"""
NeoForge 数据库迁移系统

支持:
- 版本化数据库迁移
- 自动检测和执行迁移
- 迁移回滚
- 迁移历史记录
"""

from __future__ import annotations
from dataclasses import dataclass, field
from datetime import datetime
from pathlib import Path
from typing import Callable, Dict, List, Optional, Tuple
import json
import os
import hashlib


@dataclass
class Migration:
    """单个迁移"""
    version: str
    description: str
    up: Callable[[], None]
    down: Optional[Callable[[], None]] = None
    applied_at: Optional[datetime] = None
    checksum: str = ""
    
    def __post_init__(self):
        if not self.checksum:
            self.checksum = hashlib.md5(
                f"{self.version}:{self.description}".encode()
            ).hexdigest()[:8]


class MigrationRegistry:
    """迁移注册中心"""
    
    def __init__(self):
        self._migrations: List[Migration] = []
    
    def register(self, version: str, description: str,
                 up: Callable[[], None],
                 down: Optional[Callable[[], None]] = None) -> Migration:
        """注册迁移"""
        migration = Migration(
            version=version,
            description=description,
            up=up,
            down=down,
        )
        self._migrations.append(migration)
        return migration
    
    def get_all(self) -> List[Migration]:
        return sorted(self._migrations, key=lambda m: m.version)
    
    def get_pending(self, current_version: str) -> List[Migration]:
        return [
            m for m in self.get_all()
            if m.version > current_version
        ]


class MigrationManager:
    """迁移管理器"""
    
    def __init__(self, data_dir: str = "/data/neoforge/data"):
        self.data_dir = Path(data_dir)
        self.data_dir.mkdir(parents=True, exist_ok=True)
        self.history_file = self.data_dir / "migration_history.json"
        self._registry = MigrationRegistry()
        self._load_history()
    
    @property
    def registry(self) -> MigrationRegistry:
        return self._registry
    
    @property
    def current_version(self) -> str:
        history = self._get_history()
        if history:
            return history[-1]["version"]
        return "0.0.0"
    
    def migrate(self, target_version: Optional[str] = None) -> List[str]:
        """执行迁移到目标版本"""
        pending = self._registry.get_pending(self.current_version)
        if target_version:
            pending = [m for m in pending if m.version <= target_version]
        
        if not pending:
            return []
        
        applied = []
        for migration in pending:
            try:
                migration.up()
                self._record_migration(migration)
                applied.append(migration.version)
            except Exception as e:
                raise MigrationError(
                    f"迁移 {migration.version} 失败: {e}",
                    version=migration.version
                )
        
        return applied
    
    def rollback(self, steps: int = 1) -> List[str]:
        """回滚最近的迁移"""
        history = self._get_history()
        if not history or steps <= 0:
            return []
        
        rolled_back = []
        for _ in range(min(steps, len(history))):
            entry = history.pop()
            version = entry["version"]
            
            # 找到对应的迁移
            migration = self._find_migration(version)
            if migration and migration.down:
                try:
                    migration.down()
                    self._save_history(history)
                    rolled_back.append(version)
                except Exception as e:
                    raise MigrationError(
                        f"回滚 {version} 失败: {e}",
                        version=version
                    )
            else:
                history.append(entry)
                break
        
        return rolled_back
    
    def status(self) -> Dict[str, Any]:
        """获取迁移状态"""
        all_migrations = self._registry.get_all()
        history = self._get_history()
        applied_versions = {h["version"] for h in history}
        
        return {
            "current_version": self.current_version,
            "total_migrations": len(all_migrations),
            "applied_migrations": len(history),
            "pending_migrations": len(all_migrations) - len(history),
            "migrations": [
                {
                    "version": m.version,
                    "description": m.description,
                    "applied": m.version in applied_versions,
                    "applied_at": m.applied_at.isoformat() if m.applied_at else None,
                }
                for m in all_migrations
            ],
        }
    
    def _find_migration(self, version: str) -> Optional[Migration]:
        for m in self._registry.get_all():
            if m.version == version:
                return m
        return None
    
    def _get_history(self) -> List[Dict]:
        return self._history
    
    def _load_history(self):
        if self.history_file.exists():
            try:
                with open(self.history_file) as f:
                    self._history = json.load(f)
            except (json.JSONDecodeError, FileNotFoundError):
                self._history = []
        else:
            self._history = []
    
    def _record_migration(self, migration: Migration):
        migration.applied_at = datetime.utcnow()
        entry = {
            "version": migration.version,
            "description": migration.description,
            "checksum": migration.checksum,
            "applied_at": migration.applied_at.isoformat(),
        }
        self._history.append(entry)
        self._save_history(self._history)
    
    def _save_history(self, history: List[Dict]):
        with open(self.history_file, 'w') as f:
            json.dump(history, f, indent=2)


class MigrationError(Exception):
    """迁移错误"""
    def __init__(self, message: str, version: str = ""):
        self.version = version
        super().__init__(message)


# NeoForge 数据库迁移定义

def setup_default_migrations(manager: MigrationManager):
    """设置默认迁移"""
    
    def v001_create_games_table():
        """创建游戏存储"""
        games_file = manager.data_dir / "games.json"
        if not games_file.exists():
            games_file.write_text("{}")
    
    def v001_rollback():
        (manager.data_dir / "games.json").unlink(missing_ok=True)
    
    manager.registry.register(
        "0.0.1",
        "创建游戏存储 (games.json)",
        v001_create_games_table,
        v001_rollback,
    )
    
    def v002_create_mods_table():
        """创建 Mod 存储"""
        mods_file = manager.data_dir / "mods.json"
        if not mods_file.exists():
            mods_file.write_text("{}")
    
    manager.registry.register(
        "0.0.2",
        "创建 Mod 存储 (mods.json)",
        v002_create_mods_table,
    )
    
    def v003_create_pipelines_table():
        """创建流水线存储"""
        pipe_file = manager.data_dir / "pipelines.json"
        if not pipe_file.exists():
            pipe_file.write_text("{}")
    
    manager.registry.register(
        "0.0.3",
        "创建流水线存储 (pipelines.json)",
        v003_create_pipelines_table,
    )
    
    def v004_add_timestamps():
        """为已有数据添加时间戳字段"""
        for fname in ["games.json", "mods.json", "pipelines.json"]:
            fpath = manager.data_dir / fname
            if fpath.exists():
                try:
                    data = json.loads(fpath.read_text())
                    changed = False
                    for key, value in data.items():
                        if isinstance(value, dict) and "created_at" not in value:
                            value["created_at"] = datetime.utcnow().isoformat()
                            changed = True
                    if changed:
                        fpath.write_text(json.dumps(data, indent=2))
                except:
                    pass
    
    manager.registry.register(
        "0.0.4",
        "添加时间戳字段",
        v004_add_timestamps,
    )


# 全局迁移管理器
migration_manager = MigrationManager()
