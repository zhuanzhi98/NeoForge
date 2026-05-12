"""
NeoForge 项目入口

启动方式:
  CLI:     python -m neoforge scan <game_dir>
  API:     uvicorn neoforge.presentation.api.server:get_app --port 8002
  Pipeline: python -m neoforge run <game_dir>
  Tests:   python tests/test_suite.py
"""

from . import domain
from . import application
from . import infrastructure
from . import presentation
from . import engines
from . import plugins
from .utils import (
    sha256_file, sha256_string, md5_file,
    atomic_write, safe_copy, find_files, find_executable,
    run_command, retry, timed, chunked, flatten, unique,
    truncate, format_bytes, format_duration,
    timestamp, timestamp_file, load_json, save_json,
    is_admin, get_free_space, ensure_dir,
    clean_directory, backup_file, get_python_info,
)

__version__ = "1.0.0"
__author__ = "NeoForge AI Lab"
__all__ = [
    "domain", "application", "infrastructure", "presentation",
    "engines", "plugins",
]
