"""
NeoForge 领域模型 — 核心实体与值对象

遵循 DDD (Domain-Driven Design) 原则:
- 实体 (Entity): 有唯一标识，可变
- 值对象 (Value Object): 无标识，不可变
- 聚合根 (Aggregate Root): 实体，维护一致性边界
"""

from __future__ import annotations
from dataclasses import dataclass, field
from datetime import datetime
from enum import Enum, auto
from pathlib import Path
from typing import Optional, List, Dict, Any, Set, ClassVar
from uuid import UUID, uuid4
import hashlib


# ═══════════════════════════════════════════════════════════════
# 标识类型
# ═══════════════════════════════════════════════════════════════

@dataclass(frozen=True)
class GameId:
    """游戏唯一标识"""
    value: UUID = field(default_factory=uuid4)
    
    def __str__(self) -> str:
        return str(self.value)[:8]


@dataclass(frozen=True)
class ModId:
    """Mod 唯一标识"""
    value: UUID = field(default_factory=uuid4)
    
    def __str__(self) -> str:
        return str(self.value)[:8]


@dataclass(frozen=True)
class AgentId:
    """Agent 唯一标识"""
    value: str
    
    def __str__(self) -> str:
        return self.value


@dataclass(frozen=True)
class PipelineId:
    """流水线运行唯一标识"""
    value: UUID = field(default_factory=uuid4)


# ═══════════════════════════════════════════════════════════════
# 值对象
# ═══════════════════════════════════════════════════════════════

class EngineFamily(str, Enum):
    """引擎家族"""
    GODOT = "godot"
    UNITY = "unity"
    UNREAL = "unreal"
    RE_ENGINE = "re_engine"
    SOURCE = "source"
    CUSTOM = "custom"
    UNKNOWN = "unknown"


class GodotVariant(str, Enum):
    """Godot 变体"""
    GODOT3_GDS = "godot3_gds"
    GODOT3_CS = "godot3_cs"
    GODOT4_GDS = "godot4_gds"
    GODOT4_NET = "godot4_net"


class UnityVariant(str, Enum):
    """Unity 变体"""
    MONO = "mono"
    IL2CPP = "il2cpp"


class UnrealVariant(str, Enum):
    """Unreal 变体"""
    UE4 = "ue4"
    UE5 = "ue5"


@dataclass(frozen=True)
class EngineVersion:
    """引擎版本"""
    major: int
    minor: int = 0
    patch: int = 0
    
    def __str__(self) -> str:
        return f"{self.major}.{self.minor}.{self.patch}"
    
    @classmethod
    def parse(cls, version_str: str) -> EngineVersion:
        parts = version_str.replace("v", "").split(".")
        nums = [int(p) for p in parts[:3]]
        while len(nums) < 3:
            nums.append(0)
        return cls(*nums[:3])


@dataclass(frozen=True)
class DotNetVersion:
    """.NET 运行时版本"""
    version: EngineVersion
    
    @property
    def is_coreclr(self) -> bool:
        return self.version.major >= 5
    
    @property
    def is_mono(self) -> bool:
        return self.version.major < 5


@dataclass(frozen=True)
class FileFingerprint:
    """文件指纹 — 用于引擎识别"""
    filename: str
    magic_bytes: Optional[bytes] = None
    exists: bool = False
    
    @property
    def present(self) -> bool:
        return self.exists


@dataclass(frozen=True)
class ModFeature:
    """Mod 功能定义"""
    name: str                        # 显示名称，如 "上帝模式"
    key: str                         # 内部键名，如 "god_mode"
    category: str = "gameplay"       # 分类: gameplay/visual/utility
    hotkey: Optional[str] = None     # 热键，如 "F2"
    description: str = ""
    requires: List[str] = field(default_factory=list)  # 依赖的类/字段
    default_enabled: bool = False


@dataclass(frozen=True)
class InjectionPoint:
    """IL 注入点"""
    target_class: str
    target_method: str
    strategy: str                    # cecil_prepend / cecil_append / cecil_replace
    il_offset: int = 0
    priority: int = 100
    description: str = ""
    required_fields: List[str] = field(default_factory=list)
    call_signature: str = ""         # 要插入的 call 方法签名


# ═══════════════════════════════════════════════════════════════
# 实体 — Engine (聚合根)
# ═══════════════════════════════════════════════════════════════

@dataclass
class Engine:
    """引擎信息 — 聚合根"""
    family: EngineFamily
    variant: Optional[str] = None
    version: Optional[EngineVersion] = None
    dotnet: Optional[DotNetVersion] = None
    
    # 引擎特征
    fingerprints: List[FileFingerprint] = field(default_factory=list)
    confidence: float = 0.0          # 识别置信度 0-1
    detected_at: Optional[datetime] = None
    
    # 引擎特定信息
    metadata: Dict[str, Any] = field(default_factory=dict)
    
    @property
    def is_identified(self) -> bool:
        return self.family != EngineFamily.UNKNOWN
    
    @property
    def is_godot(self) -> bool:
        return self.family == EngineFamily.GODOT
    
    @property
    def is_godot_net(self) -> bool:
        return self.family == EngineFamily.GODOT and self.variant in (
            GodotVariant.GODOT4_NET.value, GodotVariant.GODOT3_CS.value
        )
    
    @property
    def is_unity_il2cpp(self) -> bool:
        return self.family == EngineFamily.UNITY and self.variant == UnityVariant.IL2CPP.value
    
    @property
    def is_unity_mono(self) -> bool:
        return self.family == EngineFamily.UNITY and self.variant == UnityVariant.MONO.value
    
    @property
    def display_name(self) -> str:
        parts = [self.family.value]
        if self.variant:
            parts.append(self.variant)
        if self.version:
            parts.append(str(self.version))
        return " ".join(parts)
    
    def add_fingerprint(self, filename: str, exists: bool, magic: Optional[bytes] = None):
        fp = FileFingerprint(filename=filename, magic_bytes=magic, exists=exists)
        self.fingerprints.append(fp)
    
    def mark_detected(self):
        self.detected_at = datetime.utcnow()


# ═══════════════════════════════════════════════════════════════
# 实体 — Game (聚合根)
# ═══════════════════════════════════════════════════════════════

@dataclass
class Game:
    """游戏 — 聚合根"""
    id: GameId = field(default_factory=GameId)
    name: str = ""
    
    # 路径信息
    install_path: Optional[Path] = None
    executable_path: Optional[Path] = None
    data_path: Optional[Path] = None
    
    # 引擎
    engine: Engine = field(default_factory=lambda: Engine(EngineFamily.UNKNOWN))
    
    # DLL 信息
    main_dll_path: Optional[Path] = None
    dll_backup_path: Optional[Path] = None
    dll_patched_path: Optional[Path] = None
    
    # 反编译结果
    total_classes: int = 0
    total_methods: int = 0
    total_fields: int = 0
    key_classes: List[str] = field(default_factory=list)
    item_ids: List[str] = field(default_factory=list)
    
    # 注入点
    injection_points: List[InjectionPoint] = field(default_factory=list)
    
    # Mod
    features: List[ModFeature] = field(default_factory=list)
    mods_installed: List[ModId] = field(default_factory=list)
    
    # 元数据
    created_at: datetime = field(default_factory=datetime.utcnow)
    updated_at: datetime = field(default_factory=datetime.utcnow)
    tags: Set[str] = field(default_factory=set)
    
    def __post_init__(self):
        if self.install_path and isinstance(self.install_path, str):
            self.install_path = Path(self.install_path)
        if self.executable_path and isinstance(self.executable_path, str):
            self.executable_path = Path(self.executable_path)
        if self.data_path and isinstance(self.data_path, str):
            self.data_path = Path(self.data_path)
        if self.main_dll_path and isinstance(self.main_dll_path, str):
            self.main_dll_path = Path(self.main_dll_path)
    
    @property
    def mod_count(self) -> int:
        return len(self.mods_installed)
    
    @property
    def feature_count(self) -> int:
        return len(self.features)
    
    def add_feature(self, feature: ModFeature):
        if feature.key not in {f.key for f in self.features}:
            self.features.append(feature)
            self.touch()
    
    def remove_feature(self, key: str):
        self.features = [f for f in self.features if f.key != key]
        self.touch()
    
    def has_feature(self, key: str) -> bool:
        return any(f.key == key for f in self.features)
    
    def get_feature(self, key: str) -> Optional[ModFeature]:
        for f in self.features:
            if f.key == key:
                return f
        return None
    
    def add_injection_point(self, point: InjectionPoint):
        if point not in self.injection_points:
            self.injection_points.append(point)
    
    def touch(self):
        self.updated_at = datetime.utcnow()
    
    def summary(self) -> Dict[str, Any]:
        return {
            "id": str(self.id),
            "name": self.name,
            "engine": self.engine.display_name,
            "confidence": self.engine.confidence,
            "classes": self.total_classes,
            "methods": self.total_methods,
            "features": self.feature_count,
            "mods": self.mod_count,
            "injection_points": len(self.injection_points),
            "path": str(self.install_path) if self.install_path else None,
        }


# ═══════════════════════════════════════════════════════════════
# 实体 — Mod (聚合根)
# ═══════════════════════════════════════════════════════════════

@dataclass
class Mod:
    """Mod — 聚合根"""
    id: ModId = field(default_factory=ModId)
    game_id: Optional[GameId] = None
    
    # 基本信息
    name: str = ""
    version: str = "1.0.0"
    author: str = "NeoForge"
    description: str = ""
    
    # Mod 类型
    mod_type: str = "cecil_embed"    # cecil_embed / native_trainer / harmony / resource
    
    # 功能
    features: List[ModFeature] = field(default_factory=list)
    
    # 文件
    source_files: List[str] = field(default_factory=list)
    build_output: Optional[str] = None
    
    # 安装信息
    installed: bool = False
    installed_at: Optional[datetime] = None
    
    # 状态
    build_status: str = "pending"    # pending / building / built / verified / failed / installed
    verify_status: str = "pending"   # pending / passed / failed
    
    created_at: datetime = field(default_factory=datetime.utcnow)
    updated_at: datetime = field(default_factory=datetime.utcnow)


# ═══════════════════════════════════════════════════════════════
# 值对象 — Pipeline
# ═══════════════════════════════════════════════════════════════

class PipelineStatus(str, Enum):
    PENDING = "pending"
    RUNNING = "running"
    COMPLETED = "completed"
    FAILED = "failed"
    CANCELLED = "cancelled"
    PAUSED = "paused"


class StepStatus(str, Enum):
    PENDING = "pending"
    RUNNING = "running"
    COMPLETED = "completed"
    FAILED = "failed"
    SKIPPED = "skipped"
    CANCELLED = "cancelled"


@dataclass
class PipelineStep:
    """流水线步骤"""
    name: str
    agent: str
    status: StepStatus = StepStatus.PENDING
    started_at: Optional[datetime] = None
    completed_at: Optional[datetime] = None
    duration_ms: float = 0.0
    message: str = ""
    error: Optional[str] = None
    retry_count: int = 0
    metadata: Dict[str, Any] = field(default_factory=dict)
    
    @property
    def is_done(self) -> bool:
        return self.status in (StepStatus.COMPLETED, StepStatus.FAILED, 
                               StepStatus.SKIPPED, StepStatus.CANCELLED)
    
    @property
    def is_success(self) -> bool:
        return self.status in (StepStatus.COMPLETED, StepStatus.SKIPPED)
    
    def start(self):
        self.status = StepStatus.RUNNING
        self.started_at = datetime.utcnow()
    
    def complete(self, message: str = ""):
        self.status = StepStatus.COMPLETED
        self.completed_at = datetime.utcnow()
        self.message = message
        if self.started_at:
            self.duration_ms = (self.completed_at - self.started_at).total_seconds() * 1000
    
    def fail(self, error: str = ""):
        self.status = StepStatus.FAILED
        self.completed_at = datetime.utcnow()
        self.error = error
        if self.started_at:
            self.duration_ms = (self.completed_at - self.started_at).total_seconds() * 1000


@dataclass
class PipelineRun:
    """一次流水线执行"""
    id: PipelineId = field(default_factory=PipelineId)
    game_id: Optional[GameId] = None
    game_name: str = ""
    
    status: PipelineStatus = PipelineStatus.PENDING
    steps: List[PipelineStep] = field(default_factory=list)
    
    # 时间
    started_at: Optional[datetime] = None
    completed_at: Optional[datetime] = None
    
    # 结果
    total_steps: int = 0
    completed_steps: int = 0
    failed_steps: int = 0
    skipped_steps: int = 0
    
    # 日志
    logs: List[str] = field(default_factory=list)
    
    # 上下文
    context: Dict[str, Any] = field(default_factory=dict)
    
    @property
    def duration_seconds(self) -> float:
        if self.started_at:
            end = self.completed_at or datetime.utcnow()
            return (end - self.started_at).total_seconds()
        return 0.0
    
    @property
    def progress_pct(self) -> float:
        if self.total_steps == 0:
            return 0.0
        return self.completed_steps / self.total_steps * 100
    
    def add_step(self, name: str, agent: str) -> PipelineStep:
        step = PipelineStep(name=name, agent=agent)
        self.steps.append(step)
        self.total_steps = len(self.steps)
        return step
    
    def log(self, agent: str, message: str):
        entry = f"[{agent}] {datetime.utcnow().strftime('%H:%M:%S')} {message}"
        self.logs.append(entry)
        if len(self.logs) > 10000:
            self.logs = self.logs[-5000:]
    
    def to_dict(self) -> Dict[str, Any]:
        return {
            "id": str(self.id.value)[:8],
            "game": self.game_name,
            "status": self.status.value,
            "progress": f"{self.progress_pct:.0f}%",
            "duration": f"{self.duration_seconds:.1f}s",
            "steps": [
                {
                    "name": s.name,
                    "agent": s.agent,
                    "status": s.status.value,
                    "duration_ms": s.duration_ms,
                    "message": s.message[:100] if s.message else "",
                    "error": s.error[:100] if s.error else None,
                }
                for s in self.steps
            ],
            "log_count": len(self.logs),
        }
