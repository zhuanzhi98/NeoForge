"""
NeoForge 应用层 — 流水线编排服务

完整的 6 Agent 流水线编排，支持:
- 线性执行
- 断点续跑
- 并行步骤
- 重试与超时
- 事件通知
"""

from __future__ import annotations
from datetime import datetime
from pathlib import Path
from typing import Any, Callable, Dict, List, Optional, Tuple
import time

from neoforge.domain.models.entities import (
    Game, GameId, Engine, PipelineRun, PipelineStep, PipelineId,
    PipelineStatus, StepStatus,
)
from neoforge.domain.exceptions import PipelineStepFailedError
from neoforge.domain.events import (
    event_bus,
    PipelineStartedEvent, PipelineStepStartedEvent,
    PipelineStepCompletedEvent, PipelineStepFailedEvent,
    PipelineCompletedEvent,
)
from neoforge.infrastructure.logging.logger import get_logger
from neoforge.infrastructure.persistence.store import repos


class PipelineOrchestrator:
    """
    流水线编排器
    
    负责:
    - 构建流水线步骤
    - 按序执行
    - 错误处理和重试
    - 事件发布
    """
    
    # 默认流水线步骤定义
    DEFAULT_STEPS = [
        {"name": "引擎识别", "agent": "fingerprinter", "retry": 1, "timeout": 30},
        {"name": "IL反编译", "agent": "decompiler", "retry": 2, "timeout": 120},
        {"name": "IL织入", "agent": "il_weaver", "retry": 2, "timeout": 180},
        {"name": "代码生成", "agent": "code_generator", "retry": 1, "timeout": 60},
        {"name": "质量验证", "agent": "validator", "retry": 2, "timeout": 60},
        {"name": "打包交付", "agent": "deliverer", "retry": 1, "timeout": 30},
    ]
    
    def __init__(self):
        self._logger = get_logger("pipeline")
        self._handlers: Dict[str, Callable] = {}
        self._running: Dict[str, PipelineRun] = {}
    
    def register_handler(self, agent_name: str, handler: Callable):
        """注册 Agent 处理器"""
        self._handlers[agent_name] = handler
    
    def build_pipeline(self, game: Game, 
                       steps: List[str] = None,
                       from_step: int = 0) -> PipelineRun:
        """构建流水线"""
        run = PipelineRun(
            game_id=game.id,
            game_name=game.name,
        )
        
        step_defs = self.DEFAULT_STEPS
        if steps:
            step_defs = [s for s in step_defs if s["agent"] in steps]
        
        for i, sd in enumerate(step_defs):
            if i < from_step:
                step = PipelineStep(
                    name=sd["name"],
                    agent=sd["agent"],
                    status=StepStatus.SKIPPED,
                )
            else:
                step = PipelineStep(
                    name=sd["name"],
                    agent=sd["agent"],
                    status=StepStatus.PENDING,
                )
                step.metadata["retry_max"] = sd["retry"]
                step.metadata["timeout"] = sd["timeout"]
            
            run.add_step(sd["name"], sd["agent"])
            run.steps[-1] = step
        
        return run
    
    def execute(self, run: PipelineRun, 
                context: Dict[str, Any] = None) -> PipelineRun:
        """执行流水线"""
        run.status = PipelineStatus.RUNNING
        run.started_at = datetime.utcnow()
        run.context = context or {}
        
        # 持久化
        repos.pipelines.add(run)
        
        # 发布事件
        event_bus.publish(PipelineStartedEvent(
            source="orchestrator",
            pipeline_id=str(run.id.value)[:8],
            game_name=run.game_name,
            total_steps=run.total_steps,
            agent_chain=[s.agent for s in run.steps],
        ))
        
        self._logger.info(f"启动流水线: {run.game_name}", 
                         pipeline_id=str(run.id.value)[:8])
        
        try:
            for i, step in enumerate(run.steps):
                if step.status == StepStatus.SKIPPED:
                    run.skipped_steps += 1
                    continue
                
                # 重试循环
                max_retry = step.metadata.get("retry_max", 1)
                timeout = step.metadata.get("timeout", 60)
                success = False
                
                for attempt in range(max_retry + 1):
                    try:
                        step.retry_count = attempt
                        success = self._execute_step(run, step, i, timeout)
                        if success:
                            break
                        
                        if attempt < max_retry:
                            self._logger.warning(
                                f"重试 {step.name} ({attempt+1}/{max_retry})",
                                pipeline_id=str(run.id.value)[:8]
                            )
                            time.sleep(1.0)
                    except Exception as e:
                        step.error = str(e)
                
                if not success and not step.is_success:
                    step.fail(step.error or "未知错误")
                    run.failed_steps += 1
                    
                    event_bus.publish(PipelineStepFailedEvent(
                        source="orchestrator",
                        pipeline_id=str(run.id.value)[:8],
                        step_index=i,
                        step_name=step.name,
                        error=step.error or "",
                        can_resume_from=i,
                    ))
                    
                    run.status = PipelineStatus.FAILED
                    break
                
                run.completed_steps += 1
            
            if run.status != PipelineStatus.FAILED:
                run.status = PipelineStatus.COMPLETED
            
        except Exception as e:
            run.status = PipelineStatus.FAILED
            self._logger.error(f"流水线异常: {e}")
        
        finally:
            run.completed_at = datetime.utcnow()
            repos.pipelines.update(run)
            
            event_bus.publish(PipelineCompletedEvent(
                source="orchestrator",
                pipeline_id=str(run.id.value)[:8],
                total_duration_ms=run.duration_seconds * 1000,
                steps_completed=run.completed_steps,
                steps_failed=run.failed_steps,
                game_name=run.game_name,
            ))
        
        return run
    
    def _execute_step(self, run: PipelineRun, step: PipelineStep, 
                      index: int, timeout: int) -> bool:
        """执行单个步骤"""
        step.start()
        
        event_bus.publish(PipelineStepStartedEvent(
            source="orchestrator",
            pipeline_id=str(run.id.value)[:8],
            step_index=index,
            step_name=step.name,
            agent_name=step.agent,
        ))
        
        handler = self._handlers.get(step.agent)
        if handler is None:
            step.complete("跳过（无处理器）")
            return True
        
        try:
            result = handler(run.context)
            
            if isinstance(result, dict) and not result.get("success", True):
                step.error = result.get("message", "未知错误")
                return False
            
            step.complete(result.get("message", "") if isinstance(result, dict) else str(result))
            
            event_bus.publish(PipelineStepCompletedEvent(
                source="orchestrator",
                pipeline_id=str(run.id.value)[:8],
                step_index=index,
                step_name=step.name,
                duration_ms=step.duration_ms,
                message=step.message,
            ))
            
            return True
            
        except Exception as e:
            step.error = str(e)
            return False
    
    def resume(self, pipeline_id: PipelineId, 
               from_step: int) -> Optional[PipelineRun]:
        """断点续跑"""
        run = repos.pipelines.get(pipeline_id)
        if not run:
            return None
        
        # 重置后续步骤
        for i, step in enumerate(run.steps):
            if i >= from_step:
                step.status = StepStatus.PENDING
                step.error = None
        
        return self.execute(run, run.context)
    
    def cancel(self, pipeline_id: PipelineId) -> bool:
        """取消流水线"""
        run = repos.pipelines.get(pipeline_id)
        if run and run.status == PipelineStatus.RUNNING:
            run.status = PipelineStatus.CANCELLED
            run.completed_at = datetime.utcnow()
            repos.pipelines.update(run)
            return True
        return False
    
    def get_status(self, pipeline_id: PipelineId) -> Optional[Dict[str, Any]]:
        """获取流水线状态"""
        run = repos.pipelines.get(pipeline_id)
        if run:
            return run.to_dict()
        return None


# 全局编排器
orchestrator = PipelineOrchestrator()
