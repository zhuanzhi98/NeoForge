#!/usr/bin/env python3
"""
NeoForge CLI — AI 驱动的 Godot .NET / Unity IL2CPP 游戏 Mod 工厂

用法:
    python -m neoforge scan <游戏目录>      # 引擎识别
    python -m neoforge analyze <DLL路径>    # DLL 分析
    python -m neoforge inject <DLL路径>     # IL 注入
    python -m neoforge build <游戏名>       # 构建 Mod
    python -m neoforge verify <DLL路径>     # 验证注入
    python -m neoforge deploy <游戏>        # 部署 Mod
    python -m neoforge run <游戏目录>       # 完整流水线
    python -m neoforge list                 # 列出游戏
    python -m neoforge status <游戏名>      # 游戏状态
    python -m neoforge config               # 配置管理
    python -m neoforge migrate              # 数据库迁移
    python -m neoforge health               # 健康检查
    python -m neoforge metrics              # 指标输出
"""

import sys
from .presentation.cli.commands import main

if __name__ == "__main__":
    sys.exit(main())
