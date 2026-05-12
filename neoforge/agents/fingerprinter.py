"""
Agent 1: 源码考古师 (EngineFingerprinter) — 游戏引擎识别

通过文件指纹、魔数、特征文件识别游戏引擎类型。
支持 Godot .NET / Unity / UE4 / RE Engine / 等。
"""

import os
from pathlib import Path
from typing import Optional, Tuple
import re

from ..core.agent_base import BaseAgent, AgentResult
from ..core.context import PipelineContext, EngineType, GameInfo


class EngineFingerprinter(BaseAgent):
    """
    引擎识别 Agent — 通过文件指纹识别游戏引擎
    
    指纹策略（按优先级）:
    1. Godot .NET: GodotSharp.dll + .runtimeconfig.json
    2. Godot GDScript: .pck 文件 (魔数 GDPC)
    3. Unity IL2CPP: GameAssembly.dll + globalgamemanagers + UnityPlayer.dll
    4. Unity Mono: Assembly-CSharp.dll + UnityPlayer.dll
    5. UE4/5: .uproject + .pak 文件
    6. RE Engine: re_chunk_000.pak + .exe 包含 RE Engine 特征
    """
    
    name = "fingerprinter"
    chinese_name = "源码考古师"
    description = "识别游戏引擎类型，分析可修改点"
    depends_on = []
    
    # 引擎指纹库
    FINGERPRINTS = [
        {
            "engine": EngineType.GODOT_NET,
            "required": ["GodotSharp.dll"],
            "optional": [".runtimeconfig.json", "*.pck"],
            "exclude": ["UnityPlayer.dll", "UE4Editor"],
        },
        {
            "engine": EngineType.GODOT_GDS,
            "required": ["*.pck"],
            "optional": [],
            "exclude": ["GodotSharp.dll", "UnityPlayer.dll"],
        },
        {
            "engine": EngineType.UNITY_IL2CPP,
            "required": ["GameAssembly.dll", "UnityPlayer.dll", "globalgamemanagers"],
            "optional": [],
            "exclude": [],
        },
        {
            "engine": EngineType.UNITY_MONO,
            "required": ["UnityPlayer.dll", "globalgamemanagers"],
            "optional": ["Assembly-CSharp.dll"],
            "exclude": ["GameAssembly.dll"],
        },
        {
            "engine": EngineType.UE4,
            "required": ["*.uproject"],
            "optional": ["*.pak"],
            "exclude": [],
        },
        {
            "engine": EngineType.RE_ENGINE,
            "required": ["re_chunk_000.pak"],
            "optional": ["re_dlc_*.pak"],
            "exclude": [],
        },
    ]
    
    def run(self, ctx: PipelineContext) -> AgentResult:
        ctx.log(self.chinese_name, f"开始扫描游戏目录: {ctx.game.exe_path}")
        
        game_dir = Path(ctx.game.exe_path).parent if ctx.game.exe_path else None
        
        if not game_dir or not game_dir.exists():
            return AgentResult(
                success=False,
                message=f"游戏目录不存在: {ctx.game.exe_path}"
            )
        
        # 扫描目录
        files = self._list_files(game_dir)
        ctx.log(self.chinese_name, f"发现 {len(files)} 个文件")
        
        # 引擎识别
        engine, confidence, matched = self._identify(files)
        
        if engine == EngineType.UNKNOWN:
            return AgentResult(
                success=False,
                message=f"无法识别引擎类型。目录: {game_dir}\n匹配特征: {matched}"
            )
        
        # 填充 GameInfo
        ctx.game.engine = engine
        ctx.game.fingerprint_confidence = confidence
        ctx.engine_detected = True
        
        # Godot .NET 特殊处理
        if engine == EngineType.GODOT_NET:
            ctx.game.main_dll = self._find_main_dll(files)
            ctx.game.dotnet_version = self._detect_dotnet_version(game_dir)
            
            if ctx.game.main_dll:
                ctx.log(self.chinese_name, 
                    f"主 DLL: {ctx.game.main_dll}")
            if ctx.game.dotnet_version:
                ctx.log(self.chinese_name, 
                    f".NET 版本: {ctx.game.dotnet_version}")
        
        ctx.log(self.chinese_name, 
            f"✅ 识别完成: {engine.value} (置信度 {confidence:.0%})")
        
        ctx.game.features = {
            "engine_name": engine.value,
            "confidence": confidence,
            "matched_files": matched,
            "total_files": len(files),
        }
        
        return AgentResult(
            success=True,
            message=f"识别为 {engine.value}，置信度 {confidence:.0%}",
            data=ctx.game
        )
    
    def _list_files(self, directory: Path, max_depth: int = 2) -> list:
        """列出目录中的文件（最多递归 2 层）"""
        files = []
        try:
            for entry in directory.iterdir():
                if entry.is_file():
                    files.append(entry.name)
                elif entry.is_dir() and max_depth > 0:
                    for sub in entry.iterdir():
                        if sub.is_file():
                            files.append(str(sub.relative_to(directory)))
        except PermissionError:
            pass
        return files
    
    def _identify(self, files: list) -> Tuple[EngineType, float, list]:
        """
        引擎识别核心算法
        
        Returns:
            (engine_type, confidence, matched_rules)
        """
        best_engine = EngineType.UNKNOWN
        best_score = 0.0
        best_matched = []
        
        for fp in self.FINGERPRINTS:
            matched = []
            total_checks = 0
            
            # 检查必要文件（权重 2x）
            for pattern in fp["required"]:
                total_checks += 2
                if self._match_pattern(files, pattern):
                    matched.append(f"✓{pattern}")
            
            # 检查可选文件（权重 1x）
            for pattern in fp["optional"]:
                total_checks += 1
                if self._match_pattern(files, pattern):
                    matched.append(f"~{pattern}")
            
            # 检查排除文件（负分）
            for pattern in fp["exclude"]:
                if self._match_pattern(files, pattern):
                    total_checks += 2
                    # 不做 count，但会拉低 score
            
            # 计算得分
            if total_checks == 0:
                continue
            
            required_count = sum(1 for p in fp["required"] 
                               if self._match_pattern(files, p))
            opt_count = sum(1 for p in fp["optional"] 
                          if self._match_pattern(files, p))
            excl_count = sum(1 for p in fp["exclude"] 
                           if self._match_pattern(files, p))
            
            if required_count < len(fp["required"]):
                continue  # 缺少必要文件，跳过
            
            if excl_count > 0:
                continue  # 命中排除规则
            
            score = (required_count * 2 + opt_count) / total_checks
            
            if score > best_score:
                best_score = score
                best_engine = fp["engine"]
                best_matched = matched
        
        return best_engine, best_score, best_matched
    
    def _match_pattern(self, files: list, pattern: str) -> bool:
        """检查文件列表中是否存在匹配 pattern 的文件"""
        import fnmatch
        for f in files:
            # 支持 basename 和相对路径匹配
            basename = os.path.basename(f)
            if fnmatch.fnmatch(f, pattern) or fnmatch.fnmatch(basename, pattern):
                return True
        return False
    
    def _find_main_dll(self, files: list) -> Optional[str]:
        """
        查找 Godot .NET 游戏的主 DLL
        
        通常命名为 游戏名.dll，位于 data_* 子目录
        """
        # 排除 Godot 系统 DLL
        system_dlls = {
            "GodotSharp.dll", "0Harmony.dll", "ImGui.NET.dll",
            "System.dll", "Microsoft.dll", "mscorlib.dll",
            "netstandard.dll",
        }
        
        candidates = []
        for f in files:
            basename = os.path.basename(f)
            if basename.endswith(".dll") and basename not in system_dlls:
                # Godot 游戏 DLL 通常在 data_* 子目录
                if "data_" in f.lower() or "_Data" in f:
                    candidates.append(f)
        
        if candidates:
            return candidates[0]
        
        # 回退: 找任何非系统的 .dll
        for f in files:
            basename = os.path.basename(f)
            if basename.endswith(".dll") and basename not in system_dlls:
                # 排除明显的系统 DLL
                if not basename.startswith(("System", "Microsoft", "netstandard")):
                    return f
        
        return None
    
    def _detect_dotnet_version(self, game_dir: Path) -> Optional[str]:
        """检测 .NET 版本"""
        # 找 .runtimeconfig.json
        for f in game_dir.glob("*.runtimeconfig.json"):
            try:
                import json
                with open(f) as fp:
                    config = json.load(fp)
                
                framework = config.get("runtimeOptions", {}).get("framework", {})
                version = framework.get("version")
                if version:
                    return version
            except:
                pass
        
        # 回退: 看 GodotSharp.dll 文件名
        for f in game_dir.glob("**/GodotSharp.dll"):
            # 检查数据目录名
            parent = f.parent.name
            m = re.search(r'net(\d+\.\d+)', parent, re.IGNORECASE)
            if m:
                return m.group(1)
        
        return None
