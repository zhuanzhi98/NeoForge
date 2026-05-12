"""
NeoForge 结构化日志系统

基于 structlog 的 JSON 结构化日志:
- 所有日志可被日志聚合器（ELK/Loki）消费
- 支持控制台 + 文件双输出
- 自动轮转
- 请求追踪（correlation_id）
"""

from __future__ import annotations
import json
import logging
import logging.handlers
import sys
import os
import time
import threading
from datetime import datetime
from pathlib import Path
from typing import Any, Callable, Dict, Optional


class JsonFormatter(logging.Formatter):
    """JSON 格式化器"""
    
    def format(self, record: logging.LogRecord) -> str:
        log_entry: Dict[str, Any] = {
            "timestamp": datetime.utcfromtimestamp(record.created).isoformat() + "Z",
            "level": record.levelname,
            "logger": record.name,
            "module": record.module,
            "function": record.funcName,
            "line": record.lineno,
            "message": record.getMessage(),
            "thread": threading.current_thread().name,
            "pid": os.getpid(),
        }
        
        # 添加额外属性
        for key in ("agent", "game_name", "pipeline_id", "step_name", 
                     "correlation_id", "duration_ms", "error"):
            value = getattr(record, key, None)
            if value is not None:
                log_entry[key] = value
        
        # 异常信息
        if record.exc_info and record.exc_info[1]:
            log_entry["exception"] = {
                "type": type(record.exc_info[1]).__name__,
                "message": str(record.exc_info[1]),
            }
        
        # 堆栈
        if record.exc_info and record.exc_info[2]:
            import traceback
            log_entry["stacktrace"] = "".join(
                traceback.format_tb(record.exc_info[2])
            )
        
        return json.dumps(log_entry, ensure_ascii=False)


class ColoredFormatter(logging.Formatter):
    """彩色控制台格式化器"""
    
    COLORS = {
        "DEBUG": "\033[36m",     # 青色
        "INFO": "\033[32m",      # 绿色
        "WARNING": "\033[33m",   # 黄色
        "ERROR": "\033[31m",     # 红色
        "CRITICAL": "\033[35m",  # 紫色
    }
    RESET = "\033[0m"
    BOLD = "\033[1m"
    DIM = "\033[2m"
    
    def format(self, record: logging.LogRecord) -> str:
        color = self.COLORS.get(record.levelname, "")
        
        # 时间
        time_str = datetime.utcfromtimestamp(record.created).strftime("%H:%M:%S")
        
        # 级别
        level = f"{color}{record.levelname:<8}{self.RESET}"
        
        # 来源
        agent = getattr(record, "agent", None)
        step = getattr(record, "step_name", None)
        source = ""
        if agent:
            source = f"{self.DIM}[{agent}]{self.RESET} "
        elif step:
            source = f"{self.DIM}[{step}]{self.RESET} "
        
        # 消息
        message = record.getMessage()
        if record.levelname in ("ERROR", "CRITICAL"):
            message = f"{self.BOLD}{message}{self.RESET}"
        
        result = f"{self.DIM}{time_str}{self.RESET} {level} {source}{message}"
        
        # 耗时
        duration = getattr(record, "duration_ms", None)
        if duration:
            result += f" {self.DIM}({duration:.0f}ms){self.RESET}"
        
        return result


class LoggerFactory:
    """日志工厂"""
    
    _instance: Optional[LoggerFactory] = None
    _lock = threading.Lock()
    
    def __new__(cls) -> LoggerFactory:
        if cls._instance is None:
            with cls._lock:
                if cls._instance is None:
                    cls._instance = super().__new__(cls)
                    cls._instance._initialized = False
        return cls._instance
    
    def __init__(self):
        if self._initialized:
            return
        self._loggers: Dict[str, logging.Logger] = {}
        self._handlers: list = []
        self._initialized = True
    
    def setup(self, log_dir: Optional[str] = None, 
              level: str = "INFO",
              format: str = "json",
              output: str = "both"):
        """设置日志系统"""
        root = logging.getLogger()
        root.setLevel(getattr(logging, level.upper(), logging.INFO))
        
        # 清除旧处理器
        for h in root.handlers[:]:
            root.removeHandler(h)
        self._handlers.clear()
        
        # 控制台输出
        if output in ("console", "both"):
            console = logging.StreamHandler(sys.stdout)
            if format == "json":
                console.setFormatter(JsonFormatter())
            else:
                console.setFormatter(ColoredFormatter())
            root.addHandler(console)
            self._handlers.append(console)
        
        # 文件输出
        if output in ("file", "both") and log_dir:
            os.makedirs(log_dir, exist_ok=True)
            
            # 普通日志
            log_file = os.path.join(log_dir, "neoforge.log")
            file_handler = logging.handlers.RotatingFileHandler(
                log_file, maxBytes=10 * 1024 * 1024, backupCount=5,
                encoding='utf-8'
            )
            file_handler.setFormatter(JsonFormatter())
            root.addHandler(file_handler)
            self._handlers.append(file_handler)
            
            # 错误日志（单独文件）
            error_file = os.path.join(log_dir, "neoforge_error.log")
            error_handler = logging.handlers.RotatingFileHandler(
                error_file, maxBytes=5 * 1024 * 1024, backupCount=3,
                encoding='utf-8'
            )
            error_handler.setLevel(logging.ERROR)
            error_handler.setFormatter(JsonFormatter())
            root.addHandler(error_handler)
            self._handlers.append(error_handler)
    
    def get_logger(self, name: str, **context) -> logging.Logger:
        """获取带上下文的日志器"""
        if name not in self._loggers:
            logger = logging.getLogger(name)
            self._loggers[name] = logger
        return self._loggers[name]


class AgentLogger:
    """Agent 专用日志器"""
    
    def __init__(self, agent_name: str, logger: Optional[logging.Logger] = None):
        self.agent_name = agent_name
        self._logger = logger or logging.getLogger(f"neoforge.agent.{agent_name}")
        self._context: Dict[str, Any] = {"agent": agent_name}
    
    def with_context(self, **kwargs) -> AgentLogger:
        """创建带额外上下文的日志器"""
        new_ctx = {**self._context, **kwargs}
        new_logger = AgentLogger(self.agent_name, self._logger)
        new_logger._context = new_ctx
        return new_logger
    
    def _log(self, level: int, msg: str, **kwargs):
        extra = {**self._context, **kwargs}
        self._logger.log(level, msg, extra=extra)
    
    def debug(self, msg: str, **kwargs):
        self._log(logging.DEBUG, msg, **kwargs)
    
    def info(self, msg: str, **kwargs):
        self._log(logging.INFO, msg, **kwargs)
    
    def warning(self, msg: str, **kwargs):
        self._log(logging.WARNING, msg, **kwargs)
    
    def error(self, msg: str, **kwargs):
        self._log(logging.ERROR, msg, **kwargs)
    
    def critical(self, msg: str, **kwargs):
        self._log(logging.CRITICAL, msg, **kwargs)
    
    def exception(self, msg: str, exc_info: bool = True, **kwargs):
        self._logger.exception(msg, extra={**self._context, **kwargs})


# 全局工厂
logger_factory = LoggerFactory()


def get_logger(name: str, **context) -> AgentLogger:
    """获取日志器的便捷函数"""
    raw = logger_factory.get_logger(name)
    return AgentLogger(name, raw)
