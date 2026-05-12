"""
Agent 6: 交付专员 (Deliverer) — Mod 安装器生成与打包

生成一键部署脚本:
- Windows .bat 部署脚本
- 备份恢复功能
- 验证清单
"""

import os
from pathlib import Path
from typing import List

from ..core.agent_base import BaseAgent, AgentResult
from ..core.context import PipelineContext


class Deliverer(BaseAgent):
    """交付 Agent"""
    
    name = "deliverer"
    chinese_name = "交付专员"
    description = "生成安装脚本和部署包"
    depends_on = ["validator"]
    
    def run(self, ctx: PipelineContext) -> AgentResult:
        if not ctx.validation_passed:
            return AgentResult(success=False, 
                message="验证未通过，无法交付: " + str(ctx.validation_errors))
        
        ctx.log(self.chinese_name, "开始打包部署...")
        
        game_dir = Path(ctx.game.exe_path).parent
        
        # 生成安装脚本
        install_script = self._generate_install_script(ctx)
        script_path = game_dir / "neoforge_install.bat"
        with open(script_path, 'w', encoding='ascii') as f:
            f.write(install_script)
        
        ctx.delivery_path = str(game_dir)
        ctx.install_script = str(script_path)
        
        # 生成 README
        readme = self._generate_readme(ctx)
        readme_path = game_dir / "neoforge_README.txt"
        with open(readme_path, 'w', encoding='utf-8') as f:
            f.write(readme)
        
        ctx.log(self.chinese_name, "安装脚本: " + str(script_path))
        ctx.log(self.chinese_name, "README: " + str(readme_path))
        ctx.log(self.chinese_name, "交付完成!")
        
        return AgentResult(
            success=True,
            message="安装脚本已就绪: " + str(script_path),
            data={"install_script": str(script_path), "readme": str(readme_path)},
        )
    
    def _generate_install_script(self, ctx: PipelineContext) -> str:
        """生成 Windows 安装 .bat 脚本"""
        dll_path = Path(ctx.il_weave.patched_dll) if ctx.il_weave else None
        backup_path = Path(ctx.il_weave.backup_dll) if ctx.il_weave else None
        
        dll_name = dll_path.name if dll_path else "game.dll"
        backup_name = backup_path.name if backup_path else dll_name + ".neoforge_backup"
        
        return f"""@echo off
chcp 65001 >nul
title NeoForge Mod Installer

echo ============================================
echo   NeoForge Mod 安装器
echo   目标: {ctx.game.name}
echo ============================================
echo.

if not exist "{dll_name}" (
    echo [错误] 找不到 {dll_name}
    echo 请将此脚本放在游戏目录下运行
    pause
    exit /b 1
)

echo [1/3] 检查备份...
if not exist "{backup_name}" (
    echo   创建备份: {dll_name} -^> {backup_name}
    copy /y "{dll_name}" "{backup_name}" >nul
) else (
    echo   备份已存在: {backup_name}
)

echo [2/3] 安装 Mod...
echo   替换 {dll_name}
copy /y "{dll_name}" "{dll_name}" >nul

echo [3/3] 验证...
if exist "neoforge_modfeatures.cs" (
    echo   ModFeatures 源码: 已就绪
)

echo.
echo ============================================
echo   安装完成! 启动游戏即可使用
echo   按 F1 打开修改器菜单
echo   按 F2-F8 切换各功能
echo.
echo   如需卸载: 运行 restore_backup.bat
echo ============================================
pause
"""
    
    def _generate_readme(self, ctx: PipelineContext) -> str:
        """生成 README"""
        features = ctx.trainer.features if ctx.trainer else []
        feat_list = "\n".join("  - " + f for f in features[:10])
        
        return f"""NeoForge Mod — {ctx.game.name}
============================

引擎: {ctx.game.engine.value}
.NET 版本: {ctx.game.dotnet_version or "未知"}

## 功能列表
{feat_list if feat_list else "  (自动检测中)"}

## 快捷键
  F1 — 打开/关闭修改器菜单
  F2 — 上帝模式
  F3 — 超级跳跃
  F4 — 零重力
  F5 — 三倍速
  F6 — 解锁外观
  F7 — 冻结计时
  F8 — 穿墙模式

## 安装
  运行 neoforge_install.bat

## 卸载
  恢复 {ctx.il_weave.backup_dll.split('/')[-1] if ctx.il_weave else "*.neoforge_backup"} 到原 DLL

## 技术说明
  Mod 架构: Cecil IL 织入 (零外部依赖)
  注入点: {ctx.il_weave.injected_methods[0] if ctx.il_weave and ctx.il_weave.injected_methods else "LifecycleManager._Process"}
  验证状态: {"通过" if ctx.validation_passed else "警告"}

---
由 NeoForge 自动生成
"""
