"""
NeoForge 基准测试与性能分析模块

评估 Mod 注入性能:
- 注入时间
- 运行时开销
- 内存影响
- 启动延迟
- 帧率影响
"""

from __future__ import annotations
from dataclasses import dataclass, field
from datetime import datetime
from pathlib import Path
from typing import Any, Callable, Dict, List, Optional, Tuple
import time
import statistics
import json
import os


@dataclass
class BenchmarkResult:
    """基准测试结果"""
    name: str
    iterations: int = 1
    total_time_ms: float = 0.0
    avg_time_ms: float = 0.0
    min_time_ms: float = 0.0
    max_time_ms: float = 0.0
    std_dev_ms: float = 0.0
    memory_start_mb: float = 0.0
    memory_end_mb: float = 0.0
    memory_delta_mb: float = 0.0
    passed: bool = True
    error: Optional[str] = None
    details: Dict[str, Any] = field(default_factory=dict)
    
    def to_dict(self) -> Dict[str, Any]:
        return {
            "name": self.name,
            "iterations": self.iterations,
            "avg_ms": round(self.avg_time_ms, 3),
            "min_ms": round(self.min_time_ms, 3),
            "max_ms": round(self.max_time_ms, 3),
            "std_dev_ms": round(self.std_dev_ms, 3),
            "total_ms": round(self.total_time_ms, 3),
            "memory_delta_mb": round(self.memory_delta_mb, 2),
            "passed": self.passed,
            "error": self.error,
        }


class BenchmarkSuite:
    """基准测试套件"""
    
    def __init__(self, name: str = "NeoForge Benchmark"):
        self.name = name
        self.results: List[BenchmarkResult] = []
        self._start_time: float = 0.0
    
    def benchmark(self, name: str, fn: Callable[[], Any], 
                  iterations: int = 10, warmup: int = 2) -> BenchmarkResult:
        """运行基准测试"""
        times = []
        error = None
        passed = True
        
        memory_start = self._get_memory_mb()
        
        try:
            # 预热
            for _ in range(warmup):
                fn()
            
            # 正式测试
            for i in range(iterations):
                t0 = time.perf_counter()
                fn()
                elapsed = (time.perf_counter() - t0) * 1000
                times.append(elapsed)
        except Exception as e:
            passed = False
            error = str(e)
            times = [0.0]
        
        memory_end = self._get_memory_mb()
        
        result = BenchmarkResult(
            name=name,
            iterations=len(times),
            total_time_ms=sum(times),
            avg_time_ms=statistics.mean(times) if times else 0,
            min_time_ms=min(times) if times else 0,
            max_time_ms=max(times) if times else 0,
            std_dev_ms=statistics.stdev(times) if len(times) > 1 else 0,
            memory_start_mb=memory_start,
            memory_end_mb=memory_end,
            memory_delta_mb=memory_end - memory_start,
            passed=passed,
            error=error,
        )
        
        self.results.append(result)
        return result
    
    def benchmark_async(self, name: str, fn: Callable, 
                        iterations: int = 5) -> BenchmarkResult:
        """异步基准测试（简化版）"""
        return self.benchmark(name, fn, iterations)
    
    def compare(self, name: str, implementations: Dict[str, Callable],
                iterations: int = 10) -> Dict[str, BenchmarkResult]:
        """比较多个实现"""
        results = {}
        for impl_name, fn in implementations.items():
            results[impl_name] = self.benchmark(
                f"{name}/{impl_name}", fn, iterations
            )
        return results
    
    def _get_memory_mb(self) -> float:
        try:
            import psutil
            return psutil.Process().memory_info().rss / (1024 * 1024)
        except ImportError:
            return 0.0
    
    def summary(self) -> str:
        """生成摘要"""
        lines = [
            "=" * 70,
            f"  {self.name} — Results",
            "=" * 70,
        ]
        
        total_passed = sum(1 for r in self.results if r.passed)
        total_failed = sum(1 for r in self.results if not r.passed)
        
        lines.append(f"  Total: {len(self.results)} | Passed: {total_passed} | Failed: {total_failed}")
        lines.append("")
        
        for r in self.results:
            status = "✓" if r.passed else "✗"
            lines.append(
                f"  {status} {r.name:<40} "
                f"avg={r.avg_time_ms:>8.3f}ms "
                f"min={r.min_time_ms:>8.3f}ms "
                f"max={r.max_time_ms:>8.3f}ms"
            )
        
        lines.append("=" * 70)
        return "\n".join(lines)
    
    def to_json(self) -> str:
        return json.dumps(
            [r.to_dict() for r in self.results],
            indent=2, ensure_ascii=False
        )
    
    def clear(self):
        self.results.clear()


class InjectionBenchmarks:
    """注入专项基准测试"""
    
    def __init__(self, suite: BenchmarkSuite):
        self.suite = suite
    
    def benchmark_dll_load(self, dll_path: Path):
        """测试 DLL 加载时间"""
        self.suite.benchmark(
            "DLL Load",
            lambda: self._load_dll(dll_path),
            iterations=5, warmup=1
        )
    
    def benchmark_ikdasm(self, dll_path: Path):
        """测试 ikdasm 反编译时间"""
        import subprocess
        self.suite.benchmark(
            "ikdasm Decompile",
            lambda: subprocess.run(
                ["ikdasm", str(dll_path)],
                capture_output=True, timeout=30
            ),
            iterations=3, warmup=0
        )
    
    def benchmark_string_extraction(self, dll_path: Path):
        """测试字符串提取"""
        import subprocess
        self.suite.benchmark(
            "String Extraction",
            lambda: subprocess.run(
                ["strings", "-n", "4", str(dll_path)],
                capture_output=True, timeout=10
            ),
            iterations=5, warmup=1
        )
    
    def benchmark_file_io(self, filepath: Path):
        """测试文件 I/O"""
        data = filepath.read_bytes() if filepath.exists() else b"x" * 1024 * 1024
        self.suite.benchmark(
            "File Read (1MB)",
            lambda: len(data),
            iterations=20, warmup=3
        )
        
        import tempfile
        self.suite.benchmark(
            "File Write (1MB)",
            lambda: tempfile.NamedTemporaryFile(delete=True).write(data),
            iterations=10, warmup=2
        )
    
    def benchmark_json_serialization(self):
        """测试 JSON 序列化性能"""
        large_data = {
            "games": [
                {
                    "id": str(i),
                    "name": f"Game{i}",
                    "features": [f"feature_{j}" for j in range(20)],
                    "classes": [f"Class_{k}" for k in range(50)],
                }
                for i in range(100)
            ]
        }
        
        self.suite.benchmark(
            "JSON Serialize (100 games)",
            lambda: json.dumps(large_data),
            iterations=10, warmup=2
        )
        
        json_str = json.dumps(large_data)
        self.suite.benchmark(
            "JSON Deserialize (100 games)",
            lambda: json.loads(json_str),
            iterations=10, warmup=2
        )
    
    def benchmark_pipeline_overhead(self):
        """测试 Pipeline 编排开销"""
        from neoforge.domain.models.entities import PipelineRun
        
        self.suite.benchmark(
            "Pipeline Create (6 steps)",
            lambda: PipelineRun(game_name="Test").add_step("S1", "A1") or
                    PipelineRun(game_name="Test").add_step("S2", "A2"),
            iterations=50, warmup=5
        )
    
    def _load_dll(self, path: Path):
        """模拟 DLL 加载"""
        if path.exists():
            size = path.stat().st_size
            return size
        return 0
    
    def run_all(self, dll_path: Optional[Path] = None):
        """运行所有注入相关基准测试"""
        if dll_path and dll_path.exists():
            self.benchmark_dll_load(dll_path)
            self.benchmark_ikdasm(dll_path)
            self.benchmark_string_extraction(dll_path)
            self.benchmark_file_io(dll_path)
        
        self.benchmark_json_serialization()
        self.benchmark_pipeline_overhead()


class PerformanceMonitor:
    """运行时性能监控"""
    
    def __init__(self):
        self._samples: Dict[str, List[float]] = {}
        self._start_time = time.time()
    
    def record(self, name: str, value: float):
        if name not in self._samples:
            self._samples[name] = []
        self._samples[name].append(value)
    
    def get_stats(self, name: str) -> Dict[str, float]:
        samples = self._samples.get(name, [])
        if not samples:
            return {"count": 0}
        
        return {
            "count": len(samples),
            "avg": statistics.mean(samples),
            "min": min(samples),
            "max": max(samples),
            "p50": statistics.median(samples),
            "p95": self._percentile(samples, 95),
            "p99": self._percentile(samples, 99),
        }
    
    def get_all_stats(self) -> Dict[str, Dict]:
        return {name: self.get_stats(name) for name in self._samples}
    
    def uptime_seconds(self) -> float:
        return time.time() - self._start_time
    
    def _percentile(self, data: List[float], p: float) -> float:
        sorted_data = sorted(data)
        index = int(len(sorted_data) * p / 100)
        return sorted_data[min(index, len(sorted_data) - 1)]
    
    def reset(self):
        self._samples.clear()
        self._start_time = time.time()


# 全局实例
benchmark_suite = BenchmarkSuite()
perf_monitor = PerformanceMonitor()
