"""
NeoForge 领域事件系统

事件驱动架构:
- Agent 之间通过事件解耦
- 支持同步和异步事件处理
- 内置事件日志和审计
"""

from __future__ import annotations
from dataclasses import dataclass, field
from datetime import datetime
from enum import Enum
from typing import Any, Callable, Dict, List, Optional, Set, Type
from uuid import uuid4
import asyncio
import threading
import weakref


class EventPriority(int, Enum):
    """事件优先级"""
    LOW = 0
    NORMAL = 50
    HIGH = 100
    CRITICAL = 200


@dataclass
class DomainEvent:
    """领域事件基类"""
    event_id: str = field(default_factory=lambda: str(uuid4())[:12])
    occurred_at: datetime = field(default_factory=datetime.utcnow)
    source: str = ""      # 事件来源 (agent name)
    correlation_id: Optional[str] = None   # 关联 ID（用于分布式追踪）
    
    @property
    def event_type(self) -> str:
        return self.__class__.__name__


# ═══════════════════════════════════════════════════════════════
# 引擎事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class EngineDetectedEvent(DomainEvent):
    """引擎识别完成"""
    engine_family: str = ""
    engine_variant: str = ""
    confidence: float = 0.0
    game_name: str = ""


@dataclass
class EngineIdentificationFailedEvent(DomainEvent):
    """引擎识别失败"""
    game_path: str = ""
    reason: str = ""
    attempted_methods: List[str] = field(default_factory=list)


# ═══════════════════════════════════════════════════════════════
# 反编译事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class DecompileStartedEvent(DomainEvent):
    """反编译开始"""
    dll_path: str = ""
    tool: str = ""    # ikdasm / monodis / strings


@dataclass
class DecompileCompletedEvent(DomainEvent):
    """反编译完成"""
    dll_path: str = ""
    total_classes: int = 0
    total_methods: int = 0
    total_strings: int = 0
    duration_ms: float = 0.0


@dataclass
class InjectionPointsFoundEvent(DomainEvent):
    """注入点发现"""
    points: List[Dict] = field(default_factory=list)
    count: int = 0


@dataclass
class ItemsDiscoveredEvent(DomainEvent):
    """物品/道具 ID 发现"""
    item_count: int = 0
    item_ids: List[str] = field(default_factory=list)
    cc_effect_count: int = 0


# ═══════════════════════════════════════════════════════════════
# IL 注入事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class InjectionStartedEvent(DomainEvent):
    """IL 注入开始"""
    dll_path: str = ""
    target_class: str = ""
    target_method: str = ""
    strategy: str = ""


@dataclass
class InjectionCompletedEvent(DomainEvent):
    """IL 注入完成"""
    dll_path: str = ""
    backup_path: str = ""
    injection_count: int = 0
    methods_injected: List[str] = field(default_factory=list)


@dataclass
class InjectionVerifiedEvent(DomainEvent):
    """IL 注入验证"""
    passed: bool = False
    checks_total: int = 0
    checks_passed: int = 0
    verification_details: str = ""


@dataclass
class InjectionFailedEvent(DomainEvent):
    """IL 注入失败"""
    dll_path: str = ""
    error: str = ""
    rollback_performed: bool = False


# ═══════════════════════════════════════════════════════════════
# Pipeline 事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class PipelineStartedEvent(DomainEvent):
    """流水线启动"""
    pipeline_id: str = ""
    game_name: str = ""
    total_steps: int = 0
    agent_chain: List[str] = field(default_factory=list)


@dataclass
class PipelineStepStartedEvent(DomainEvent):
    """流水线步骤开始"""
    pipeline_id: str = ""
    step_index: int = 0
    step_name: str = ""
    agent_name: str = ""


@dataclass
class PipelineStepCompletedEvent(DomainEvent):
    """流水线步骤完成"""
    pipeline_id: str = ""
    step_index: int = 0
    step_name: str = ""
    duration_ms: float = 0.0
    message: str = ""


@dataclass
class PipelineStepFailedEvent(DomainEvent):
    """流水线步骤失败"""
    pipeline_id: str = ""
    step_index: int = 0
    step_name: str = ""
    error: str = ""
    can_resume_from: int = 0


@dataclass
class PipelineCompletedEvent(DomainEvent):
    """流水线完成"""
    pipeline_id: str = ""
    total_duration_ms: float = 0.0
    steps_completed: int = 0
    steps_failed: int = 0
    game_name: str = ""


# ═══════════════════════════════════════════════════════════════
# Mod 事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class ModGeneratedEvent(DomainEvent):
    """Mod 生成完成"""
    mod_name: str = ""
    mod_type: str = ""
    feature_count: int = 0
    source_file_count: int = 0


@dataclass
class ModInstalledEvent(DomainEvent):
    """Mod 安装完成"""
    mod_name: str = ""
    game_name: str = ""
    install_path: str = ""


@dataclass
class ModBuildFailedEvent(DomainEvent):
    """Mod 构建失败"""
    mod_name: str = ""
    reason: str = ""


# ═══════════════════════════════════════════════════════════════
# 事件总线
# ═══════════════════════════════════════════════════════════════

EventHandler = Callable[[DomainEvent], None]
AsyncEventHandler = Callable[[DomainEvent], Any]


class EventBus:
    """
    事件总线 — 单例模式
    
    支持:
    - 同步事件订阅/发布
    - 异步事件订阅/发布
    - 事件优先级
    - 弱引用（防止内存泄漏）
    - 事件日志
    """
    
    _instance: Optional[EventBus] = None
    _lock = threading.Lock()
    
    def __new__(cls) -> EventBus:
        if cls._instance is None:
            with cls._lock:
                if cls._instance is None:
                    cls._instance = super().__new__(cls)
                    cls._instance._initialized = False
        return cls._instance
    
    def __init__(self):
        if self._initialized:
            return
        
        self._sync_handlers: Dict[Type[DomainEvent], List[tuple]] = {}
        self._async_handlers: Dict[Type[DomainEvent], List[tuple]] = {}
        self._event_log: List[DomainEvent] = []
        self._max_log_size: int = 10000
        self._initialized = True
    
    def subscribe(self, event_type: Type[DomainEvent], 
                  handler: EventHandler,
                  priority: EventPriority = EventPriority.NORMAL):
        """订阅同步事件"""
        if event_type not in self._sync_handlers:
            self._sync_handlers[event_type] = []
        self._sync_handlers[event_type].append((priority, weakref.ref(handler) if hasattr(handler, '__self__') else handler))
        self._sync_handlers[event_type].sort(key=lambda x: x[0].value, reverse=True)
    
    def subscribe_async(self, event_type: Type[DomainEvent],
                        handler: AsyncEventHandler,
                        priority: EventPriority = EventPriority.NORMAL):
        """订阅异步事件"""
        if event_type not in self._async_handlers:
            self._async_handlers[event_type] = []
        self._async_handlers[event_type].append((priority, handler))
        self._async_handlers[event_type].sort(key=lambda x: x[0].value, reverse=True)
    
    def unsubscribe(self, event_type: Type[DomainEvent], 
                    handler: EventHandler) -> bool:
        """取消订阅"""
        if event_type in self._sync_handlers:
            before = len(self._sync_handlers[event_type])
            self._sync_handlers[event_type] = [
                (p, h) for p, h in self._sync_handlers[event_type]
                if h is not handler
            ]
            return len(self._sync_handlers[event_type]) < before
        return False
    
    def publish(self, event: DomainEvent):
        """发布同步事件"""
        self._log_event(event)
        handlers = self._sync_handlers.get(type(event), [])
        for priority, handler in handlers:
            try:
                actual = handler() if isinstance(handler, weakref.ref) else handler
                if actual is None:
                    continue
                actual(event)
            except Exception as e:
                # 事件处理不应中断总线
                self._log_event(EventHandlerErrorEvent(
                    source="EventBus",
                    handler=str(handler),
                    error=str(e),
                ))
    
    async def publish_async(self, event: DomainEvent):
        """发布异步事件"""
        self._log_event(event)
        handlers = self._async_handlers.get(type(event), [])
        for priority, handler in handlers:
            try:
                result = handler(event)
                if asyncio.iscoroutine(result):
                    await result
            except Exception as e:
                pass
    
    def _log_event(self, event: DomainEvent):
        self._event_log.append(event)
        if len(self._event_log) > self._max_log_size:
            self._event_log = self._event_log[-self._max_log_size // 2:]
    
    def get_log(self, event_type: Type[DomainEvent] = None, 
                limit: int = 100) -> List[DomainEvent]:
        """获取事件日志"""
        events = self._event_log
        if event_type:
            events = [e for e in events if isinstance(e, event_type)]
        return events[-limit:]
    
    def clear_log(self):
        self._event_log.clear()


@dataclass
class EventHandlerErrorEvent(DomainEvent):
    """事件处理器错误（内部事件）"""
    handler: str = ""
    error: str = ""


# 全局事件总线实例
event_bus = EventBus()
