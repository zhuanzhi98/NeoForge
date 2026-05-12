"""
NeoForge 领域异常层次

分层异常设计:
- DomainError: 所有领域异常的基类
- 每个领域有自己的异常子类
- 提供清晰的错误消息和错误码
"""

from typing import Optional, Any, Dict


class DomainError(Exception):
    """领域异常基类"""
    
    code: str = "DOMAIN_ERROR"
    message: str = "领域异常"
    status_code: int = 500
    
    def __init__(self, message: Optional[str] = None, details: Optional[Dict[str, Any]] = None):
        self.message = message or self.message
        self.details = details or {}
        super().__init__(self.message)
    
    def to_dict(self) -> Dict[str, Any]:
        return {
            "error": self.code,
            "message": self.message,
            "details": self.details,
        }


# ═══════════════════════════════════════════════════════════════
# 游戏相关异常
# ═══════════════════════════════════════════════════════════════

class GameError(DomainError):
    code = "GAME_ERROR"
    message = "游戏操作异常"


class GameNotFoundError(GameError):
    code = "GAME_NOT_FOUND"
    message = "游戏未找到"
    status_code = 404
    
    def __init__(self, game_name: str = "", path: str = ""):
        super().__init__(
            message=f"游戏未找到: {game_name or path}",
            details={"game_name": game_name, "path": path}
        )


class GameAlreadyExistsError(GameError):
    code = "GAME_ALREADY_EXISTS"
    message = "游戏已存在"
    status_code = 409


class GameNotSupportedError(GameError):
    code = "GAME_NOT_SUPPORTED"
    message = "不支持的引擎类型"
    status_code = 422
    
    def __init__(self, engine_type: str = ""):
        super().__init__(
            message=f"不支持的引擎类型: {engine_type}",
            details={"engine_type": engine_type}
        )


# ═══════════════════════════════════════════════════════════════
# 引擎识别异常
# ═══════════════════════════════════════════════════════════════

class EngineError(DomainError):
    code = "ENGINE_ERROR"
    message = "引擎操作异常"


class EngineNotDetectedError(EngineError):
    code = "ENGINE_NOT_DETECTED"
    message = "无法识别游戏引擎"
    status_code = 422
    
    def __init__(self, path: str = "", reason: str = ""):
        super().__init__(
            message=f"无法识别引擎: {path}. {reason}",
            details={"path": path, "reason": reason}
        )


class FingerprintMismatchError(EngineError):
    code = "FINGERPRINT_MISMATCH"
    message = "引擎指纹不匹配"
    status_code = 409


# ═══════════════════════════════════════════════════════════════
# 反编译异常
# ═══════════════════════════════════════════════════════════════

class DecompileError(DomainError):
    code = "DECOMPILE_ERROR"
    message = "反编译异常"


class DllNotFoundError(DecompileError):
    code = "DLL_NOT_FOUND"
    message = "游戏 DLL 未找到"
    status_code = 404
    
    def __init__(self, dll_path: str = "", game_name: str = ""):
        super().__init__(
            message=f"DLL 未找到: {dll_path} (游戏: {game_name})",
            details={"dll_path": dll_path, "game_name": game_name}
        )


class IkdasmError(DecompileError):
    code = "IKDASM_ERROR"
    message = "ikdasm 反编译失败"
    status_code = 500
    
    def __init__(self, dll_path: str = "", stderr: str = ""):
        super().__init__(
            message=f"ikdasm 失败: {dll_path}",
            details={"dll_path": dll_path, "stderr": stderr[:500]}
        )


class DecompileTimeoutError(DecompileError):
    code = "DECOMPILE_TIMEOUT"
    message = "反编译超时"
    status_code = 504


class MonodisError(DecompileError):
    code = "MONODIS_ERROR"
    message = "monodis 反编译失败"


# ═══════════════════════════════════════════════════════════════
# IL 注入异常
# ═══════════════════════════════════════════════════════════════

class InjectionError(DomainError):
    code = "INJECTION_ERROR"
    message = "IL 注入异常"


class InjectionPointNotFoundError(InjectionError):
    code = "INJECTION_POINT_NOT_FOUND"
    message = "未找到注入点"
    
    def __init__(self, target_class: str = "", target_method: str = ""):
        super().__init__(
            message=f"注入点未找到: {target_class}.{target_method}",
            details={"target_class": target_class, "target_method": target_method}
        )


class CecilError(InjectionError):
    code = "CECIL_ERROR"
    message = "Mono.Cecil 操作失败"
    
    def __init__(self, operation: str = "", reason: str = ""):
        super().__init__(
            message=f"Cecil {operation} 失败: {reason}",
            details={"operation": operation, "reason": reason}
        )


class IlVerificationError(InjectionError):
    code = "IL_VERIFICATION_FAILED"
    message = "IL 验证失败"
    
    def __init__(self, checks_failed: list = None):
        super().__init__(
            message=f"IL 验证失败: {checks_failed}",
            details={"checks_failed": checks_failed or []}
        )


class BackupError(InjectionError):
    code = "BACKUP_ERROR"
    message = "DLL 备份失败"
    
    def __init__(self, dll_path: str = "", reason: str = ""):
        super().__init__(
            message=f"备份失败: {dll_path} - {reason}",
            details={"dll_path": dll_path, "reason": reason}
        )


# ═══════════════════════════════════════════════════════════════
# Pipeline 异常
# ═══════════════════════════════════════════════════════════════

class PipelineError(DomainError):
    code = "PIPELINE_ERROR"
    message = "流水线异常"


class PipelineStepFailedError(PipelineError):
    code = "PIPELINE_STEP_FAILED"
    message = "流水线步骤失败"
    
    def __init__(self, step_name: str = "", reason: str = "", step_index: int = 0):
        super().__init__(
            message=f"步骤 [{step_index}] {step_name} 失败: {reason}",
            details={"step_name": step_name, "reason": reason, "step_index": step_index, "can_resume_from": step_index}
        )


class PipelineTimeoutError(PipelineError):
    code = "PIPELINE_TIMEOUT"
    message = "流水线超时"
    status_code = 504


class PipelineCancelledError(PipelineError):
    code = "PIPELINE_CANCELLED"
    message = "流水线已取消"


# ═══════════════════════════════════════════════════════════════
# Mod/Trainer 异常
# ═══════════════════════════════════════════════════════════════

class ModError(DomainError):
    code = "MOD_ERROR"
    message = "Mod 操作异常"


class ModBuildError(ModError):
    code = "MOD_BUILD_FAILED"
    message = "Mod 构建失败"
    
    def __init__(self, mod_name: str = "", reason: str = ""):
        super().__init__(
            message=f"Mod '{mod_name}' 构建失败: {reason}",
            details={"mod_name": mod_name, "reason": reason}
        )


class ModValidationError(ModError):
    code = "MOD_VALIDATION_FAILED"
    message = "Mod 验证失败"
    
    def __init__(self, mod_name: str = "", errors: list = None):
        super().__init__(
            message=f"Mod '{mod_name}' 验证失败: {len(errors or [])} 项错误",
            details={"mod_name": mod_name, "errors": errors or []}
        )


class TemplateError(ModError):
    code = "TEMPLATE_ERROR"
    message = "模板生成错误"


# ═══════════════════════════════════════════════════════════════
# 配置异常
# ═══════════════════════════════════════════════════════════════

class ConfigError(DomainError):
    code = "CONFIG_ERROR"
    message = "配置异常"


class ConfigNotFoundError(ConfigError):
    code = "CONFIG_NOT_FOUND"
    message = "配置文件未找到"
    status_code = 404


class ConfigValidationError(ConfigError):
    code = "CONFIG_VALIDATION_FAILED"
    message = "配置验证失败"
    status_code = 422


# ═══════════════════════════════════════════════════════════════
# 持久化异常
# ═══════════════════════════════════════════════════════════════

class PersistenceError(DomainError):
    code = "PERSISTENCE_ERROR"
    message = "持久化操作异常"


class RepositoryError(PersistenceError):
    code = "REPOSITORY_ERROR"
    message = "仓库操作失败"


class MigrationError(PersistenceError):
    code = "MIGRATION_ERROR"
    message = "数据迁移失败"


# ═══════════════════════════════════════════════════════════════
# 通用异常
# ═══════════════════════════════════════════════════════════════

class ValidationError(DomainError):
    code = "VALIDATION_ERROR"
    message = "输入验证失败"
    status_code = 422
    
    def __init__(self, field: str = "", reason: str = ""):
        super().__init__(
            message=f"验证失败: {field} - {reason}",
            details={"field": field, "reason": reason}
        )


class UnsupportedOperationError(DomainError):
    code = "UNSUPPORTED_OPERATION"
    message = "不支持的操作"
    status_code = 422
    
    def __init__(self, operation: str = "", reason: str = ""):
        super().__init__(
            message=f"不支持的操作: {operation} - {reason}",
            details={"operation": operation, "reason": reason}
        )


class TimeoutError(DomainError):
    code = "TIMEOUT"
    message = "操作超时"
    status_code = 504


class ResourceNotFoundError(DomainError):
    code = "RESOURCE_NOT_FOUND"
    message = "资源未找到"
    status_code = 404
