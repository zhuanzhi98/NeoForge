"""
Agent 4: Trainer工匠 (TrainerBuilder) — C++ 外部训练器构建

支持两种方案:
- 方案 A: Cecil 嵌入型（ModFeatures 类，零外部依赖）
- 方案 B: 独立 EXE DX11 覆盖窗（全中文 ImGui 菜单）
"""

from pathlib import Path
from typing import List, Dict, Optional
import subprocess

from ..core.agent_base import BaseAgent, AgentResult
from ..core.context import PipelineContext, TrainerResult


class TrainerBuilder(BaseAgent):
    """训练器构建 Agent"""
    
    name = "trainer_builder"
    chinese_name = "Trainer工匠"
    description = "生成 Cecil 嵌入型 Mod 或 DX11 覆盖窗训练器"
    depends_on = ["il_weaver"]
    
    def run(self, ctx: PipelineContext) -> AgentResult:
        if not ctx.decompile:
            return AgentResult(success=False, message="请先执行反编译")
        
        ctx.log(self.chinese_name, "开始构建训练器模板...")
        
        result = TrainerResult()
        result.trainer_type = "cecil_embed"
        
        features = self._detect_features(ctx)
        result.features = features
        ctx.log(self.chinese_name, "可用功能: " + ", ".join(features))
        
        game_dir = Path(ctx.game.exe_path).parent
        modfeatures_path = game_dir / "_neoforge_modfeatures.cs"
        
        modfeatures_path.parent.mkdir(parents=True, exist_ok=True)
        source = self._generate_modfeatures(features, ctx)
        with open(modfeatures_path, 'w', encoding='utf-8') as f:
            f.write(source)
        
        result.source_files = [str(modfeatures_path)]
        ctx.log(self.chinese_name, "ModFeatures 源码: " + str(modfeatures_path))
        
        overlay_path = game_dir / "_neoforge_trainer.cpp"
        overlay_path.parent.mkdir(parents=True, exist_ok=True)
        cpp_source = self._generate_overlay(features)
        with open(overlay_path, 'w', encoding='utf-8') as f:
            f.write(cpp_source)
        result.source_files.append(str(overlay_path))
        
        result.build_status = "generated"
        ctx.trainer = result
        ctx.log(self.chinese_name, "生成 " + str(len(result.source_files)) + " 个源文件")
        
        return AgentResult(
            success=True,
            message="功能: " + str(len(features)) + " | 文件: " + str(len(result.source_files)),
            data=result,
        )
    
    def _detect_features(self, ctx: PipelineContext) -> List[str]:
        features = []
        if not ctx.decompile:
            return features
        key_classes = ctx.decompile.key_classes
        item_ids = ctx.decompile.item_ids
        kc = str(key_classes)
        ii = str(item_ids)
        if "HitPointsComponent" in kc:
            features.extend(["上帝模式", "无限血量"])
        if "DeathComponent" in kc:
            features.append("不死之身")
        if "GravityComponent" in kc or "gravity" in kc.lower():
            features.extend(["零重力", "超级跳跃"])
        if item_ids:
            features.append("道具生成")
        if "PlayerSpeed" in kc or "move" in kc.lower():
            features.append("三倍速")
        if "Cosmetic" in kc or "COSMETIC_" in ii:
            features.append("解锁外观")
        if "Timer" in kc or "Time" in kc:
            features.append("冻结计时")
        if "Collision" in kc or "Physics" in kc:
            features.append("穿墙模式")
        features.append("修改器菜单")
        return features
    
    def _generate_modfeatures(self, features, ctx):
        """生成 ModFeatures C# 类 —— 使用列表拼接避免 f-string 反斜杠问题"""
        
        has = {f: (f in features) for f in [
            "上帝模式", "超级跳跃", "零重力", "三倍速", 
            "解锁外观", "冻结计时", "穿墙模式", "道具生成"
        ]}
        
        def opt(cond, text):
            return text if cond else ""
        
        lines = []
        def add(line):
            lines.append(line)
        
        add("// NeoForge 自动生成 — ModFeatures Cecil 嵌入型")
        add("// 目标游戏: " + ctx.game.name)
        add("// 引擎: " + ctx.game.engine.value)
        add("")
        add("using System;")
        add("using System.Reflection;")
        add("using System.Runtime.InteropServices;")
        add("using System.Threading;")
        add("")
        add("namespace NeoForge")
        add("{")
        add("    public static class ModFeatures")
        add("    {")
        
        # 功能开关
        add("        static bool _godMode = false;")
        add("        static bool _superJump = false;")
        add("        static bool _zeroGravity = false;")
        if has["三倍速"]:
            add("        static bool _tripleSpeed = false;")
        if has["解锁外观"]:
            add("        static bool _unlockCosmetics = false;")
        if has["冻结计时"]:
            add("        static bool _freezeTimer = false;")
        if has["穿墙模式"]:
            add("        static bool _wallhack = false;")
        
        # 反射缓存
        add("        static Type _playerType = null;")
        add("        static PropertyInfo _localPlayerProp = null;")
        add("        static bool _initDone = false;")
        add("        static int _frameCount = 0;")
        add("        static bool _menuVisible = false;")
        
        # Win32
        add('        [DllImport("user32.dll")]')
        add("        static extern short GetAsyncKeyState(int vKey);")
        add("        static bool IsKeyDown(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;")
        
        # OnFrame
        add("")
        add("        public static void OnFrame()")
        add("        {")
        add("            _frameCount++;")
        add("            if (!_initDone && _frameCount > 120) { Init(); _initDone = true; }")
        add("            if (!_initDone) return;")
        add("            if (_frameCount % 2 == 0) HandleKeys();")
        add("            if (_frameCount % 2 == 0) ApplyFeatures();")
        add("            if (_frameCount % 30 == 0) RenderMenu();")
        add("        }")
        
        # Init
        add("")
        add("        static void Init()")
        add("        {")
        add("            try {")
        add("                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())")
        add("                    foreach (var t in asm.GetTypes())")
        add("                        if (t.Name == \"Player\")")
        add("                        {")
        add('                            _playerType = t;')
        add('                            _localPlayerProp = t.GetProperty("LocalPlayer",')
        add("                                BindingFlags.Public | BindingFlags.Static);")
        add("                            break;")
        add("                        }")
        add('                Console.WriteLine("[NeoForge] OK" + (_playerType != null ? " — Player" : ""));')
        add("            } catch (Exception ex) { Console.WriteLine(\"[NeoForge] Init: \" + ex.Message); }")
        add("        }")
        
        # HandleKeys
        add("")
        add("        static void HandleKeys()")
        add("        {")
        add("            if (IsKeyDown(0x70)) { _menuVisible = !_menuVisible; Thread.Sleep(200); }")
        
        if has["上帝模式"]:
            add("            if (IsKeyDown(0x71)) { _godMode = !_godMode; LogState(\"上帝模式\", _godMode); Thread.Sleep(200); }")
        if has["超级跳跃"]:
            add("            if (IsKeyDown(0x72)) { _superJump = !_superJump; LogState(\"超级跳跃\", _superJump); Thread.Sleep(200); }")
        if has["零重力"]:
            add("            if (IsKeyDown(0x73)) { _zeroGravity = !_zeroGravity; LogState(\"零重力\", _zeroGravity); Thread.Sleep(200); }")
        if has["三倍速"]:
            add("            if (IsKeyDown(0x74)) { _tripleSpeed = !_tripleSpeed; LogState(\"三倍速\", _tripleSpeed); Thread.Sleep(200); }")
        if has["解锁外观"]:
            add("            if (IsKeyDown(0x75)) { _unlockCosmetics = !_unlockCosmetics; LogState(\"解锁外观\", _unlockCosmetics); Thread.Sleep(200); }")
        if has["冻结计时"]:
            add("            if (IsKeyDown(0x76)) { _freezeTimer = !_freezeTimer; LogState(\"冻结计时\", _freezeTimer); Thread.Sleep(200); }")
        if has["穿墙模式"]:
            add("            if (IsKeyDown(0x77)) { _wallhack = !_wallhack; LogState(\"穿墙模式\", _wallhack); Thread.Sleep(200); }")
        add("        }")
        
        # LogState helper
        add("")
        add('        static void LogState(string name, bool state)')
        add("        {")
        add('            Console.WriteLine("[NeoForge] " + name + ": " + (state ? "开" : "关"));')
        add("        }")
        
        # ApplyFeatures
        add("")
        add("        static void ApplyFeatures()")
        add("        {")
        add("            if (_playerType == null) return;")
        add("            try {")
        add("                var player = _localPlayerProp?.GetValue(null);")
        add("                if (player == null) return;")
        if has["上帝模式"]:
            add("                if (_godMode) ApplyGodMode(player);")
        if has["超级跳跃"] or has["零重力"]:
            add("                if (_superJump || _zeroGravity) ApplyGravity(player);")
        if has["三倍速"]:
            add("                if (_tripleSpeed) ApplySpeed(player);")
        if has["穿墙模式"]:
            add("                if (_wallhack) ApplyWallhack(player);")
        add("            } catch { }")
        add("        }")
        
        # GodMode
        if has["上帝模式"]:
            add("")
            add("        static void ApplyGodMode(object player)")
            add("        {")
            add("            try {")
            add('                var m = player.GetType().GetMethod("get_HitPointsComponent",')
            add("                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);")
            add("                if (m == null) return;")
            add("                var hp = m.Invoke(player, null);")
            add("                if (hp == null) return;")
            add('                hp.GetType().GetField("HasInfiniteHitPoints")?.SetValue(hp, true);')
            add("            } catch { }")
            add("        }")
        
        # Gravity
        if has["超级跳跃"] or has["零重力"]:
            add("")
            add("        static void ApplyGravity(object player)")
            add("        {")
            add("            try {")
            add('                var f = player.GetType().GetField("GravityScale",')
            add("                    BindingFlags.Public | BindingFlags.Instance);")
            add("                if (f != null)")
            add("                {")
            add("                    if (_zeroGravity) f.SetValue(player, 0f);")
            add("                    else if (_superJump) f.SetValue(player, 0.3f);")
            add("                }")
            add("            } catch { }")
            add("        }")
        
        # RenderMenu
        add("")
        add("        static void RenderMenu()")
        add("        {")
        add("            if (!_menuVisible) return;")
        add("            Console.WriteLine();")
        add("            Console.WriteLine(\"╔══════════════════════════════╗\");")
        add("            Console.WriteLine(\"║    NeoForge 修改器菜单        ║\");")
        add("            Console.WriteLine(\"╠══════════════════════════════╣\");")
        
        menu_items = [
            ("F2 上帝模式", "_godMode", has["上帝模式"]),
            ("F3 超级跳跃", "_superJump", has["超级跳跃"]),
            ("F4 零重力", "_zeroGravity", has["零重力"]),
            ("F5 三倍速", "_tripleSpeed", has["三倍速"]),
            ("F6 解锁外观", "_unlockCosmetics", has["解锁外观"]),
            ("F7 冻结计时", "_freezeTimer", has["冻结计时"]),
            ("F8 穿墙模式", "_wallhack", has["穿墙模式"]),
        ]
        for label, var, active in menu_items:
            if active:
                add('            Console.WriteLine("║ ' + label + '         [" + (' + var + ' ? "开" : "关") + "] ║");')
        
        add("            Console.WriteLine(\"╚══════════════════════════════╝\");")
        add("        }")
        add("    }")
        add("}")
        
        return "\n".join(lines)
    
    def _generate_overlay(self, features):
        """生成 C++ DX11 覆盖窗（精简版）"""
        return """// NeoForge — C++ DX11 外部覆盖窗 Trainer
// 基于 game-trainer-overlay skill

#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <d3d11.h>
#include <imgui.h>
#include <imgui_impl_win32.h>
#include <imgui_impl_dx11.h>
#include <atomic>
#include <cstdio>

#pragma comment(lib, "d3d11.lib")

#ifndef DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
#define DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 ((DPI_AWARENESS_CONTEXT)-4)
#endif

extern IMGUI_IMPL_API LRESULT ImGui_ImplWin32_WndProcHandler(HWND, UINT, WPARAM, LPARAM);

// ===== 状态 =====
static std::atomic<bool> 菜单可见{false};

int WINAPI WinMain(HINSTANCE hInst, HINSTANCE, LPSTR, int nShow) {
    HMODULE hUser32 = GetModuleHandleW(L"user32.dll");
    auto pDPI = (BOOL(WINAPI*)(DPI_AWARENESS_CONTEXT))
        GetProcAddress(hUser32, "SetProcessDpiAwarenessContext");
    if (pDPI) pDPI(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
    else SetProcessDPIAware();
    
    // 窗口创建 / D3D11 / ImGui / 消息循环省略
    // 详见 game-trainer-overlay skill 完整模板
    
    return 0;
}
"""
