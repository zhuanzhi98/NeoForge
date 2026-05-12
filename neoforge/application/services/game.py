"""
NeoForge 应用层 — 用例服务

协调领域对象和基础设施的用例实现。
每个用例对应一个完整的业务流程。
"""

from __future__ import annotations
from dataclasses import dataclass
from pathlib import Path
from typing import Dict, List, Optional, Any
from datetime import datetime

from neoforge.domain.models.entities import (
    Game, GameId, Engine, EngineFamily,
)
from neoforge.domain.exceptions import (
    GameNotFoundError, GameNotSupportedError,
    EngineNotDetectedError,
    GameAlreadyExistsError,
)
from neoforge.domain.events import event_bus
from neoforge.infrastructure.persistence.store import repos
from neoforge.infrastructure.logging.logger import get_logger


class GameManagementService:
    """游戏管理用例服务"""
    
    def __init__(self):
        self._logger = get_logger("game.management")
        self._games = repos.games
    
    def register_game(self, name: str, path: str) -> Game:
        """注册新游戏"""
        game_path = Path(path)
        
        if not game_path.exists():
            raise GameNotFoundError(path=path)
        
        # 检查重复
        existing = self._games.find_by_path(game_path)
        if existing:
            raise GameAlreadyExistsError(
                f"游戏已注册: {existing.name} ({existing.id})"
            )
        
        game = Game(
            name=name,
            install_path=game_path,
        )
        
        self._games.add(game)
        self._logger.info(f"注册游戏: {name}", game_id=str(game.id))
        
        return game
    
    def scan_game(self, game_id: GameId) -> Dict[str, Any]:
        """扫描游戏（完整分析）"""
        game = self._get_game(game_id)
        game_path = game.install_path
        
        if not game_path or not game_path.exists():
            raise GameNotFoundError(path=str(game_path))
        
        self._logger.info(f"开始扫描: {game.name}", game_id=str(game_id))
        
        results = {"engine": None, "classes": 0, "methods": 0, "items": 0}
        
        # 1. 引擎检测
        try:
            fingerprinter = EngineFingerprintService()
            engine = fingerprinter.detect(game_path)
            game.engine = engine
            results["engine"] = engine.display_name
            results["confidence"] = engine.confidence
            self._logger.info(f"引擎: {engine.display_name}", 
                            game_id=str(game_id))
        except EngineNotDetectedError as e:
            self._logger.warning(f"引擎检测失败: {e}")
            results["engine"] = "unknown"
        
        # 2. DLL 分析
        if game.engine.is_godot_net:
            dll_path = self._find_main_dll(game_path)
            if dll_path:
                game.main_dll_path = dll_path
                # 这里可以进一步分析 DLL
                results["dll"] = str(dll_path)
        
        game.touch()
        self._games.update(game)
        
        return results
    
    def _get_game(self, game_id: GameId) -> Game:
        game = self._games.get(game_id)
        if not game:
            raise GameNotFoundError(f"ID: {game_id}")
        return game
    
    def _find_main_dll(self, game_path: Path) -> Optional[Path]:
        """查找主游戏 DLL"""
        system_dlls = {"GodotSharp.dll", "0Harmony.dll", "ImGui.NET.dll"}
        for dll in game_path.rglob("*.dll"):
            if dll.name not in system_dlls:
                return dll
        return None


class EngineFingerprintService:
    """引擎指纹检测服务实现"""
    
    # 完整引擎指纹库
    FINGERPRINT_DB = [
        # Godot 4 .NET
        {
            "family": EngineFamily.GODOT,
            "variant": "godot4_net",
            "required": ["GodotSharp.dll"],
            "optional": [".runtimeconfig.json", "*.pck"],
            "exclude": ["UnityPlayer.dll", "UE4Editor", "GameAssembly.dll"],
            "confidence_boost": 0.95,
        },
        # Godot 4 GDScript
        {
            "family": EngineFamily.GODOT,
            "variant": "godot4_gds",
            "required": ["*.pck"],
            "optional": [],
            "exclude": ["GodotSharp.dll", "UnityPlayer.dll"],
            "confidence_boost": 0.90,
        },
        # Unity IL2CPP
        {
            "family": EngineFamily.UNITY,
            "variant": "il2cpp",
            "required": ["GameAssembly.dll", "UnityPlayer.dll"],
            "optional": ["globalgamemanagers", "*.assets"],
            "exclude": ["Assembly-CSharp.dll"],
            "confidence_boost": 0.95,
        },
        # Unity Mono
        {
            "family": EngineFamily.UNITY,
            "variant": "mono",
            "required": ["UnityPlayer.dll", "globalgamemanagers"],
            "optional": ["Assembly-CSharp.dll", "MonoBleedingEdge"],
            "exclude": ["GameAssembly.dll"],
            "confidence_boost": 0.90,
        },
        # Unreal Engine 4/5
        {
            "family": EngineFamily.UNREAL,
            "variant": "ue4",
            "required": ["*.uproject"],
            "optional": ["*.pak", "UE4Editor"],
            "exclude": [],
            "confidence_boost": 0.95,
        },
        # RE Engine
        {
            "family": EngineFamily.RE_ENGINE,
            "variant": None,
            "required": ["re_chunk_000.pak"],
            "optional": ["re_dlc_*.pak", "amd_ags_x64.dll"],
            "exclude": [],
            "confidence_boost": 0.98,
        },
        # Source 2
        {
            "family": EngineFamily.SOURCE,
            "variant": "source2",
            "required": ["gameinfo.gi", "*.vpk"],
            "optional": [],
            "exclude": [],
            "confidence_boost": 0.90,
        },
    ]
    
    def detect(self, game_path: Path) -> Engine:
        """检测游戏引擎"""
        files = self._list_files(game_path, max_depth=3)
        
        best_match = None
        best_score = 0.0
        
        for fp in self.FINGERPRINT_DB:
            score = self._calculate_score(files, fp)
            if score > best_score:
                best_score = score
                best_match = fp
        
        if best_match and best_score > 0.3:
            engine = Engine(
                family=best_match["family"],
                variant=best_match["variant"],
                confidence=best_score,
            )
            
            # 检测版本
            version = self._detect_version(game_path, best_match)
            if version:
                engine.version = version
            
            engine.mark_detected()
            return engine
        
        raise EngineNotDetectedError(
            path=str(game_path),
            reason=f"最高匹配得分: {best_score:.2f}"
        )
    
    def _calculate_score(self, files: List[str], fingerprint: Dict) -> float:
        """计算指纹匹配分数"""
        base = fingerprint["confidence_boost"]
        score = 0.0
        total_weight = 0
        
        # 必要文件（权重 3x）
        for pattern in fingerprint["required"]:
            total_weight += 3
            if self._match_glob(files, pattern):
                score += 3
        
        # 可选文件（权重 1x）
        for pattern in fingerprint.get("optional", []):
            total_weight += 1
            if self._match_glob(files, pattern):
                score += 1
        
        # 排除文件（如果命中则扣分）
        for pattern in fingerprint.get("exclude", []):
            if self._match_glob(files, pattern):
                score -= 5
        
        if total_weight == 0:
            return 0.0
        
        normalized = max(0.0, score / total_weight)
        return normalized * base
    
    def _match_glob(self, files: List[str], pattern: str) -> bool:
        """通配符文件匹配"""
        import fnmatch
        for f in files:
            if fnmatch.fnmatch(f, pattern) or fnmatch.fnmatch(Path(f).name, pattern):
                return True
        return False
    
    def _list_files(self, directory: Path, max_depth: int = 3) -> List[str]:
        """列出目录文件"""
        files = []
        try:
            for entry in directory.rglob("*"):
                if entry.is_file():
                    depth = len(entry.relative_to(directory).parts)
                    if depth <= max_depth:
                        files.append(str(entry.relative_to(directory)))
        except PermissionError:
            pass
        return files
    
    def _detect_version(self, game_path: Path, fingerprint: Dict) -> Optional:
        """检测引擎版本"""
        from neoforge.domain.models.entities import EngineVersion
        
        family = fingerprint["family"]
        
        if family == EngineFamily.GODOT:
            # 检查 .runtimeconfig.json
            for f in game_path.glob("*.runtimeconfig.json"):
                try:
                    import json
                    with open(f) as fp:
                        config = json.load(fp)
                    version = config.get("runtimeOptions", {}).get("framework", {}).get("version")
                    if version:
                        return EngineVersion.parse(version)
                except:
                    pass
        elif family == EngineFamily.UNITY:
            # 检查 globalgamemanagers 或 ProjectSettings
            for pattern in ["*_Data/globalgamemanagers", "**/ProjectSettings.asset"]:
                for f in game_path.glob(pattern):
                    try:
                        data = f.read_bytes()
                        # 在二进制中搜索版本字符串
                        import re
                        match = re.search(rb'(\d{4}\.\d+\.\d+[a-z]\d+)', data)
                        if match:
                            return EngineVersion.parse(match.group(1).decode())
                    except:
                        pass
        
        return None
    
    def get_fingerprint_database(self) -> Dict[str, Any]:
        return {"fingerprints": self.FINGERPRINT_DB, "count": len(self.FINGERPRINT_DB)}


# 额外的领域事件（补充 events.py）
from neoforge.domain.events import DomainEvent

@dataclass
class GameRegisteredEvent(DomainEvent):
    game_name: str = ""
    game_path: str = ""

@dataclass  
class GameScanCompletedEvent(DomainEvent):
    game_name: str = ""
    engine: str = ""
    classes: int = 0

@dataclass
class GameScanFailedEvent(DomainEvent):
    game_name: str = ""
    error: str = ""


# 全局服务实例
game_service = GameManagementService()
fingerprint_service = EngineFingerprintService()
