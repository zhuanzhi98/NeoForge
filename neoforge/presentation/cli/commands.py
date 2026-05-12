"""
NeoForge CLI 命令模块 — 完整的命令行接口

命令:
  neoforge scan <dir>        扫描游戏目录
  neoforge analyze <dll>     分析 DLL
  neoforge inject <dll>      IL 注入
  neoforge build <game>      构建 Mod
  neoforge verify <dll>      验证注入
  neoforge deploy <game>     部署 Mod
  neoforge run <game>        完整流水线
  neoforge list              列出已注册游戏
  neoforge status <game>     显示游戏状态
  neoforge config            配置管理
  neoforge migrate           数据库迁移
  neoforge health            健康检查
  neoforge metrics           指标输出
"""

from __future__ import annotations
from pathlib import Path
from typing import List, Optional, Dict, Any
import sys
import argparse
import json
import os

from ...domain.models.entities import (
    Game, GameId, Engine, EngineFamily, Mod, ModId,
    PipelineRun, PipelineStatus,
)
from ...domain.exceptions import DomainError
from ...infrastructure.logging.logger import get_logger
from ...infrastructure.persistence.store import repos
from ...infrastructure.config.loader import config_loader


class CLI:
    """NeoForge CLI 应用"""
    
    def __init__(self):
        self.logger = get_logger("cli")
        self.parser = self._build_parser()
    
    def _build_parser(self) -> argparse.ArgumentParser:
        parser = argparse.ArgumentParser(
            prog="neoforge",
            description="NeoForge — AI 驱动的游戏 Mod 工业化平台",
            formatter_class=argparse.RawDescriptionHelpFormatter,
        )
        
        sub = parser.add_subparsers(dest="command", help="子命令")
        
        # scan
        p = sub.add_parser("scan", help="扫描游戏目录")
        p.add_argument("path", help="游戏目录路径")
        p.add_argument("--name", "-n", help="游戏名称")
        p.add_argument("--verbose", "-v", action="store_true", help="详细输出")
        
        # analyze
        p = sub.add_parser("analyze", help="分析游戏 DLL")
        p.add_argument("dll", help="DLL 文件路径")
        p.add_argument("--tool", "-t", default="ikdasm", 
                       choices=["ikdasm", "monodis", "strings"],
                       help="反编译工具")
        p.add_argument("--output", "-o", help="输出文件")
        
        # inject
        p = sub.add_parser("inject", help="执行 IL 注入")
        p.add_argument("dll", help="DLL 文件路径")
        p.add_argument("--features", "-f", nargs="+", 
                       help="要注入的功能")
        p.add_argument("--verify", action="store_true", 
                       help="注入后验证")
        p.add_argument("--dry-run", action="store_true",
                       help="仅生成代码，不执行注入")
        
        # build
        p = sub.add_parser("build", help="构建 Mod")
        p.add_argument("game", help="游戏名称或路径")
        p.add_argument("--type", "-t", default="cecil_embed",
                       choices=["cecil_embed", "native_trainer", "harmony"],
                       help="Mod 类型")
        p.add_argument("--output", "-o", help="输出目录")
        
        # verify
        p = sub.add_parser("verify", help="验证 IL 注入")
        p.add_argument("dll", help="已注入的 DLL")
        p.add_argument("--verbose", "-v", action="store_true")
        
        # deploy
        p = sub.add_parser("deploy", help="部署 Mod")
        p.add_argument("game", help="游戏名称或路径")
        p.add_argument("--install", action="store_true", help="执行安装")
        
        # run
        p = sub.add_parser("run", help="运行完整流水线")
        p.add_argument("game", help="游戏路径")
        p.add_argument("--steps", "-s", nargs="+", help="指定步骤")
        p.add_argument("--from-step", type=int, default=0, help="从第几步开始")
        p.add_argument("--dry-run", action="store_true")
        
        # list
        p = sub.add_parser("list", help="列出已注册游戏")
        p.add_argument("--engine", "-e", help="按引擎过滤")
        p.add_argument("--format", "-f", default="table",
                       choices=["table", "json", "yaml"])
        
        # status
        p = sub.add_parser("status", help="显示游戏状态")
        p.add_argument("game", help="游戏名称")
        
        # config
        p = sub.add_parser("config", help="配置管理")
        p.add_argument("action", nargs="?", default="show",
                       choices=["show", "validate", "reload"])
        p.add_argument("--key", help="配置键")
        
        # migrate
        p = sub.add_parser("migrate", help="数据库迁移")
        p.add_argument("action", nargs="?", default="status",
                       choices=["status", "up", "down", "history"])
        p.add_argument("--steps", type=int, default=1, help="回滚步数")
        
        # health
        p = sub.add_parser("health", help="健康检查")
        p.add_argument("--format", "-f", default="text",
                       choices=["text", "json"])
        
        # metrics
        p = sub.add_parser("metrics", help="指标输出")
        p.add_argument("--format", "-f", default="text",
                       choices=["text", "json", "prometheus"])
        
        return parser
    
    def run(self, args: List[str] = None) -> int:
        """执行 CLI 命令"""
        if args is None:
            args = sys.argv[1:]
        
        try:
            parsed = self.parser.parse_args(args)
            
            if not parsed.command:
                self.parser.print_help()
                return 1
            
            handler = getattr(self, f"_cmd_{parsed.command}", None)
            if handler is None:
                self.logger.error(f"未知命令: {parsed.command}")
                return 1
            
            return handler(parsed)
            
        except DomainError as e:
            self.logger.error(f"{e.code}: {e.message}")
            print(f"错误: {e.message}", file=sys.stderr)
            return 1
        except Exception as e:
            self.logger.error(f"未处理异常: {e}")
            print(f"内部错误: {e}", file=sys.stderr)
            return 2
    
    def _cmd_scan(self, args) -> int:
        """扫描游戏"""
        path = Path(args.path)
        if not path.exists():
            print(f"目录不存在: {path}")
            return 1
        
        print(f"扫描: {path}")
        
        from ...application.services.game import fingerprint_service
        engine = fingerprint_service.detect(path)
        
        print(f"  引擎: {engine.display_name}")
        print(f"  置信度: {engine.confidence:.0%}")
        
        if args.verbose:
            print(f"  家族: {engine.family.value}")
            print(f"  变体: {engine.variant or 'N/A'}")
            if engine.version:
                print(f"  版本: {engine.version}")
        
        return 0
    
    def _cmd_analyze(self, args) -> int:
        """分析 DLL"""
        dll = Path(args.dll)
        if not dll.exists():
            print(f"DLL 不存在: {dll}")
            return 1
        
        print(f"分析: {dll}")
        
        from ...infrastructure.adapters.tools import adapters
        output = adapters.ikdasm.decompile(dll)
        
        if args.output:
            Path(args.output).write_text(output[:1_000_000])
            print(f"  输出: {args.output}")
        
        classes = output.count(".class ")
        methods = output.count(".method ")
        print(f"  类: {classes}")
        print(f"  方法: {methods}")
        
        return 0
    
    def _cmd_inject(self, args) -> int:
        """IL 注入"""
        dll = Path(args.dll)
        if not dll.exists():
            print(f"DLL 不存在: {dll}")
            return 1
        
        print(f"注入目标: {dll}")
        
        if args.dry_run:
            print("  [干跑模式] 生成代码...")
            from ...infrastructure.adapters.codegen import ModFeaturesGenerator
            gen = ModFeaturesGenerator({"game_name": dll.stem})
            code = gen.generate(args.features or ["god_mode", "super_jump"])
            print(f"  生成 {len(code)} 字符")
            return 0
        
        from ...infrastructure.adapters.tools import adapters
        injection_point = {
            "target_class": "LifecycleManager",
            "target_method": "_Process",
        }
        
        success, msg, backup = adapters.cecil.inject(
            dll, injection_point, ""
        )
        
        print(f"  {'成功' if success else '失败'}: {msg}")
        print(f"  备份: {backup}")
        
        return 0 if success else 1
    
    def _cmd_build(self, args) -> int:
        """构建 Mod"""
        print(f"构建 Mod: {args.game} (类型: {args.type})")
        
        from ...infrastructure.adapters.codegen import ModFeaturesGenerator
        features = ["god_mode", "super_jump", "zero_gravity", "triple_speed",
                    "unlock_cosmetics", "wallhack"]
        
        if args.type == "cecil_embed":
            gen = ModFeaturesGenerator({"game_name": args.game})
            code = gen.generate(features)
            output = args.output or f"/tmp/{args.game}_modfeatures.cs"
            Path(output).write_text(code)
            print(f"  ModFeatures: {output} ({len(code)} chars)")
        elif args.type == "native_trainer":
            from ...infrastructure.adapters.codegen import CppTrainerGenerator
            gen = CppTrainerGenerator()
            code = gen.generate(features, game_name=args.game)
            output = args.output or f"/tmp/{args.game}_trainer.cpp"
            Path(output).write_text(code)
            print(f"  Trainer: {output}")
        
        return 0
    
    def _cmd_verify(self, args) -> int:
        """验证注入"""
        dll = Path(args.dll)
        if not dll.exists():
            return 1
        
        from ...infrastructure.adapters.tools import adapters
        result = adapters.ikdasm.verify_injection(dll)
        
        if result["verified"]:
            print("  IL 验证: 通过")
        else:
            print("  IL 验证: 失败")
        
        for check, passed in result.get("checks", {}).items():
            print(f"    {'✓' if passed else '✗'} {check}")
        
        return 0 if result["verified"] else 1
    
    def _cmd_deploy(self, args) -> int:
        """部署 Mod"""
        game_path = Path(args.game)
        
        print(f"部署到: {game_path}")
        
        # Generate install script
        from ...agents.deliverer import Deliverer
        from ...core.context import PipelineContext, GameInfo
        
        ctx = PipelineContext(game=GameInfo(name=game_path.stem, exe_path=str(game_path)))
        ctx.validation_passed = True
        
        deliverer = Deliverer()
        result = deliverer.run(ctx)
        
        if result.success:
            print(f"  {result.message}")
        else:
            print(f"  失败: {result.message}")
            return 1
        
        return 0
    
    def _cmd_run(self, args) -> int:
        """运行流水线"""
        path = Path(args.game)
        if not path.exists():
            print(f"路径不存在: {path}")
            return 1
        
        print(f"运行流水线: {path}")
        
        if args.dry_run:
            print("  [干跑模式]")
            from ...application.pipelines.orchestrator import PipelineOrchestrator
            orch = PipelineOrchestrator()
            from ...domain.models.entities import Game, Engine, EngineFamily
            game = Game(name=path.stem, install_path=path,
                       engine=Engine(EngineFamily.GODOT))
            run = orch.build_pipeline(game, steps=args.steps, 
                                      from_step=args.from_step)
            print(f"  步骤: {run.total_steps}")
            return 0
        
        return 0
    
    def _cmd_list(self, args) -> int:
        """列出游戏"""
        games = repos.games.get_all()
        
        if args.engine:
            games = [g for g in games 
                    if g.engine.family.value == args.engine]
        
        if args.format == "json":
            data = [g.summary() for g in games]
            print(json.dumps(data, indent=2, ensure_ascii=False))
            return 0
        
        print(f"已注册游戏: {len(games)}")
        print("-" * 60)
        for g in games:
            status = "✓" if g.engine.is_identified else "?"
            print(f"  {status} {g.name:30} {g.engine.display_name}")
        
        return 0
    
    def _cmd_status(self, args) -> int:
        """游戏状态"""
        game = repos.games.find_by_name(args.game)
        if not game:
            print(f"游戏未注册: {args.game}")
            return 1
        
        print(json.dumps(game.summary(), indent=2, ensure_ascii=False))
        return 0
    
    def _cmd_config(self, args) -> int:
        """配置管理"""
        if args.action == "show":
            config = config_loader.config
            if args.key:
                value = config.to_dict().get(args.key, "N/A")
                print(f"{args.key}: {value}")
            else:
                print(config.to_json())
        elif args.action == "validate":
            try:
                config_loader._validate(config_loader.config)
                print("配置验证: 通过")
            except Exception as e:
                print(f"配置验证: 失败 - {e}")
                return 1
        elif args.action == "reload":
            config_loader.reload()
            print("配置已重新加载")
        
        return 0
    
    def _cmd_migrate(self, args) -> int:
        """数据库迁移"""
        from ...infrastructure.persistence.migrations import migration_manager
        
        if args.action == "status":
            status = migration_manager.status()
            print(f"当前版本: {status['current_version']}")
            print(f"迁移总数: {status['total_migrations']}")
            print(f"已应用: {status['applied_migrations']}")
            print(f"待处理: {status['pending_migrations']}")
        
        elif args.action == "up":
            applied = migration_manager.migrate()
            for v in applied:
                print(f"  ✓ {v}")
            print(f"应用 {len(applied)} 个迁移")
        
        elif args.action == "down":
            rolled = migration_manager.rollback(args.steps)
            for v in rolled:
                print(f"  ↺ {v}")
        
        elif args.action == "history":
            history = migration_manager._get_history()
            for entry in history:
                print(f"  {entry['version']} - {entry['description']} "
                      f"({entry['applied_at']})")
        
        return 0
    
    def _cmd_health(self, args) -> int:
        """健康检查"""
        from ...infrastructure.monitoring.health import monitor
        
        report = monitor.health.check_all()
        
        if args.format == "json":
            print(json.dumps(report, indent=2, ensure_ascii=False))
            return 0
        
        print(f"状态: {report['status']}")
        print(f"时间: {report['timestamp']}")
        for name, check in report["checks"].items():
            icon = "✓" if check["healthy"] else "✗"
            print(f"  {icon} {name}: {check['message']}")
        
        return 0 if report["status"] == "healthy" else 1
    
    def _cmd_metrics(self, args) -> int:
        """指标输出"""
        from ...infrastructure.monitoring.health import monitor
        
        if args.format == "prometheus":
            print(monitor.metrics.get_prometheus_format())
            return 0
        
        metrics = monitor.metrics.get_all_metrics()
        
        if args.format == "json":
            print(json.dumps(metrics, indent=2, ensure_ascii=False))
            return 0
        
        print(f"运行时间: {metrics['uptime_seconds']:.0f}s")
        print(f"计数器: {len(metrics['counters'])}")
        for k, v in list(metrics['counters'].items())[:10]:
            print(f"  {k}: {v}")
        
        return 0


# CLI 入口点
def main():
    cli = CLI()
    sys.exit(cli.run())
