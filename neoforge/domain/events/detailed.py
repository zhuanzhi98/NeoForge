"""
NeoForge 领域事件 — 补充事件定义

包含 Pipeline 执行过程中的详细状态变更事件。
"""

from dataclasses import dataclass, field
from datetime import datetime
from typing import Any, Dict, List, Optional
from .events import DomainEvent


# ═══════════════════════════════════════════════════════════════
# 游戏生命周期事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class GameRegisteredEvent(DomainEvent):
    """游戏注册事件"""
    game_name: str = ""
    game_path: str = ""
    engine_family: str = ""

@dataclass
class GameUpdatedEvent(DomainEvent):
    """游戏更新事件"""
    game_name: str = ""
    field: str = ""
    old_value: str = ""
    new_value: str = ""

@dataclass
class GameDeletedEvent(DomainEvent):
    """游戏删除事件"""
    game_name: str = ""

@dataclass
class GameScanStartedEvent(DomainEvent):
    """游戏扫描开始"""
    game_name: str = ""
    scan_depth: int = 3

@dataclass
class GameScanCompletedEvent(DomainEvent):
    """游戏扫描完成"""
    game_name: str = ""
    engine: str = ""
    classes: int = 0
    methods: int = 0
    items: int = 0
    duration_ms: float = 0.0

@dataclass
class GameScanFailedEvent(DomainEvent):
    """游戏扫描失败"""
    game_name: str = ""
    error: str = ""
    step: str = ""

# ═══════════════════════════════════════════════════════════════
# DLL 分析事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class DllAnalysisStartedEvent(DomainEvent):
    """DLL 分析开始"""
    dll_path: str = ""
    tool: str = ""

@dataclass
class DllAnalysisProgressEvent(DomainEvent):
    """DLL 分析进度"""
    dll_path: str = ""
    progress_pct: float = 0.0
    current_step: str = ""
    items_found: int = 0

@dataclass
class DllAnalysisCompletedEvent(DomainEvent):
    """DLL 分析完成"""
    dll_path: str = ""
    total_classes: int = 0
    total_methods: int = 0
    total_strings: int = 0
    total_items: int = 0
    duration_ms: float = 0.0

# ═══════════════════════════════════════════════════════════════
# IL 注入详细事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class IlWeaveProgressEvent(DomainEvent):
    """IL 织入进度"""
    dll_path: str = ""
    step: str = ""  # backup / clone / inject / verify / save
    status: str = ""  # started / completed / failed

@dataclass
class IlTypeClonedEvent(DomainEvent):
    """类型克隆完成"""
    source_type: str = ""
    target_assembly: str = ""
    fields_cloned: int = 0
    methods_cloned: int = 0

@dataclass
class IlInstructionInjectedEvent(DomainEvent):
    """IL 指令注入完成"""
    target_method: str = ""
    instruction_count: int = 0
    il_offset: int = 0

# ═══════════════════════════════════════════════════════════════
# Mod 生命周期详细事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class ModBuildStartedEvent(DomainEvent):
    """Mod 构建开始"""
    mod_name: str = ""
    mod_type: str = ""
    source_files: int = 0

@dataclass
class ModBuildProgressEvent(DomainEvent):
    """Mod 构建进度"""
    mod_name: str = ""
    step: str = ""  # generate / compile / package
    progress_pct: float = 0.0

@dataclass
class ModFeaturesGeneratedEvent(DomainEvent):
    """ModFeatures 代码生成完成"""
    mod_name: str = ""
    feature_count: int = 0
    code_size: int = 0
    features: List[str] = field(default_factory=list)

@dataclass
class ModInstalledEvent(DomainEvent):
    """Mod 安装完成"""
    mod_name: str = ""
    game_name: str = ""
    install_path: str = ""
    install_duration_ms: float = 0.0

@dataclass
class ModUninstalledEvent(DomainEvent):
    """Mod 卸载完成"""
    mod_name: str = ""
    game_name: str = ""
    rollback_performed: bool = False

@dataclass
class ModBuildFailedEvent(DomainEvent):
    """Mod 构建失败"""
    mod_name: str = ""
    reason: str = ""
    step: str = ""

# ═══════════════════════════════════════════════════════════════
# 配置事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class ConfigLoadedEvent(DomainEvent):
    """配置加载完成"""
    config_path: str = ""
    environment: str = ""

@dataclass
class ConfigReloadedEvent(DomainEvent):
    """配置重新加载"""
    reason: str = ""

@dataclass
class ConfigValidationFailedEvent(DomainEvent):
    """配置验证失败"""
    errors: List[str] = field(default_factory=list)

# ═══════════════════════════════════════════════════════════════
# 系统事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class SystemStartupEvent(DomainEvent):
    """系统启动"""
    version: str = ""
    environment: str = ""
    adapters_loaded: int = 0

@dataclass
class SystemShutdownEvent(DomainEvent):
    """系统关闭"""
    reason: str = ""
    uptime_seconds: float = 0.0

@dataclass
class HealthCheckEvent(DomainEvent):
    """健康检查"""
    status: str = ""  # healthy / unhealthy
    checks_total: int = 0
    checks_passed: int = 0

@dataclass
class ErrorEvent(DomainEvent):
    """错误事件"""
    error_code: str = ""
    error_message: str = ""
    severity: str = "ERROR"  # WARNING / ERROR / CRITICAL
    stack_trace: str = ""

@dataclass
class WarningEvent(DomainEvent):
    """警告事件"""
    warning_code: str = ""
    warning_message: str = ""
    suggestion: str = ""

# ═══════════════════════════════════════════════════════════════
# IPC / 通信事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class IpcConnectedEvent(DomainEvent):
    """IPC 连接建立"""
    pipe_name: str = ""
    mode: str = ""  # server / client

@dataclass
class IpcDisconnectedEvent(DomainEvent):
    """IPC 连接断开"""
    pipe_name: str = ""
    reason: str = ""

@dataclass
class IpcCommandReceivedEvent(DomainEvent):
    """IPC 命令接收"""
    command: str = ""
    args: List[str] = field(default_factory=list)

@dataclass
class IpcCommandSentEvent(DomainEvent):
    """IPC 命令发送"""
    command: str = ""
    args: List[str] = field(default_factory=list)
    success: bool = False

# ═══════════════════════════════════════════════════════════════
# 安全事件
# ═══════════════════════════════════════════════════════════════

@dataclass
class SecurityAuditEvent(DomainEvent):
    """安全审计事件"""
    action: str = ""
    target: str = ""
    result: str = ""  # success / failure

@dataclass
class FileIntegrityCheckEvent(DomainEvent):
    """文件完整性检查"""
    file_path: str = ""
    sha256: str = ""
    passed: bool = False

@dataclass
class BackupCreatedEvent(DomainEvent):
    """备份创建"""
    original_path: str = ""
    backup_path: str = ""
    size: int = 0

@dataclass
class RollbackEvent(DomainEvent):
    """回滚操作"""
    target_path: str = ""
    backup_path: str = ""
    success: bool = False
