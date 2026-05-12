"""
NeoForge 集成测试

跨模块集成测试，验证:
- 引擎识别 → 反编译 → 注入完整流程
- 配置加载与验证
- 持久化 CRUD 操作
- 事件总线发布/订阅
- 迁移系统
- 序列化/反序列化
- Pipeline 编排
"""

import unittest
import tempfile
import os
import json
import shutil
import sys
from pathlib import Path
from datetime import datetime
from unittest.mock import Mock, patch, MagicMock

sys.path.insert(0, str(Path(__file__).parent.parent))

from neoforge.domain.models.entities import (
    GameId, ModId, PipelineId,
    EngineFamily, EngineVersion, DotNetVersion,
    ModFeature, InjectionPoint, Engine, Game, Mod,
    PipelineStatus, StepStatus, PipelineStep, PipelineRun,
)
from neoforge.domain.exceptions import (
    DomainError, GameNotFoundError, PipelineStepFailedError,
)
from neoforge.domain.events import EventBus, EngineDetectedEvent, PipelineCompletedEvent
from neoforge.domain.services import GameRepository


class TestGameLifecycle(unittest.TestCase):
    """游戏完整生命周期测试"""
    
    def setUp(self):
        self.tmpdir = tempfile.mkdtemp()
        self.game_path = Path(self.tmpdir) / "TestGame"
        self.game_path.mkdir()
    
    def tearDown(self):
        shutil.rmtree(self.tmpdir, ignore_errors=True)
    
    def test_create_game(self):
        g = Game(name="TestGame", install_path=self.game_path)
        self.assertEqual(g.name, "TestGame")
        self.assertEqual(g.install_path, self.game_path)
    
    def test_add_remove_features(self):
        g = Game(name="Test")
        g.add_feature(ModFeature(name="上帝模式", key="god_mode", hotkey="F2"))
        g.add_feature(ModFeature(name="零重力", key="zero_gravity"))
        
        self.assertEqual(g.feature_count, 2)
        self.assertTrue(g.has_feature("god_mode"))
        
        g.remove_feature("god_mode")
        self.assertFalse(g.has_feature("god_mode"))
    
    def test_injection_points(self):
        g = Game(name="Test")
        points = [
            InjectionPoint(
                target_class="LifecycleManager",
                target_method="_Process",
                strategy="cecil_prepend",
                priority=100,
            ),
            InjectionPoint(
                target_class="Player",
                target_method="_Ready",
                strategy="cecil_prepend",
                priority=70,
            ),
        ]
        
        for p in points:
            g.add_injection_point(p)
        
        self.assertEqual(len(g.injection_points), 2)


class TestModLifecycle(unittest.TestCase):
    """Mod 生命周期测试"""
    
    def test_create_mod(self):
        m = Mod(name="TestMod", version="1.0.0")
        self.assertEqual(m.name, "TestMod")
        self.assertEqual(m.build_status, "pending")
    
    def test_mod_with_features(self):
        m = Mod(name="Trainer")
        m.features = [
            ModFeature(name="上帝模式", key="god", hotkey="F2"),
            ModFeature(name="零重力", key="grav", hotkey="F4"),
        ]
        self.assertEqual(len(m.features), 2)
    
    def test_mod_status_transitions(self):
        m = Mod(name="Test")
        m.build_status = "building"
        self.assertEqual(m.build_status, "building")
        m.build_status = "built"
        self.assertEqual(m.build_status, "built")
        m.verify_status = "passed"
        self.assertEqual(m.verify_status, "passed")


class TestPipelineLifecycle(unittest.TestCase):
    """Pipeline 生命周期测试"""
    
    def test_full_pipeline(self):
        run = PipelineRun(game_name="TestGame")
        run.add_step("引擎识别", "fingerprinter")
        run.add_step("IL反编译", "decompiler")
        run.add_step("IL织入", "il_weaver")
        run.add_step("代码生成", "codegen")
        run.add_step("质检", "validator")
        run.add_step("交付", "deliverer")
        
        self.assertEqual(run.total_steps, 6)
        self.assertEqual(run.status, PipelineStatus.PENDING)
        
        # Simulate execution
        run.status = PipelineStatus.RUNNING
        for step in run.steps:
            step.start()
            step.complete("OK")
            run.completed_steps += 1
        
        run.status = PipelineStatus.COMPLETED
        self.assertEqual(run.progress_pct, 100.0)
    
    def test_pipeline_failure(self):
        run = PipelineRun(game_name="TestGame")
        run.add_step("S1", "a1")
        run.add_step("S2", "a2")
        
        run.steps[0].start()
        run.steps[0].fail("错误")
        run.status = PipelineStatus.FAILED
        
        self.assertEqual(run.status, PipelineStatus.FAILED)
        self.assertEqual(run.steps[0].status, StepStatus.FAILED)
    
    def test_pipeline_logs(self):
        run = PipelineRun(game_name="Test")
        run.log("agent1", "Starting scan")
        run.log("agent1", "Engine detected")
        run.log("agent2", "Injection complete")
        
        self.assertEqual(len(run.logs), 3)
        self.assertIn("agent1", run.logs[0])
    
    def test_pipeline_to_dict(self):
        run = PipelineRun(game_name="TestGame")
        run.add_step("引擎", "fingerprinter")
        d = run.to_dict()
        
        self.assertEqual(d["game"], "TestGame")
        self.assertEqual(len(d["steps"]), 1)


class TestEventSystem(unittest.TestCase):
    """事件系统集成测试"""
    
    def setUp(self):
        self.bus = EventBus()
        self.events = []
    
    def test_chain_of_events(self):
        """测试事件链"""
        order = []
        
        def on_engine(e):
            order.append("engine")
        
        def on_pipeline(e):
            order.append("pipeline")
        
        self.bus.subscribe(EngineDetectedEvent, on_engine)
        self.bus.subscribe(PipelineCompletedEvent, on_pipeline)
        
        self.bus.publish(EngineDetectedEvent(source="test", engine_family="godot"))
        self.bus.publish(PipelineCompletedEvent(source="test", steps_completed=6))
        
        self.assertEqual(order, ["engine", "pipeline"])
    
    def test_priority_ordering(self):
        from neoforge.domain.events import EventPriority
        
        order = []
        
        def low(e): order.append("low")
        def high(e): order.append("high")
        def normal(e): order.append("normal")
        
        self.bus.subscribe(EngineDetectedEvent, low, EventPriority.LOW)
        self.bus.subscribe(EngineDetectedEvent, high, EventPriority.HIGH)
        self.bus.subscribe(EngineDetectedEvent, normal, EventPriority.NORMAL)
        
        self.bus.publish(EngineDetectedEvent(source="test"))
        
        # HIGH should be first, LOW last
        self.assertEqual(order[0], "high")
        self.assertEqual(order[-1], "low")


class TestSerialization(unittest.TestCase):
    """序列化测试"""
    
    def test_game_serialization(self):
        from neoforge.infrastructure.persistence.serializers import game_serializer
        
        g = Game(name="TestGame")
        g.add_feature(ModFeature(name="God", key="god"))
        
        json_str = game_serializer.serialize_game(g)
        self.assertIsInstance(json_str, str)
        self.assertIn("TestGame", json_str)
    
    def test_datetime_encoding(self):
        from neoforge.infrastructure.persistence.serializers import DateTimeEncoder
        
        now = datetime.utcnow()
        encoded = json.dumps({"time": now}, cls=DateTimeEncoder)
        self.assertIn("datetime", encoded)
    
    def test_schema_migration(self):
        from neoforge.infrastructure.persistence.serializers import SchemaVersion
        
        data = {"name": "test"}
        migrated = SchemaVersion.migrate(data, "1.0.0")
        self.assertIn("_schema_version", migrated)


class TestMigration(unittest.TestCase):
    """数据库迁移测试"""
    
    def setUp(self):
        self.tmpdir = tempfile.mkdtemp()
    
    def tearDown(self):
        shutil.rmtree(self.tmpdir, ignore_errors=True)
    
    def test_migration_status(self):
        from neoforge.infrastructure.persistence.migrations import (
            MigrationManager, setup_default_migrations
        )
        
        mgr = MigrationManager(self.tmpdir)
        setup_default_migrations(mgr)
        
        status = mgr.status()
        self.assertEqual(status["current_version"], "0.0.0")
        self.assertGreater(status["pending_migrations"], 0)


class TestConfigLoading(unittest.TestCase):
    """配置加载测试"""
    
    def test_default_config(self):
        from neoforge.infrastructure.config.loader import NeoForgeConfig, ConfigLoader
        
        config = NeoForgeConfig()
        self.assertEqual(config.version, "1.0.0")
        self.assertEqual(config.cecil.delay_frames, 120)
        self.assertEqual(config.api.port, 8002)
    
    def test_environment_override(self):
        from neoforge.infrastructure.config.loader import ConfigLoader, NeoForgeConfig
        
        with patch.dict(os.environ, {"NEOFORGE_ENV": "testing"}):
            loader = ConfigLoader(config_path="/nonexistent.yaml")
            config = loader.load()
            self.assertEqual(config.environment, "testing")


class TestFingerprintMatching(unittest.TestCase):
    """引擎指纹匹配测试"""
    
    def setUp(self):
        self.tmpdir = tempfile.mkdtemp()
    
    def tearDown(self):
        shutil.rmtree(self.tmpdir, ignore_errors=True)
    
    def test_godot_fingerprint(self):
        (Path(self.tmpdir) / "GodotSharp.dll").touch()
        
        from neoforge.infrastructure.adapters.fingerprints import FingerprintMatcher
        matcher = FingerprintMatcher()
        result = matcher.best_match(Path(self.tmpdir))
        
        self.assertIsNotNone(result)
    
    def test_unity_fingerprint(self):
        (Path(self.tmpdir) / "GameAssembly.dll").touch()
        (Path(self.tmpdir) / "UnityPlayer.dll").touch()
        
        from neoforge.infrastructure.adapters.fingerprints import FingerprintMatcher
        matcher = FingerprintMatcher()
        result = matcher.best_match(Path(self.tmpdir))
        
        self.assertIsNotNone(result)
        self.assertEqual(result[0].family, "unity")


class TestCodeGeneration(unittest.TestCase):
    """代码生成测试"""
    
    def test_modfeatures_generation(self):
        from neoforge.infrastructure.adapters.codegen import ModFeaturesGenerator
        
        gen = ModFeaturesGenerator({"game_name": "TestGame"})
        code = gen.generate(["god_mode", "super_jump", "zero_gravity"])
        
        self.assertIn("ModFeatures", code)
        self.assertIn("OnFrame", code)
        self.assertIn("_godMode", code)
        self.assertIn("_superJump", code)
        self.assertIn("_zeroGravity", code)
        self.assertIn("GetAsyncKeyState", code)
    
    def test_cpp_trainer_generation(self):
        from neoforge.infrastructure.adapters.codegen import CppTrainerGenerator
        
        gen = CppTrainerGenerator()
        code = gen.generate(
            ["god_mode", "super_jump"],
            game_name="TestGame"
        )
        
        self.assertIn("WinMain", code)
        self.assertIn("D3D11CreateDeviceAndSwapChain", code)
        self.assertIn("ImGui", code)


class TestLogging(unittest.TestCase):
    """日志系统测试"""
    
    def test_json_formatter(self):
        from neoforge.infrastructure.logging.logger import JsonFormatter
        import logging
        
        formatter = JsonFormatter()
        record = logging.LogRecord(
            "test", logging.INFO, "", 0, "hello world", (), None
        )
        record.agent = "test_agent"
        
        output = formatter.format(record)
        data = json.loads(output)
        
        self.assertEqual(data["message"], "hello world")
        self.assertEqual(data["agent"], "test_agent")
    
    def test_agent_logger(self):
        from neoforge.infrastructure.logging.logger import AgentLogger
        import logging
        
        logger = logging.getLogger("test")
        agent = AgentLogger("test_agent", logger)
        
        agent.info("starting scan")
        agent.warning("low disk space")
        agent.error("scan failed")
        # Should not raise


class TestPatternMatching(unittest.TestCase):
    """模式匹配测试"""
    
    def test_pattern_matching(self):
        from neoforge.infrastructure.adapters.analyzer import PatternMatcher
        
        il = """
.method public void OnEffect(string effectId) { }
.class CrowdControlConnection { }
"""
        strings = ["CrowdControlConnection", "CCEffect", "OnEffect"]
        
        matches = PatternMatcher.match(il, strings)
        self.assertGreater(len(matches), 0)
    
    def test_game_analyzer(self):
        from neoforge.infrastructure.adapters.analyzer import GameAnalyzer
        
        analyzer = GameAnalyzer()
        self.assertIsNotNone(analyzer)
        self.assertEqual(len(analyzer._analyze_injection_targets()), 5)


class TestProjectScaffolding(unittest.TestCase):
    """项目脚手架测试"""
    
    def setUp(self):
        self.tmpdir = tempfile.mkdtemp()
    
    def tearDown(self):
        shutil.rmtree(self.tmpdir, ignore_errors=True)
    
    def test_scaffold_cecil(self):
        from neoforge.infrastructure.adapters.scaffolder import ProjectScaffolder
        
        scaffolder = ProjectScaffolder(self.tmpdir)
        proj_dir = scaffolder.scaffold_cecil_injector("TestGame")
        
        self.assertTrue(proj_dir.exists())
        self.assertTrue((proj_dir / "Program.cs").exists())
        self.assertTrue((proj_dir / "ModFeatures.cs").exists())
        self.assertTrue((proj_dir / "Injector.cs").exists())
    
    def test_scaffold_trainer(self):
        from neoforge.infrastructure.adapters.scaffolder import ProjectScaffolder
        
        scaffolder = ProjectScaffolder(self.tmpdir)
        proj_dir = scaffolder.scaffold_native_trainer("TestGame")
        
        self.assertTrue(proj_dir.exists())
        src_dir = proj_dir / "src"
        self.assertTrue((src_dir / "main.cpp").exists())
        self.assertTrue((src_dir / "memory.h").exists())
        self.assertTrue((src_dir / "features.cpp").exists())


def suite():
    loader = unittest.TestLoader()
    test_suite = unittest.TestSuite()
    
    test_classes = [
        TestGameLifecycle, TestModLifecycle, TestPipelineLifecycle,
        TestEventSystem, TestSerialization, TestMigration,
        TestConfigLoading, TestFingerprintMatching, TestCodeGeneration,
        TestLogging, TestPatternMatching, TestProjectScaffolding,
    ]
    
    for tc in test_classes:
        test_suite.addTests(loader.loadTestsFromTestCase(tc))
    
    return test_suite


if __name__ == "__main__":
    runner = unittest.TextTestRunner(verbosity=2)
    result = runner.run(suite())
    
    total = result.testsRun
    failures = len(result.failures) + len(result.errors)
    passed = total - failures
    
    print(f"\n{'='*60}")
    print(f"  Integration Tests: {passed}/{total} passed")
    print(f"{'='*60}")
    
    sys.exit(0 if failures == 0 else 1)
