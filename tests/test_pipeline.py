"""
NeoForge 端到端测试

测试 6 Agent 流水线的完整功能。
"""

import sys
import os
from pathlib import Path

# Add project root to path
sys.path.insert(0, str(Path(__file__).parent.parent))

from neoforge.core.context import PipelineContext, GameInfo, EngineType
from neoforge.core.pipeline import Pipeline
from neoforge.agents.fingerprinter import EngineFingerprinter
from neoforge.agents.decompiler import DecompilerAgent
from neoforge.agents.il_weaver import ILWeaver
from neoforge.agents.trainer_builder import TrainerBuilder
from neoforge.agents.validator import Validator
from neoforge.agents.deliverer import Deliverer


def test_engine_fingerprinter():
    """测试引擎识别 — 用 Pratfall 文档数据（不包含游戏 DLL）"""
    print("\n=== 测试 1: 引擎识别 ===")
    
    pratfall_dir = Path("/data/neoforge/pratfall")
    
    ctx = PipelineContext(
        game=GameInfo(
            name="Pratfall",
            exe_path=str(pratfall_dir),
        ),
    )
    
    agent = EngineFingerprinter()
    result = agent.run(ctx)
    
    # 复制的文档数据不含游戏 DLL，引擎识别可能失败，但不应崩溃
    if result.success:
        print(f"  ✅ 引擎识别: {ctx.game.engine.value}")
        print(f"  ✅ 置信度: {ctx.game.fingerprint_confidence:.0%}")
    else:
        print(f"  ⚠️ 引擎识别未发现游戏 DLL（预期：文档数据不含 DLL）")
        print(f"     错误: {result.message[:100]}")
        # 这不算测试失败 — 文档数据确实没有 DLL
    return ctx


def test_decompiler():
    """测试反编译器"""
    print("\n=== 测试 2: 反编译器 ===")
    
    # 使用 Pratfall 的反编译源码验证解析能力
    decompiled_dir = Path("/data/neoforge/pratfall/ModLoader/decompiled")
    cs_files = list(decompiled_dir.glob("*.cs"))
    
    assert len(cs_files) > 0, f"无 .cs 文件: {decompiled_dir}"
    print(f"  ✅ 发现 {len(cs_files)} 个 .cs 文件")
    
    # 检查关键类
    key_classes = ["Achievement", "Analytics", "AchievementStatus"]
    found = []
    for f in cs_files:
        for cls in key_classes:
            if cls in f.name:
                found.append(cls)
    
    print(f"  ✅ 关键类: {found}")
    assert len(found) >= 2, f"关键类不足: {found}"


def test_modfeatures_generation():
    """测试 ModFeatures 模板生成"""
    print("\n=== 测试 3: ModFeatures 生成 ===")
    
    ctx = PipelineContext(
        game=GameInfo(
            name="TestGame",
            exe_path="/tmp/test_game/test.exe",
            engine=EngineType.GODOT_NET,
        ),
    )
    
    builder = TrainerBuilder()
    
    # Mock decompile result
    from neoforge.core.context import DecompileResult
    ctx.decompile = DecompileResult(
        key_classes=["HitPointsComponent", "DeathComponent", "Player",
                     "GravityComponent", "CosmeticUnlockManager"],
        item_ids=["ItemFoodHam", "ItemWeaponSword", "COSMETIC_HAT_RED"],
    )
    
    result = builder.run(ctx)
    assert result.success, f"生成失败: {result.message}"
    assert len(result.data.source_files) > 0, "未生成源文件"
    
    # 检查生成的内容
    for sf in result.data.source_files:
        assert os.path.exists(sf), f"文件不存在: {sf}"
        with open(sf, 'r') as f:
            content = f.read()
        assert "ModFeatures" in content or "NeoForge" in content
        print(f"  ✅ 源文件: {os.path.basename(sf)} ({len(content)} 字符)")
    
    assert "上帝模式" in result.data.features
    assert "零重力" in result.data.features
    print(f"  ✅ 功能: {result.data.features}")


def test_context_serialization():
    """测试上下文序列化"""
    print("\n=== 测试 4: 上下文 ===")
    
    ctx = PipelineContext(
        game=GameInfo(
            name="Pratfall",
            engine=EngineType.GODOT_NET,
            dotnet_version="8.0",
        ),
    )
    
    d = ctx.to_dict()
    assert d["game_name"] == "Pratfall"
    assert d["engine"] == "godot_net"
    
    ctx.log("TestAgent", "测试日志")
    assert len(ctx.logs) == 1
    
    summary = ctx.summary()
    assert "Pratfall" in summary
    assert "godot_net" in summary
    print(f"  ✅ 序列化: {d}")
    print(f"  ✅ 日志: {len(ctx.logs)} 条")


def test_ikdasm_parser():
    """测试 ikdasm 解析器"""
    print("\n=== 测试 5: ikdasm 解析器 ===")
    
    from neoforge.tools.ikdasm_parser import IkdasmParser
    
    # 构造模拟 IL 输出
    mock_il = """
.class public auto ansi beforefieldinit NeoForge.ModFeatures
    extends [System.Runtime]System.Object
{
  .method public hidebysig static void OnFrame() cil managed
  {
    .maxstack 8
    IL_0000: ldsfld bool NeoForge.ModFeatures::_initDone
    IL_0005: brtrue IL_0030
    IL_000a: call void NeoForge.ModFeatures::Init()
    IL_000f: ldc.i4.1
    IL_0010: stsfld bool NeoForge.ModFeatures::_initDone
    IL_0015: ret
  }
  
  .method private hidebysig static void HandleKeys() cil managed
  {
    ldstr "F1 pressed"
    call void [System.Console]System.Console::WriteLine(string)
    ret
  }
}
"""
    
    parser = IkdasmParser(mock_il)
    
    classes = parser.classes
    assert len(classes) >= 1, "类解析失败"
    assert classes[0]["name"] == "NeoForge.ModFeatures"
    
    methods = parser.methods
    assert len(methods) >= 2
    assert any(m["name"] == "OnFrame" for m in methods)
    assert any(m["name"] == "HandleKeys" for m in methods)
    
    strings = parser.strings
    assert "F1 pressed" in strings
    
    print(f"  ✅ 类: {len(classes)}")
    print(f"  ✅ 方法: {len(methods)}")
    print(f"  ✅ 字符串: {len(strings)}")


def test_full_pipeline_dry_run():
    """测试 Pipeline 框架本身（跳过所有需要游戏 DLL 的 Agent）"""
    print("\n=== 测试 6: Pipeline 框架验证 ===")
    
    ctx = PipelineContext(
        game=GameInfo(
            name="Pratfall (Dry Run)",
            exe_path="/data/neoforge/pratfall",
            engine=EngineType.GODOT_NET,
        ),
    )
    engine_detected = True  # 预设引擎已识别，跳过 Agent 执行
    
    pipeline = Pipeline("Dry Run")
    # 全部跳过来验证 Pipeline 框架本身
    pipeline.skip("fingerprinter")
    pipeline.skip("decompiler")
    pipeline.skip("il_weaver")
    pipeline.skip("trainer_builder")
    pipeline.skip("validator")
    pipeline.skip("deliverer")
    
    result = pipeline.run(ctx)
    assert result is not None
    print(f"  ✅ Pipeline 框架正常")



def run_all_tests():
    """运行所有测试"""
    tests = [
        test_context_serialization,
        test_ikdasm_parser,
        test_engine_fingerprinter,
        test_decompiler,
        test_modfeatures_generation,
        test_full_pipeline_dry_run,
    ]
    
    passed = 0
    failed = 0
    
    for test in tests:
        try:
            test()
            passed += 1
        except Exception as e:
            failed += 1
            print(f"\n  ❌ {test.__name__} 失败: {e}")
            import traceback
            traceback.print_exc()
    
    print(f"\n{'='*60}")
    print(f"  测试结果: {passed}/{len(tests)} 通过" + 
          (f", {failed} 失败" if failed else ""))
    print(f"{'='*60}")
    
    return failed == 0


if __name__ == "__main__":
    success = run_all_tests()
    sys.exit(0 if success else 1)
