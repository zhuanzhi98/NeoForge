"""
NeoForge 游戏分析引擎

深层分析游戏可修改点:
- DLL 字符串 → 物品/道具列表
- IL 指令 → 类层次和方法签名
- 反射目标映射
- 注入点优先级排序
- 代码模式识别
"""

from __future__ import annotations
from dataclasses import dataclass, field
from pathlib import Path
from typing import Dict, List, Optional, Set, Tuple, Any
import re
import subprocess
import json
from collections import defaultdict, Counter


@dataclass
class ClassInfo:
    """类信息"""
    name: str
    namespace: str = ""
    base_class: str = ""
    interfaces: List[str] = field(default_factory=list)
    methods: List[MethodInfo] = field(default_factory=list)
    fields: List[FieldInfo] = field(default_factory=list)
    properties: List[PropertyInfo] = field(default_factory=list)
    is_public: bool = True
    is_static: bool = False
    is_sealed: bool = False
    is_abstract: bool = False
    attributes: List[str] = field(default_factory=list)
    source_file: str = ""


@dataclass
class MethodInfo:
    """方法信息"""
    name: str
    return_type: str = "void"
    parameters: List[Tuple[str, str]] = field(default_factory=list)
    is_public: bool = True
    is_static: bool = False
    is_virtual: bool = False
    is_override: bool = False
    il_instructions: int = 0
    attributes: List[str] = field(default_factory=list)
    injection_priority: int = 0   # 注入优先级 0-100


@dataclass
class FieldInfo:
    """字段信息"""
    name: str
    field_type: str = "object"
    is_public: bool = False
    is_static: bool = False
    is_readonly: bool = False
    default_value: Optional[str] = None


@dataclass
class PropertyInfo:
    """属性信息"""
    name: str
    property_type: str = "object"
    has_getter: bool = False
    has_setter: bool = False
    is_public: bool = False


class GameAnalyzer:
    """游戏分析器"""
    
    def __init__(self, dll_path: Optional[Path] = None):
        self.dll_path = dll_path
        self._classes: Dict[str, ClassInfo] = {}
        self._strings: List[str] = []
        self._items: List[str] = []
        self._cc_effects: List[str] = []
        self._injection_targets: List[Dict] = []
    
    def analyze(self, dll_path: Path) -> Dict[str, Any]:
        """执行完整分析"""
        self.dll_path = dll_path
        
        results = {}
        
        # 1. 字符串提取
        results["strings"] = self._analyze_strings()
        
        # 2. 类分析
        results["classes"] = self._analyze_classes()
        
        # 3. 物品提取
        results["items"] = self._analyze_items()
        
        # 4. CC 效果
        results["cc_effects"] = self._analyze_cc_effects()
        
        # 5. 注入点
        results["injection_targets"] = self._analyze_injection_targets()
        
        # 6. 反射目标
        results["reflection_targets"] = self._analyze_reflection_targets()
        
        return results
    
    def _analyze_strings(self) -> Dict:
        """分析字符串"""
        if not self.dll_path or not self.dll_path.exists():
            return {"count": 0}
        
        try:
            r = subprocess.run(
                ["strings", "-n", "3", str(self.dll_path)],
                capture_output=True, text=True, timeout=30
            )
            lines = r.stdout.split('\n')
            
            # 过滤噪音
            meaningful = []
            for line in lines:
                line = line.strip()
                if len(line) < 3:
                    continue
                if self._is_noise(line):
                    continue
                meaningful.append(line)
            
            self._strings = meaningful
            
            # 字符串分类
            categories = {
                "paths": [s for s in meaningful if '/' in s or '\\' in s],
                "classes": [s for s in meaningful if re.match(r'^[A-Z][a-zA-Z]+$', s)],
                "methods": [s for s in meaningful if re.match(r'^[a-z][a-zA-Z]+$', s) and len(s) > 5],
                "resources": [s for s in meaningful if s.startswith("res://")],
            }
            
            return {
                "total": len(meaningful),
                "categories": {k: len(v) for k, v in categories.items()},
                "samples": {k: v[:10] for k, v in categories.items()},
            }
        except Exception:
            return {"count": 0}
    
    def _analyze_classes(self) -> Dict:
        """分析类结构"""
        if not self.dll_path or not self.dll_path.exists():
            return {"count": 0}
        
        try:
            r = subprocess.run(
                ["ikdasm", str(self.dll_path)],
                capture_output=True, text=True, timeout=60
            )
            output = r.stdout
            
            if not output:
                return {"count": 0}
            
            # 解析类
            class_pattern = re.compile(
                r'\.class\s+.*?([\w.]+(?:/[\w.]+)*)\s*(?:extends|\{|$)',
                re.MULTILINE
            )
            classes = []
            for m in class_pattern.finditer(output):
                name = m.group(1)
                classes.append(name)
            
            # 解析方法
            method_pattern = re.compile(
                r'\.method\s+.*?\s+(\w+)\(([^)]*)\)',
                re.MULTILINE
            )
            methods = []
            for m in method_pattern.finditer(output):
                methods.append({
                    "name": m.group(1),
                    "args": m.group(2),
                })
            
            # 关键类识别
            key_patterns = {
                "游戏逻辑": r'(Player|Enemy|Character|GameManager|GameState)',
                "生命周期": r'(Lifecycle|_Process|_Ready|_EnterTree)',
                "战斗系统": r'(Combat|Damage|Health|HitPoints|Death)',
                "物理系统": r'(Physics|Collision|Gravity|RigidBody)',
                "UI系统": r'(UI|HUD|Menu|Inventory|Shop)',
                "网络系统": r'(Network|Multiplayer|Lobby|Steam)',
                "CC直播": r'(CrowdControl|CCEffect|Twitch)',
            }
            
            key_classes = {}
            for category, pattern in key_patterns.items():
                matches = re.findall(pattern, output, re.IGNORECASE)
                if matches:
                    key_classes[category] = list(set(matches))[:20]
            
            return {
                "total_classes": len(classes),
                "total_methods": len(methods),
                "key_classes": key_classes,
                "class_list": classes[:50],
            }
            
        except Exception as e:
            return {"count": 0, "error": str(e)}
    
    def _analyze_items(self) -> Dict:
        """提取物品/道具"""
        items = []
        
        for s in self._strings:
            if re.match(r'^Item[A-Z]\w+$', s):
                items.append(s)
            elif re.match(r'^COSMETIC_\w+$', s):
                items.append(s)
            elif re.match(r'^(spawn_|give_|drop_|equip_)\w+$', s):
                items.append(s)
        
        # 分类
        categories = {
            "weapons": [s for s in items if any(kw in s.lower() for kw in 
                       ["weapon", "sword", "gun", "bow", "staff"])],
            "food": [s for s in items if "food" in s.lower() or "potion" in s.lower()],
            "cosmetics": [s for s in items if "cosmetic" in s.lower() or "skin" in s.lower()],
            "materials": [s for s in items if any(kw in s.lower() for kw in
                         ["material", "wood", "stone", "metal", "cloth"])],
            "other": [],
        }
        
        categorized = set()
        for v in categories.values():
            categorized.update(v)
        categories["other"] = [s for s in items if s not in categorized]
        
        self._items = items
        
        return {
            "total": len(items),
            "categories": {k: len(v) for k, v in categories.items()},
            "items": items[:30],
        }
    
    def _analyze_cc_effects(self) -> Dict:
        """提取 CC 效果"""
        effects = []
        for s in self._strings:
            if re.match(r'^[a-z]+_[a-z]+$', s) and len(s) > 4:
                if not s.startswith(("get_", "set_", "on_", "is_", "has_")):
                    effects.append(s)
        
        self._cc_effects = effects
        
        return {
            "total": len(effects),
            "effects": effects[:30],
        }
    
    def _analyze_injection_targets(self) -> List[Dict]:
        """分析注入目标"""
        targets = [
            {
                "class": "LifecycleManager",
                "method": "_Process",
                "priority": 100,
                "reason": "每帧调用，最可靠",
                "strategy": "cecil_prepend",
            },
            {
                "class": "LifecycleManager",
                "method": "_Ready",
                "priority": 80,
                "reason": "场景就绪",
                "strategy": "cecil_prepend",
            },
            {
                "class": "Player",
                "method": "_Ready",
                "priority": 70,
                "reason": "玩家就绪",
                "strategy": "cecil_prepend",
            },
            {
                "class": "Player",
                "method": "_Process",
                "priority": 60,
                "reason": "玩家每帧更新",
                "strategy": "cecil_append",
            },
            {
                "class": "Main",
                "method": "_Ready",
                "priority": 50,
                "reason": "主场景就绪",
                "strategy": "cecil_prepend",
            },
        ]
        
        self._injection_targets = targets
        
        return targets
    
    def _analyze_reflection_targets(self) -> Dict:
        """分析反射目标"""
        return {
            "player": {
                "class": "Player",
                "properties": {
                    "LocalPlayer": "PropertyInfo (static)",
                    "HitPointsComponent": "HitPointsComponent",
                    "DeathComponent": "DeathComponent",
                    "InventoryComponent": "InventoryComponent",
                    "GravityScale": "float",
                    "Speed": "float",
                    "JumpVelocity": "float",
                    "CollisionLayer": "uint",
                },
            },
            "health": {
                "class": "HitPointsComponent",
                "properties": {
                    "HasInfiniteHitPoints": "bool",
                    "CurrentHitPoints": "int",
                    "MaxHitPoints": "int",
                    "DamageMultiplier": "float",
                },
            },
            "death": {
                "class": "DeathComponent",
                "properties": {
                    "IsDead": "bool",
                    "DeathTimer": "float",
                    "RespawnTime": "float",
                },
            },
            "movement": {
                "class": "MovementComponent",
                "properties": {
                    "Speed": "float",
                    "Acceleration": "float",
                    "Deceleration": "float",
                    "MaxSpeed": "float",
                },
            },
        }
    
    def _is_noise(self, s: str) -> bool:
        """判断是否噪音字符串"""
        if re.match(r'^[\d\s\.\-_,;:\[\]\(\)\{\}\<\>\|\&\!\@\#\$\%\^\*\+\=\/\\\`\~\'\"\?]+$', s):
            return True
        alpha_ratio = sum(1 for c in s if c.isalpha()) / max(len(s), 1)
        if alpha_ratio < 0.4:
            return True
        return False
    
    def generate_report(self) -> str:
        """生成分析报告"""
        results = self.analyze(self.dll_path) if self.dll_path else {}
        
        report = []
        report.append("=" * 60)
        report.append("NeoForge 游戏分析报告")
        report.append("=" * 60)
        report.append(f"DLL: {self.dll_path}")
        report.append(f"日期: {__import__('datetime').datetime.utcnow().isoformat()}")
        report.append("")
        
        # 字符串
        strings = results.get("strings", {})
        report.append(f"## 字符串分析")
        report.append(f"提取: {strings.get('total', 0)} 个字符串")
        for cat, count in strings.get("categories", {}).items():
            report.append(f"  {cat}: {count}")
        report.append("")
        
        # 类
        classes = results.get("classes", {})
        report.append(f"## 类分析")
        report.append(f"类: {classes.get('total_classes', 0)}")
        report.append(f"方法: {classes.get('total_methods', 0)}")
        report.append("")
        
        for cat, cls_list in classes.get("key_classes", {}).items():
            if cls_list:
                report.append(f"### {cat}")
                for cls in cls_list[:5]:
                    report.append(f"  - {cls}")
                report.append("")
        
        # 物品
        items = results.get("items", {})
        report.append(f"## 物品分析")
        report.append(f"物品: {items.get('total', 0)}")
        for cat, count in items.get("categories", {}).items():
            report.append(f"  {cat}: {count}")
        report.append("")
        
        # 注入点
        targets = results.get("injection_targets", [])
        report.append(f"## 注入目标")
        for t in targets:
            report.append(f"  - {t['class']}.{t['method']} (优先级: {t['priority']})")
        report.append("")
        
        report.append("=" * 60)
        
        return "\n".join(report)


# 预定义模式匹配器
class PatternMatcher:
    """代码模式匹配器 — 用于识别特定游戏模式"""
    
    PATTERNS = {
        "crowdcontrol": {
            "name": "CrowdControl 直播互动",
            "classes": ["CrowdControlConnection", "CCEffect", "CCGenericEffect"],
            "methods": ["OnEffect", "HandleCC", "ProcessCC"],
            "mod_approach": "本地 CC 模拟器 / 直接触发效果",
        },
        "steam_multiplayer": {
            "name": "Steam 联机",
            "classes": ["SteamNetworkLobby", "SteamSocketManager", "SteamLobby"],
            "methods": ["CreateLobby", "JoinLobby", "SendPacket"],
            "mod_approach": "离线绕过 / 单机模式",
        },
        "speedrun": {
            "name": "速通系统",
            "classes": ["SpeedrunManager", "LiveSplitManager", "Timer"],
            "methods": ["StartTimer", "StopTimer", "Split"],
            "mod_approach": "冻结计时 / 自动分段",
        },
        "roguelike": {
            "name": "Roguelike 系统",
            "classes": ["RunManager", "ProgressionManager", "UpgradeManager"],
            "methods": ["StartRun", "EndRun", "UnlockUpgrade"],
            "mod_approach": "解锁全部升级 / 跳过死亡",
        },
        "battle_pass": {
            "name": "战斗通行证",
            "classes": ["BattlePassManager", "SeasonManager", "ProgressionTracker"],
            "methods": ["AddXP", "UnlockTier", "ClaimReward"],
            "mod_approach": "解锁全部等级 / 自动领取奖励",
        },
        "achievement": {
            "name": "成就系统",
            "classes": ["AchievementManager", "AchievementTracker", "AchievementStatus"],
            "methods": ["UnlockAchievement", "UpdateProgress", "NotifyAchievement"],
            "mod_approach": "解锁全部成就",
        },
        "cosmetic": {
            "name": "外观系统",
            "classes": ["CosmeticManager", "CosmeticUnlockManager", "PlayerAppearance"],
            "methods": ["UnlockCosmetic", "EquipCosmetic", "GetAllCosmetics"],
            "mod_approach": "解锁全部外观 / 自由换装",
        },
    }
    
    @classmethod
    def match(cls, il_output: str, strings: List[str]) -> List[Dict]:
        """匹配所有已知模式"""
        matches = []
        
        for key, pattern in cls.PATTERNS.items():
            score = 0
            max_score = len(pattern["classes"]) + len(pattern["methods"])
            
            for cls_name in pattern["classes"]:
                if cls_name in il_output or any(cls_name in s for s in strings):
                    score += 1
            
            for method_name in pattern["methods"]:
                if method_name in il_output:
                    score += 1
            
            confidence = score / max_score if max_score > 0 else 0
            
            if confidence > 0.3:
                matches.append({
                    "pattern": key,
                    "name": pattern["name"],
                    "confidence": confidence,
                    "mod_approach": pattern["mod_approach"],
                })
        
        return sorted(matches, key=lambda m: m["confidence"], reverse=True)
