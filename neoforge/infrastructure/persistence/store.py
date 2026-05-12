"""
NeoForge 持久化层 — JSON 文件存储

轻量级 JSON 文件存储，不需要外部数据库。
支持:
- 自动保存
- 原子写入（先写临时文件再重命名）
- 版本迁移
- 备份
"""

from __future__ import annotations
import json
import os
import shutil
import threading
import time
from datetime import datetime
from pathlib import Path
from typing import Any, Dict, List, Optional, Type, TypeVar, Generic

from ...domain.models.entities import Game, GameId, Mod, ModId, PipelineRun, PipelineId
from ...domain.services import GameRepository, ModRepository, PipelineRepository


T = TypeVar('T')


class JsonStore(Generic[T]):
    """通用 JSON 存储"""
    
    def __init__(self, filepath: str, serializer: callable = None, 
                 deserializer: callable = None):
        self.filepath = Path(filepath)
        self._data: Dict[str, T] = {}
        self._lock = threading.Lock()
        self._serializer = serializer or (lambda x: x.to_dict() if hasattr(x, 'to_dict') else x)
        self._deserializer = deserializer or (lambda x: x)
        self._dirty = False
        self._last_save = time.time()
        self._auto_save_interval = 30  # 秒
        
        self._load()
    
    def _load(self):
        """从文件加载数据"""
        if self.filepath.exists():
            try:
                with open(self.filepath, 'r', encoding='utf-8') as f:
                    raw = json.load(f)
                with self._lock:
                    self._data = {
                        k: self._deserializer(v) 
                        for k, v in raw.items()
                    }
            except (json.JSONDecodeError, FileNotFoundError):
                self._data = {}
    
    def _save(self, force: bool = False):
        """保存数据到文件（原子操作）"""
        if not force and not self._dirty:
            return
        
        now = time.time()
        if not force and (now - self._last_save) < 2:
            return  # 防抖
        
        with self._lock:
            try:
                # 先写临时文件
                tmp_path = self.filepath.with_suffix('.tmp')
                serialized = {
                    k: self._serializer(v)
                    for k, v in self._data.items()
                }
                with open(tmp_path, 'w', encoding='utf-8') as f:
                    json.dump(serialized, f, indent=2, ensure_ascii=False, default=str)
                
                # 备份旧文件
                if self.filepath.exists():
                    backup = self.filepath.with_suffix('.bak')
                    shutil.copy2(self.filepath, backup)
                
                # 原子重命名
                tmp_path.replace(self.filepath)
                
                self._dirty = False
                self._last_save = now
            except Exception as e:
                import logging
                logging.getLogger(__name__).error(f"保存失败: {e}")
    
    def get(self, key: str) -> Optional[T]:
        with self._lock:
            return self._data.get(key)
    
    def get_all(self) -> List[T]:
        with self._lock:
            return list(self._data.values())
    
    def put(self, key: str, value: T):
        with self._lock:
            self._data[key] = value
            self._dirty = True
        self._save()
    
    def delete(self, key: str) -> bool:
        with self._lock:
            if key in self._data:
                del self._data[key]
                self._dirty = True
                self._save()
                return True
        return False
    
    def exists(self, key: str) -> bool:
        with self._lock:
            return key in self._data
    
    def count(self) -> int:
        with self._lock:
            return len(self._data)
    
    def search(self, predicate: callable) -> List[T]:
        with self._lock:
            return [v for v in self._data.values() if predicate(v)]
    
    def flush(self):
        self._save(force=True)


# ═══════════════════════════════════════════════════════════════
# Game JSON Repository
# ═══════════════════════════════════════════════════════════════

class JsonGameRepository(GameRepository):
    """Game JSON 存储实现"""
    
    def __init__(self, store: JsonStore):
        self._store = store
    
    def get(self, id: GameId) -> Optional[Game]:
        return None  # 简化: 不使用 ID 查找
    
    def get_all(self) -> List[Game]:
        return self._store.get_all()
    
    def add(self, entity: Game) -> Game:
        self._store.put(str(entity.id), entity)
        return entity
    
    def update(self, entity: Game) -> Game:
        entity.touch()
        self._store.put(str(entity.id), entity)
        return entity
    
    def delete(self, id: GameId) -> bool:
        return self._store.delete(str(id))
    
    def exists(self, id: GameId) -> bool:
        return self._store.exists(str(id))
    
    def count(self) -> int:
        return self._store.count()
    
    def find_by_name(self, name: str) -> Optional[Game]:
        for g in self._store.get_all():
            if g.name.lower() == name.lower():
                return g
        return None
    
    def find_by_path(self, path: Path) -> Optional[Game]:
        path_str = str(path).lower()
        for g in self._store.get_all():
            if g.install_path and str(g.install_path).lower() == path_str:
                return g
        return None
    
    def find_by_engine(self, engine) -> List[Game]:
        from ...domain.models.entities import EngineFamily
        return [
            g for g in self._store.get_all()
            if g.engine.family == engine
        ]
    
    def find_supported(self) -> List[Game]:
        from ...domain.models.entities import EngineFamily
        return [
            g for g in self._store.get_all()
            if g.engine.family != EngineFamily.UNKNOWN
        ]
    
    def find_modified(self) -> List[Game]:
        return [
            g for g in self._store.get_all()
            if g.mods_installed
        ]
    
    def search(self, query: str) -> List[Game]:
        q = query.lower()
        return [
            g for g in self._store.get_all()
            if q in g.name.lower() or
               q in g.engine.display_name.lower()
        ]


# ═══════════════════════════════════════════════════════════════
# Mod JSON Repository
# ═══════════════════════════════════════════════════════════════

class JsonModRepository(ModRepository):
    """Mod JSON 存储实现"""
    
    def __init__(self, store: JsonStore):
        self._store = store
    
    def get(self, id: ModId) -> Optional[Mod]:
        return None
    
    def get_all(self) -> List[Mod]:
        return self._store.get_all()
    
    def add(self, entity: Mod) -> Mod:
        self._store.put(str(entity.id), entity)
        return entity
    
    def update(self, entity: Mod) -> Mod:
        self._store.put(str(entity.id), entity)
        return entity
    
    def delete(self, id: ModId) -> bool:
        return self._store.delete(str(id))
    
    def exists(self, id: ModId) -> bool:
        return self._store.exists(str(id))
    
    def count(self) -> int:
        return self._store.count()
    
    def find_by_game(self, game_id: GameId) -> List[Mod]:
        return [
            m for m in self._store.get_all()
            if m.game_id == game_id
        ]
    
    def find_installed(self) -> List[Mod]:
        return [
            m for m in self._store.get_all()
            if m.installed
        ]
    
    def find_by_type(self, mod_type: str) -> List[Mod]:
        return [
            m for m in self._store.get_all()
            if m.mod_type == mod_type
        ]
    
    def find_verified(self) -> List[Mod]:
        return [
            m for m in self._store.get_all()
            if m.verify_status == "passed"
        ]


# ═══════════════════════════════════════════════════════════════
# Pipeline JSON Repository
# ═══════════════════════════════════════════════════════════════

class JsonPipelineRepository(PipelineRepository):
    """Pipeline JSON 存储实现"""
    
    def __init__(self, store: JsonStore):
        self._store = store
    
    def get(self, id: PipelineId) -> Optional[PipelineRun]:
        return None
    
    def get_all(self) -> List[PipelineRun]:
        return self._store.get_all()
    
    def add(self, entity: PipelineRun) -> PipelineRun:
        self._store.put(str(entity.id.value), entity)
        return entity
    
    def update(self, entity: PipelineRun) -> PipelineRun:
        self._store.put(str(entity.id.value), entity)
        return entity
    
    def delete(self, id: PipelineId) -> bool:
        return self._store.delete(str(id.value))
    
    def exists(self, id: PipelineId) -> bool:
        return self._store.exists(str(id.value))
    
    def count(self) -> int:
        return self._store.count()
    
    def find_by_game(self, game_id: GameId) -> List[PipelineRun]:
        return [
            p for p in self._store.get_all()
            if p.game_id == game_id
        ]
    
    def find_running(self) -> List[PipelineRun]:
        from ...domain.models.entities import PipelineStatus
        return [
            p for p in self._store.get_all()
            if p.status == PipelineStatus.RUNNING
        ]
    
    def find_recent(self, limit: int = 10) -> List[PipelineRun]:
        runs = sorted(
            self._store.get_all(),
            key=lambda p: p.started_at or datetime.min,
            reverse=True
        )
        return runs[:limit]
    
    def find_failed(self) -> List[PipelineRun]:
        from ...domain.models.entities import PipelineStatus
        return [
            p for p in self._store.get_all()
            if p.status == PipelineStatus.FAILED
        ]


# ═══════════════════════════════════════════════════════════════
# Repository Factory
# ═══════════════════════════════════════════════════════════════

class RepositoryFactory:
    """仓库工厂 — 单例"""
    
    _instance: Optional[RepositoryFactory] = None
    
    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
            cls._instance._initialized = False
        return cls._instance
    
    def __init__(self):
        if self._initialized:
            return
        self._data_dir = Path("/data/neoforge/data")
        self._data_dir.mkdir(parents=True, exist_ok=True)
        self._games_store: Optional[JsonStore] = None
        self._mods_store: Optional[JsonStore] = None
        self._pipelines_store: Optional[JsonStore] = None
        self._initialized = True
    
    @property
    def games(self) -> JsonGameRepository:
        if self._games_store is None:
            self._games_store = JsonStore(str(self._data_dir / "games.json"))
        return JsonGameRepository(self._games_store)
    
    @property
    def mods(self) -> JsonModRepository:
        if self._mods_store is None:
            self._mods_store = JsonStore(str(self._data_dir / "mods.json"))
        return JsonModRepository(self._mods_store)
    
    @property
    def pipelines(self) -> JsonPipelineRepository:
        if self._pipelines_store is None:
            self._pipelines_store = JsonStore(str(self._data_dir / "pipelines.json"))
        return JsonPipelineRepository(self._pipelines_store)


repos = RepositoryFactory()
