"""
NeoForge Agent 基类 — 所有 6 个 Agent 的共同接口

Agent 是无状态的纯函数：输入 Context → 输出 Context
"""

from abc import ABC, abstractmethod
from dataclasses import dataclass
from typing import Optional, Any, Dict
from pathlib import Path


@dataclass
class AgentResult:
    """Agent 执行结果"""
    success: bool
    message: str = ""
    data: Any = None
    errors: list = None
    
    def __post_init__(self):
        if self.errors is None:
            self.errors = []


class BaseAgent(ABC):
    """
    Agent 基类
    
    子类只需实现 run() 方法。
    """
    
    # Agent 标识
    name: str = "base_agent"
    chinese_name: str = "基础Agent"
    description: str = ""
    
    # 依赖的上游 Agent（用于 pipeline 编排）
    depends_on: list = []
    
    def __init__(self):
        self.config: Dict = {}
    
    @abstractmethod
    def run(self, ctx) -> AgentResult:
        """
        执行 Agent 任务
        
        Args:
            ctx: PipelineContext — 上游 Agent 的产物
        
        Returns:
            AgentResult: 执行结果，包含对 ctx 的修改
        """
        pass
    
    def validate_input(self, ctx) -> bool:
        """验证输入是否满足执行条件"""
        return True
    
    def __repr__(self):
        return f"{self.chinese_name}({self.name})"
