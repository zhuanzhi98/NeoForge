"""
NeoForge 插件系统 — Agent 插件架构

支持动态加载 Agent 插件，实现可扩展的流水线。
"""

from __future__ import annotations
from abc import ABC, abstractmethod
from dataclasses import dataclass, field
from typing import Any, Callable, Dict, List, Optional, Type
from pathlib import Path
import importlib
import inspect
import os
import sys
import pkgutil


class AgentPlugin(ABC):
    """Agent 插件基类 — 所有 Agent 插件的抽象接口"""
    
    # 插件元数据
    name: str = "base_plugin"
    version: str = "1.0.0"
    description: str = ""
    author: str = "NeoForge"
    
    # 依赖
    requires: List[str] = []       # 依赖的其他插件名
    engine_support: List[str] = []  # 支持的引擎: ["godot4_net", "unity_il2cpp"]
    
    # 配置
    config_schema: Dict[str, Any] = {}  # JSON Schema
    
    def __init__(self, config: Dict[str, Any] = None):
        self.config = config or {}
        self._initialized = False
    
    def initialize(self) -> bool:
        """初始化插件"""
        try:
            self._initialized = self._do_initialize()
            return self._initialized
        except Exception:
            return False
    
    def shutdown(self):
        """关闭插件"""
        self._do_shutdown()
    
    @abstractmethod
    def _do_initialize(self) -> bool:
        """子类实现初始化逻辑"""
        return True
    
    def _do_shutdown(self):
        """子类实现关闭逻辑"""
        pass
    
    @abstractmethod
    def run(self, context: Dict[str, Any]) -> Dict[str, Any]:
        """执行插件逻辑"""
        ...
    
    @property
    def is_initialized(self) -> bool:
        return self._initialized
    
    def validate_config(self) -> List[str]:
        """验证配置"""
        return []
    
    def get_info(self) -> Dict[str, Any]:
        return {
            "name": self.name,
            "version": self.version,
            "description": self.description,
            "author": self.author,
            "engine_support": self.engine_support,
            "requires": self.requires,
            "initialized": self._initialized,
        }


@dataclass
class PluginMetadata:
    """插件元数据"""
    name: str
    version: str
    description: str = ""
    author: str = ""
    path: str = ""
    enabled: bool = True
    loaded: bool = False
    dependencies: List[str] = field(default_factory=list)
    errors: List[str] = field(default_factory=list)


class PluginManager:
    """插件管理器"""
    
    def __init__(self, plugin_dirs: List[str] = None):
        self._plugins: Dict[str, AgentPlugin] = {}
        self._metadata: Dict[str, PluginMetadata] = {}
        self._plugin_dirs = plugin_dirs or [
            "/data/neoforge/neoforge/plugins",
            "/data/neoforge/plugins",
        ]
        self._hooks: Dict[str, List[Callable]] = {}
    
    def discover(self) -> List[PluginMetadata]:
        """发现可用插件"""
        discovered = []
        
        for plugin_dir in self._plugin_dirs:
            plugin_path = Path(plugin_dir)
            if not plugin_path.exists():
                continue
            
            for item in plugin_path.iterdir():
                if item.is_dir() and not item.name.startswith('_'):
                    meta = self._scan_plugin(item)
                    if meta:
                        discovered.append(meta)
                        self._metadata[meta.name] = meta
        
        return discovered
    
    def _scan_plugin(self, plugin_path: Path) -> Optional[PluginMetadata]:
        """扫描单个插件目录"""
        # 查找所有 AgentPlugin 子类
        sys.path.insert(0, str(plugin_path.parent))
        
        try:
            for finder, name, ispkg in pkgutil.iter_modules([str(plugin_path)]):
                if ispkg:
                    continue
                
                try:
                    module = importlib.import_module(f"{plugin_path.name}.{name}")
                    for attr_name in dir(module):
                        attr = getattr(module, attr_name)
                        if (isinstance(attr, type) and 
                            issubclass(attr, AgentPlugin) and 
                            attr is not AgentPlugin):
                            
                            instance = attr()
                            return PluginMetadata(
                                name=instance.name,
                                version=instance.version,
                                description=instance.description,
                                author=instance.author,
                                path=str(plugin_path),
                                dependencies=instance.requires,
                            )
                except Exception as e:
                    pass
        finally:
            if str(plugin_path.parent) in sys.path:
                sys.path.remove(str(plugin_path.parent))
        
        return None
    
    def load(self, plugin_name: str) -> bool:
        """加载插件"""
        if plugin_name in self._plugins:
            return True
        
        meta = self._metadata.get(plugin_name)
        if not meta:
            return False
        
        try:
            # 加载依赖
            for dep in meta.dependencies:
                if dep not in self._plugins:
                    if not self.load(dep):
                        return False
            
            # 动态导入
            spec = importlib.util.spec_from_file_location(
                plugin_name, 
                Path(meta.path) / "__init__.py"
            )
            if spec and spec.loader:
                module = importlib.util.module_from_spec(spec)
                spec.loader.exec_module(module)
                
                # 查找插件实例
                for attr_name in dir(module):
                    attr = getattr(module, attr_name)
                    if (isinstance(attr, type) and 
                        issubclass(attr, AgentPlugin) and 
                        attr is not AgentPlugin):
                        
                        plugin = attr()
                        if plugin.initialize():
                            self._plugins[plugin_name] = plugin
                            meta.loaded = True
                            return True
        except Exception as e:
            meta.errors.append(str(e))
        
        return False
    
    def unload(self, plugin_name: str) -> bool:
        """卸载插件"""
        if plugin_name in self._plugins:
            self._plugins[plugin_name].shutdown()
            del self._plugins[plugin_name]
            if plugin_name in self._metadata:
                self._metadata[plugin_name].loaded = False
            return True
        return False
    
    def get(self, plugin_name: str) -> Optional[AgentPlugin]:
        return self._plugins.get(plugin_name)
    
    def get_all(self) -> List[AgentPlugin]:
        return list(self._plugins.values())
    
    def get_by_engine(self, engine: str) -> List[AgentPlugin]:
        return [
            p for p in self._plugins.values()
            if engine in p.engine_support
        ]
    
    # 钩子系统
    def register_hook(self, hook_name: str, callback: Callable):
        if hook_name not in self._hooks:
            self._hooks[hook_name] = []
        self._hooks[hook_name].append(callback)
    
    def unregister_hook(self, hook_name: str, callback: Callable):
        if hook_name in self._hooks:
            self._hooks[hook_name] = [
                h for h in self._hooks[hook_name]
                if h is not callback
            ]
    
    def trigger_hook(self, hook_name: str, *args, **kwargs) -> List[Any]:
        """触发钩子"""
        results = []
        for callback in self._hooks.get(hook_name, []):
            try:
                result = callback(*args, **kwargs)
                results.append(result)
            except Exception:
                pass
        return results
    
    def status(self) -> Dict[str, Any]:
        return {
            "total_discovered": len(self._metadata),
            "total_loaded": len(self._plugins),
            "plugins": {
                name: meta.loaded
                for name, meta in self._metadata.items()
            }
        }


# 全局插件管理器
plugin_manager = PluginManager()
