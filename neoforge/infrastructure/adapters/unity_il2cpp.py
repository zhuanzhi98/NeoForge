"""
NeoForge Unity IL2CPP 适配器

Unity IL2CPP (Intermediate Language To C++) 游戏逆向分析:
- global-metadata.dat 解析
- IL2CPP 方法指针追踪
- 内存偏移计算
- 字段/属性/方法反射模拟

IL2CPP 将 C# IL 编译为 C++ 原生代码，无法直接用 Cecil/Mono.Cecil 分析。
需要通过 global-metadata.dat + 二进制分析来恢复类型信息。
"""

from __future__ import annotations
from dataclasses import dataclass, field
from enum import IntEnum
from pathlib import Path
from typing import Dict, List, Optional, Set, Tuple, Any
import struct
import re


class Il2CppTypeEnum(IntEnum):
    """IL2CPP 类型枚举"""
    IL2CPP_TYPE_OBJECT = 1
    IL2CPP_TYPE_STRING = 2
    IL2CPP_TYPE_I1 = 3
    IL2CPP_TYPE_U1 = 4
    IL2CPP_TYPE_I2 = 5
    IL2CPP_TYPE_U2 = 6
    IL2CPP_TYPE_I4 = 7
    IL2CPP_TYPE_U4 = 8
    IL2CPP_TYPE_I8 = 9
    IL2CPP_TYPE_U8 = 10
    IL2CPP_TYPE_R4 = 11
    IL2CPP_TYPE_R8 = 12
    IL2CPP_TYPE_BOOLEAN = 13
    IL2CPP_TYPE_CHAR = 14
    IL2CPP_TYPE_VOID = 15
    IL2CPP_TYPE_CLASS = 16
    IL2CPP_TYPE_VALUETYPE = 17
    IL2CPP_TYPE_GENERICINST = 18
    IL2CPP_TYPE_ARRAY = 19
    IL2CPP_TYPE_SZARRAY = 20
    IL2CPP_TYPE_PTR = 21
    IL2CPP_TYPE_BYREF = 22
    IL2CPP_TYPE_VAR = 23
    IL2CPP_TYPE_MVAR = 24
    IL2CPP_TYPE_ENUM = 25


@dataclass
class Il2CppType:
    """IL2CPP 类型定义"""
    type_enum: Il2CppTypeEnum
    type_index: int = -1
    array_rank: int = 0
    generic_args: List[Il2CppType] = field(default_factory=list)
    element_type: Optional[Il2CppType] = None
    
    @property
    def type_name(self) -> str:
        names = {
            Il2CppTypeEnum.IL2CPP_TYPE_OBJECT: "System.Object",
            Il2CppTypeEnum.IL2CPP_TYPE_STRING: "System.String",
            Il2CppTypeEnum.IL2CPP_TYPE_I1: "System.SByte",
            Il2CppTypeEnum.IL2CPP_TYPE_U1: "System.Byte",
            Il2CppTypeEnum.IL2CPP_TYPE_I2: "System.Int16",
            Il2CppTypeEnum.IL2CPP_TYPE_U2: "System.UInt16",
            Il2CppTypeEnum.IL2CPP_TYPE_I4: "System.Int32",
            Il2CppTypeEnum.IL2CPP_TYPE_U4: "System.UInt32",
            Il2CppTypeEnum.IL2CPP_TYPE_I8: "System.Int64",
            Il2CppTypeEnum.IL2CPP_TYPE_U8: "System.UInt64",
            Il2CppTypeEnum.IL2CPP_TYPE_R4: "System.Single",
            Il2CppTypeEnum.IL2CPP_TYPE_R8: "System.Double",
            Il2CppTypeEnum.IL2CPP_TYPE_BOOLEAN: "System.Boolean",
            Il2CppTypeEnum.IL2CPP_TYPE_CHAR: "System.Char",
            Il2CppTypeEnum.IL2CPP_TYPE_VOID: "System.Void",
            Il2CppTypeEnum.IL2CPP_TYPE_CLASS: "Class",
            Il2CppTypeEnum.IL2CPP_TYPE_VALUETYPE: "ValueType",
            Il2CppTypeEnum.IL2CPP_TYPE_ENUM: "Enum",
            Il2CppTypeEnum.IL2CPP_TYPE_ARRAY: "Array",
            Il2CppTypeEnum.IL2CPP_TYPE_SZARRAY: "SZArray",
            Il2CppTypeEnum.IL2CPP_TYPE_PTR: "Pointer",
            Il2CppTypeEnum.IL2CPP_TYPE_BYREF: "ByRef",
            Il2CppTypeEnum.IL2CPP_TYPE_GENERICINST: "GenericInstance",
        }
        return names.get(self.type_enum, f"Unknown({self.type_enum.value})")


@dataclass
class Il2CppField:
    """IL2CPP 字段定义"""
    name: str
    type: Il2CppType
    offset: int = -1
    is_static: bool = False
    is_literal: bool = False
    custom_type_index: int = -1
    
    @property
    def display_name(self) -> str:
        prefix = "static " if self.is_static else ""
        return f"{prefix}{self.type.type_name} {self.name} @ 0x{self.offset:X}"


@dataclass
class Il2CppMethod:
    """IL2CPP 方法定义"""
    name: str
    return_type: Il2CppType
    parameters: List[Il2CppType] = field(default_factory=list)
    method_index: int = -1
    slot: int = -1
    flags: int = 0
    is_static: bool = False
    is_virtual: bool = False
    is_generic: bool = False
    address: int = 0  # 函数指针地址
    name_index: int = -1
    
    @property
    def signature(self) -> str:
        params = ", ".join(p.type_name for p in self.parameters)
        return f"{self.return_type.type_name} {self.name}({params})"


@dataclass
class Il2CppClass:
    """IL2CPP 类定义"""
    name: str
    namespace: str = ""
    parent_class: Optional[Il2CppClass] = None
    fields: List[Il2CppField] = field(default_factory=list)
    methods: List[Il2CppMethod] = field(default_factory=list)
    properties: List[Dict] = field(default_factory=list)
    interfaces: List[str] = field(default_factory=list)
    type_index: int = -1
    is_value_type: bool = False
    is_enum: bool = False
    is_generic: bool = False
    is_abstract: bool = False
    is_sealed: bool = False
    instance_size: int = 0
    static_fields_size: int = 0
    vtable_count: int = 0
    rgctx_data_index: int = -1
    
    @property
    def full_name(self) -> str:
        if self.namespace:
            return f"{self.namespace}.{self.name}"
        return self.name


class GlobalMetadataParser:
    """
    global-metadata.dat 解析器
    
    IL2CPP 将 .NET 元数据序列化到 global-metadata.dat 文件中。
    此解析器可以恢复:
    - 类型定义
    - 字段偏移
    - 方法签名
    - 字符串常量
    """
    
    # global-metadata.dat 文件头
    HEADER_FORMAT = "<4sIIIII"
    HEADER_SIZE = 24
    SANITY_MAGIC = 0xFAB11BAF
    
    # 各个节的偏移
    SECTIONS = [
        "string_literal",        # 字符串常量
        "string_literal_data",   # 字符串数据
        "string_literal_offset", # 字符串偏移
        "type_definition",       # 类型定义
        "field_definition",      # 字段定义
        "method_definition",     # 方法定义
        "parameter_definition",  # 参数定义
        "property_definition",   # 属性定义
    ]
    
    def __init__(self, metadata_path: Path):
        self.path = metadata_path
        self._classes: Dict[str, Il2CppClass] = {}
        self._strings: List[str] = []
        self._type_index_map: Dict[int, Il2CppClass] = {}
    
    def parse(self) -> Dict[str, Any]:
        """解析 metadata 文件"""
        if not self.path.exists():
            return {"error": "Metadata file not found"}
        
        with open(self.path, 'rb') as f:
            data = f.read()
        
        # 验证头部
        magic, version, string_count, type_count, field_count, method_count = \
            struct.unpack_from(self.HEADER_FORMAT, data, 0)
        
        if magic != self.SANITY_MAGIC.encode()[:4]:
            return {"error": f"Invalid magic: {magic!r}"}
        
        result = {
            "magic": magic.hex(),
            "version": version,
            "estimated_types": type_count,
            "estimated_fields": field_count,
            "estimated_methods": method_count,
            "string_count": string_count,
        }
        
        # 提取字符串（简单模式：UTF-8 字符串扫描）
        strings = self._extract_strings(data)
        result["strings_extracted"] = len(strings)
        result["strings_sample"] = strings[:50]
        
        # 识别类型名（从字符串中匹配命名空间格式）
        types = self._identify_types(strings)
        result["types_identified"] = len(types)
        result["types_sample"] = types[:50]
        
        # 识别方法名
        methods = self._identify_methods(strings)
        result["methods_identified"] = len(methods)
        
        return result
    
    def _extract_strings(self, data: bytes) -> List[str]:
        """从二进制中提取 UTF-8 字符串"""
        strings = []
        i = 0
        buf = bytearray()
        
        while i < len(data):
            b = data[i]
            if 0x20 <= b < 0x7F:  # 可打印 ASCII
                buf.append(b)
            else:
                if len(buf) >= 3:
                    try:
                        s = buf.decode('utf-8')
                        if self._is_valid_identifier(s):
                            strings.append(s)
                    except:
                        pass
                buf.clear()
            i += 1
        
        return list(set(strings))
    
    def _is_valid_identifier(self, s: str) -> bool:
        """检查是否合法标识符"""
        return bool(re.match(r'^[A-Za-z_][\w.]*$', s)) and len(s) >= 3
    
    def _identify_types(self, strings: List[str]) -> List[str]:
        """从字符串中识别类型名"""
        types = []
        for s in strings:
            if '.' in s and not s.startswith('.'):
                parts = s.split('.')
                if all(re.match(r'^[A-Z]\w*$', p) for p in parts[:2]):
                    types.append(s)
            elif re.match(r'^[A-Z][a-z]+[A-Z]', s):
                types.append(s)
        return sorted(set(types))[:100]
    
    def _identify_methods(self, strings: List[str]) -> List[str]:
        """识别方法名"""
        methods = []
        for s in strings:
            if re.match(r'^[a-z][a-zA-Z]+$', s) and len(s) > 4:
                if not s.startswith(('get_', 'set_')):
                    methods.append(s)
        return sorted(set(methods))[:100]


class Il2CppMemoryScanner:
    """
    IL2CPP 运行时内存扫描器
    
    在运行时通过 /proc/pid/mem 扫描游戏内存，定位:
    - 类型定义表
    - VTable
    - 对象实例
    - Garbage Collected (GC) 堆
    """
    
    def __init__(self, pid: int = -1):
        self.pid = pid
        self._proc_mem: Optional[Path] = None
        self._mappings: List[MemoryRegion] = []
    
    def attach(self, pid: int) -> bool:
        """附加到进程"""
        self.pid = pid
        self._proc_mem = Path(f"/proc/{pid}/mem")
        if not self._proc_mem.exists():
            return False
        self._scan_mappings()
        return True
    
    def _scan_mappings(self):
        """扫描内存映射"""
        self._mappings.clear()
        maps_path = Path(f"/proc/{self.pid}/maps")
        if not maps_path.exists():
            return
        
        with open(maps_path, 'r') as f:
            for line in f:
                region = MemoryRegion.from_maps_line(line.strip())
                if region and region.readable:
                    self._mappings.append(region)
    
    def find_pattern(self, pattern: bytes, mask: bytes = None) -> List[int]:
        """AOB (Array of Bytes) 模式扫描"""
        results = []
        
        for region in self._mappings[:20]:  # 限扫描前20个区域
            try:
                with open(self._proc_mem, 'rb') as f:
                    f.seek(region.start)
                    data = f.read(min(region.size, 10 * 1024 * 1024))
                
                # Boyer-Moore 风格搜索
                for i in range(len(data) - len(pattern)):
                    match = True
                    for j, b in enumerate(pattern):
                        if mask and mask[j] == ord('?'):
                            continue
                        if data[i + j] != b:
                            match = False
                            break
                    if match:
                        results.append(region.start + i)
            except (OSError, IOError):
                continue
        
        return results
    
    def read_memory(self, address: int, size: int) -> Optional[bytes]:
        """读取内存"""
        try:
            with open(self._proc_mem, 'rb') as f:
                f.seek(address)
                return f.read(size)
        except:
            return None
    
    def read_pointer(self, address: int) -> Optional[int]:
        """读取指针"""
        data = self.read_memory(address, 8)
        if data:
            return struct.unpack('<Q', data)[0]
        return None
    
    def read_float(self, address: int) -> Optional[float]:
        """读取浮点"""
        data = self.read_memory(address, 4)
        if data:
            return struct.unpack('<f', data)[0]
        return None
    
    def read_int32(self, address: int) -> Optional[int]:
        """读取整数"""
        data = self.read_memory(address, 4)
        if data:
            return struct.unpack('<i', data)[0]
        return None
    
    def scan_floats(self, min_val: float, max_val: float,
                    changed_from: Optional[float] = None) -> List[int]:
        """扫描浮点值（CE 风格）"""
        candidates = []
        
        for region in self._mappings:
            if not region.readable or not region.writable:
                continue
            if region.size > 100 * 1024 * 1024:
                continue  # 跳过大区域
            
            try:
                data = self.read_memory(region.start, min(region.size, 10*1024*1024))
                if not data:
                    continue
                
                for i in range(0, len(data) - 3, 4):
                    val = struct.unpack_from('<f', data, i)[0]
                    if min_val <= val <= max_val:
                        addr = region.start + i
                        if changed_from is None or self.read_float(addr) != changed_from:
                            candidates.append(addr)
            except:
                continue
        
        return candidates
    
    def close(self):
        self._proc_mem = None
        self._mappings.clear()


@dataclass
class MemoryRegion:
    """内存区域"""
    start: int
    end: int
    size: int
    readable: bool = False
    writable: bool = False
    executable: bool = False
    name: str = ""
    offset: int = 0
    device: str = ""
    inode: int = 0
    
    @classmethod
    def from_maps_line(cls, line: str) -> Optional[MemoryRegion]:
        """从 /proc/pid/maps 行解析"""
        parts = line.split()
        if len(parts) < 5:
            return None
        
        try:
            addr_range = parts[0].split('-')
            start = int(addr_range[0], 16)
            end = int(addr_range[1], 16)
            
            perms = parts[1]
            offset = int(parts[2], 16)
            device = parts[3]
            inode = int(parts[4]) if len(parts) > 4 else 0
            
            name = parts[5] if len(parts) > 5 else ""
            
            return cls(
                start=start,
                end=end,
                size=end - start,
                readable='r' in perms,
                writable='w' in perms,
                executable='x' in perms,
                name=name,
                offset=offset,
                device=device,
                inode=inode,
            )
        except (ValueError, IndexError):
            return None


class Il2CppTypeResolver:
    """
    IL2CPP 类型解析器
    
    恢复 IL2CPP 编译后的类型信息，用于:
    - 字段偏移计算
    - 方法地址定位
    - 反射模拟
    """
    
    def __init__(self):
        self._class_cache: Dict[str, Dict] = {}
    
    def resolve_field_offset(self, class_name: str, field_name: str) -> Optional[int]:
        """
        解析字段偏移
        
        Unity IL2CPP 字段的大致偏移可通过以下方式估算:
        1. 基类大小（从 Object 开始累加）
        2. 字段在类中的顺序位置
        3. 对齐填充
        """
        cls_info = self._get_class_info(class_name)
        if not cls_info:
            return None
        
        base_offset = self._calculate_base_offset(class_name)
        
        for i, field in enumerate(cls_info.get("fields", [])):
            if field["name"] == field_name:
                return base_offset + i * 8  # 简化为 8 字节对齐
        
        return None
    
    def _get_class_info(self, class_name: str) -> Optional[Dict]:
        """获取类信息"""
        if class_name in self._class_cache:
            return self._class_cache[class_name]
        
        # 模拟类信息（实际需要解析 global-metadata.dat）
        info = {
            "name": class_name,
            "base_size": 32,  # System.Object 基础大小
            "fields": [],
        }
        self._class_cache[class_name] = info
        return info
    
    def _calculate_base_offset(self, class_name: str) -> int:
        """计算基类偏移"""
        base_size = 32  # System.Object
        
        # Unity 常见基类
        if "MonoBehaviour" in class_name:
            base_size += 64
        if "Component" in class_name:
            base_size += 48
        
        return base_size
    
    def find_method_address(self, module_base: int, 
                            method_name: str, 
                            class_name: str = None) -> Optional[int]:
        """
        查找方法在内存中的地址
        
        IL2CPP 方法地址 = 模块基址 + 方法 RVA (Relative Virtual Address)
        需要通过 global-metadata.dat 的 methodToken → RVA 映射
        """
        # 实现需要通过 PE 解析 .text 段或通过符号表
        return None


class Il2CppGameAdapter:
    """
    IL2CPP 游戏适配器 — 高层接口
    
    将 IL2CPP 游戏分析整合为一个统一接口。
    """
    
    def __init__(self, game_path: Path):
        self.game_path = game_path
        self.metadata_parser: Optional[GlobalMetadataParser] = None
        self.memory_scanner = Il2CppMemoryScanner()
        self.type_resolver = Il2CppTypeResolver()
        
        # 自动定位 metadata 文件
        self._locate_metadata()
    
    def _locate_metadata(self):
        """定位 global-metadata.dat"""
        candidates = list(self.game_path.glob("**/global-metadata.dat"))
        if not candidates:
            candidates = list(self.game_path.glob("**/*_Data/il2cpp_data/Metadata/global-metadata.dat"))
        
        if candidates:
            self.metadata_parser = GlobalMetadataParser(candidates[0])
    
    def analyze(self) -> Dict[str, Any]:
        """执行完整分析"""
        results = {
            "engine": "Unity IL2CPP",
            "game_path": str(self.game_path),
        }
        
        if self.metadata_parser:
            meta = self.metadata_parser.parse()
            results["metadata"] = meta
        
        # 探测关键文件
        key_files = {
            "GameAssembly.dll": "IL2CPP 运行时",
            "UnityPlayer.dll": "Unity 引擎",
            "globalgamemanagers": "Unity 资源索引",
            "level0": "场景数据",
        }
        
        found_files = {}
        for fname, desc in key_files.items():
            found = list(self.game_path.glob(f"**/{fname}"))
            if found:
                found_files[fname] = {"path": str(found[0]), "description": desc}
        
        results["key_files"] = found_files
        results["total_files_found"] = len(found_files)
        
        # 估算 Unity 版本
        unity_version = self._detect_unity_version()
        results["unity_version"] = unity_version
        
        return results
    
    def _detect_unity_version(self) -> Optional[str]:
        """检测 Unity 版本"""
        # 从 globalgamemanagers 中提取
        for f in self.game_path.glob("**/globalgamemanagers"):
            try:
                data = f.read_bytes()[:1024 * 1024]
                # 搜索版本字符串
                match = re.search(rb'(\d{4}\.\d+\.\d+[a-z]\d+)', data)
                if match:
                    return match.group(1).decode()
            except:
                pass
        
        # 从 UnityPlayer.dll 提取
        for f in self.game_path.glob("**/UnityPlayer.dll"):
            try:
                data = f.read_bytes()[:10 * 1024 * 1024]
                match = re.search(rb'Unity (\d{4}\.\d+\.\d+)', data)
                if match:
                    return match.group(1).decode()
            except:
                pass
        
        return None
    
    def generate_mod_approach(self) -> Dict[str, Any]:
        """生成 IL2CPP Mod 方案建议"""
        analysis = self.analyze()
        
        approaches = {
            "native_injection": {
                "name": "原生 DLL 注入",
                "difficulty": "hard",
                "description": "使用 CreateRemoteThread 注入原生 DLL，Hook IL2CPP 方法",
                "tools": ["Cheat Engine", "x64dbg", "IDA Pro"],
                "pros": ["完全控制", "可修改任意内存"],
                "cons": ["需要逆向工程技能", "每版本偏移可能变化"],
            },
            "bepinex_il2cpp": {
                "name": "BepInEx IL2CPP",
                "difficulty": "medium",
                "description": "使用 BepInEx 框架的 IL2CPP 支持进行 Mod",
                "tools": ["BepInEx", "HarmonyX", "Unhollower"],
                "pros": ["框架支持", "社区活跃"],
                "cons": ["依赖 BepInEx", "某些游戏反作弊"],
            },
            "melonloader": {
                "name": "MelonLoader",
                "difficulty": "easy",
                "description": "使用 MelonLoader 框架加载 Mod",
                "tools": ["MelonLoader", "Harmony"],
                "pros": ["易于使用", "自动代理生成"],
                "cons": ["性能开销", "兼容性问题"],
            },
            "external_memory": {
                "name": "外部内存修改",
                "difficulty": "medium",
                "description": "通过 ReadProcessMemory/WriteProcessMemory 修改游戏",
                "tools": ["Python/Rust 外部程序"],
                "pros": ["无注入检测", "跨版本兼容"],
                "cons": ["需要定位偏移", "无法调用游戏函数"],
            },
        }
        
        return {
            "analysis": analysis,
            "recommended_approach": "bepinex_il2cpp",
            "approaches": approaches,
        }
