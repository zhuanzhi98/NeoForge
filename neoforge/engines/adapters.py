"""
NeoForge 引擎适配器统一接口层

整合所有引擎适配器，提供统一的 Mod 开发接口。
支持 5+ 引擎家族的完整适配。
"""

from __future__ import annotations
from dataclasses import dataclass, field
from enum import Enum
from pathlib import Path
from typing import Dict, List, Optional, Tuple, Any, Protocol, runtime_checkable
import json
import shutil

from neoforge.domain.models.entities import (
    Engine, EngineFamily, EngineVersion, DotNetVersion,
    GodotVariant, UnityVariant, UnrealVariant,
    ModFeature, InjectionPoint,
)


class ModStrategy(str, Enum):
    """Mod 执行策略"""
    CECIL_EMBED = "cecil_embed"           # Cecil 类型克隆（Godot .NET）
    CECIL_BOOTSTRAP = "cecil_bootstrap"   # Cecil Bootstrap + 外部 DLL
    NATIVE_INJECT = "native_inject"       # 原生 DLL 注入（Unity IL2CPP）
    NATIVE_TRAINER = "native_trainer"     # 独立 EXE 覆盖窗（通用）
    HARMONY_RUNTIME = "harmony_runtime"   # Harmony 运行时补丁（Unity Mono）
    BEPINEX_PLUGIN = "bepinex_plugin"     # BepInEx 插件（Unity IL2CPP）
    MELONLOADER = "melonloader"           # MelonLoader Mod
    RESOURCE_REPLACE = "resource_replace" # 资源替换（UE4/RE Engine）


@runtime_checkable
class EngineAdapterProtocol(Protocol):
    """引擎适配器协议"""
    
    @property
    def family(self) -> EngineFamily: ...
    @property
    def supported_strategies(self) -> List[ModStrategy]: ...
    
    def detect(self, game_path: Path) -> Tuple[bool, Engine]: ...
    def get_injection_points(self, engine: Engine) -> List[InjectionPoint]: ...
    def get_mod_features(self, engine: Engine) -> List[ModFeature]: ...
    def validate_game(self, game_path: Path) -> List[str]: ...


class EngineAdapterRegistry:
    """引擎适配器注册中心"""
    
    def __init__(self):
        self._adapters: Dict[EngineFamily, EngineAdapterProtocol] = {}
    
    def register(self, adapter: EngineAdapterProtocol):
        self._adapters[adapter.family] = adapter
    
    def get(self, family: EngineFamily) -> Optional[EngineAdapterProtocol]:
        return self._adapters.get(family)
    
    def detect_all(self, game_path: Path) -> List[Tuple[EngineAdapterProtocol, Engine, float]]:
        """尝试所有适配器检测引擎"""
        results = []
        for family, adapter in self._adapters.items():
            try:
                detected, engine = adapter.detect(game_path)
                if detected and engine.is_identified:
                    results.append((adapter, engine, engine.confidence))
            except Exception:
                pass
        
        results.sort(key=lambda x: x[2], reverse=True)
        return results
    
    def get_best_adapter(self, game_path: Path) -> Optional[Tuple[EngineAdapterProtocol, Engine]]:
        """获取最佳适配器"""
        results = self.detect_all(game_path)
        if results:
            return (results[0][0], results[0][1])
        return None
    
    def list_adapters(self) -> List[Dict[str, Any]]:
        return [
            {
                "family": adapter.family.value,
                "strategies": [s.value for s in adapter.supported_strategies],
                "has_detection": True,
            }
            for adapter in self._adapters.values()
        ]


class BaseEngineAdapter:
    """引擎适配器基类"""
    
    family: EngineFamily = EngineFamily.UNKNOWN
    supported_strategies: List[ModStrategy] = []
    
    def get_injection_points(self, engine: Engine) -> List[InjectionPoint]:
        return []
    
    def get_mod_features(self, engine: Engine) -> List[ModFeature]:
        return [
            ModFeature(name="上帝模式", key="god_mode", hotkey="F2", category="gameplay"),
            ModFeature(name="超级跳跃", key="super_jump", hotkey="F3", category="gameplay"),
            ModFeature(name="零重力", key="zero_gravity", hotkey="F4", category="gameplay"),
        ]
    
    def validate_game(self, game_path: Path) -> List[str]:
        errors = []
        if not game_path.exists():
            errors.append(f"游戏目录不存在: {game_path}")
        return errors


class GodotNetAdapter(BaseEngineAdapter):
    """Godot 4 .NET 完整适配器"""
    
    family = EngineFamily.GODOT
    supported_strategies = [
        ModStrategy.CECIL_EMBED,
        ModStrategy.CECIL_BOOTSTRAP,
        ModStrategy.NATIVE_TRAINER,
    ]
    
    def detect(self, game_path: Path) -> Tuple[bool, Engine]:
        engine = Engine(EngineFamily.GODOT, variant=GodotVariant.GODOT4_NET.value)
        files = self._list_files(game_path)
        
        if not self._has_file(files, "GodotSharp.dll"):
            return False, engine
        
        engine.confidence = 0.80
        
        # 检查 .NET CoreCLR
        if self._has_file(files, "coreclr.dll") or self._has_glob(files, "*.runtimeconfig.json"):
            engine.dotnet = DotNetVersion(EngineVersion(8, 0))
            engine.confidence = 0.95
        
        # 检测版本
        for f in game_path.glob("*.runtimeconfig.json"):
            try:
                data = json.loads(f.read_text())
                ver = data.get("runtimeOptions", {}).get("framework", {}).get("version")
                if ver:
                    engine.dotnet = DotNetVersion(EngineVersion.parse(ver))
                    engine.version = engine.dotnet.version
                    engine.confidence = 0.98
            except:
                pass
        
        engine.mark_detected()
        return True, engine
    
    def get_injection_points(self, engine: Engine) -> List[InjectionPoint]:
        return [
            InjectionPoint(
                target_class="LifecycleManager",
                target_method="_Process",
                strategy="cecil_prepend",
                priority=100,
                description="每帧调用 — 最可靠注入点",
            ),
            InjectionPoint(
                target_class="LifecycleManager",
                target_method="_Ready",
                strategy="cecil_prepend",
                priority=80,
                description="场景就绪回调",
            ),
            InjectionPoint(
                target_class="LifecycleManager",
                target_method="_PhysicsProcess",
                strategy="cecil_prepend",
                priority=75,
                description="物理帧 — 适合物理相关 Mod",
            ),
            InjectionPoint(
                target_class="Player",
                target_method="_Process",
                strategy="cecil_prepend",
                priority=60,
                description="玩家每帧 — 如果 Player 类存在",
            ),
        ]
    
    def get_mod_features(self, engine: Engine) -> List[ModFeature]:
        base = super().get_mod_features(engine)
        base.extend([
            ModFeature(name="三倍速", key="triple_speed", hotkey="F5", category="gameplay"),
            ModFeature(name="解锁外观", key="unlock_cosmetics", hotkey="F6", category="visual"),
            ModFeature(name="冻结计时", key="freeze_timer", hotkey="F7", category="utility"),
            ModFeature(name="穿墙模式", key="wallhack", hotkey="F8", category="gameplay"),
            ModFeature(name="道具生成", key="item_spawner", hotkey="F9", category="utility"),
        ])
        return base
    
    def _list_files(self, path: Path, depth: int = 3) -> List[str]:
        files = []
        try:
            for entry in path.rglob("*"):
                if entry.is_file():
                    if len(entry.relative_to(path).parts) <= depth:
                        files.append(entry.name)
        except PermissionError:
            pass
        return files
    
    def _has_file(self, files: List[str], name: str) -> bool:
        return name in files
    
    def _has_glob(self, files: List[str], pattern: str) -> bool:
        import fnmatch
        return any(fnmatch.fnmatch(f, pattern) for f in files)


class UnityIL2CPPAdapter(BaseEngineAdapter):
    """Unity IL2CPP 适配器"""
    
    family = EngineFamily.UNITY
    supported_strategies = [
        ModStrategy.BEPINEX_PLUGIN,
        ModStrategy.MELONLOADER,
        ModStrategy.NATIVE_INJECT,
        ModStrategy.NATIVE_TRAINER,
    ]
    
    def detect(self, game_path: Path) -> Tuple[bool, Engine]:
        engine = Engine(EngineFamily.UNITY, variant=UnityVariant.IL2CPP.value)
        files = self._list_files(game_path)
        
        if not (self._has_file(files, "GameAssembly.dll") and 
                self._has_file(files, "UnityPlayer.dll")):
            return False, engine
        
        engine.confidence = 0.90
        
        if self._has_file(files, "globalgamemanagers"):
            engine.confidence = 0.95
        
        engine.mark_detected()
        return True, engine
    
    def get_injection_points(self, engine: Engine) -> List[InjectionPoint]:
        return [
            InjectionPoint(
                target_class="",
                target_method="",
                strategy="bepinex_plugin",
                priority=90,
                description="BepInEx IL2CPP 插件 — 推荐方案",
            ),
        ]
    
    def _list_files(self, path: Path, depth: int = 2) -> List[str]:
        files = []
        try:
            for entry in path.iterdir():
                if entry.is_file():
                    files.append(entry.name)
                elif entry.is_dir() and depth > 0:
                    for sub in entry.iterdir():
                        if sub.is_file():
                            files.append(sub.name)
        except PermissionError:
            pass
        return files
    
    def _has_file(self, files: List[str], name: str) -> bool:
        return name in files


class UnityMonoAdapter(BaseEngineAdapter):
    """Unity Mono 适配器"""
    
    family = EngineFamily.UNITY
    supported_strategies = [
        ModStrategy.HARMONY_RUNTIME,
        ModStrategy.NATIVE_TRAINER,
    ]
    
    def detect(self, game_path: Path) -> Tuple[bool, Engine]:
        engine = Engine(EngineFamily.UNITY, variant=UnityVariant.MONO.value)
        files = self._list_files(game_path)
        
        if not (self._has_file(files, "UnityPlayer.dll") and
                self._has_file(files, "globalgamemanagers")):
            return False, engine
        
        if self._has_file(files, "GameAssembly.dll"):
            return False, engine  # 实际是 IL2CPP
        
        engine.confidence = 0.88
        if self._has_file(files, "Assembly-CSharp.dll"):
            engine.confidence = 0.95
        
        engine.mark_detected()
        return True, engine
    
    def _list_files(self, path: Path) -> List[str]:
        return [f.name for f in path.iterdir() if f.is_file()]
    
    def _has_file(self, files: List[str], name: str) -> bool:
        return name in files


class UnrealEngineAdapter(BaseEngineAdapter):
    """Unreal Engine 适配器"""
    
    family = EngineFamily.UNREAL
    supported_strategies = [
        ModStrategy.RESOURCE_REPLACE,
        ModStrategy.NATIVE_INJECT,
        ModStrategy.NATIVE_TRAINER,
    ]
    
    def detect(self, game_path: Path) -> Tuple[bool, Engine]:
        engine = Engine(EngineFamily.UNREAL)
        
        uproject_files = list(game_path.glob("*.uproject"))
        if not uproject_files:
            return False, engine
        
        engine.confidence = 0.85
        
        # UE4 vs UE5
        if any(game_path.glob("**/UE5Editor*.dll")):
            engine.variant = UnrealVariant.UE5.value
            engine.confidence = 0.95
        else:
            engine.variant = UnrealVariant.UE4.value
        
        engine.mark_detected()
        return True, engine


class ReEngineAdapter(BaseEngineAdapter):
    """RE Engine 适配器"""
    
    family = EngineFamily.RE_ENGINE
    supported_strategies = [
        ModStrategy.NATIVE_INJECT,
        ModStrategy.RESOURCE_REPLACE,
    ]
    
    def detect(self, game_path: Path) -> Tuple[bool, Engine]:
        engine = Engine(EngineFamily.RE_ENGINE)
        
        if not list(game_path.glob("re_chunk_000.pak")):
            return False, engine
        
        engine.confidence = 0.98
        engine.mark_detected()
        return True, engine


# 全局注册表
engine_registry = EngineAdapterRegistry()
engine_registry.register(GodotNetAdapter())
engine_registry.register(UnityIL2CPPAdapter())
engine_registry.register(UnityMonoAdapter())
engine_registry.register(UnrealEngineAdapter())
engine_registry.register(ReEngineAdapter())
