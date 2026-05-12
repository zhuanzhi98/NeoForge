"""
NeoForge 配置管理系统

多层配置优先级（高→低）:
1. 环境变量 (NEOFORGE_*)
2. YAML 配置文件 (config/neoforge.yaml)
3. 默认值

支持:
- 嵌套配置访问
- 配置验证
- 热重载
- 引擎特定配置
"""

from __future__ import annotations
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any, Dict, List, Optional, Type, Union
from enum import Enum
import os
import json
import copy


class LogLevel(str, Enum):
    DEBUG = "DEBUG"
    INFO = "INFO"
    WARNING = "WARNING"
    ERROR = "ERROR"
    CRITICAL = "CRITICAL"


class ConfigError(Exception):
    """配置错误"""
    pass


class ConfigValidationError(ConfigError):
    """配置验证错误"""
    pass


@dataclass
class EngineConfig:
    """引擎特定配置"""
    name: str
    enabled: bool = True
    tools: Dict[str, str] = field(default_factory=dict)
    injection_targets: List[Dict] = field(default_factory=list)
    reflection_targets: Dict[str, List[str]] = field(default_factory=dict)


@dataclass
class PathsConfig:
    """路径配置"""
    workspace: str = "/data/neoforge"
    templates: str = ""
    output: str = ""
    logs: str = ""
    backups: str = ""
    cache: str = ""
    
    def __post_init__(self):
        base = Path(self.workspace)
        if not self.templates:
            self.templates = str(base / "templates")
        if not self.output:
            self.output = str(base / "output")
        if not self.logs:
            self.logs = str(base / "logs")
        if not self.backups:
            self.backups = str(base / "backups")
        if not self.cache:
            self.cache = str(base / "cache")


@dataclass
class CecilConfig:
    """Cecil 注入配置"""
    backup_enabled: bool = True
    verify_after_inject: bool = True
    verify_tool: str = "ikdasm"
    injection_strategy: str = "cecil_prepend"
    delay_frames: int = 120
    namespace: str = "NeoForge"
    class_name: str = "ModFeatures"


@dataclass
class DecompileConfig:
    """反编译配置"""
    preferred_tool: str = "ikdasm"
    fallback_tool: str = "monodis"
    timeout_seconds: int = 120
    max_output_size: int = 10_000_000  # 10MB
    extract_strings: bool = True
    extract_item_ids: bool = True
    extract_cc_effects: bool = True


@dataclass
class PipelineConfig:
    """流水线配置"""
    max_retries: int = 3
    retry_delay_seconds: float = 1.0
    timeout_seconds: int = 600
    parallel_agents: bool = False
    max_parallel_agents: int = 2
    fail_fast: bool = True
    log_level: str = "INFO"


@dataclass
class ApiConfig:
    """API 配置"""
    host: str = "0.0.0.0"
    port: int = 8002
    cors_origins: List[str] = field(default_factory=lambda: ["*"])
    workers: int = 2
    rate_limit: int = 100  # 请求/分钟


@dataclass
class DatabaseConfig:
    """数据库配置"""
    type: str = "json"  # json / sqlite
    path: str = "/data/neoforge/data"
    auto_save: bool = True
    auto_save_interval: int = 60  # 秒


@dataclass
class LoggingConfig:
    """日志配置"""
    level: LogLevel = LogLevel.INFO
    format: str = "json"  # json / text
    output: str = "both"  # console / file / both
    file_path: str = ""
    max_file_size: int = 10_000_000
    retention_days: int = 30
    structured: bool = True


@dataclass
class NeoForgeConfig:
    """NeoForge 总配置"""
    version: str = "1.0.0"
    environment: str = "development"  # development / production / testing
    
    paths: PathsConfig = field(default_factory=PathsConfig)
    cecil: CecilConfig = field(default_factory=CecilConfig)
    decompile: DecompileConfig = field(default_factory=DecompileConfig)
    pipeline: PipelineConfig = field(default_factory=PipelineConfig)
    api: ApiConfig = field(default_factory=ApiConfig)
    database: DatabaseConfig = field(default_factory=DatabaseConfig)
    logging: LoggingConfig = field(default_factory=LoggingConfig)
    
    engines: Dict[str, EngineConfig] = field(default_factory=dict)
    
    # 自定义配置
    custom: Dict[str, Any] = field(default_factory=dict)
    
    def to_dict(self) -> Dict[str, Any]:
        """序列化为字典"""
        result = {}
        for key, value in self.__dict__.items():
            if hasattr(value, '__dataclass_fields__'):
                result[key] = {
                    k: v for k, v in value.__dict__.items()
                }
            else:
                result[key] = value
        return result
    
    def to_json(self, indent: int = 2) -> str:
        return json.dumps(self.to_dict(), indent=indent, ensure_ascii=False)


class ConfigLoader:
    """配置加载器"""
    
    DEFAULT_CONFIG_PATH = "/data/neoforge/config/neoforge.yaml"
    ENV_PREFIX = "NEOFORGE_"
    
    def __init__(self, config_path: Optional[str] = None):
        self.config_path = config_path or self.DEFAULT_CONFIG_PATH
        self._config: Optional[NeoForgeConfig] = None
    
    def load(self) -> NeoForgeConfig:
        """加载配置"""
        config = NeoForgeConfig()
        
        # Layer 1: 默认值（已内置于 dataclass defaults）
        
        # Layer 2: YAML 配置文件
        yaml_path = Path(self.config_path)
        if yaml_path.exists():
            try:
                yaml_data = self._load_yaml(yaml_path)
                config = self._merge_dict(config, yaml_data)
            except Exception as e:
                raise ConfigError(f"加载配置文件失败: {yaml_path}: {e}")
        
        # Layer 3: JSON 配置文件（备选）
        json_path = yaml_path.with_suffix('.json')
        if json_path.exists():
            try:
                with open(json_path) as f:
                    json_data = json.load(f)
                config = self._merge_dict(config, json_data)
            except Exception as e:
                raise ConfigError(f"加载 JSON 配置失败: {json_path}: {e}")
        
        # Layer 4: 环境变量
        config = self._apply_env_overrides(config)
        
        # 验证
        self._validate(config)
        
        self._config = config
        return config
    
    @property
    def config(self) -> NeoForgeConfig:
        if self._config is None:
            self._config = self.load()
        return self._config
    
    def reload(self) -> NeoForgeConfig:
        """热重载配置"""
        self._config = None
        return self.load()
    
    def _load_yaml(self, path: Path) -> Dict:
        """加载 YAML 文件"""
        try:
            import yaml
            with open(path) as f:
                return yaml.safe_load(f) or {}
        except ImportError:
            # Fallback: 手动解析简单 YAML
            return self._parse_simple_yaml(path)
    
    def _parse_simple_yaml(self, path: Path) -> Dict:
        """简单的 YAML 解析器（不依赖 PyYAML）"""
        result = {}
        current_section = result
        
        with open(path) as f:
            for line in f:
                line = line.strip()
                if not line or line.startswith('#'):
                    continue
                
                # 简单的 key: value 解析
                if ':' in line and not line.startswith('-'):
                    key, _, value = line.partition(':')
                    key = key.strip()
                    value = value.strip().strip('"').strip("'")
                    
                    # 检测子节
                    if not value:
                        current_section = {}
                        result[key] = current_section
                    else:
                        # 类型转换
                        if value.lower() in ('true', 'yes'):
                            value = True
                        elif value.lower() in ('false', 'no'):
                            value = False
                        elif value.isdigit():
                            value = int(value)
                        elif value.replace('.', '').isdigit():
                            value = float(value)
                        
                        current_section[key] = value
        
        return result
    
    def _merge_dict(self, config: NeoForgeConfig, data: Dict) -> NeoForgeConfig:
        """合并配置字典"""
        for key, value in data.items():
            if hasattr(config, key):
                attr = getattr(config, key)
                if hasattr(attr, '__dataclass_fields__') and isinstance(value, dict):
                    for sub_key, sub_value in value.items():
                        if hasattr(attr, sub_key):
                            setattr(attr, sub_key, sub_value)
                else:
                    setattr(config, key, value)
            else:
                config.custom[key] = value
        return config
    
    def _apply_env_overrides(self, config: NeoForgeConfig) -> NeoForgeConfig:
        """应用环境变量覆盖"""
        env_map = {
            "NEOFORGE_ENV": ("environment", str),
            "NEOFORGE_WORKSPACE": ("paths.workspace", str),
            "NEOFORGE_LOG_LEVEL": ("logging.level", str),
            "NEOFORGE_API_HOST": ("api.host", str),
            "NEOFORGE_API_PORT": ("api.port", int),
            "NEOFORGE_DB_TYPE": ("database.type", str),
            "NEOFORGE_DB_PATH": ("database.path", str),
            "NEOFORGE_CECIL_BACKUP": ("cecil.backup_enabled", lambda x: x.lower() == "true"),
            "NEOFORGE_PIPELINE_RETRIES": ("pipeline.max_retries", int),
            "NEOFORGE_PIPELINE_TIMEOUT": ("pipeline.timeout_seconds", int),
        }
        
        for env_key, (config_path, conv) in env_map.items():
            env_value = os.environ.get(env_key)
            if env_value is not None:
                self._set_nested(config, config_path, conv(env_value))
        
        return config
    
    def _set_nested(self, obj: Any, path: str, value: Any):
        """设置嵌套属性"""
        parts = path.split('.')
        for part in parts[:-1]:
            obj = getattr(obj, part)
        setattr(obj, parts[-1], value)
    
    def _validate(self, config: NeoForgeConfig):
        """验证配置"""
        errors = []
        
        # 端口范围
        if not (1 <= config.api.port <= 65535):
            errors.append(f"API端口无效: {config.api.port}")
        
        # 环境
        if config.environment not in ("development", "production", "testing"):
            errors.append(f"无效环境: {config.environment}")
        
        # 日志级别
        if config.pipeline.log_level not in ("DEBUG", "INFO", "WARNING", "ERROR", "CRITICAL"):
            errors.append(f"无效日志级别: {config.pipeline.log_level}")
        
        if errors:
            raise ConfigValidationError("; ".join(errors))


# 全局配置加载器
config_loader = ConfigLoader()
