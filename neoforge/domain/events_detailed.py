"""
NeoForge 详细事件定义 — 独立模块
"""
from dataclasses import dataclass, field
from datetime import datetime
from typing import List, Optional
from .events import DomainEvent

@dataclass
class GameRegisteredEvent(DomainEvent):
    game_name: str = ""
    game_path: str = ""

@dataclass  
class GameScanCompletedEvent(DomainEvent):
    game_name: str = ""
    engine: str = ""
    classes: int = 0
    methods: int = 0
    duration_ms: float = 0.0

@dataclass
class DllAnalysisCompletedEvent(DomainEvent):
    dll_path: str = ""
    total_classes: int = 0
    total_methods: int = 0
    total_strings: int = 0
    duration_ms: float = 0.0

@dataclass
class IlWeaveProgressEvent(DomainEvent):
    dll_path: str = ""
    step: str = ""
    status: str = ""

@dataclass
class ModBuildStartedEvent(DomainEvent):
    mod_name: str = ""
    mod_type: str = ""

@dataclass
class ModBuildProgressEvent(DomainEvent):
    mod_name: str = ""
    step: str = ""
    progress_pct: float = 0.0

@dataclass
class SystemStartupEvent(DomainEvent):
    version: str = ""
    environment: str = ""
    adapters_loaded: int = 0

@dataclass
class SystemShutdownEvent(DomainEvent):
    reason: str = ""
    uptime_seconds: float = 0.0

@dataclass
class ErrorEvent(DomainEvent):
    error_code: str = ""
    error_message: str = ""
    severity: str = "ERROR"

@dataclass
class IpcConnectedEvent(DomainEvent):
    pipe_name: str = ""
    mode: str = ""

@dataclass
class SecurityAuditEvent(DomainEvent):
    action: str = ""
    target: str = ""
    result: str = ""

@dataclass
class BackupCreatedEvent(DomainEvent):
    original_path: str = ""
    backup_path: str = ""
    size: int = 0

@dataclass
class RollbackEvent(DomainEvent):
    target_path: str = ""
    backup_path: str = ""
    success: bool = False
