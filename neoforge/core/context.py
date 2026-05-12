"""
NeoForge 共享上下文 — Agent 间数据传递总线

设计原则：
- Agent 无状态，所有状态通过 Context 传递
- Context 是 pipeline 的数据流载体
- 支持任意 JSON 可序列化数据的存取
"""

from dataclasses import dataclass, field
from typing import Any, Dict, List, Optional
from enum import Enum
from pathlib import Path
import json
import time


class EngineType(str, Enum):
    """支持的引擎类型"""
    GODOT_NET = "godot_net"        # Godot 4 .NET
    GODOT_GDS = "godot_gds"        # Godot GDScript
    UNITY_IL2CPP = "unity_il2cpp"  # Unity IL2CPP
    UNITY_MONO = "unity_mono"      # Unity Mono
    UE4 = "ue4"                    # Unreal Engine 4
    UE5 = "ue5"                    # Unreal Engine 5
    RE_ENGINE = "re_engine"        # Capcom RE Engine
    UNKNOWN = "unknown"


class ModType(str, Enum):
    """Mod 类型"""
    IL_INJECTION = "il_injection"      # Cecil IL 织入（源码级）
    RUNTIME_PATCH = "runtime_patch"    # Harmony 运行时补丁
    NATIVE_TRAINER = "native_trainer"  # C++ 外部训练器
    RESOURCE_REPLACE = "resource_replace"  # 资源替换
    CODE_GENERATION = "code_generation" # 代码生成


@dataclass
class GameInfo:
    """游戏信息 — 引擎识别结果"""
    name: str = ""
    exe_path: str = ""
    engine: EngineType = EngineType.UNKNOWN
    dotnet_version: Optional[str] = None   # .NET 版本 (如 "8.0")
    main_dll: Optional[str] = None         # 主游戏 DLL (如 "Pratfall.dll")
    features: Dict[str, Any] = field(default_factory=dict)
    fingerprint_confidence: float = 0.0    # 引擎识别置信度


@dataclass
class DecompileResult:
    """反编译结果"""
    dll_path: str = ""
    total_classes: int = 0
    total_methods: int = 0
    total_fields: int = 0
    key_classes: List[str] = field(default_factory=list)     # 关键类名列表
    key_methods: List[str] = field(default_factory=list)     # 关键方法名列表
    item_ids: List[str] = field(default_factory=list)        # 物品/道具 ID 列表
    cc_effects: List[str] = field(default_factory=list)      # CC 效果 ID 列表
    injection_points: List[Dict] = field(default_factory=list)  # 注入点列表
    raw_il_output: Optional[str] = None                      # ikdasm 原始输出路径


@dataclass
class ILWeaveResult:
    """IL 织入结果"""
    original_dll: str = ""
    patched_dll: str = ""
    backup_dll: str = ""
    injection_count: int = 0
    injected_methods: List[str] = field(default_factory=list)
    il_diff: Optional[str] = None           # IL 差异（before/after）
    verify_status: str = "pending"          # pending / passed / failed
    verify_output: Optional[str] = None


@dataclass
class TrainerResult:
    """Trainer 构建结果"""
    trainer_type: str = ""                   # external_exe / dll_inject / cecil_embed
    source_files: List[str] = field(default_factory=list)
    build_output: Optional[str] = None
    build_status: str = "pending"
    features: List[str] = field(default_factory=list)  # 功能列表


@dataclass
class PipelineContext:
    """
    Pipeline 执行上下文 — 6 Agent 共享的数据总线
    
    每个 Agent 从 Context 读取上游产物，写入自己的产物。
    """
    # 全局
    game: GameInfo = field(default_factory=GameInfo)
    timestamp: float = field(default_factory=time.time)
    
    # Agent 1: 引擎识别
    engine_detected: bool = False
    
    # Agent 2: 反编译
    decompile: Optional[DecompileResult] = None
    
    # Agent 3: IL 织入
    il_weave: Optional[ILWeaveResult] = None
    
    # Agent 4: 训练器构建
    trainer: Optional[TrainerResult] = None
    
    # Agent 5: 质检
    validation_passed: bool = False
    validation_errors: List[str] = field(default_factory=list)
    
    # Agent 6: 交付
    delivery_path: Optional[str] = None
    install_script: Optional[str] = None
    
    # 日志
    logs: List[str] = field(default_factory=list)
    
    def log(self, agent: str, message: str):
        entry = f"[{agent}] {message}"
        self.logs.append(entry)
        print(f"  {entry}")
    
    def to_dict(self) -> Dict:
        return {
            "game_name": self.game.name,
            "engine": self.game.engine.value,
            "timestamp": self.timestamp,
            "engine_detected": self.engine_detected,
            "decompile_classes": self.decompile.total_classes if self.decompile else 0,
            "decompile_methods": self.decompile.total_methods if self.decompile else 0,
            "il_injection_count": self.il_weave.injection_count if self.il_weave else 0,
            "il_verify": self.il_weave.verify_status if self.il_weave else "n/a",
            "trainer_status": self.trainer.build_status if self.trainer else "n/a",
            "validation_passed": self.validation_passed,
            "log_count": len(self.logs),
        }
    
    def summary(self) -> str:
        """生成摘要"""
        d = self.to_dict()
        return json.dumps(d, indent=2, ensure_ascii=False)
