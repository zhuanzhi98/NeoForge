"""
NeoForge 引擎指纹数据库

完整的游戏引擎指纹库，支持 7 大引擎家族的精确识别。
"""

from dataclasses import dataclass, field
from typing import Dict, List, Optional, Any, Tuple
from pathlib import Path
import hashlib


@dataclass
class EngineFingerprint:
    """单个引擎指纹"""
    name: str
    family: str
    variant: Optional[str] = None
    description: str = ""
    
    # 文件匹配
    required_files: List[str] = field(default_factory=list)
    optional_files: List[str] = field(default_factory=list)
    exclude_files: List[str] = field(default_factory=list)
    
    # 魔数匹配
    magic_bytes: Dict[str, bytes] = field(default_factory=dict)
    
    # EXE/DLL 特征
    pe_imports: List[str] = field(default_factory=list)
    pe_exports: List[str] = field(default_factory=list)
    
    # 目录特征
    directory_patterns: List[str] = field(default_factory=list)
    
    # 计分
    confidence_base: float = 0.9
    required_weight: int = 3
    optional_weight: int = 1
    
    # 元数据
    tags: List[str] = field(default_factory=list)
    examples: List[str] = field(default_factory=list)


from dataclasses import dataclass, field


# ═══════════════════════════════════════════════════════════════
# Godot 引擎指纹
# ═══════════════════════════════════════════════════════════════

GODOT4_NET = EngineFingerprint(
    name="Godot 4 .NET",
    family="godot",
    variant="godot4_net",
    description="Godot Engine 4.x with C#/.NET 8 support",
    required_files=["GodotSharp.dll"],
    optional_files=[
        "*.runtimeconfig.json", "*.pck", "*.deps.json",
        "hostfxr.dll", "hostpolicy.dll", "coreclr.dll",
    ],
    exclude_files=["UnityPlayer.dll", "GameAssembly.dll", "UE4Editor*.dll"],
    magic_bytes={
        "*.pck": b"GDPC",
    },
    pe_imports=["GodotSharp.dll"],
    directory_patterns=["data_*_windows_x86_64", "*.pck"],
    confidence_base=0.95,
    examples=["Pratfall", "Cassette Beasts", "Sonic Colors: Ultimate"],
    tags=["csharp", "dotnet8", "godot4", "cross-platform"],
)

GODOT4_GDS = EngineFingerprint(
    name="Godot 4 GDScript",
    family="godot",
    variant="godot4_gds",
    description="Godot Engine 4.x with GDScript",
    required_files=["*.pck"],
    optional_files=[],
    exclude_files=["GodotSharp.dll", "UnityPlayer.dll"],
    magic_bytes={"*.pck": b"GDPC"},
    confidence_base=0.90,
    examples=["Brotato", "Dome Keeper"],
    tags=["gdscript", "godot4"],
)

GODOT3_CS = EngineFingerprint(
    name="Godot 3 C#",
    family="godot",
    variant="godot3_cs",
    description="Godot Engine 3.x with Mono/C# support",
    required_files=["GodotSharp.dll", "mono"],
    optional_files=["*.pck", "*.dll"],
    exclude_files=["UnityPlayer.dll", "coreclr.dll"],
    directory_patterns=["mono", "GodotSharp"],
    confidence_base=0.88,
    examples=["City Game Studio"],
    tags=["csharp", "mono", "godot3"],
)


# ═══════════════════════════════════════════════════════════════
# Unity 引擎指纹
# ═══════════════════════════════════════════════════════════════

UNITY_IL2CPP = EngineFingerprint(
    name="Unity IL2CPP",
    family="unity",
    variant="il2cpp",
    description="Unity engine with IL2CPP scripting backend",
    required_files=["GameAssembly.dll", "UnityPlayer.dll"],
    optional_files=[
        "globalgamemanagers", "globalgamemanagers.assets",
        "*.assets", "*.resource", "*.bundle",
        "MonoBleedingEdge", "il2cpp_data",
    ],
    exclude_files=["Assembly-CSharp.dll", "Assembly-CSharp-firstpass.dll"],
    magic_bytes={
        "globalgamemanagers": b"UnityFS",
        "*.assets": b"UnityFS",
    },
    pe_imports=["UnityPlayer.dll"],
    confidence_base=0.95,
    examples=[
        "Genshin Impact", "Among Us VR", "Subnautica",
        "Climber Animals Together", "ChainedTogether",
        "7 Days To Die", "Valheim", "Raft",
    ],
    tags=["il2cpp", "aot", "high-performance"],
)

UNITY_MONO = EngineFingerprint(
    name="Unity Mono",
    family="unity",
    variant="mono",
    description="Unity engine with Mono scripting backend",
    required_files=["UnityPlayer.dll", "globalgamemanagers"],
    optional_files=[
        "Assembly-CSharp.dll", "Assembly-CSharp-firstpass.dll",
        "MonoBleedingEdge", "*.assets",
    ],
    exclude_files=["GameAssembly.dll"],
    magic_bytes={"globalgamemanagers": b"UnityFS"},
    confidence_base=0.90,
    examples=["Cities: Skylines", "Kerbal Space Program", "RimWorld"],
    tags=["mono", "csharp", "moddable"],
)

UNITY_2022 = EngineFingerprint(
    name="Unity 2022+",
    family="unity",
    variant="2022",
    description="Unity 2022 LTS and newer",
    required_files=["UnityPlayer.dll"],
    optional_files=["UnityEngine.dll", "UnityEngine.CoreModule.dll"],
    confidence_base=0.85,
    examples=["Hollow Knight: Silksong"],
    tags=["unity2022", "modern"],
)


# ═══════════════════════════════════════════════════════════════
# Unreal Engine 指纹
# ═══════════════════════════════════════════════════════════════

UE4 = EngineFingerprint(
    name="Unreal Engine 4",
    family="unreal",
    variant="ue4",
    description="Unreal Engine 4.x",
    required_files=["*.uproject"],
    optional_files=[
        "*.pak", "UE4Editor*.dll", "UE4Game*.dll",
        "Manifest_NonUFSFiles*.txt", "Manifest_DebugFiles*.txt",
    ],
    exclude_files=[],
    magic_bytes={"*.pak": b"\xE1\x12\x6F\x5A"},
    directory_patterns=["Content", "Binaries", "Plugins"],
    confidence_base=0.95,
    examples=[
        "It Takes Two", "Grounded", "Soulmask", "Palworld",
        "Fortnite", "Borderlands 3",
    ],
    tags=["ue4", "pak", "uasset"],
)

UE5 = EngineFingerprint(
    name="Unreal Engine 5",
    family="unreal",
    variant="ue5",
    description="Unreal Engine 5.x",
    required_files=["*.uproject"],
    optional_files=["UE5Editor*.dll", "*.pak", "*.ucas", "*.utoc"],
    directory_patterns=["Content", "Binaries"],
    confidence_base=0.95,
    examples=["Fortnite (Chapter 4+)", "The Matrix Awakens"],
    tags=["ue5", "nanite", "lumen"],
)


# ═══════════════════════════════════════════════════════════════
# RE Engine 指纹
# ═══════════════════════════════════════════════════════════════

RE_ENGINE = EngineFingerprint(
    name="RE Engine",
    family="re_engine",
    description="Capcom's RE Engine (Reach for the Moon Engine)",
    required_files=["re_chunk_000.pak"],
    optional_files=[
        "re_dlc_*.pak", "amd_ags_x64.dll",
        "re_chunk_000.pak.patch_*.pak",
    ],
    magic_bytes={"re_chunk_000.pak": b"KPKA"},
    pe_imports=[],
    directory_patterns=["natives", "streaming"],
    confidence_base=0.98,
    examples=[
        "Resident Evil 2/3/4/7/8",
        "Devil May Cry 5",
        "Monster Hunter Rise",
        "Street Fighter 6",
    ],
    tags=["capcom", "re_engine", "kpka", "mesh"],
)


# ═══════════════════════════════════════════════════════════════
# Source / Source 2 指纹
# ═══════════════════════════════════════════════════════════════

SOURCE2 = EngineFingerprint(
    name="Source 2",
    family="source",
    variant="source2",
    description="Valve's Source 2 Engine",
    required_files=["gameinfo.gi"],
    optional_files=["*.vpk", "*.vpk_dir", "libengine2.dll"],
    confidence_base=0.90,
    examples=["Dota 2", "Half-Life: Alyx", "Counter-Strike 2"],
    tags=["valve", "source2", "vpk"],
)

SOURCE1 = EngineFingerprint(
    name="Source 1",
    family="source",
    variant="source1",
    description="Valve's Source Engine",
    required_files=["gameinfo.txt"],
    optional_files=["*.vpk", "hl2.exe", "engine.dll"],
    confidence_base=0.88,
    examples=["Half-Life 2", "Portal 2", "Team Fortress 2", "Garry's Mod"],
    tags=["valve", "source", "classic"],
)


# ═══════════════════════════════════════════════════════════════
# 自定义引擎指纹
# ═══════════════════════════════════════════════════════════════

CUSTOM_ENSHROUDED = EngineFingerprint(
    name="Enshrouded (Custom)",
    family="custom",
    variant="enshrouded",
    description="Keen Games' custom engine for Enshrouded",
    required_files=["enshrouded.exe"],
    optional_files=["enshrouded_*.dat", "enshrouded.kfc", "enshrouded.kfc_resources"],
    confidence_base=0.75,
    examples=["Enshrouded"],
    tags=["custom", "voxel", "survival"],
)

CUSTOM_SIFU = EngineFingerprint(
    name="Sifu (Unreal-based Custom)",
    family="custom",
    variant="sifu",
    description="Sloclap's custom engine based on Unreal",
    required_files=["Sifu.exe"],
    optional_files=["Sifu/Binaries", "Sifu/Content", "Manifest_*.txt"],
    confidence_base=0.80,
    examples=["Sifu", "Absolver"],
    tags=["custom", "martial-arts", "sifu"],
)


# ═══════════════════════════════════════════════════════════════
# 指纹数据库
# ═══════════════════════════════════════════════════════════════

FINGERPRINT_DATABASE: List[EngineFingerprint] = [
    # Godot
    GODOT4_NET,
    GODOT4_GDS,
    GODOT3_CS,
    # Unity
    UNITY_IL2CPP,
    UNITY_MONO,
    UNITY_2022,
    # Unreal
    UE4,
    UE5,
    # RE Engine
    RE_ENGINE,
    # Source
    SOURCE2,
    SOURCE1,
    # Custom
    CUSTOM_ENSHROUDED,
    CUSTOM_SIFU,
]


class FingerprintMatcher:
    """指纹匹配器"""
    
    def __init__(self, database: List[EngineFingerprint] = None):
        self.database = database or FINGERPRINT_DATABASE
    
    def match(self, game_path: Path) -> List[Tuple[EngineFingerprint, float]]:
        """匹配所有可能的引擎（按分数排序）"""
        results = []
        
        for fp in self.database:
            score = self._calculate_score(game_path, fp)
            if score > 0.1:
                results.append((fp, score))
        
        results.sort(key=lambda x: x[1], reverse=True)
        return results
    
    def best_match(self, game_path: Path) -> Optional[Tuple[EngineFingerprint, float]]:
        """最佳匹配"""
        results = self.match(game_path)
        return results[0] if results else None
    
    def _calculate_score(self, game_path: Path, fp: EngineFingerprint) -> float:
        """计算匹配分数"""
        files = self._list_files(game_path)
        
        score = 0.0
        total_weight = 0
        
        # 必要文件
        for pattern in fp.required_files:
            total_weight += fp.required_weight
            if self._match_file(files, pattern):
                score += fp.required_weight
        
        # 可选文件
        for pattern in fp.optional_files:
            total_weight += fp.optional_weight
            if self._match_file(files, pattern):
                score += fp.optional_weight
        
        # 排除文件
        for pattern in fp.exclude_files:
            if self._match_file(files, pattern):
                score -= 5
                total_weight += 5
        
        # 魔数验证
        for pattern, magic in fp.magic_bytes.items():
            candidates = [f for f in files if self._glob_match(f, pattern)]
            for candidate in candidates:
                try:
                    with open(game_path / candidate, 'rb') as f:
                        header = f.read(len(magic))
                    if header == magic:
                        score += fp.required_weight
                        total_weight += fp.required_weight
                        break
                except:
                    pass
        
        if total_weight == 0:
            return 0.0
        
        normalized = max(0.0, score / total_weight)
        return normalized * fp.confidence_base
    
    def _list_files(self, path: Path, max_depth: int = 3) -> List[str]:
        files = []
        try:
            for entry in path.rglob("*"):
                if entry.is_file():
                    depth = len(entry.relative_to(path).parts)
                    if depth <= max_depth:
                        files.append(str(entry.relative_to(path)))
        except PermissionError:
            pass
        return files
    
    def _match_file(self, files: List[str], pattern: str) -> bool:
        import fnmatch
        for f in files:
            if fnmatch.fnmatch(f, pattern) or fnmatch.fnmatch(Path(f).name, pattern):
                return True
        return False
    
    def _glob_match(self, filename: str, pattern: str) -> bool:
        import fnmatch
        return fnmatch.fnmatch(filename, pattern) or fnmatch.fnmatch(Path(filename).name, pattern)
