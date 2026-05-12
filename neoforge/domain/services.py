"""
NeoForge 领域服务 — Repository 接口定义

遵循依赖倒置原则 (DIP):
- 领域层定义接口
- 基础设施层提供实现
- 应用层只依赖接口
"""

from __future__ import annotations
from abc import ABC, abstractmethod
from typing import List, Optional, Dict, Any, Generic, TypeVar
from pathlib import Path

from .models.entities import (
    Game, GameId, Mod, ModId, PipelineRun, PipelineId,
    Engine, EngineFamily,
)


# ═══════════════════════════════════════════════════════════════
# 泛型 Repository 基类
# ═══════════════════════════════════════════════════════════════

T = TypeVar('T')
ID = TypeVar('ID')


class Repository(ABC, Generic[T, ID]):
    """泛型 Repository 接口"""
    
    @abstractmethod
    def get(self, id: ID) -> Optional[T]:
        """按 ID 获取"""
        ...
    
    @abstractmethod
    def get_all(self) -> List[T]:
        """获取所有"""
        ...
    
    @abstractmethod
    def add(self, entity: T) -> T:
        """添加实体"""
        ...
    
    @abstractmethod
    def update(self, entity: T) -> T:
        """更新实体"""
        ...
    
    @abstractmethod
    def delete(self, id: ID) -> bool:
        """删除实体"""
        ...
    
    @abstractmethod
    def exists(self, id: ID) -> bool:
        """检查是否存在"""
        ...
    
    @abstractmethod
    def count(self) -> int:
        """计数"""
        ...


# ═══════════════════════════════════════════════════════════════
# Game Repository
# ═══════════════════════════════════════════════════════════════

class GameRepository(Repository[Game, GameId], ABC):
    """游戏仓库接口"""
    
    @abstractmethod
    def find_by_name(self, name: str) -> Optional[Game]:
        """按名称查找"""
        ...
    
    @abstractmethod
    def find_by_path(self, path: Path) -> Optional[Game]:
        """按路径查找"""
        ...
    
    @abstractmethod
    def find_by_engine(self, engine: EngineFamily) -> List[Game]:
        """按引擎查找"""
        ...
    
    @abstractmethod
    def find_supported(self) -> List[Game]:
        """查找所有支持的游戏（已识别引擎）"""
        ...
    
    @abstractmethod
    def find_modified(self) -> List[Game]:
        """查找已安装 Mod 的游戏"""
        ...
    
    @abstractmethod
    def search(self, query: str) -> List[Game]:
        """模糊搜索"""
        ...


# ═══════════════════════════════════════════════════════════════
# Mod Repository
# ═══════════════════════════════════════════════════════════════

class ModRepository(Repository[Mod, ModId], ABC):
    """Mod 仓库接口"""
    
    @abstractmethod
    def find_by_game(self, game_id: GameId) -> List[Mod]:
        """按游戏查找"""
        ...
    
    @abstractmethod
    def find_installed(self) -> List[Mod]:
        """查找所有已安装的 Mod"""
        ...
    
    @abstractmethod
    def find_by_type(self, mod_type: str) -> List[Mod]:
        """按类型查找"""
        ...
    
    @abstractmethod
    def find_verified(self) -> List[Mod]:
        """查找已验证的 Mod"""
        ...


# ═══════════════════════════════════════════════════════════════
# Pipeline Repository
# ═══════════════════════════════════════════════════════════════

class PipelineRepository(Repository[PipelineRun, PipelineId], ABC):
    """流水线仓库接口"""
    
    @abstractmethod
    def find_by_game(self, game_id: GameId) -> List[PipelineRun]:
        """按游戏查找"""
        ...
    
    @abstractmethod
    def find_running(self) -> List[PipelineRun]:
        """查找运行中的流水线"""
        ...
    
    @abstractmethod
    def find_recent(self, limit: int = 10) -> List[PipelineRun]:
        """查找最近的流水线"""
        ...
    
    @abstractmethod
    def find_failed(self) -> List[PipelineRun]:
        """查找失败的流水线"""
        ...


# ═══════════════════════════════════════════════════════════════
# 领域服务接口
# ═══════════════════════════════════════════════════════════════

class EngineDetectionService(ABC):
    """引擎检测服务接口"""
    
    @abstractmethod
    def detect(self, game_path: Path) -> Engine:
        """检测游戏引擎"""
        ...
    
    @abstractmethod
    def get_fingerprint_database(self) -> Dict[str, Any]:
        """获取指纹库"""
        ...


class DecompilationService(ABC):
    """反编译服务接口"""
    
    @abstractmethod
    def decompile(self, dll_path: Path, tool: str = "ikdasm") -> Dict[str, Any]:
        """反编译 DLL"""
        ...
    
    @abstractmethod
    def extract_strings(self, dll_path: Path) -> List[str]:
        """提取字符串"""
        ...
    
    @abstractmethod
    def find_injection_points(self, dll_path: Path, 
                               engine: Engine) -> List[Dict]:
        """查找注入点"""
        ...


class ILInjectionService(ABC):
    """IL 注入服务接口"""
    
    @abstractmethod
    def inject(self, dll_path: Path, injection_point: Dict,
               mod_features: str) -> Dict[str, Any]:
        """执行 IL 注入"""
        ...
    
    @abstractmethod
    def verify(self, dll_path: Path) -> Dict[str, Any]:
        """验证注入结果"""
        ...
    
    @abstractmethod
    def rollback(self, dll_path: Path, backup_path: Path) -> bool:
        """回滚到备份"""
        ...


class CodeGenerationService(ABC):
    """代码生成服务接口"""
    
    @abstractmethod
    def generate_modfeatures(self, features: List[str],
                              engine: Engine) -> str:
        """生成 ModFeatures C# 代码"""
        ...
    
    @abstractmethod
    def generate_trainer_cpp(self, features: List[str],
                              engine: Engine) -> str:
        """生成 C++ Trainer 代码"""
        ...
    
    @abstractmethod
    def generate_install_script(self, game: Game) -> str:
        """生成安装脚本"""
        ...


class ValidationService(ABC):
    """验证服务接口"""
    
    @abstractmethod
    def validate_dll(self, dll_path: Path) -> Dict[str, Any]:
        """验证 DLL"""
        ...
    
    @abstractmethod
    def validate_injection(self, dll_path: Path,
                           expected_methods: List[str]) -> Dict[str, Any]:
        """验证注入"""
        ...
    
    @abstractmethod
    def validate_backup(self, original: Path, backup: Path) -> bool:
        """验证备份"""
        ...
