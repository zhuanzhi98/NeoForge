"""
NeoForge 安全与验证模块

Mod 注入安全保障:
- DLL 完整性校验 (SHA256)
- 备份管理
- 回滚策略
- 沙箱验证
- 权限检查
"""

import hashlib
import os
import shutil
import stat
import tempfile
from datetime import datetime
from pathlib import Path
from typing import Dict, List, Optional, Tuple, Any
from dataclasses import dataclass, field


@dataclass
class FileIntegrity:
    """文件完整性信息"""
    path: Path
    sha256: str
    size: int
    modified_at: str
    is_backup: bool = False

    @classmethod
    def compute(cls, filepath: Path) -> Optional['FileIntegrity']:
        if not filepath.exists():
            return None
        sha = hashlib.sha256()
        with open(filepath, 'rb') as f:
            for chunk in iter(lambda: f.read(65536), b''):
                sha.update(chunk)
        stat_info = filepath.stat()
        return cls(
            path=filepath,
            sha256=sha.hexdigest(),
            size=stat_info.st_size,
            modified_at=datetime.fromtimestamp(stat_info.st_mtime).isoformat(),
        )


class BackupManager:
    """备份管理器"""
    
    def __init__(self, backup_dir: Optional[str] = None):
        self.backup_dir = Path(backup_dir or "/data/neoforge/backups")
        self.backup_dir.mkdir(parents=True, exist_ok=True)
        self._history: Dict[str, List[FileIntegrity]] = {}
    
    def backup(self, filepath: Path, tag: str = "") -> Optional[FileIntegrity]:
        """创建备份"""
        if not filepath.exists():
            return None
        
        timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
        suffix = f".{timestamp}.bak"
        if tag:
            suffix = f".{tag}_{timestamp}.bak"
        
        backup_path = self.backup_dir / (filepath.name + suffix)
        shutil.copy2(filepath, backup_path)
        
        integrity = FileIntegrity.compute(backup_path)
        if integrity:
            integrity.is_backup = True
            key = str(filepath)
            if key not in self._history:
                self._history[key] = []
            self._history[key].append(integrity)
        
        return integrity
    
    def restore(self, filepath: Path, backup: Optional[FileIntegrity] = None) -> bool:
        """恢复备份"""
        if backup is None:
            key = str(filepath)
            if key in self._history and self._history[key]:
                backup = self._history[key][-1]
            else:
                return False
        
        if not backup.path.exists():
            return False
        
        shutil.copy2(backup.path, filepath)
        return True
    
    def rollback(self, filepath: Path, steps: int = 1) -> bool:
        """回滚指定步数"""
        key = str(filepath)
        if key not in self._history or len(self._history[key]) < steps:
            return False
        
        target = self._history[key][-steps]
        return self.restore(filepath, target)
    
    def list_backups(self, filepath: Optional[Path] = None) -> List[FileIntegrity]:
        """列出备份"""
        if filepath:
            key = str(filepath)
            return self._history.get(key, [])
        
        all_backups = []
        for backups in self._history.values():
            all_backups.extend(backups)
        return sorted(all_backups, key=lambda b: b.modified_at, reverse=True)
    
    def cleanup(self, keep_count: int = 10):
        """清理旧备份"""
        for key in list(self._history.keys()):
            if len(self._history[key]) > keep_count:
                old = self._history[key][:-keep_count]
                for integrity in old:
                    try:
                        integrity.path.unlink(missing_ok=True)
                    except:
                        pass
                self._history[key] = self._history[key][-keep_count:]
    
    def verify_integrity(self, filepath: Path, expected: FileIntegrity) -> bool:
        """验证文件完整性"""
        current = FileIntegrity.compute(filepath)
        if current is None:
            return False
        return current.sha256 == expected.sha256


class SandboxValidator:
    """沙箱验证器"""
    
    def __init__(self, game_dir: Path):
        self.game_dir = game_dir
        self._allowed_paths: List[Path] = []
        self._blocked_patterns: List[str] = [
            "*.sys", "*.dll",  # 系统文件
            "C:\\Windows\\*", "C:\\Program Files\\*"
        ]
    
    def allow(self, path: Path):
        self._allowed_paths.append(path)
    
    def is_safe(self, target_path: Path) -> bool:
        """检查路径是否安全"""
        target = target_path.resolve()
        
        # 必须在允许范围内
        for allowed in self._allowed_paths:
            try:
                target.relative_to(allowed.resolve())
                return True
            except ValueError:
                continue
        
        return False
    
    def validate_injection_target(self, dll_path: Path) -> bool:
        """验证注入目标 DLL"""
        if not self.is_safe(dll_path):
            return False
        
        if not dll_path.exists():
            return False
        
        if dll_path.suffix.lower() != '.dll':
            return False
        
        if dll_path.stat().st_size < 1024:  # < 1KB
            return False
        
        return True
    
    def validate_mod_output(self, output_dir: Path) -> bool:
        """验证 Mod 输出目录"""
        output_dir.mkdir(parents=True, exist_ok=True)
        
        # 检查写入权限
        test_file = output_dir / ".neoforge_write_test"
        try:
            test_file.write_text("test")
            test_file.unlink()
            return True
        except:
            return False


class PermissionsChecker:
    """权限检查器"""
    
    @staticmethod
    def check_read(path: Path) -> bool:
        return os.access(path, os.R_OK)
    
    @staticmethod
    def check_write(path: Path) -> bool:
        if path.exists():
            return os.access(path, os.W_OK)
        return os.access(path.parent, os.W_OK)
    
    @staticmethod
    def check_execute(path: Path) -> bool:
        return os.access(path, os.X_OK)
    
    @staticmethod
    def check_symlink(path: Path) -> bool:
        return path.is_symlink()
    
    @staticmethod
    def get_file_permissions(path: Path) -> Dict[str, bool]:
        return {
            "exists": path.exists(),
            "readable": PermissionsChecker.check_read(path),
            "writable": PermissionsChecker.check_write(path),
            "executable": PermissionsChecker.check_execute(path),
            "is_symlink": PermissionsChecker.check_symlink(path),
            "is_dir": path.is_dir() if path.exists() else False,
            "is_file": path.is_file() if path.exists() else False,
        }


class InjectionValidator:
    """注入验证器"""
    
    def __init__(self):
        self.backup = BackupManager()
    
    def full_validation(self, dll_path: Path) -> Dict[str, Any]:
        """完整验证流程"""
        results = {
            "timestamp": datetime.utcnow().isoformat(),
            "dll_path": str(dll_path),
            "checks": {},
        }
        
        # 1. 文件存在性
        exists = dll_path.exists()
        results["checks"]["exists"] = {"passed": exists, "message": "DLL exists" if exists else "DLL not found"}
        
        if not exists:
            return results
        
        # 2. 完整性
        integrity = FileIntegrity.compute(dll_path)
        results["checks"]["integrity"] = {
            "passed": integrity is not None,
            "sha256": integrity.sha256[:16] if integrity else "N/A",
            "size": integrity.size if integrity else 0,
        }
        
        # 3. 备份状态
        backups = self.backup.list_backups(dll_path)
        results["checks"]["backup"] = {
            "passed": len(backups) > 0,
            "count": len(backups),
            "latest": backups[-1].modified_at if backups else "N/A",
        }
        
        # 4. 权限
        perms = PermissionsChecker.get_file_permissions(dll_path)
        results["checks"]["permissions"] = {"passed": perms["readable"], "details": perms}
        
        # 5. 总体
        all_pass = all(c.get("passed", False) for c in results["checks"].values())
        results["passed"] = all_pass
        
        return results


class SecurityAuditor:
    """安全审计器"""
    
    def __init__(self):
        self._events: List[Dict] = []
    
    def audit(self, action: str, target: str, result: bool, details: Dict = None):
        """记录审计事件"""
        self._events.append({
            "timestamp": datetime.utcnow().isoformat(),
            "action": action,
            "target": target,
            "result": "success" if result else "failure",
            "details": details or {},
        })
    
    def get_audit_log(self, limit: int = 50) -> List[Dict]:
        return self._events[-limit:]
    
    def get_failures(self) -> List[Dict]:
        return [e for e in self._events if e["result"] == "failure"]
    
    def clear(self):
        self._events.clear()
    
    def generate_report(self) -> str:
        """生成审计报告"""
        total = len(self._events)
        failures = len(self.get_failures())
        success_rate = (total - failures) / max(total, 1) * 100
        
        lines = [
            "=" * 60,
            "  NeoForge Security Audit Report",
            "=" * 60,
            f"  Total events: {total}",
            f"  Success rate: {success_rate:.1f}%",
            f"  Failures: {failures}",
            "=" * 60,
        ]
        
        for event in self._events[-10:]:
            icon = "✓" if event["result"] == "success" else "✗"
            lines.append(f"  {icon} {event['action']}: {event['target']}")
        
        return "\n".join(lines)


# 全局实例
backup_manager = BackupManager()
security_auditor = SecurityAuditor()
