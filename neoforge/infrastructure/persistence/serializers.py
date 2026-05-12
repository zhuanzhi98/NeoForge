"""
NeoForge 序列化器 — 对象 ↔ JSON/二进制转换

支持:
- Game/Mod/Pipeline 实体序列化
- 版本兼容的 schema 迁移
- 二进制格式化（可选）
- 压缩支持
"""

from __future__ import annotations
from dataclasses import dataclass, field, asdict
from datetime import datetime
from enum import Enum
from pathlib import Path
from typing import Any, Callable, Dict, List, Optional, Type, TypeVar, Union
import json
import uuid
import zlib
import base64

T = TypeVar('T')


class SchemaVersion:
    """Schema 版本管理"""
    CURRENT = "1.0.0"
    MIGRATIONS: Dict[str, Callable[[Dict], Dict]] = {}
    
    @classmethod
    def register_migration(cls, from_ver: str, to_ver: str, fn: Callable):
        cls.MIGRATIONS[f"{from_ver}->{to_ver}"] = fn
    
    @classmethod
    def migrate(cls, data: Dict, target: str = CURRENT) -> Dict:
        ver = data.get("_schema_version", "0.0.0")
        data["_schema_version"] = ver
        
        if ver == target:
            return data
        
        while ver != target:
            key = f"{ver}->{target}"
            if key in cls.MIGRATIONS:
                data = cls.MIGRATIONS[key](data)
                ver = target
                data["_schema_version"] = ver
            else:
                migrated = False
                for k, fn in cls.MIGRATIONS.items():
                    f, t = k.split("->")
                    if f == ver:
                        data = fn(data)
                        ver = t
                        data["_schema_version"] = ver
                        migrated = True
                        break
                if not migrated:
                    data["_schema_version"] = target
                    break
        return data


class DateTimeEncoder(json.JSONEncoder):
    """JSON 编码器 — 支持 datetime/UUID/Path 等"""
    
    def default(self, obj):
        if isinstance(obj, datetime):
            return {"__type__": "datetime", "value": obj.isoformat()}
        if isinstance(obj, uuid.UUID):
            return {"__type__": "uuid", "value": str(obj)}
        if isinstance(obj, Path):
            return {"__type__": "path", "value": str(obj)}
        if isinstance(obj, Enum):
            return {"__type__": "enum", "value": obj.value, "class": obj.__class__.__name__}
        if isinstance(obj, set):
            return {"__type__": "set", "value": list(obj)}
        if isinstance(obj, bytes):
            return {"__type__": "bytes", "value": base64.b64encode(obj).decode()}
        if hasattr(obj, '__dataclass_fields__'):
            data = asdict(obj)
            data["__type__"] = obj.__class__.__name__
            return data
        if hasattr(obj, '__dict__'):
            return obj.__dict__
        return super().default(obj)


class DateTimeDecoder:
    """JSON 解码器 — 恢复特殊类型"""
    
    TYPE_MAP: Dict[str, Callable] = {
        "datetime": lambda v: datetime.fromisoformat(v["value"]),
        "uuid": lambda v: uuid.UUID(v["value"]),
        "path": lambda v: Path(v["value"]),
        "set": lambda v: set(v["value"]),
        "bytes": lambda v: base64.b64decode(v["value"]),
    }
    
    @classmethod
    def decode(cls, obj: Any) -> Any:
        if isinstance(obj, dict):
            type_name = obj.get("__type__")
            if type_name and type_name in cls.TYPE_MAP:
                return cls.TYPE_MAP[type_name](obj)
            if type_name == "enum":
                return obj["value"]
            return {k: cls.decode(v) for k, v in obj.items()}
        if isinstance(obj, list):
            return [cls.decode(v) for v in obj]
        return obj


class Serializer:
    """通用序列化器"""
    
    def __init__(self, compress: bool = False, encoder_class=DateTimeEncoder):
        self.compress = compress
        self.encoder_class = encoder_class
    
    def serialize(self, obj: Any) -> str:
        """对象 → JSON 字符串"""
        data = self._to_dict(obj)
        data["_schema_version"] = SchemaVersion.CURRENT
        data["_serialized_at"] = datetime.utcnow().isoformat()
        
        json_str = json.dumps(data, cls=self.encoder_class, 
                             ensure_ascii=False, indent=2)
        
        if self.compress:
            compressed = zlib.compress(json_str.encode('utf-8'))
            return base64.b64encode(compressed).decode('ascii')
        
        return json_str
    
    def deserialize(self, json_str: str, target_class: Type[T] = None) -> Any:
        """JSON 字符串 → 对象"""
        if self.compress:
            try:
                compressed = base64.b64decode(json_str.encode('ascii'))
                json_str = zlib.decompress(compressed).decode('utf-8')
            except:
                pass
        
        data = json.loads(json_str)
        
        # Schema 迁移
        data = SchemaVersion.migrate(data)
        
        # 类型恢复
        data = DateTimeDecoder.decode(data)
        
        if target_class and hasattr(target_class, '__dataclass_fields__'):
            return self._from_dict(data, target_class)
        
        return data
    
    def _to_dict(self, obj: Any) -> Dict:
        """对象 → 字典"""
        if hasattr(obj, '__dataclass_fields__'):
            result = {}
            for field_name in obj.__dataclass_fields__:
                value = getattr(obj, field_name)
                result[field_name] = self._value_to_dict(value)
            result["__type__"] = obj.__class__.__name__
            return result
        if isinstance(obj, dict):
            return {k: self._value_to_dict(v) for k, v in obj.items()}
        if isinstance(obj, (list, tuple, set)):
            return [self._value_to_dict(v) for v in obj]
        return obj
    
    def _value_to_dict(self, value: Any) -> Any:
        if value is None:
            return None
        if isinstance(value, (str, int, float, bool)):
            return value
        if isinstance(value, datetime):
            return {"__type__": "datetime", "value": value.isoformat()}
        if isinstance(value, uuid.UUID):
            return {"__type__": "uuid", "value": str(value)}
        if isinstance(value, Path):
            return {"__type__": "path", "value": str(value)}
        if isinstance(value, Enum):
            return {"__type__": "enum", "value": value.value}
        if hasattr(value, '__dataclass_fields__'):
            return self._to_dict(value)
        if isinstance(value, (list, tuple, set)):
            return [self._value_to_dict(v) for v in value]
        if isinstance(value, dict):
            return {k: self._value_to_dict(v) for k, v in value.items()}
        return str(value)
    
    def _from_dict(self, data: Dict, target_class: Type[T]) -> T:
        """字典 → 数据类对象"""
        kwargs = {}
        for field_name, field_def in target_class.__dataclass_fields__.items():
            if field_name in data:
                value = data[field_name]
                field_type = field_def.type
                kwargs[field_name] = self._coerce(value, field_type)
        return target_class(**kwargs)
    
    def _coerce(self, value: Any, target_type: Type) -> Any:
        """类型强制转换"""
        if value is None:
            return None
        
        origin = getattr(target_type, '__origin__', None)
        
        if origin is list:
            item_type = target_type.__args__[0] if target_type.__args__ else str
            if isinstance(value, list):
                return [self._coerce(v, item_type) for v in value]
            return []
        
        if origin is dict:
            return value if isinstance(value, dict) else {}
        
        if origin is set:
            return set(value) if isinstance(value, (list, set)) else set()
        
        if origin is Optional:
            inner = target_type.__args__[0]
            return self._coerce(value, inner) if value is not None else None
        
        if target_type is datetime:
            if isinstance(value, dict) and value.get("__type__") == "datetime":
                return datetime.fromisoformat(value["value"])
            if isinstance(value, str):
                return datetime.fromisoformat(value)
            return value
        
        if target_type is Path:
            return Path(str(value))
        
        if target_type is uuid.UUID:
            return uuid.UUID(str(value)) if value else None
        
        return value


class GameSerializer(Serializer):
    """Game 实体专用序列化器"""
    
    def serialize_game(self, game) -> str:
        """序列化 Game 实体"""
        from neoforge.domain.models.entities import Game
        return self.serialize(game)
    
    def deserialize_game(self, json_str: str):
        """反序列化 Game 实体"""
        from neoforge.domain.models.entities import Game
        return self.deserialize(json_str, Game)


class PipelineSerializer(Serializer):
    """Pipeline 实体专用序列化器"""
    
    def serialize_run(self, run) -> str:
        from neoforge.domain.models.entities import PipelineRun
        return self.serialize(run)
    
    def deserialize_run(self, json_str: str):
        from neoforge.domain.models.entities import PipelineRun
        return self.deserialize(json_str, PipelineRun)


# 全局实例
serializer = Serializer()
game_serializer = GameSerializer()
pipeline_serializer = PipelineSerializer()


# ===== 二进制格式支持 =====

class BinarySerializer:
    """二进制序列化器（使用 MessagePack 风格）"""
    
    FORMAT_VERSION = 1
    
    @staticmethod
    def pack(obj: Any) -> bytes:
        """打包为二进制"""
        import struct
        
        def _pack(value) -> bytes:
            if value is None:
                return b'\xc0'
            if isinstance(value, bool):
                return b'\xc3' if value else b'\xc2'
            if isinstance(value, int):
                if -32 <= value < 128:
                    return struct.pack('b', value)
                return b'\xcd' + struct.pack('>I', value)
            if isinstance(value, float):
                return b'\xcb' + struct.pack('>d', value)
            if isinstance(value, str):
                encoded = value.encode('utf-8')
                if len(encoded) < 32:
                    return struct.pack('B', 0xa0 | len(encoded)) + encoded
                return b'\xda' + struct.pack('>H', len(encoded)) + encoded
            if isinstance(value, (list, tuple)):
                result = b'\xdc' + struct.pack('>H', len(value))
                for v in value:
                    result += _pack(v)
                return result
            if isinstance(value, dict):
                result = b'\xde' + struct.pack('>H', len(value))
                for k, v in value.items():
                    result += _pack(k) + _pack(v)
                return result
            return b'\xc0'
        
        return _pack(obj)
    
    @staticmethod
    def unpack(data: bytes) -> Any:
        """从二进制解包"""
        # Simplified unpack
        if not data:
            return None
        first = data[0]
        if first == 0xc0: return None
        if first == 0xc2: return False
        if first == 0xc3: return True
        # ... full implementation would be much longer
        return data


# Schema 迁移定义
def register_default_migrations():
    def v001_to_v002(data):
        if "created_at" not in data:
            data["created_at"] = datetime.utcnow().isoformat()
        if "updated_at" not in data:
            data["updated_at"] = data["created_at"]
        return data
    
    def v002_to_v003(data):
        if "tags" not in data:
            data["tags"] = []
        return data
    
    SchemaVersion.register_migration("0.0.1", "0.0.2", v001_to_v002)
    SchemaVersion.register_migration("0.0.2", "0.0.3", v002_to_v003)

register_default_migrations()
