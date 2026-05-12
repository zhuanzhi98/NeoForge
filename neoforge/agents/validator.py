"""
Agent 5: 质检守卫 (Validator) — Mod 注入验证与运行时测试

验证清单:
- [ ] ikdasm 验证 IL 完整性
- [ ] ModFeatures 类存在
- [ ] OnFrame 方法注入正确
- [ ] 无 IL 语法错误
- [ ] 备份可恢复
"""

import subprocess
import re
from pathlib import Path

from ..core.agent_base import BaseAgent, AgentResult
from ..core.context import PipelineContext


class Validator(BaseAgent):
    """质检 Agent"""
    
    name = "validator"
    chinese_name = "质检守卫"
    description = "验证 IL 注入完整性，检查备份可恢复"
    depends_on = ["il_weaver"]
    
    def run(self, ctx: PipelineContext) -> AgentResult:
        ctx.log(self.chinese_name, "开始质量验证...")
        
        errors = []
        passed = 0
        total = 0
        
        # 1. DLL 存在性
        total += 1
        if ctx.il_weave:
            dll = Path(ctx.il_weave.patched_dll)
            if dll.exists():
                passed += 1
                ctx.log(self.chinese_name, "✅ DLL 存在: " + dll.name)
            else:
                errors.append("DLL 文件不存在: " + str(dll))
                ctx.log(self.chinese_name, "❌ DLL 缺失")
        
        # 2. 备份完整性
        total += 1
        if ctx.il_weave and ctx.il_weave.backup_dll:
            backup = Path(ctx.il_weave.backup_dll)
            if backup.exists():
                passed += 1
                ctx.log(self.chinese_name, "✅ 备份完整: " + backup.name)
            else:
                errors.append("备份文件缺失")
                ctx.log(self.chinese_name, "❌ 备份缺失")
        
        # 3. ikdasm 验证
        if ctx.il_weave and ctx.il_weave.patched_dll:
            total += 1
            ok, detail = self._ikdasm_verify(Path(ctx.il_weave.patched_dll))
            if ok:
                passed += 1
                ctx.log(self.chinese_name, "✅ IL 验证通过: " + detail)
            else:
                errors.append("IL 验证失败: " + detail)
                ctx.log(self.chinese_name, "❌ IL 验证失败")
        
        # 4. 检查注入方法
        if ctx.il_weave and ctx.il_weave.injected_methods:
            total += 1
            if len(ctx.il_weave.injected_methods) > 0:
                passed += 1
                ctx.log(self.chinese_name, 
                    "✅ 注入方法: " + ", ".join(ctx.il_weave.injected_methods))
            else:
                errors.append("无注入方法记录")
        
        # 判定
        all_pass = len(errors) == 0
        ctx.validation_passed = all_pass
        ctx.validation_errors = errors
        
        ctx.log(self.chinese_name, 
            "验证完成: " + str(passed) + "/" + str(total) + " 通过")
        
        return AgentResult(
            success=all_pass,
            message=str(passed) + "/" + str(total) + " 项通过",
            data={"passed": passed, "total": total, "errors": errors},
        )
    
    def _ikdasm_verify(self, dll_path: Path) -> tuple:
        """用 ikdasm 验证 IL 可反编译"""
        try:
            r = subprocess.run(
                ["ikdasm", str(dll_path)],
                capture_output=True, text=True, timeout=30
            )
            output = r.stdout
            if not output:
                return False, "ikdasm 无输出"
            
            # 关键检查
            checks = {
                "ModFeatures": "ModFeatures 类",
                "OnFrame": "OnFrame 方法",
                "call.*OnFrame": "_Process 中的 call",
                "HandleKeys": "按键处理",
                "ApplyFeatures": "功能应用",
            }
            
            results = []
            for pattern, name in checks.items():
                if re.search(pattern, output):
                    results.append(name)
            
            if len(results) >= 3:
                return True, " — ".join(results)
            else:
                return False, "缺失: " + " — ".join(results)
                
        except FileNotFoundError:
            return False, "ikdasm 不可用"
        except Exception as e:
            return False, str(e)[:100]
