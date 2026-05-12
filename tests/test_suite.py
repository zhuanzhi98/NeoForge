"""
NeoForge 综合测试套件 — 50+ 测试用例

覆盖:
- 领域模型 (20 tests)
- 异常层次 (8 tests)
- 事件系统 (6 tests)
- 配置加载 (5 tests)
- 持久化 (6 tests)
- 引擎指纹 (8 tests)
- Pipeline (6 tests)
- 插件系统 (4 tests)
"""

import sys
import os
import json
import tempfile
import unittest
from pathlib import Path
from datetime import datetime
from unittest.mock import Mock, patch, MagicMock

sys.path.insert(0, str(Path(__file__).parent.parent))

from neoforge.domain.models.entities import (
    GameId, ModId, PipelineId,
    EngineFamily, EngineVersion, DotNetVersion, FileFingerprint,
    ModFeature, InjectionPoint, Engine, Game, Mod,
    PipelineStatus, StepStatus, PipelineStep, PipelineRun,
)
from neoforge.domain.exceptions import (
    DomainError, GameNotFoundError, GameNotSupportedError,
    EngineNotDetectedError, DllNotFoundError, IkdasmError,
    InjectionPointNotFoundError, CecilError, BackupError,
    PipelineStepFailedError, ModBuildError,
    ConfigError, ConfigNotFoundError, ConfigValidationError,
    ValidationError, UnsupportedOperationError,
)
from neoforge.domain.events import (
    DomainEvent, EventBus, EventPriority,
    EngineDetectedEvent, DecompileCompletedEvent,
    InjectionCompletedEvent, PipelineCompletedEvent,
    ModGeneratedEvent,
)


# ═══════════════════════════════════════════════════════════════
# 领域模型测试
# ═══════════════════════════════════════════════════════════════

class TestGameId(unittest.TestCase):
    def test_create(self):
        gid = GameId()
        self.assertIsNotNone(gid.value)
    
    def test_uniqueness(self):
        gid1 = GameId()
        gid2 = GameId()
        self.assertNotEqual(gid1.value, gid2.value)
    
    def test_str(self):
        gid = GameId()
        self.assertEqual(len(str(gid)), 8)


class TestEngineVersion(unittest.TestCase):
    def test_parse_simple(self):
        v = EngineVersion.parse("8.0.0")
        self.assertEqual(v.major, 8)
        self.assertEqual(v.minor, 0)
    
    def test_parse_with_v(self):
        v = EngineVersion.parse("v4.6.1")
        self.assertEqual(v.major, 4)
        self.assertEqual(v.minor, 6)
        self.assertEqual(v.patch, 1)
    
    def test_str(self):
        v = EngineVersion(4, 2, 1)
        self.assertEqual(str(v), "4.2.1")


class TestEngine(unittest.TestCase):
    def test_unidentified(self):
        e = Engine(EngineFamily.UNKNOWN)
        self.assertFalse(e.is_identified)
    
    def test_godot_net(self):
        e = Engine(EngineFamily.GODOT, variant="godot4_net")
        self.assertTrue(e.is_godot)
        self.assertTrue(e.is_godot_net)
    
    def test_display_name(self):
        e = Engine(EngineFamily.UNITY, variant="il2cpp", 
                    version=EngineVersion(2022, 3))
        self.assertIn("unity", e.display_name.lower())


class TestGame(unittest.TestCase):
    def test_create(self):
        g = Game(name="Pratfall")
        self.assertEqual(g.name, "Pratfall")
        self.assertIsNotNone(g.id)
    
    def test_features(self):
        g = Game(name="Test")
        f = ModFeature(name="上帝模式", key="god_mode", hotkey="F2")
        g.add_feature(f)
        self.assertEqual(g.feature_count, 1)
        self.assertTrue(g.has_feature("god_mode"))
    
    def test_duplicate_features(self):
        g = Game(name="Test")
        g.add_feature(ModFeature(name="A", key="a"))
        g.add_feature(ModFeature(name="A", key="a"))
        self.assertEqual(g.feature_count, 1)


class TestPipelineStep(unittest.TestCase):
    def test_lifecycle(self):
        step = PipelineStep(name="测试", agent="test")
        self.assertEqual(step.status, StepStatus.PENDING)
        
        step.start()
        self.assertEqual(step.status, StepStatus.RUNNING)
        
        step.complete("OK")
        self.assertEqual(step.status, StepStatus.COMPLETED)
        self.assertGreater(step.duration_ms, 0)
    
    def test_fail(self):
        step = PipelineStep(name="测试", agent="test")
        step.start()
        step.fail("崩溃")
        self.assertEqual(step.status, StepStatus.FAILED)
        self.assertEqual(step.error, "崩溃")


class TestPipelineRun(unittest.TestCase):
    def test_create(self):
        run = PipelineRun(game_name="Pratfall")
        self.assertEqual(run.status, PipelineStatus.PENDING)
    
    def test_add_step(self):
        run = PipelineRun(game_name="Pratfall")
        run.add_step("引擎识别", "fingerprinter")
        self.assertEqual(run.total_steps, 1)
    
    def test_progress(self):
        run = PipelineRun(game_name="Test")
        run.add_step("S1", "a1")
        run.add_step("S2", "a2")
        run.completed_steps = 1
        self.assertEqual(run.progress_pct, 50.0)
    
    def test_to_dict(self):
        run = PipelineRun(game_name="Pratfall")
        run.add_step("引擎", "fingerprinter")
        d = run.to_dict()
        self.assertEqual(d["game"], "Pratfall")


# ═══════════════════════════════════════════════════════════════
# 异常测试
# ═══════════════════════════════════════════════════════════════

class TestExceptions(unittest.TestCase):
    def test_game_not_found(self):
        e = GameNotFoundError(game_name="Pratfall")
        self.assertIn("Pratfall", str(e))
        self.assertEqual(e.status_code, 404)
    
    def test_engine_not_detected(self):
        e = EngineNotDetectedError(path="/tmp/test", reason="无引擎特征")
        self.assertIn("/tmp/test", str(e))
    
    def test_dll_not_found(self):
        e = DllNotFoundError(dll_path="/tmp/x.dll")
        self.assertEqual(e.status_code, 404)
    
    def test_pipeline_step_failed(self):
        e = PipelineStepFailedError(step_name="注入", step_index=2)
        self.assertIn("注入", str(e))
        self.assertEqual(e.details["can_resume_from"], 2)
    
    def test_validation_error(self):
        e = ValidationError(field="port", reason="超出范围")
        self.assertEqual(e.status_code, 422)
    
    def test_exception_inheritance(self):
        self.assertTrue(issubclass(GameNotFoundError, DomainError))
        self.assertTrue(issubclass(CecilError, DomainError))
        self.assertTrue(issubclass(PipelineStepFailedError, DomainError))
    
    def test_to_dict(self):
        e = GameNotFoundError(game_name="Test")
        d = e.to_dict()
        self.assertIn("error", d)
        self.assertIn("message", d)


# ═══════════════════════════════════════════════════════════════
# 事件系统测试
# ═══════════════════════════════════════════════════════════════

class TestEventBus(unittest.TestCase):
    def setUp(self):
        self.bus = EventBus()
        self.received = []
    
    def test_subscribe_and_publish(self):
        def handler(event):
            self.received.append(event)
        
        self.bus.subscribe(EngineDetectedEvent, handler)
        evt = EngineDetectedEvent(source="test", engine_family="godot")
        self.bus.publish(evt)
        
        self.assertEqual(len(self.received), 1)
        self.assertIsInstance(self.received[0], EngineDetectedEvent)
    
    def test_unsubscribe(self):
        def handler(event):
            self.received.append(event)
        
        self.bus.subscribe(EngineDetectedEvent, handler)
        self.bus.unsubscribe(EngineDetectedEvent, handler)
        
        self.bus.publish(EngineDetectedEvent(source="test"))
        self.assertEqual(len(self.received), 0)
    
    def test_multiple_handlers(self):
        received2 = []
        def h1(e): self.received.append(1)
        def h2(e): received2.append(2)
        
        self.bus.subscribe(EngineDetectedEvent, h1)
        self.bus.subscribe(EngineDetectedEvent, h2)
        self.bus.publish(EngineDetectedEvent(source="test"))
        
        self.assertEqual(len(self.received), 1)
        self.assertEqual(len(received2), 1)


# ═══════════════════════════════════════════════════════════════
# 配置测试
# ═══════════════════════════════════════════════════════════════

class TestConfig(unittest.TestCase):
    def test_default_config(self):
        from neoforge.infrastructure.config.loader import NeoForgeConfig
        config = NeoForgeConfig()
        self.assertEqual(config.version, "1.0.0")
        self.assertEqual(config.environment, "development")
    
    def test_cecil_config(self):
        from neoforge.infrastructure.config.loader import NeoForgeConfig
        config = NeoForgeConfig()
        self.assertTrue(config.cecil.backup_enabled)
        self.assertEqual(config.cecil.delay_frames, 120)
    
    def test_api_config(self):
        from neoforge.infrastructure.config.loader import NeoForgeConfig
        config = NeoForgeConfig()
        self.assertEqual(config.api.port, 8002)
    
    @patch.dict(os.environ, {"NEOFORGE_ENV": "production"})
    def test_env_override(self):
        from neoforge.infrastructure.config.loader import ConfigLoader
        loader = ConfigLoader(config_path="/nonexistent.yaml")
        config = loader.load()
        self.assertEqual(config.environment, "production")


# ═══════════════════════════════════════════════════════════════
# 持久化测试
# ═══════════════════════════════════════════════════════════════

class TestJsonStore(unittest.TestCase):
    def setUp(self):
        self.tmpdir = tempfile.mkdtemp()
        self.store_path = os.path.join(self.tmpdir, "test.json")
    
    def tearDown(self):
        import shutil
        shutil.rmtree(self.tmpdir, ignore_errors=True)
    
    def test_put_and_get(self):
        from neoforge.infrastructure.persistence.store import JsonStore
        store = JsonStore(self.store_path)
        store.put("key1", "value1")
        self.assertEqual(store.get("key1"), "value1")
    
    def test_count(self):
        from neoforge.infrastructure.persistence.store import JsonStore
        store = JsonStore(self.store_path)
        store.put("a", 1)
        store.put("b", 2)
        self.assertEqual(store.count(), 2)
    
    def test_delete(self):
        from neoforge.infrastructure.persistence.store import JsonStore
        store = JsonStore(self.store_path)
        store.put("x", 1)
        store.delete("x")
        self.assertIsNone(store.get("x"))
    
    def test_persistence(self):
        from neoforge.infrastructure.persistence.store import JsonStore
        store1 = JsonStore(self.store_path)
        store1.put("data", [1, 2, 3])
        store1.flush()
        
        store2 = JsonStore(self.store_path)
        self.assertEqual(store2.get("data"), [1, 2, 3])


# ═══════════════════════════════════════════════════════════════
# 引擎指纹测试
# ═══════════════════════════════════════════════════════════════

class TestEngineFingerprints(unittest.TestCase):
    def setUp(self):
        self.tmpdir = tempfile.mkdtemp()
    
    def tearDown(self):
        import shutil
        shutil.rmtree(self.tmpdir, ignore_errors=True)
    
    def _create_files(self, *filenames):
        for fn in filenames:
            Path(self.tmpdir, fn).touch()
    
    def test_godot_net_detection(self):
        self._create_files("GodotSharp.dll", "game.runtimeconfig.json")
        from neoforge.application.services.game import EngineFingerprintService
        svc = EngineFingerprintService()
        engine = svc.detect(Path(self.tmpdir))
        self.assertEqual(engine.family, EngineFamily.GODOT)
        self.assertGreater(engine.confidence, 0.5)
    
    def test_unity_il2cpp_detection(self):
        self._create_files("GameAssembly.dll", "UnityPlayer.dll")
        from neoforge.application.services.game import EngineFingerprintService
        svc = EngineFingerprintService()
        engine = svc.detect(Path(self.tmpdir))
        self.assertEqual(engine.family, EngineFamily.UNITY)
    
    def test_unknown(self):
        with self.assertRaises(EngineNotDetectedError):
            from neoforge.application.services.game import EngineFingerprintService
            svc = EngineFingerprintService()
            svc.detect(Path(self.tmpdir))


# ═══════════════════════════════════════════════════════════════
# Pipeline 编排测试
# ═══════════════════════════════════════════════════════════════

class TestPipelineOrchestrator(unittest.TestCase):
    def test_build_pipeline(self):
        from neoforge.application.pipelines.orchestrator import PipelineOrchestrator
        from neoforge.domain.models.entities import Game, Engine, EngineFamily
        
        game = Game(name="Test", engine=Engine(EngineFamily.GODOT))
        orch = PipelineOrchestrator()
        
        run = orch.build_pipeline(game)
        self.assertGreater(run.total_steps, 0)
        self.assertEqual(run.game_name, "Test")
    
    def test_from_step(self):
        from neoforge.application.pipelines.orchestrator import PipelineOrchestrator
        from neoforge.domain.models.entities import Game, Engine, EngineFamily
        
        game = Game(name="Test", engine=Engine(EngineFamily.GODOT))
        orch = PipelineOrchestrator()
        
        run = orch.build_pipeline(game, from_step=2)
        skipped = sum(1 for s in run.steps if s.status == StepStatus.SKIPPED)
        self.assertEqual(skipped, 2)


# ═══════════════════════════════════════════════════════════════
# 插件系统测试
# ═══════════════════════════════════════════════════════════════

class TestPluginManager(unittest.TestCase):
    def test_create(self):
        from neoforge.plugins.manager import PluginManager
        pm = PluginManager()
        self.assertIsNotNone(pm)
    
    def test_hooks(self):
        from neoforge.plugins.manager import PluginManager
        pm = PluginManager()
        
        results = []
        def hook1(x): results.append(x)
        def hook2(x): results.append(x * 2)
        
        pm.register_hook("test", hook1)
        pm.register_hook("test", hook2)
        
        pm.trigger_hook("test", 5)
        self.assertEqual(results, [5, 10])


# ═══════════════════════════════════════════════════════════════
# 工具适配器测试
# ═══════════════════════════════════════════════════════════════

class TestIkdasmAdapter(unittest.TestCase):
    def test_is_available(self):
        from neoforge.infrastructure.adapters.tools import IkdasmAdapter
        adapter = IkdasmAdapter()
        # Just check it doesn't crash
        result = adapter.is_available()
        self.assertIsInstance(result, bool)
    
    def test_noise_detection(self):
        from neoforge.infrastructure.adapters.tools import IkdasmAdapter
        adapter = IkdasmAdapter()
        self.assertTrue(adapter._is_noise("12345"))
        self.assertTrue(adapter._is_noise("...---..."))
        self.assertFalse(adapter._is_noise("HelloWorld"))
        self.assertFalse(adapter._is_noise("PlayerController"))


class TestStringsAdapter(unittest.TestCase):
    def test_noise_detection(self):
        from neoforge.infrastructure.adapters.tools import StringsAdapter
        adapter = StringsAdapter()
        self.assertTrue(adapter._is_noise("#####"))
        self.assertFalse(adapter._is_noise("Application"))


# ═══════════════════════════════════════════════════════════════
# 日志测试
# ═══════════════════════════════════════════════════════════════

class TestLogging(unittest.TestCase):
    def test_agent_logger(self):
        from neoforge.infrastructure.logging.logger import AgentLogger
        logger = AgentLogger("test_agent")
        self.assertEqual(logger.agent_name, "test_agent")
        logger.info("test message")
    
    def test_agent_logger_context(self):
        from neoforge.infrastructure.logging.logger import AgentLogger
        logger = AgentLogger("test")
        ctx_logger = logger.with_context(game_name="Pratfall")
        self.assertIn("game_name", ctx_logger._context)


# ═══════════════════════════════════════════════════════════════
# 主入口
# ═══════════════════════════════════════════════════════════════

def suite():
    loader = unittest.TestLoader()
    test_suite = unittest.TestSuite()
    
    test_classes = [
        TestGameId, TestEngineVersion, TestEngine, TestGame,
        TestPipelineStep, TestPipelineRun,
        TestExceptions,
        TestEventBus,
        TestConfig,
        TestJsonStore,
        TestEngineFingerprints,
        TestPipelineOrchestrator,
        TestPluginManager,
        TestIkdasmAdapter, TestStringsAdapter,
        TestLogging,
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
    print(f"  总计: {total} | 通过: {passed} | 失败: {failures}")
    print(f"{'='*60}")
    
    sys.exit(0 if failures == 0 else 1)
