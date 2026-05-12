"""
Agent 2: 逻辑分析官 (DecompilerAgent) — IL/C# 反编译与结构分析

使用 ikdasm / monodis / strings 反编译 Godot .NET DLL，
提取类层次、方法签名、字段定义，识别注入点和可修改属性。
"""

import os
import re
import subprocess
from pathlib import Path
from typing import List, Dict, Optional, Set, Tuple
from dataclasses import dataclass, field

from ..core.agent_base import BaseAgent, AgentResult
from ..core.context import PipelineContext, DecompileResult, EngineType


class DecompilerAgent(BaseAgent):
    """
    IL/C# 反编译 Agent
    
    工具链:
    - ikdasm: .NET 8 DLL IL 反汇编（首选）
    - monodis: .NET Framework/Mono DLL 反汇编（备选）
    - strings: 快速字符串提取
    """
    
    name = "decompiler"
    chinese_name = "逻辑分析官"
    description = "反编译游戏 DLL，提取类/方法/字段，识别注入点"
    depends_on = ["fingerprinter"]
    
    # Godot 游戏的关键类（用于识别注入点）
    GODOT_KEY_CLASSES = [
        "LifecycleManager", "Player", "HitPointsComponent",
        "DeathComponent", "InventoryComponent", "GravityComponent",
        "CrowdControlConnection", "CCEffect",
    ]
    
    # Godot 4 .NET 的可靠注入点
    INJECTION_TARGETS = [
        {
            "class": "LifecycleManager",
            "method": "_Process",
            "args": "(float64)",
            "description": "每帧调用，最可靠的注入点",
            "strategy": "cecil_prepend",  # 在方法体第一行前插入 call
        },
    ]
    
    def run(self, ctx: PipelineContext) -> AgentResult:
        if not ctx.engine_detected:
            return AgentResult(success=False, message="请先执行引擎识别")
        
        game_dir = Path(ctx.game.exe_path).parent
        main_dll = ctx.game.main_dll
        
        if not main_dll:
            return AgentResult(success=False, message="未找到主游戏 DLL")
        
        dll_path = game_dir / main_dll
        if not dll_path.exists():
            # 尝试在子目录查找
            for pattern in [f"**/{main_dll}", f"**/*.dll"]:
                found = list(game_dir.glob(pattern))
                if found:
                    dll_path = found[0]
                    break
        
        if not dll_path.exists():
            return AgentResult(success=False, 
                message=f"找不到 DLL: {main_dll}")
        
        ctx.log(self.chinese_name, f"反编译: {dll_path}")
        
        result = DecompileResult(dll_path=str(dll_path))
        
        # 步骤 1: strings 快速提取
        ctx.log(self.chinese_name, "▶ strings 扫描中...")
        strings_data = self._extract_strings(dll_path)
        ctx.log(self.chinese_name, f"  提取 {len(strings_data)} 个关键字符串")
        
        # 步骤 2: ikdasm IL 反汇编
        ctx.log(self.chinese_name, "▶ ikdasm IL 反编译中...")
        il_output = self._run_ikdasm(dll_path)
        
        if il_output:
            result.raw_il_output = str(dll_path) + ".il.txt"
            # 保存 IL 输出
            with open(result.raw_il_output, 'w') as f:
                f.write(il_output[:1_000_000])  # 限 1MB
            
            ctx.log(self.chinese_name, f"  IL 输出: {len(il_output)} 字符")
            
            # 解析 IL
            classes, methods, fields = self._parse_il_stats(il_output)
            result.total_classes = classes
            result.total_methods = methods
            result.total_fields = fields
            ctx.log(self.chinese_name, 
                f"  {classes} 类 · {methods} 方法 · {fields} 字段")
        
        # 步骤 3: 提取关键类
        ctx.log(self.chinese_name, "▶ 分析关键类...")
        result.key_classes = self._find_key_classes(strings_data, il_output or "")
        for cls in result.key_classes[:10]:
            ctx.log(self.chinese_name, f"  📦 {cls}")
        
        # 步骤 4: 提取物品/道具 ID
        ctx.log(self.chinese_name, "▶ 提取物品 ID...")
        result.item_ids = self._extract_item_ids(strings_data)
        ctx.log(self.chinese_name, f"  发现 {len(result.item_ids)} 个物品 ID")
        
        # 步骤 5: 提取 CC 效果
        result.cc_effects = self._extract_cc_effects(strings_data)
        ctx.log(self.chinese_name, f"  发现 {len(result.cc_effects)} 个 CC 效果")
        
        # 步骤 6: 识别注入点
        ctx.log(self.chinese_name, "▶ 识别注入点...")
        result.injection_points = self._find_injection_points(
            il_output or "", strings_data
        )
        for pt in result.injection_points:
            ctx.log(self.chinese_name, 
                f"  🎯 {pt['class']}.{pt['method']} — {pt['description']}")
        
        ctx.decompile = result
        ctx.log(self.chinese_name, "✅ 反编译分析完成")
        
        return AgentResult(
            success=True,
            message=(f"{result.total_classes}类·{result.total_methods}方法·"
                    f"{len(result.item_ids)}物品·{len(result.injection_points)}注入点"),
            data=result
        )
    
    def _extract_strings(self, dll_path: Path) -> List[str]:
        """用 strings 命令提取 DLL 中的字符串"""
        try:
            r = subprocess.run(
                ["strings", str(dll_path)],
                capture_output=True, text=True, timeout=30
            )
            lines = r.stdout.split('\n')
            # 过滤有意义的字符串
            meaningful = []
            for line in lines:
                line = line.strip()
                if len(line) >= 3 and not self._is_noise(line):
                    meaningful.append(line)
            return meaningful
        except Exception as e:
            return []
    
    def _is_noise(self, s: str) -> bool:
        """判断字符串是否为噪音"""
        # 纯数字/符号
        if re.match(r'^[\d\s\.\-_,;:\[\]\(\)\{\}\<\>\|\&\!\@\#\$\%\^\*\+\=\/\\\`\~\'\"\?]+$', s):
            return True
        # 乱码检测
        if sum(1 for c in s if c.isalpha() or c in '._-') / max(len(s), 1) < 0.5:
            return True
        return False
    
    def _run_ikdasm(self, dll_path: Path) -> Optional[str]:
        """运行 ikdasm 反编译"""
        try:
            r = subprocess.run(
                ["ikdasm", str(dll_path)],
                capture_output=True, text=True, timeout=60
            )
            if r.returncode == 0 and r.stdout:
                return r.stdout
            # 如果 ikdasm 失败，尝试 monodis
            return self._run_monodis(dll_path)
        except FileNotFoundError:
            return self._run_monodis(dll_path)
    
    def _run_monodis(self, dll_path: Path) -> Optional[str]:
        """运行 monodis 作为备选"""
        try:
            r = subprocess.run(
                ["monodis", "--typedef", "--method", "--memberref", str(dll_path)],
                capture_output=True, text=True, timeout=60
            )
            return r.stdout if r.stdout else None
        except FileNotFoundError:
            return None
    
    def _parse_il_stats(self, il_output: str) -> Tuple[int, int, int]:
        """从 IL 输出中统计类/方法/字段数量"""
        classes = len(re.findall(r'^\.class\s', il_output, re.MULTILINE))
        methods = len(re.findall(r'^\.method\s', il_output, re.MULTILINE))
        fields = len(re.findall(r'^\.field\s', il_output, re.MULTILINE))
        return classes, methods, fields
    
    def _find_key_classes(self, strings: List[str], il_output: str) -> List[str]:
        """查找关键类"""
        found = []
        for cls in self.GODOT_KEY_CLASSES:
            if cls in il_output or any(cls in s for s in strings):
                found.append(cls)
        
        # 额外: 查找所有包含特定后缀的类
        patterns = [
            r'(\w+Component)',      # 组件
            r'(\w+Manager)',         # 管理器
            r'(\w+Controller)',      # 控制器
            r'(\w+System)',          # 系统
        ]
        extra = set()
        for p in patterns:
            matches = re.findall(p, il_output)
            for m in matches:
                if m not in found and len(m) > 3:
                    extra.add(m)
        
        return found + sorted(extra)[:20]
    
    def _extract_item_ids(self, strings: List[str]) -> List[str]:
        """提取物品/道具 ID"""
        items = []
        for s in strings:
            # 匹配 like "ItemFoodHam", "COSMETIC_*", "spawn_*", "give_*"
            if re.match(r'^Item[A-Z]\w+$', s):
                items.append(s)
            elif re.match(r'^COSMETIC_\w+$', s):
                items.append(s)
            elif re.match(r'^(spawn_|give_|drop_)\w+$', s):
                items.append(s)
            elif re.match(r'^[A-Z][a-z]+[A-Z]\w+$', s) and len(s) > 8:
                # 可能的道具类名
                if any(kw in s.lower() for kw in 
                       ['item', 'weapon', 'food', 'potion', 'cosmetic', 'skin']):
                    items.append(s)
        return sorted(set(items))
    
    def _extract_cc_effects(self, strings: List[str]) -> List[str]:
        """提取 CC (CrowdControl) 效果 ID"""
        effects = []
        for s in strings:
            if re.match(r'^[a-z]+_[a-z]+$', s) and len(s) > 4:
                effects.append(s)
        return sorted(set(effects))[:50]
    
    def _find_injection_points(self, il_output: str, strings: List[str]) -> List[Dict]:
        """识别注入点"""
        points = []
        
        for target in self.INJECTION_TARGETS:
            cls = target["class"]
            method = target["method"]
            
            # 检查类是否存在
            if cls not in il_output:
                continue
            
            # 检查方法是否存在
            if method in il_output:
                points.append({
                    "class": cls,
                    "method": method,
                    "args": target["args"],
                    "description": target["description"],
                    "strategy": target["strategy"],
                    "confidence": 1.0,
                })
        
        # 额外: 查找 _Ready 和 _Process 方法
        for cls_name in self.GODOT_KEY_CLASSES:
            for method_name in ["_Ready", "_Process", "_PhysicsProcess", "_Input"]:
                if (cls_name in il_output and 
                    f".method" in il_output and
                    method_name in il_output):
                    # 确认是该类的方法
                    if re.search(
                        rf'\.method\s+.*?{cls_name}.*?{method_name}', 
                        il_output, re.DOTALL
                    ):
                        points.append({
                            "class": cls_name,
                            "method": method_name,
                            "args": "",
                            "description": f"{cls_name} 的 {method_name} 回调",
                            "strategy": "cecil_prepend",
                            "confidence": 0.8,
                        })
        
        return points
