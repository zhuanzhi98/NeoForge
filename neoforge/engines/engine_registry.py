"""
引擎注册中心 + Godot .NET 引擎适配器

负责:
1. 引擎指纹库管理
2. 引擎特定工具链配置
3. 注入点优先级策略
"""

from ..core.context import EngineType


class EngineRegistry:
    """引擎注册中心"""
    
    _adapters = {}
    
    @classmethod
    def register(cls, engine_type: EngineType, adapter):
        cls._adapters[engine_type] = adapter
    
    @classmethod
    def get(cls, engine_type: EngineType):
        return cls._adapters.get(engine_type)
    
    @classmethod
    def supported_engines(cls):
        return list(cls._adapters.keys())


class GodotNetAdapter:
    """Godot 4 .NET 引擎适配器"""
    
    ENGINE = EngineType.GODOT_NET
    VERSION = "1.0"
    
    # Godot 4 .NET 的关键注入点（按优先级）
    INJECTION_TARGETS = [
        {
            "class": "LifecycleManager",
            "method": "_Process",
            "args": "(float64)",
            "priority": 100,
            "description": "每帧调用 — 最可靠注入点",
            "strategy": "cecil_prepend",
            "note": "在 IL_0000 插入 call ModFeatures.OnFrame()",
        },
        {
            "class": "LifecycleManager",
            "method": "_Ready",
            "args": "()",
            "priority": 80,
            "description": "场景就绪回调",
            "strategy": "cecil_prepend",
        },
        {
            "class": "Main",
            "method": "_Ready",
            "args": "()",
            "priority": 60,
            "description": "主场景就绪",
            "strategy": "cecil_prepend",
        },
    ]
    
    # Godot 4 .NET 的关键反射目标
    REFLECTION_TARGETS = {
        "player": {
            "class": "Player",
            "local_player_prop": "LocalPlayer",
            "properties": ["HitPointsComponent", "GravityScale", "Speed"],
        },
        "health": {
            "class": "HitPointsComponent",
            "properties": ["HasInfiniteHitPoints", "CurrentHitPoints", "MaxHitPoints"],
        },
        "death": {
            "class": "DeathComponent",
            "properties": ["IsDead", "DeathTimer"],
        },
        "inventory": {
            "class": "InventoryComponent",
            "properties": ["Slots", "HandSlot", "SetSlot"],
        },
    }
    
    # IL2CPP 游戏关键类（用于未来扩展）
    @classmethod
    def get_injection_targets(cls, game_name: str = None):
        """返回优先级排序的注入点列表"""
        return sorted(cls.INJECTION_TARGETS, 
                     key=lambda x: x["priority"], reverse=True)
    
    @classmethod
    def get_reflection_targets(cls, category: str = None):
        """返回反射目标"""
        if category:
            return cls.REFLECTION_TARGETS.get(category)
        return cls.REFLECTION_TARGETS


class UnityIL2CPPAdapter:
    """Unity IL2CPP 引擎适配器（预留）"""
    
    ENGINE = EngineType.UNITY_IL2CPP
    VERSION = "0.1-dev"
    
    INJECTION_TARGETS = []
    REFLECTION_TARGETS = {}


# 注册适配器
EngineRegistry.register(EngineType.GODOT_NET, GodotNetAdapter)
EngineRegistry.register(EngineType.UNITY_IL2CPP, UnityIL2CPPAdapter)
