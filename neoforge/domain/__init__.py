"""
NeoForge 领域层 — 完整 __init__.py

包含所有领域对象的便捷导入。
"""

from .models.entities import (
    GameId, ModId, AgentId, PipelineId,
    EngineFamily, GodotVariant, UnityVariant, UnrealVariant,
    EngineVersion, DotNetVersion, FileFingerprint,
    ModFeature, InjectionPoint,
    Engine, Game, Mod,
    PipelineStatus, StepStatus, PipelineStep, PipelineRun,
)

from .exceptions import (
    DomainError, GameError, GameNotFoundError, GameNotSupportedError,
    GameAlreadyExistsError,
    EngineError, EngineNotDetectedError, FingerprintMismatchError,
    DecompileError, DllNotFoundError, IkdasmError, DecompileTimeoutError,
    MonodisError,
    InjectionError, InjectionPointNotFoundError, CecilError,
    IlVerificationError, BackupError,
    PipelineError, PipelineStepFailedError,
    PipelineTimeoutError, PipelineCancelledError,
    ModError, ModBuildError, ModValidationError, TemplateError,
    ConfigError, ConfigNotFoundError, ConfigValidationError,
    PersistenceError, RepositoryError, MigrationError,
    ValidationError, UnsupportedOperationError,
    TimeoutError, ResourceNotFoundError,
)

from .events import (
    DomainEvent, EventBus, EventPriority,
    EngineDetectedEvent, EngineIdentificationFailedEvent,
    DecompileStartedEvent, DecompileCompletedEvent,
    InjectionPointsFoundEvent, ItemsDiscoveredEvent,
    InjectionStartedEvent, InjectionCompletedEvent,
    InjectionVerifiedEvent, InjectionFailedEvent,
    PipelineStartedEvent, PipelineStepStartedEvent,
    PipelineStepCompletedEvent, PipelineStepFailedEvent,
    PipelineCompletedEvent,
    ModGeneratedEvent, ModInstalledEvent,
    ModBuildFailedEvent,
    EventHandlerErrorEvent,
    event_bus,
)

from .events_detailed import (
    GameRegisteredEvent, GameScanCompletedEvent,
    DllAnalysisCompletedEvent, IlWeaveProgressEvent,
    ModBuildStartedEvent, ModBuildProgressEvent,
    SystemStartupEvent, SystemShutdownEvent,
    ErrorEvent, IpcConnectedEvent,
    SecurityAuditEvent, BackupCreatedEvent, RollbackEvent,
)

from .services import (
    Repository, GameRepository, ModRepository, PipelineRepository,
    EngineDetectionService, DecompilationService,
    ILInjectionService, CodeGenerationService, ValidationService,
)

__all__ = [
    # IDs
    "GameId", "ModId", "AgentId", "PipelineId",
    # Engine
    "EngineFamily", "GodotVariant", "UnityVariant", "UnrealVariant",
    "EngineVersion", "DotNetVersion", "FileFingerprint",
    "Engine", "Game", "Mod",
    # Features
    "ModFeature", "InjectionPoint",
    # Pipeline
    "PipelineStatus", "StepStatus", "PipelineStep", "PipelineRun",
    # Exceptions (all)
    "DomainError", "GameError", "GameNotFoundError", "GameNotSupportedError",
    "EngineError", "EngineNotDetectedError",
    "DecompileError", "DllNotFoundError", "IkdasmError",
    "InjectionError", "InjectionPointNotFoundError", "CecilError",
    "IlVerificationError", "BackupError",
    "PipelineError", "PipelineStepFailedError",
    "ModError", "ModBuildError", "ModValidationError",
    "ConfigError", "ConfigNotFoundError", "ConfigValidationError",
    "ValidationError", "TimeoutError", "ResourceNotFoundError",
    # Events
    "EventBus", "EventPriority",
    "EngineDetectedEvent", "DecompileCompletedEvent",
    "InjectionStartedEvent", "InjectionCompletedEvent",
    "PipelineStartedEvent", "PipelineCompletedEvent",
    "ModGeneratedEvent", "ModInstalledEvent",
    "GameRegisteredEvent", "SystemStartupEvent", "ErrorEvent",
    "event_bus",
    # Services
    "Repository", "GameRepository", "ModRepository", "PipelineRepository",
    "EngineDetectionService", "DecompilationService",
    "ILInjectionService", "CodeGenerationService", "ValidationService",
]
