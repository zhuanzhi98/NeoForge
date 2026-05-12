"""
Agent 3: IL织入者 (ILWeaver) — Mono.Cecil IL 织入与注入

核心能力:
- 克隆 ModFeatures 类型到游戏 DLL
- 在 LifecycleManager._Process IL_0000 插入 call
- 处理所有 IL 操作数类型（Cecil 陷阱防护）
- 自动备份 + ikdasm 验证
"""

import os
import shutil
import subprocess
from pathlib import Path
from typing import List, Dict, Optional, Tuple

from ..core.agent_base import BaseAgent, AgentResult
from ..core.context import PipelineContext, ILWeaveResult


class ILWeaver(BaseAgent):
    """
    IL 织入 Agent
    
    使用 Mono.Cecil 对 Godot .NET DLL 进行:
    1. 类型克隆 — 将 ModFeatures 嵌入游戏 DLL
    2. 方法注入 — 在 _Process 中插入 call 指令
    3. 备份恢复 — 自动备份原始 DLL
    4. IL 验证 — ikdasm 验证注入成功
    """
    
    name = "il_weaver"
    chinese_name = "IL织入者"
    description = "Cecil IL 织入，将 Mod 嵌入游戏 DLL"
    depends_on = ["decompiler"]
    
    def run(self, ctx: PipelineContext) -> AgentResult:
        if not ctx.decompile:
            return AgentResult(success=False, message="请先执行反编译")
        
        dll_path = Path(ctx.decompile.dll_path)
        if not dll_path.exists():
            return AgentResult(success=False, 
                message=f"DLL 不存在: {dll_path}")
        
        ctx.log(self.chinese_name, f"开始 IL 织入: {dll_path.name}")
        
        # 确定注入点
        injection_pt = self._find_best_injection(ctx)
        if not injection_pt:
            return AgentResult(success=False, message="未找到可用注入点")
        
        ctx.log(self.chinese_name, 
            f"注入目标: {injection_pt['class']}.{injection_pt['method']}")
        
        # 备份原始 DLL
        backup_path = self._backup(dll_path)
        ctx.log(self.chinese_name, f"备份: {backup_path}")
        
        # 执行 Cecil 注入
        result = ILWeaveResult(
            original_dll=str(dll_path),
            patched_dll=str(dll_path),
            backup_dll=str(backup_path),
        )
        
        success, message = self._inject(
            dll_path=dll_path,
            injection_pt=injection_pt,
            mod_features_source=self._get_mod_features_source(),
        )
        
        if not success:
            # 恢复备份
            shutil.copy2(backup_path, dll_path)
            return AgentResult(success=False, message=message)
        
        result.injection_count = 1
        result.injected_methods = [
            f"{injection_pt['class']}::{injection_pt['method']}",
            "ModFeatures::OnFrame",
        ]
        
        # 验证注入
        ctx.log(self.chinese_name, "验证 IL...")
        verify_ok, verify_msg = self._verify_injection(dll_path)
        result.verify_status = "passed" if verify_ok else "failed"
        result.verify_output = verify_msg
        
        if verify_ok:
            ctx.log(self.chinese_name, "✅ IL 验证通过")
        else:
            ctx.log(self.chinese_name, f"⚠️ IL 验证: {verify_msg}")
        
        ctx.il_weave = result
        ctx.log(self.chinese_name, "✅ IL 织入完成")
        
        return AgentResult(
            success=verify_ok,
            message=f"注入 {injection_pt['class']}.{injection_pt['method']} — 验证{'通过' if verify_ok else '警告'}",
            data=result
        )
    
    def _find_best_injection(self, ctx: PipelineContext) -> Optional[Dict]:
        """找到最佳注入点"""
        if ctx.decompile and ctx.decompile.injection_points:
            # 按优先级: LifecycleManager._Process 最优先
            for pt in ctx.decompile.injection_points:
                if "LifecycleManager" in pt.get("class", ""):
                    return pt
            
            # 回退: 第一个可用的
            return ctx.decompile.injection_points[0]
        
        # 默认: LifecycleManager._Process
        return {
            "class": "LifecycleManager",
            "method": "_Process",
            "args": "(float64)",
            "strategy": "cecil_prepend",
        }
    
    def _backup(self, dll_path: Path) -> Path:
        """备份原始 DLL"""
        backup = dll_path.with_suffix(dll_path.suffix + ".neoforge_backup")
        if not backup.exists():
            shutil.copy2(dll_path, backup)
        return backup
    
    def _inject(self, dll_path: Path, injection_pt: Dict, 
                mod_features_source: str) -> Tuple[bool, str]:
        """
        执行 Cecil IL 注入
        
        使用 Python 调用 dotnet 执行 Cecil 注入器。
        """
        # 生成注入器脚本
        injector_script = self._generate_injector(
            dll_path=dll_path,
            injection_pt=injection_pt,
            mod_features_source=mod_features_source,
        )
        
        injector_path = dll_path.parent / "_neoforge_injector.csx"
        with open(injector_path, 'w') as f:
            f.write(injector_script)
        
        # 执行 dotnet-script 或直接编译
        try:
            # 方案 1: 尝试 dotnet-script
            r = subprocess.run(
                ["dotnet-script", str(injector_path)],
                capture_output=True, text=True, timeout=120,
                cwd=str(dll_path.parent)
            )
            if r.returncode == 0:
                return True, "注入成功"
            else:
                return False, f"注入器执行失败: {r.stderr[:500]}"
        except FileNotFoundError:
            pass
        
        # 方案 2: 直接编译 .cs 并运行
        cs_path = dll_path.parent / "_neoforge_injector.cs"
        injector_script_cs = self._generate_injector_cs(
            dll_path=dll_path,
            injection_pt=injection_pt,
            mod_features_source=mod_features_source,
        )
        with open(cs_path, 'w') as f:
            f.write(injector_script_cs)
        
        try:
            r = subprocess.run(
                ["dotnet", "run", "--project", 
                 str(dll_path.parent / "_neoforge_injector.csproj")],
                capture_output=True, text=True, timeout=120,
                cwd=str(dll_path.parent)
            )
            if r.returncode == 0:
                return True, "注入成功"
            return False, r.stderr[:500]
        except Exception as e:
            return False, str(e)
    
    def _generate_injector(self, dll_path: Path, injection_pt: Dict,
                           mod_features_source: str) -> str:
        """生成 Cecil 注入器 C# 脚本"""
        cls = injection_pt["class"]
        method = injection_pt["method"]
        
        return f'''#!/usr/bin/env dotnet-script
#r "nuget: Mono.Cecil, 0.11.6"

using Mono.Cecil;
using Mono.Cecil.Cil;

var dllPath = @"{dll_path}";
Console.WriteLine($"Loading: {{dllPath}}");

using var asm = AssemblyDefinition.ReadAssembly(dllPath, 
    new ReaderParameters {{ ReadWrite = true }});

// 1. 克隆 ModFeatures 类型
{mod_features_source}

// 2. 找到目标方法
TypeDefinition targetType = null;
MethodDefinition targetMethod = null;

foreach (var t in asm.MainModule.Types) {{
    if (t.Name == "{cls}" || t.FullName.Contains("{cls}")) {{
        targetType = t;
        foreach (var m in t.Methods) {{
            if (m.Name == "{method}") {{
                targetMethod = m;
                break;
            }}
        }}
        break;
    }}
}}

if (targetMethod == null) {{
    Console.Error.WriteLine($"ERROR: 找不到 {{cls}}.{{method}}");
    return 1;
}}

Console.WriteLine($"Found: {{targetType.FullName}}.{{targetMethod.Name}}");

// 3. 在方法体第一条指令前插入 call ModFeatures.OnFrame()
var il = targetMethod.Body.GetILProcessor();
var modFeatures = asm.MainModule.Types.FirstOrDefault(t => t.Name == "ModFeatures");
var onFrame = modFeatures?.Methods.FirstOrDefault(m => m.Name == "OnFrame");

if (onFrame == null) {{
    Console.Error.WriteLine("ERROR: ModFeatures.OnFrame not found after clone");
    return 1;
}}

var first = targetMethod.Body.Instructions[0];
il.InsertBefore(first, Instruction.Create(OpCodes.Call, 
    asm.MainModule.ImportReference(onFrame)));

Console.WriteLine("Injected: call ModFeatures.OnFrame() at IL_0000");

// 4. 保存
asm.Write();
Console.WriteLine("Done!");
return 0;
'''
    
    def _generate_injector_cs(self, dll_path: Path, injection_pt: Dict,
                               mod_features_source: str) -> str:
        """生成独立的 .cs 注入器文件"""
        return self._generate_injector(dll_path, injection_pt, mod_features_source)
    
    def _get_mod_features_source(self) -> str:
        """获取 ModFeatures 类型的 Cecil 克隆代码"""
        # 从模板加载
        template_path = Path(__file__).parent.parent / "templates" / "mod_features_cecil.cs"
        if template_path.exists():
            return template_path.read_text()
        
        # 内置模板
        return '''
// Clone ModFeatures type into the assembly
var srcModule = ModuleDefinition.ReadModule(typeof(ModFeaturesTemplate).Assembly.Location);
var srcType = srcModule.Types.First(t => t.Name == "ModFeaturesTemplate");

// Create the type in target module
var modFeatures = new TypeDefinition(
    "", "ModFeatures",
    TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed,
    asm.MainModule.TypeSystem.Object
);
asm.MainModule.Types.Add(modFeatures);

// Clone fields
foreach (var field in srcType.Fields) {
    var newField = new FieldDefinition(field.Name, field.Attributes,
        asm.MainModule.ImportReference(field.FieldType));
    modFeatures.Fields.Add(newField);
}

// Clone methods
foreach (var method in srcType.Methods) {
    if (method.IsConstructor) continue;
    var newMethod = new MethodDefinition(method.Name, method.Attributes,
        asm.MainModule.ImportReference(method.ReturnType));
    
    foreach (var param in method.Parameters) {
        newMethod.Parameters.Add(new ParameterDefinition(
            asm.MainModule.ImportReference(param.ParameterType)));
    }
    
    // Clone IL body
    if (method.HasBody) {
        newMethod.Body = new MethodBody(newMethod);
        var map = new Dictionary<Instruction, Instruction>();
        
        foreach (var inst in method.Body.Instructions) {
            var newInst = CloneInstruction(inst, asm.MainModule, map);
            newMethod.Body.Instructions.Add(newInst);
            if (inst != null) map[inst] = newInst;
        }
        
        // Remap branch targets
        foreach (var inst in newMethod.Body.Instructions) {
            if (inst.Operand is Instruction oldTarget && map.ContainsKey(oldTarget)) {
                inst.Operand = map[oldTarget];
            }
        }
    }
    
    modFeatures.Methods.Add(newMethod);
}
'''
    
    def _verify_injection(self, dll_path: Path) -> Tuple[bool, str]:
        """用 ikdasm 验证注入是否成功"""
        try:
            r = subprocess.run(
                ["ikdasm", str(dll_path)],
                capture_output=True, text=True, timeout=30
            )
            output = r.stdout
            
            checks = [
                ("ModFeatures", "ModFeatures 类型"),
                ("OnFrame", "OnFrame 方法"),
                ("call.*ModFeatures.*OnFrame", "_Process 中的 call"),
            ]
            
            results = []
            all_pass = True
            for pattern, name in checks:
                found = bool(re.search(pattern, output))
                results.append(f"{'✅' if found else '❌'} {name}")
                if not found:
                    all_pass = False
            
            return all_pass, " | ".join(results)
        except Exception as e:
            return False, str(e)


# Cecil 指令克隆辅助（C# 版，嵌入到注入器脚本中使用）
# Python 层通过生成 C# 脚本间接使用 Cecil，不直接操作 IL 指令
# 参考: godot-game-modding skill → templates/cecil-injector/
import re
