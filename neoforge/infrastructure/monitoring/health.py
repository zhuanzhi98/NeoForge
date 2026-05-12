"""
NeoForge 系统监控与健康检查

提供:
- Pipeline 执行指标
- Agent 性能统计
- 系统健康检查
- Prometheus 风格指标暴露
"""

from __future__ import annotations
from dataclasses import dataclass, field
from datetime import datetime, timedelta
from typing import Any, Callable, Dict, List, Optional, Tuple
from collections import defaultdict
import threading
import time
import json
import os


@dataclass
class MetricPoint:
    """单个指标数据点"""
    name: str
    value: float
    timestamp: datetime = field(default_factory=datetime.utcnow)
    labels: Dict[str, str] = field(default_factory=dict)
    
    def to_dict(self) -> Dict[str, Any]:
        return {
            "name": self.name,
            "value": self.value,
            "timestamp": self.timestamp.isoformat(),
            "labels": self.labels,
        }


class MetricsRegistry:
    """指标注册中心"""
    
    def __init__(self):
        self._counters: Dict[str, int] = defaultdict(int)
        self._gauges: Dict[str, float] = {}
        self._histograms: Dict[str, List[float]] = defaultdict(list)
        self._lock = threading.Lock()
        self._start_time = datetime.utcnow()
    
    def counter_inc(self, name: str, value: int = 1, labels: Dict[str, str] = None):
        """递增计数器"""
        with self._lock:
            key = self._key(name, labels)
            self._counters[key] += value
    
    def counter_get(self, name: str, labels: Dict[str, str] = None) -> int:
        with self._lock:
            return self._counters.get(self._key(name, labels), 0)
    
    def gauge_set(self, name: str, value: float, labels: Dict[str, str] = None):
        with self._lock:
            self._gauges[self._key(name, labels)] = value
    
    def gauge_get(self, name: str, labels: Dict[str, str] = None) -> float:
        with self._lock:
            return self._gauges.get(self._key(name, labels), 0.0)
    
    def histogram_observe(self, name: str, value: float, labels: Dict[str, str] = None):
        with self._lock:
            self._histograms[self._key(name, labels)].append(value)
    
    def histogram_stats(self, name: str, labels: Dict[str, str] = None) -> Dict:
        with self._lock:
            values = self._histograms.get(self._key(name, labels), [])
            if not values:
                return {"count": 0, "sum": 0, "avg": 0, "min": 0, "max": 0}
            
            values.sort()
            return {
                "count": len(values),
                "sum": sum(values),
                "avg": sum(values) / len(values),
                "min": values[0],
                "max": values[-1],
                "p50": values[len(values)//2],
                "p95": values[int(len(values)*0.95)],
                "p99": values[int(len(values)*0.99)],
            }
    
    def get_all_metrics(self) -> Dict[str, Any]:
        """获取所有指标"""
        with self._lock:
            return {
                "uptime_seconds": (datetime.utcnow() - self._start_time).total_seconds(),
                "start_time": self._start_time.isoformat(),
                "counters": dict(self._counters),
                "gauges": dict(self._gauges),
                "histograms": {
                    k: self.histogram_stats(k) 
                    for k in list(self._histograms.keys())[:10]
                },
            }
    
    def get_prometheus_format(self) -> str:
        """Prometheus 文本格式"""
        lines = []
        lines.append(f"# HELP neoforge_uptime_seconds Time since process start")
        lines.append(f"# TYPE neoforge_uptime_seconds gauge")
        lines.append(f"neoforge_uptime_seconds {(datetime.utcnow() - self._start_time).total_seconds()}")
        
        for key, value in self._counters.items():
            safe_key = key.replace(".", "_").replace("-", "_")
            lines.append(f"# TYPE neoforge_{safe_key} counter")
            lines.append(f"neoforge_{safe_key} {value}")
        
        for key, value in self._gauges.items():
            safe_key = key.replace(".", "_").replace("-", "_")
            lines.append(f"# TYPE neoforge_{safe_key} gauge")
            lines.append(f"neoforge_{safe_key} {value}")
        
        return "\n".join(lines) + "\n"
    
    def _key(self, name: str, labels: Dict[str, str] = None) -> str:
        if labels:
            label_str = ",".join(f"{k}={v}" for k, v in sorted(labels.items()))
            return f"{name}{{{label_str}}}"
        return name


class HealthChecker:
    """健康检查器"""
    
    def __init__(self):
        self._checks: Dict[str, Callable[[], Tuple[bool, str]]] = {}
    
    def register(self, name: str, check: Callable[[], Tuple[bool, str]]):
        """注册健康检查"""
        self._checks[name] = check
    
    def check_all(self) -> Dict[str, Any]:
        """执行所有健康检查"""
        results = {}
        all_healthy = True
        
        for name, check in self._checks.items():
            try:
                healthy, message = check()
                results[name] = {"healthy": healthy, "message": message}
                if not healthy:
                    all_healthy = False
            except Exception as e:
                results[name] = {"healthy": False, "message": str(e)}
                all_healthy = False
        
        return {
            "status": "healthy" if all_healthy else "unhealthy",
            "timestamp": datetime.utcnow().isoformat(),
            "checks": results,
        }


class SystemMonitor:
    """系统监控器"""
    
    def __init__(self):
        self.metrics = MetricsRegistry()
        self.health = HealthChecker()
        self._setup_default_checks()
    
    def _setup_default_checks(self):
        """设置默认健康检查"""
        
        def check_disk_space():
            stat = os.statvfs("/data")
            free_gb = (stat.f_frsize * stat.f_bavail) / (1024**3)
            if free_gb < 1:
                return False, f"磁盘空间不足: {free_gb:.1f}GB"
            return True, f"{free_gb:.1f}GB free"
        
        def check_memory():
            try:
                with open("/proc/meminfo") as f:
                    for line in f:
                        if "MemAvailable" in line:
                            avail_mb = int(line.split()[1]) / 1024
                            return True, f"{avail_mb:.0f}MB available"
            except:
                pass
            return True, "OK"
        
        def check_python():
            import sys
            return True, f"Python {sys.version.split()[0]}"
        
        self.health.register("disk", check_disk_space)
        self.health.register("memory", check_memory)
        self.health.register("python", check_python)
    
    def record_pipeline_start(self, game_name: str):
        self.metrics.counter_inc("pipelines_started", labels={"game": game_name})
        self.metrics.gauge_set("pipelines_running", 
                              self.metrics.gauge_get("pipelines_running") + 1)
    
    def record_pipeline_complete(self, game_name: str, success: bool, duration_ms: float):
        status = "success" if success else "failed"
        self.metrics.counter_inc("pipelines_completed", labels={"game": game_name, "status": status})
        self.metrics.gauge_set("pipelines_running", 
                              max(0, self.metrics.gauge_get("pipelines_running") - 1))
        self.metrics.histogram_observe("pipeline_duration_ms", duration_ms, 
                                        labels={"game": game_name})
    
    def record_agent_execution(self, agent_name: str, success: bool, duration_ms: float):
        status = "success" if success else "failed"
        self.metrics.counter_inc("agent_executions", labels={"agent": agent_name, "status": status})
        self.metrics.histogram_observe("agent_duration_ms", duration_ms,
                                        labels={"agent": agent_name})
    
    def record_injection(self, game_name: str, success: bool):
        status = "success" if success else "failed"
        self.metrics.counter_inc("injections", labels={"game": game_name, "status": status})
    
    def record_mod_generated(self, mod_type: str):
        self.metrics.counter_inc("mods_generated", labels={"type": mod_type})
    
    def get_status_report(self) -> Dict[str, Any]:
        """获取完整状态报告"""
        return {
            "health": self.health.check_all(),
            "metrics": self.metrics.get_all_metrics(),
        }


# 全局监控器
monitor = SystemMonitor()


class PerformanceTimer:
    """性能计时器（上下文管理器）"""
    
    def __init__(self, name: str, labels: Dict[str, str] = None):
        self.name = name
        self.labels = labels or {}
        self.start_time = 0.0
        self.end_time = 0.0
    
    def __enter__(self):
        self.start_time = time.perf_counter()
        return self
    
    def __exit__(self, exc_type, exc_val, exc_tb):
        self.end_time = time.perf_counter()
        duration_ms = (self.end_time - self.start_time) * 1000
        
        monitor.metrics.histogram_observe(
            self.name, duration_ms, labels=self.labels
        )
        
        if exc_type is None:
            monitor.metrics.counter_inc(
                f"{self.name}_success", labels=self.labels
            )
        else:
            monitor.metrics.counter_inc(
                f"{self.name}_error", labels=self.labels
            )
        
        return False  # 不抑制异常
    
    @property
    def elapsed_ms(self) -> float:
        end = self.end_time or time.perf_counter()
        return (end - self.start_time) * 1000
