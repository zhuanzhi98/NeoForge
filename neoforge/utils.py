"""
NeoForge 工具函数集

通用工具:
- 文件操作 (sha256, md5, atomic_write, safe_copy, backup)
- 进程管理 (run_command, find_executable)
- 路径规范化 (find_files, ensure_dir, clean_directory)
- 哈希计算 (sha256_file, sha256_string, md5_file)
- 异步辅助 (retry, timed, chunked, flatten)
- 格式化 (format_bytes, format_duration, truncate)
- 时间 (timestamp, timestamp_file)
- JSON (load_json, save_json)
- 系统 (is_admin, get_free_space, get_python_info)
"""

from __future__ import annotations
from pathlib import Path
from typing import Any, Callable, Dict, List, Optional, Tuple, Union
import hashlib
import os
import shutil
import subprocess
import sys
import time
import json
from datetime import datetime
from functools import wraps


def sha256_file(filepath: Union[str, Path]) -> str:
    """计算文件 SHA256"""
    sha = hashlib.sha256()
    with open(filepath, 'rb') as f:
        for chunk in iter(lambda: f.read(65536), b''):
            sha.update(chunk)
    return sha.hexdigest()


def sha256_string(data: str) -> str:
    """计算字符串 SHA256"""
    return hashlib.sha256(data.encode('utf-8')).hexdigest()


def md5_file(filepath: Union[str, Path]) -> str:
    """计算文件 MD5（快速校验）"""
    md5 = hashlib.md5()
    with open(filepath, 'rb') as f:
        for chunk in iter(lambda: f.read(65536), b''):
            md5.update(chunk)
    return md5.hexdigest()


def atomic_write(filepath: Union[str, Path], content: str, encoding: str = 'utf-8'):
    """原子写入（先写临时文件，再重命名）"""
    path = Path(filepath)
    tmp = path.with_suffix(path.suffix + '.tmp')
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp.write_text(content, encoding=encoding)
    tmp.replace(path)


def safe_copy(src: Union[str, Path], dst: Union[str, Path], 
              overwrite: bool = False) -> bool:
    """安全复制"""
    src_path = Path(src)
    dst_path = Path(dst)
    
    if not src_path.exists():
        return False
    if dst_path.exists() and not overwrite:
        return False
    
    dst_path.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(src_path, dst_path)
    return True


def find_files(directory: Union[str, Path], pattern: str = "*", 
               recursive: bool = True, max_depth: int = 5) -> List[Path]:
    """查找文件"""
    directory = Path(directory)
    if not directory.exists():
        return []
    
    glob_func = directory.rglob if recursive else directory.glob
    files = list(glob_func(pattern))
    
    if recursive:
        files = [f for f in files 
                 if len(f.relative_to(directory).parts) <= max_depth]
    
    return sorted(files)


def find_executable(name: str) -> Optional[Path]:
    """查找可执行文件在 PATH 中的位置"""
    path = shutil.which(name)
    return Path(path) if path else None


def run_command(cmd: List[str], timeout: int = 60, 
                cwd: Optional[Union[str, Path]] = None,
                check: bool = False) -> Tuple[int, str, str]:
    """运行命令并返回 (exit_code, stdout, stderr)"""
    try:
        r = subprocess.run(
            cmd, capture_output=True, text=True,
            timeout=timeout, cwd=str(cwd) if cwd else None
        )
        if check and r.returncode != 0:
            raise subprocess.CalledProcessError(r.returncode, cmd, r.stdout, r.stderr)
        return r.returncode, r.stdout, r.stderr
    except subprocess.TimeoutExpired:
        return -1, "", "Command timed out"
    except Exception as e:
        return -1, "", str(e)


def retry(fn: Callable, max_attempts: int = 3, 
          delay: float = 1.0, backoff: float = 2.0,
          exceptions: Tuple = (Exception,)) -> Any:
    """带指数退避的重试"""
    last_error = None
    for attempt in range(max_attempts):
        try:
            return fn()
        except exceptions as e:
            last_error = e
            if attempt < max_attempts - 1:
                time.sleep(delay * (backoff ** attempt))
    raise last_error


def timed(fn: Callable) -> Callable:
    """装饰器：计时"""
    @wraps(fn)
    def wrapper(*args, **kwargs):
        t0 = time.perf_counter()
        result = fn(*args, **kwargs)
        elapsed = time.perf_counter() - t0
        return result, elapsed
    return wrapper


def chunked(iterable, size: int):
    """分块迭代"""
    for i in range(0, len(iterable), size):
        yield iterable[i:i + size]


def flatten(nested: List[List[Any]]) -> List[Any]:
    """展平嵌套列表"""
    result = []
    for item in nested:
        if isinstance(item, list):
            result.extend(flatten(item))
        else:
            result.append(item)
    return result


def unique(iterable) -> List[Any]:
    """去重保序"""
    seen = set()
    result = []
    for item in iterable:
        if item not in seen:
            seen.add(item)
            result.append(item)
    return result


def truncate(s: str, max_len: int = 100, suffix: str = "...") -> str:
    """截断字符串"""
    if len(s) <= max_len:
        return s
    return s[:max_len - len(suffix)] + suffix


def format_bytes(size: int) -> str:
    """格式化字节大小"""
    for unit in ['B', 'KB', 'MB', 'GB', 'TB']:
        if size < 1024:
            return f"{size:.1f}{unit}"
        size /= 1024
    return f"{size:.1f}PB"


def format_duration(seconds: float) -> str:
    """格式化时长"""
    if seconds < 1:
        return f"{seconds*1000:.0f}ms"
    if seconds < 60:
        return f"{seconds:.1f}s"
    minutes = int(seconds // 60)
    secs = seconds % 60
    if minutes < 60:
        return f"{minutes}m{secs:.0f}s"
    hours = minutes // 60
    mins = minutes % 60
    return f"{hours}h{mins}m"


def timestamp() -> str:
    """ISO 时间戳"""
    return datetime.utcnow().strftime("%Y-%m-%dT%H:%M:%SZ")


def timestamp_file() -> str:
    """文件安全时间戳"""
    return datetime.now().strftime("%Y%m%d_%H%M%S")


def load_json(filepath: Union[str, Path]) -> Dict:
    """安全加载 JSON"""
    with open(filepath, 'r', encoding='utf-8') as f:
        return json.load(f)


def save_json(filepath: Union[str, Path], data: Any, 
              indent: int = 2, atomic: bool = True):
    """安全保存 JSON"""
    content = json.dumps(data, indent=indent, ensure_ascii=False, default=str)
    if atomic:
        atomic_write(filepath, content)
    else:
        Path(filepath).parent.mkdir(parents=True, exist_ok=True)
        Path(filepath).write_text(content, encoding='utf-8')


def is_admin() -> bool:
    """检查是否有管理员权限"""
    try:
        return os.geteuid() == 0
    except AttributeError:
        import ctypes
        return ctypes.windll.shell32.IsUserAnAdmin() != 0


def get_free_space(path: Union[str, Path]) -> int:
    """获取可用空间（字节）"""
    stat = os.statvfs(path)
    return stat.f_frsize * stat.f_bavail


def ensure_dir(path: Union[str, Path], mode: int = 0o755):
    """确保目录存在"""
    Path(path).mkdir(parents=True, exist_ok=True)


def clean_directory(path: Union[str, Path], pattern: str = "*"):
    """清理目录"""
    directory = Path(path)
    if not directory.exists():
        return
    for item in directory.glob(pattern):
        try:
            if item.is_file():
                item.unlink()
            elif item.is_dir():
                shutil.rmtree(item)
        except:
            pass


def backup_file(filepath: Union[str, Path], backup_dir: Optional[Union[str, Path]] = None) -> Optional[Path]:
    """创建文件备份"""
    src = Path(filepath)
    if not src.exists():
        return None
    
    backup = Path(backup_dir or src.parent)
    backup.mkdir(parents=True, exist_ok=True)
    
    name = f"{src.stem}_{timestamp_file()}{src.suffix}"
    dst = backup / name
    shutil.copy2(src, dst)
    return dst


def get_python_info() -> Dict[str, str]:
    """获取 Python 环境信息"""
    return {
        "version": sys.version,
        "executable": sys.executable,
        "platform": sys.platform,
        "prefix": sys.prefix,
        "path": sys.path[:5],
    }
