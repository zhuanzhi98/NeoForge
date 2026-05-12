"""
NeoForge Pipeline — 6 步长链推理流水线编排器

流水线结构（单向 DAG）:
  [1.引擎识别] → [2.反编译] → [3.IL织入] → [4.Trainer构建] → [5.质检] → [6.交付]

每一步的输出是下一步的输入。失败时支持断点续跑。
"""

from typing import List, Optional, Dict, Callable
from dataclasses import dataclass, field
from pathlib import Path
import time

from .context import PipelineContext
from .agent_base import BaseAgent, AgentResult


@dataclass
class PipelineStep:
    """流水线步骤"""
    agent: BaseAgent
    name: str
    status: str = "pending"     # pending / running / done / failed / skipped
    result: Optional[AgentResult] = None
    duration_ms: float = 0.0


class Pipeline:
    """
    NeoForge 流水线编排器
    
    支持:
    - 线性执行（默认）
    - 断点续跑（从指定步骤开始）
    - 步骤跳过
    - 失败时停止并报告
    """
    
    def __init__(self, name: str = "NeoForge Pipeline"):
        self.name = name
        self.steps: List[PipelineStep] = []
        self.ctx: Optional[PipelineContext] = None
        
    def add_agent(self, agent: BaseAgent) -> "Pipeline":
        """添加一个 Agent 到流水线末尾"""
        step = PipelineStep(
            agent=agent,
            name=agent.chinese_name,
        )
        self.steps.append(step)
        return self
    
    def add_agents(self, agents: List[BaseAgent]) -> "Pipeline":
        """批量添加 Agent"""
        for a in agents:
            self.add_agent(a)
        return self
    
    def skip(self, agent_name: str) -> "Pipeline":
        """标记某个 Agent 为跳过"""
        for s in self.steps:
            if s.agent.name == agent_name:
                s.status = "skipped"
        return self
    
    def run(self, ctx: PipelineContext, from_step: int = 0) -> PipelineContext:
        """
        执行流水线
        
        Args:
            ctx: 流水线上下文
            from_step: 从第几步开始（0-indexed），用于断点续跑
        
        Returns:
            PipelineContext: 更新后的上下文
        """
        self.ctx = ctx
        total = len(self.steps)
        
        print(f"\n{'='*60}")
        print(f"🚀 {self.name} — 启动")
        print(f"游戏: {ctx.game.name or '(未指定)'}")
        print(f"流水线: {' → '.join(s.agent.chinese_name for s in self.steps if s.status != 'skipped')}")
        print(f"{'='*60}\n")
        
        ctx.log("Pipeline", f"启动，共 {total} 步")
        
        for i, step in enumerate(self.steps):
            if i < from_step:
                step.status = "skipped"
                continue
            
            if step.status == "skipped":
                ctx.log("Pipeline", f"跳过: {step.name}")
                continue
            
            # 执行步骤
            t0 = time.time()
            step.status = "running"
            ctx.log("Pipeline", f"▶ 第 {i+1}/{total} 步: {step.name}")
            
            try:
                step.result = step.agent.run(ctx)
                step.duration_ms = (time.time() - t0) * 1000
                
                if step.result.success:
                    step.status = "done"
                    ctx.log("Pipeline", 
                        f"✅ {step.name} — 完成 ({step.duration_ms:.0f}ms)")
                else:
                    step.status = "failed"
                    ctx.log("Pipeline", 
                        f"❌ {step.name} — 失败: {step.result.message}")
                    self._print_summary()
                    raise RuntimeError(
                        f"流水线在第 {i+1} 步失败: {step.name}\n"
                        f"原因: {step.result.message}\n"
                        f"断点续跑: pipeline.run(ctx, from_step={i})"
                    )
                    
            except Exception as e:
                step.status = "failed"
                step.duration_ms = (time.time() - t0) * 1000
                step.result = AgentResult(
                    success=False,
                    message=str(e)
                )
                ctx.log("Pipeline", f"💥 {step.name} — 异常: {e}")
                self._print_summary()
                raise
        
        ctx.log("Pipeline", "🎉 流水线全部完成")
        self._print_summary()
        return ctx
    
    def _print_summary(self):
        """打印流水线执行摘要"""
        print(f"\n{'─'*60}")
        print(f"📊 流水线执行摘要")
        print(f"{'─'*60}")
        
        for i, step in enumerate(self.steps):
            icon = {
                "done": "✅", "running": "🔄",
                "failed": "❌", "skipped": "⏭️",
                "pending": "⏳"
            }.get(step.status, "❓")
            
            dur = f"({step.duration_ms:.0f}ms)" if step.duration_ms else ""
            msg = step.result.message[:80] if step.result else ""
            print(f"  {icon} {i+1}. {step.name} {step.status} {dur}")
            if msg:
                print(f"      {msg}")
        
        print(f"{'─'*60}\n")
    
    def status(self) -> List[Dict]:
        """返回流水线状态"""
        return [
            {
                "step": i + 1,
                "agent": s.agent.name,
                "name": s.name,
                "status": s.status,
                "duration_ms": s.duration_ms,
                "message": s.result.message if s.result else "",
            }
            for i, s in enumerate(self.steps)
        ]
