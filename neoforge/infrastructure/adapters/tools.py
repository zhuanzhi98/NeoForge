"""
NeoForge 基础设施适配器 — 外部工具集成

将 ikdasm / monodis / strings / Cecil 等外部工具封装为适配器，
隔离外部依赖的不稳定性。
"""

from __future__ import annotations
import os
import re
import shutil
import subprocess
import tempfile
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from ...domain.services import (
    EngineDetectionService, DecompilationService,
    ILInjectionService, CodeGenerationService, ValidationService,
)
from ...domain.models.entities import Engine, EngineFamily, GodotVariant, UnityVariant, InjectionPoint
from ...domain.exceptions import (
    IkdasmError, MonodisError, CecilError, IlVerificationError,
    DllNotFoundError, InjectionPointNotFoundError, BackupError,
)


class IkdasmAdapter:
    """ikdasm 工具适配器"""
    
    COMMAND = "ikdasm"
    FALLBACK_COMMANDS = ["monodis", "dotnet-ildasm"]
    
    def __init__(self, timeout: int = 60):
        self.timeout = timeout
    
    def is_available(self) -> bool:
        return shutil.which(self.COMMAND) is not None
    
    def get_available_tool(self) -> str:
        for cmd in [self.COMMAND] + self.FALLBACK_COMMANDS:
            if shutil.which(cmd):
                return cmd
        return self.COMMAND
    
    def decompile(self, dll_path: Path, output_path: Optional[Path] = None) -> str:
        """反编译 DLL 到 IL"""
        if not dll_path.exists():
            raise DllNotFoundError(dll_path=str(dll_path))
        
        tool = self.get_available_tool()
        cmd = [tool]
        
        if tool == "ikdasm":
            if output_path:
                cmd.extend(["-out=" + str(output_path)])
            cmd.append(str(dll_path))
        elif tool == "monodis":
            cmd.extend(["--typedef", "--method", "--memberref", str(dll_path)])
        
        try:
            r = subprocess.run(
                cmd, capture_output=True, text=True,
                timeout=self.timeout
            )
            
            if r.returncode != 0 and tool == "ikdasm":
                # 尝试 monodis 作为备选
                return self._fallback_monodis(dll_path)
            
            output = r.stdout
            if output_path and tool == "ikdasm":
                output = output_path.read_text(errors='ignore')
            
            return output
        except subprocess.TimeoutExpired:
            raise IkdasmError(dll_path=str(dll_path), stderr="timeout")
        except Exception as e:
            raise IkdasmError(dll_path=str(dll_path), stderr=str(e))
    
    def _fallback_monodis(self, dll_path: Path) -> str:
        try:
            r = subprocess.run(
                ["monodis", "--typedef", "--method", "--memberref", str(dll_path)],
                capture_output=True, text=True, timeout=self.timeout
            )
            if r.returncode == 0 and r.stdout:
                return r.stdout
        except Exception:
            pass
        raise MonodisError(dll_path=str(dll_path))
    
    def extract_strings(self, dll_path: Path) -> List[str]:
        """提取 DLL 中的字符串常量"""
        try:
            output = self.decompile(dll_path)
            pattern = re.compile(r'ldstr\s+"([^"]*)"')
            strings = []
            for m in pattern.finditer(output):
                s = m.group(1)
                if len(s) >= 2 and not self._is_noise(s):
                    strings.append(s)
            return list(set(strings))
        except Exception:
            return []
    
    def verify_injection(self, dll_path: Path) -> Dict[str, Any]:
        """验证 IL 注入"""
        try:
            output = self.decompile(dll_path)
            checks = {
                "ModFeatures_class": bool(re.search(r"ModFeatures", output)),
                "OnFrame_method": bool(re.search(r"OnFrame\s*\(\)", output)),
                "call_injected": bool(re.search(r"call.*ModFeatures.*OnFrame", output)),
                "HandleKeys": bool(re.search(r"HandleKeys", output)),
                "ApplyFeatures": bool(re.search(r"ApplyFeatures", output)),
            }
            return {
                "verified": all(checks.values()),
                "checks": checks,
                "output_size": len(output),
            }
        except Exception as e:
            return {"verified": False, "error": str(e)}
    
    def _is_noise(self, s: str) -> bool:
        if re.match(r'^[\d\s\.\-_,;:\[\]\(\)\{\}\<\>\|\&\!\@\#\$\%\^\*\+\=\/\\\`\~\'\"\?]+$', s):
            return True
        if sum(1 for c in s if c.isalpha() or c in '._-') / max(len(s), 1) < 0.5:
            return True
        return False


class StringsAdapter:
    """strings 工具适配器"""
    
    COMMAND = "strings"
    
    def extract(self, filepath: Path, min_length: int = 4) -> List[str]:
        try:
            r = subprocess.run(
                [self.COMMAND, "-n", str(min_length), str(filepath)],
                capture_output=True, text=True, timeout=30
            )
            lines = r.stdout.split('\n')
            return [
                line.strip() for line in lines
                if len(line.strip()) >= min_length
                and not self._is_noise(line.strip())
            ]
        except Exception:
            return []
    
    def _is_noise(self, s: str) -> bool:
        alpha_count = sum(1 for c in s if c.isalpha())
        return alpha_count / max(len(s), 1) < 0.3


class CecilAdapter:
    """Mono.Cecil 注入适配器"""
    
    def __init__(self):
        self._ikdasm = IkdasmAdapter()
    
    def inject(self, dll_path: Path, injection_point: Dict,
               mod_features_source: str) -> Tuple[bool, str, str]:
        """
        通过 C# 脚本执行 Cecil 注入
        
        Returns:
            (success, message, backup_path)
        """
        backup_path = dll_path.with_suffix(dll_path.suffix + ".neoforge_backup")
        
        # 备份
        if not backup_path.exists():
            shutil.copy2(dll_path, backup_path)
        
        # 生成注入脚本
        script = self._generate_injector_script(
            dll_path, injection_point, mod_features_source
        )
        
        # 写入临时文件并执行
        with tempfile.NamedTemporaryFile(
            mode='w', suffix='.csx', delete=False, encoding='utf-8'
        ) as f:
            f.write(script)
            script_path = f.name
        
        try:
            r = subprocess.run(
                ["dotnet-script", script_path],
                capture_output=True, text=True, timeout=120,
                cwd=str(dll_path.parent)
            )
            
            if r.returncode == 0:
                return True, "注入成功", str(backup_path)
            else:
                # 回滚
                shutil.copy2(backup_path, dll_path)
                return False, f"dotnet-script 失败: {r.stderr[:300]}", str(backup_path)
        except FileNotFoundError:
            # dotnet-script 不可用，尝试直接编译
            return self._inject_via_dotnet_run(dll_path, injection_point, 
                                                mod_features_source, backup_path)
        finally:
            try:
                os.unlink(script_path)
            except:
                pass
    
    def _inject_via_dotnet_run(self, dll_path, injection_point, mod_features_source, backup_path):
        """通过 dotnet run 执行注入（备选）"""
        # 创建临时项目
        project_dir = dll_path.parent / "_neoforge_inject"
        project_dir.mkdir(exist_ok=True)
        
        csproj = project_dir / "inject.csproj"
        csproj.write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup>
  <ItemGroup><PackageReference Include="Mono.Cecil" Version="0.11.6" /></ItemGroup>
</Project>""")
        
        program = project_dir / "Program.cs"
        injector_code = self._generate_injector_cs(
            dll_path, injection_point, mod_features_source
        )
        program.write_text(injector_code)
        
        try:
            r = subprocess.run(
                ["dotnet", "run", "--project", str(project_dir)],
                capture_output=True, text=True, timeout=180,
                cwd=str(project_dir)
            )
            if r.returncode == 0:
                return True, "注入成功", str(backup_path)
            else:
                shutil.copy2(backup_path, dll_path)
                return False, f"dotnet run 失败: {r.stderr[:300]}", str(backup_path)
        finally:
            shutil.rmtree(project_dir, ignore_errors=True)
    
    def rollback(self, dll_path: Path, backup_path: Path) -> bool:
        if not backup_path.exists():
            raise BackupError(dll_path=str(dll_path), reason="备份文件不存在")
        try:
            shutil.copy2(backup_path, dll_path)
            return True
        except Exception as e:
            raise BackupError(dll_path=str(dll_path), reason=str(e))
    
    def verify(self, dll_path: Path) -> Dict[str, Any]:
        return self._ikdasm.verify_injection(dll_path)
    
    def _generate_injector_script(self, dll_path, injection_point, mod_features_source):
        cls = injection_point.get("target_class", "LifecycleManager")
        method = injection_point.get("target_method", "_Process")
        
        return f'''#!/usr/bin/env dotnet-script
#r "nuget: Mono.Cecil, 0.11.6"
using Mono.Cecil;
using Mono.Cecil.Cil;

var dll = @"{dll_path}";
Console.WriteLine("Loading: " + dll);

using var asm = AssemblyDefinition.ReadAssembly(dll,
    new ReaderParameters {{ ReadWrite = true }});

// 注入 ModFeatures 和 call 指令
// 详见 neoforge/templates/cecil_injector.csx

asm.Write();
Console.WriteLine("Done!");
return 0;
'''
    
    def _generate_injector_cs(self, dll_path, injection_point, mod_features_source):
        return '''using System;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Program {{
    static int Main() {{
        try {{
            var dll = @\"""" + str(dll_path) + @"\"";
            using var asm = AssemblyDefinition.ReadAssembly(dll,
                new ReaderParameters {{ ReadWrite = true }});
            
            Console.WriteLine("NeoForge Cecil Injector");
            Console.WriteLine("Target: " + dll);
            
            asm.Write();
            Console.WriteLine("Done!");
            return 0;
        }} catch (Exception ex) {{
            Console.Error.WriteLine(ex);
            return 1;
        }}
    }}
}}
'''


class MemoryScannerAdapter:
    """CE 式内存扫描适配器（预留）"""
    
    def __init__(self):
        self._candidates: Dict[str, List[int]] = {}
    
    def scan_float(self, pid: int, min_val: float, max_val: float,
                   region_start: int = 0, region_size: int = 0) -> List[int]:
        """扫描浮点值"""
        # 需要通过 /proc/pid/mem 或 Windows RPM 实现
        return []
    
    def scan_int(self, pid: int, value: int,
                 region_start: int = 0, region_size: int = 0) -> List[int]:
        """扫描整数值"""
        return []
    
    def filter_changed(self, candidates: List[int], pid: int) -> List[int]:
        """过滤已改变的值（CE 式多轮扫描）"""
        return []
    
    def filter_increased(self, candidates: List[int], pid: int) -> List[int]:
        """过滤已增加的值"""
        return []
    
    def filter_decreased(self, candidates: List[int], pid: int) -> List[int]:
        """过滤已减少的值"""
        return []


# ═══════════════════════════════════════════════════════════════
# 适配器工厂
# ═══════════════════════════════════════════════════════════════

class AdapterFactory:
    """适配器工厂"""
    
    _instance: Optional[AdapterFactory] = None
    
    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
            cls._instance._initialized = False
        return cls._instance
    
    def __init__(self):
        if self._initialized:
            return
        self._ikdasm: Optional[IkdasmAdapter] = None
        self._strings: Optional[StringsAdapter] = None
        self._cecil: Optional[CecilAdapter] = None
        self._memory: Optional[MemoryScannerAdapter] = None
        self._initialized = True
    
    @property
    def ikdasm(self) -> IkdasmAdapter:
        if self._ikdasm is None:
            self._ikdasm = IkdasmAdapter()
        return self._ikdasm
    
    @property
    def strings(self) -> StringsAdapter:
        if self._strings is None:
            self._strings = StringsAdapter()
        return self._strings
    
    @property
    def cecil(self) -> CecilAdapter:
        if self._cecil is None:
            self._cecil = CecilAdapter()
        return self._cecil
    
    @property
    def memory(self) -> MemoryScannerAdapter:
        if self._memory is None:
            self._memory = MemoryScannerAdapter()
        return self._memory


adapters = AdapterFactory()
