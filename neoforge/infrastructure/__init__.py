"""
NeoForge 基础设施层 — 统一初始化模块

包含 __init__.py 和模块索引，以及所有基础设施子模块的注册。
"""

from .config.loader import NeoForgeConfig, ConfigLoader, config_loader
from .logging.logger import AgentLogger, LoggerFactory, JsonFormatter, ColoredFormatter, get_logger
from .persistence.store import (
    JsonStore, JsonGameRepository, JsonModRepository, 
    JsonPipelineRepository, RepositoryFactory, repos,
)
from .persistence.migrations import MigrationManager, MigrationRegistry, migration_manager
from .persistence.serializers import (
    Serializer, GameSerializer, PipelineSerializer,
    BinarySerializer, DateTimeEncoder, DateTimeDecoder,
    SchemaVersion, serializer,
)
from .adapters.tools import (
    IkdasmAdapter, StringsAdapter, CecilAdapter,
    MemoryScannerAdapter, AdapterFactory, adapters,
)
from .adapters.codegen import ModFeaturesGenerator, CppTrainerGenerator
from .adapters.fingerprints import (
    FingerprintMatcher, FINGERPRINT_DATABASE,
    GODOT4_NET, GODOT4_GDS, GODOT3_CS,
    UNITY_IL2CPP, UNITY_MONO, UNITY_2022,
    UE4, UE5, RE_ENGINE, SOURCE2, SOURCE1,
)
from .adapters.analyzer import (
    GameAnalyzer, PatternMatcher,
    ClassInfo, MethodInfo, FieldInfo, PropertyInfo,
)
from .adapters.scaffolder import ProjectScaffolder
from .adapters.unity_il2cpp import (
    GlobalMetadataParser, Il2CppMemoryScanner, Il2CppTypeResolver,
    Il2CppGameAdapter, Il2CppClass, Il2CppMethod, Il2CppField,
    Il2CppTypeEnum, Il2CppType, MemoryRegion,
)
from .adapters.ipc import (
    NamedPipeIPC, PipeServer, PipeClient, PipeProtocol,
    CommandRegistry, TrainerCommands, ModCommands,
)
from .monitoring.health import (
    SystemMonitor, HealthChecker, MetricsRegistry,
    PerformanceTimer, MetricPoint, monitor,
)
from .monitoring.benchmarks import (
    BenchmarkSuite, BenchmarkResult, InjectionBenchmarks,
    PerformanceMonitor, benchmark_suite, perf_monitor,
)
from .security.validator import (
    BackupManager, SandboxValidator, InjectionValidator,
    SecurityAuditor, PermissionsChecker, FileIntegrity,
    backup_manager, security_auditor,
)

__all__ = [
    # Config
    "NeoForgeConfig", "ConfigLoader", "config_loader",
    # Logging
    "AgentLogger", "LoggerFactory", "JsonFormatter", "ColoredFormatter", "get_logger",
    # Persistence
    "JsonStore", "JsonGameRepository", "JsonModRepository",
    "JsonPipelineRepository", "RepositoryFactory", "repos",
    "MigrationManager", "MigrationRegistry", "migration_manager",
    "Serializer", "GameSerializer", "PipelineSerializer",
    "BinarySerializer", "DateTimeEncoder", "DateTimeDecoder",
    "SchemaVersion", "serializer",
    # Adapters - Tools
    "IkdasmAdapter", "StringsAdapter", "CecilAdapter",
    "MemoryScannerAdapter", "AdapterFactory", "adapters",
    # Adapters - CodeGen
    "ModFeaturesGenerator", "CppTrainerGenerator",
    # Adapters - Fingerprints
    "FingerprintMatcher", "FINGERPRINT_DATABASE",
    "GODOT4_NET", "UNITY_IL2CPP", "UE4", "UE5", "RE_ENGINE",
    # Adapters - Analyzer
    "GameAnalyzer", "PatternMatcher",
    "ClassInfo", "MethodInfo", "FieldInfo", "PropertyInfo",
    # Adapters - Scaffolder
    "ProjectScaffolder",
    # Adapters - Unity IL2CPP
    "GlobalMetadataParser", "Il2CppMemoryScanner", "Il2CppTypeResolver",
    "Il2CppGameAdapter", "Il2CppClass", "Il2CppMethod",
    "Il2CppTypeEnum", "Il2CppType", "MemoryRegion",
    # Adapters - IPC
    "NamedPipeIPC", "PipeServer", "PipeClient", "PipeProtocol",
    "CommandRegistry", "TrainerCommands", "ModCommands",
    # Monitoring
    "SystemMonitor", "HealthChecker", "MetricsRegistry",
    "PerformanceTimer", "monitor",
    "BenchmarkSuite", "BenchmarkResult", "InjectionBenchmarks",
    "PerformanceMonitor", "benchmark_suite", "perf_monitor",
    # Security
    "BackupManager", "SandboxValidator", "InjectionValidator",
    "SecurityAuditor", "PermissionsChecker", "FileIntegrity",
    "backup_manager", "security_auditor",
]
