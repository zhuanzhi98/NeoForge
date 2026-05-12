"""
NeoForge 代码生成模板 — 完整 ModFeatures C# 类生成器

支持:
- Godot 4 .NET Cecil 嵌入型 ModFeatures
- 热键检测 + 功能开关 + 控制台菜单
- 纯 System.Reflection + GetAsyncKeyState
- 120 帧延迟初始化
- 零外部依赖
"""

from typing import List, Dict, Optional, Tuple
from pathlib import Path
from datetime import datetime


class ModFeaturesGenerator:
    """
    ModFeatures C# 类代码生成器
    
    生成可在 Godot 4 .NET 游戏中通过 Cecil 注入的完整 ModFeatures 类。
    """
    
    # 功能模板库
    FEATURE_TEMPLATES = {
        "god_mode": {
            "name": "上帝模式",
            "hotkey": "F2",
            "code": """
        // ===== 上帝模式 =====
        static bool _godMode = false;
        
        static void ApplyGodMode(object player)
        {
            try
            {
                var hpGetter = player.GetType().GetMethod("get_HitPointsComponent",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (hpGetter == null) return;
                var hp = hpGetter.Invoke(player, null);
                if (hp == null) return;
                
                var infField = hp.GetType().GetField("HasInfiniteHitPoints");
                if (infField != null)
                    infField.SetValue(hp, _godMode);
                
                var currField = hp.GetType().GetField("CurrentHitPoints");
                var maxField = hp.GetType().GetField("MaxHitPoints");
                if (_godMode && currField != null && maxField != null)
                {
                    var maxVal = maxField.GetValue(hp);
                    currField.SetValue(hp, maxVal);
                }
            }
            catch { }
        }""",
            "handle_key": """
            if (IsKeyDown(0x71)) { _godMode = !_godMode; LogToggle("上帝模式", _godMode); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F2 上帝模式        [" + (_godMode ? "开" : "关") + "] ║");',
        },
        "super_jump": {
            "name": "超级跳跃",
            "hotkey": "F3",
            "code": """
        // ===== 超级跳跃 =====
        static bool _superJump = false;
        
        static void ApplySuperJump(object player)
        {
            try
            {
                var jumpField = player.GetType().GetField("JumpVelocity",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (jumpField == null)
                {
                    jumpField = player.GetType().GetField("_jumpVelocity",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (jumpField != null)
                {
                    float current = (float)jumpField.GetValue(player);
                    float defaultValue = _defaultJumpVelocity > 0 ? _defaultJumpVelocity : current;
                    if (_defaultJumpVelocity <= 0) _defaultJumpVelocity = current;
                    jumpField.SetValue(player, _superJump ? defaultValue * 3.0f : defaultValue);
                }
            }
            catch { }
        }
        static float _defaultJumpVelocity = 0f;""",
            "handle_key": """
            if (IsKeyDown(0x72)) { _superJump = !_superJump; LogToggle("超级跳跃", _superJump); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F3 超级跳跃        [" + (_superJump ? "开" : "关") + "] ║");',
        },
        "zero_gravity": {
            "name": "零重力",
            "hotkey": "F4",
            "code": """
        // ===== 零重力 =====
        static bool _zeroGravity = false;
        
        static void ApplyZeroGravity(object player)
        {
            try
            {
                var gravField = player.GetType().GetField("GravityScale",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (gravField == null)
                {
                    gravField = player.GetType().GetField("_gravityScale",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (gravField != null)
                {
                    gravField.SetValue(player, _zeroGravity ? 0f : 1f);
                }
            }
            catch { }
        }""",
            "handle_key": """
            if (IsKeyDown(0x73)) { _zeroGravity = !_zeroGravity; LogToggle("零重力", _zeroGravity); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F4 零重力          [" + (_zeroGravity ? "开" : "关") + "] ║");',
        },
        "triple_speed": {
            "name": "三倍速",
            "hotkey": "F5",
            "code": """
        // ===== 三倍速 =====
        static bool _tripleSpeed = false;
        static float _defaultSpeed = 0f;
        
        static void ApplySpeed(object player)
        {
            try
            {
                var speedField = player.GetType().GetField("Speed",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (speedField == null)
                {
                    speedField = player.GetType().GetField("_speed",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (speedField == null)
                {
                    speedField = player.GetType().GetField("MoveSpeed",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (speedField != null)
                {
                    float current = (float)speedField.GetValue(player);
                    if (_defaultSpeed <= 0) _defaultSpeed = current;
                    speedField.SetValue(player, _tripleSpeed ? _defaultSpeed * 3f : _defaultSpeed);
                }
            }
            catch { }
        }""",
            "handle_key": """
            if (IsKeyDown(0x74)) { _tripleSpeed = !_tripleSpeed; LogToggle("三倍速", _tripleSpeed); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F5 三倍速          [" + (_tripleSpeed ? "开" : "关") + "] ║");',
        },
        "unlock_cosmetics": {
            "name": "解锁外观",
            "hotkey": "F6",
            "code": """
        // ===== 解锁外观 =====
        static bool _unlockCosmetics = false;
        static bool _cosmeticsApplied = false;
        
        static void ApplyCosmetics(object player)
        {
            if (!_unlockCosmetics || _cosmeticsApplied) return;
            try
            {
                var cosmeticType = FindType("CosmeticManager") ?? FindType("CosmeticUnlockManager");
                if (cosmeticType == null) return;
                
                var instance = cosmeticType.GetProperty("Instance",
                    BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                if (instance == null)
                {
                    instance = cosmeticType.GetField("_instance",
                        BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
                }
                if (instance == null) return;
                
                var unlockMethod = cosmeticType.GetMethod("UnlockAll",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                unlockMethod?.Invoke(instance, null);
                
                _cosmeticsApplied = true;
            }
            catch { }
        }""",
            "handle_key": """
            if (IsKeyDown(0x75)) { _unlockCosmetics = !_unlockCosmetics; if (_unlockCosmetics) _cosmeticsApplied = false; LogToggle("解锁外观", _unlockCosmetics); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F6 解锁外观        [" + (_unlockCosmetics ? "开" : "关") + "] ║");',
        },
        "freeze_timer": {
            "name": "冻结计时",
            "hotkey": "F7",
            "code": """
        // ===== 冻结计时 =====
        static bool _freezeTimer = false;
        
        static void ApplyFreezeTimer()
        {
            if (!_freezeTimer) return;
            try
            {
                var timerType = FindType("GameTimer") ?? FindType("Timer");
                if (timerType == null) return;
                
                var timeScaleProp = timerType.GetProperty("TimeScale",
                    BindingFlags.Public | BindingFlags.Static);
                if (timeScaleProp != null)
                {
                    timeScaleProp.SetValue(null, 0f);
                }
                
                var setSpeedMethod = timerType.GetMethod("SetSpeed",
                    BindingFlags.Public | BindingFlags.Static);
                setSpeedMethod?.Invoke(null, new object[] { 0f });
            }
            catch { }
        }""",
            "handle_key": """
            if (IsKeyDown(0x76)) { _freezeTimer = !_freezeTimer; LogToggle("冻结计时", _freezeTimer); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F7 冻结计时        [" + (_freezeTimer ? "开" : "关") + "] ║");',
        },
        "wallhack": {
            "name": "穿墙模式",
            "hotkey": "F8",
            "code": """
        // ===== 穿墙模式 =====
        static bool _wallhack = false;
        
        static void ApplyWallhack(object player)
        {
            try
            {
                var colliderType = player.GetType().GetField("CollisionLayer",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (colliderType == null)
                {
                    colliderType = player.GetType().GetField("_collisionLayer",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (colliderType != null)
                {
                    colliderType.SetValue(player, _wallhack ? 0u : _originalCollisionLayer);
                }
                
                if (_wallhack && _originalCollisionLayer == 0)
                {
                    _originalCollisionLayer = (uint)colliderType.GetValue(player);
                }
            }
            catch { }
        }
        static uint _originalCollisionLayer = 0;""",
            "handle_key": """
            if (IsKeyDown(0x77)) { _wallhack = !_wallhack; LogToggle("穿墙模式", _wallhack); Thread.Sleep(200); }""",
            "menu": '            Console.WriteLine("║ F8 穿墙模式        [" + (_wallhack ? "开" : "关") + "] ║");',
        },
        "item_spawner": {
            "name": "道具生成",
            "hotkey": "F9",
            "code": """
        // ===== 道具生成 =====
        static bool _itemSpawner = false;
        static List<string> _itemList = new List<string>();
        static int _selectedItem = 0;
        
        static void InitItemList()
        {
            // 从反射中自动收集道具类型
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var t in asm.GetTypes())
                {
                    if (t.Name.StartsWith("Item") && !t.IsAbstract)
                    {
                        _itemList.Add(t.Name);
                    }
                }
            }
        }
        
        static void HandleItemKeys()
        {
            if (!_itemSpawner) return;
            if (IsKeyDown(0x26)) { _selectedItem = Math.Max(0, _selectedItem - 1); Thread.Sleep(100); } // UP
            if (IsKeyDown(0x28)) { _selectedItem = Math.Min(_itemList.Count - 1, _selectedItem + 1); Thread.Sleep(100); } // DOWN
            if (IsKeyDown(0x0D)) { SpawnItem(_selectedItem); Thread.Sleep(500); } // ENTER
        }
        
        static void SpawnItem(int index)
        {
            if (index < 0 || index >= _itemList.Count) return;
            var itemName = _itemList[index];
            try
            {
                var player = _localPlayerProp?.GetValue(null);
                if (player == null) return;
                
                var invProp = player.GetType().GetProperty("InventoryComponent",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                var inv = invProp?.GetValue(player);
                if (inv == null) return;
                
                var itemType = FindType(itemName);
                if (itemType == null) return;
                
                var item = Activator.CreateInstance(itemType);
                var giveMethod = inv.GetType().GetMethod("GiveItem",
                    BindingFlags.Public | BindingFlags.Instance);
                giveMethod?.Invoke(inv, new[] { item });
                
                Console.WriteLine("[NeoForge] 生成: " + itemName);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[NeoForge] 生成失败: " + ex.Message);
            }
        }""",
            "handle_key": """
            if (IsKeyDown(0x78)) { _itemSpawner = !_itemSpawner; LogToggle("道具生成", _itemSpawner); Thread.Sleep(200); }
            HandleItemKeys();""",
            "menu": '            Console.WriteLine("║ F9 道具生成        [" + (_itemSpawner ? "开" : "关") + "] ║");',
        },
    }
    
    # 完整的 ModFeatures 类骨架
    CLASS_SKELETON = """// NeoForge 自动生成 — ModFeatures Cecil 嵌入型
// 目标: {game_name}
// 引擎: {engine_family} {engine_variant}
// 日期: {date}
// 策略: Cecil Type Clone + _Process IL_0000 call injection
// 特性: 零外部依赖 · 纯 System.Reflection · 120帧延迟初始化

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

namespace NeoForge
{{
    public static class ModFeatures
    {{
        // ===== Win32 API =====
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);
        
        static bool IsKeyDown(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
        
        // ===== 反射缓存 =====
        static Type _playerType = null;
        static PropertyInfo _localPlayerProp = null;
        static bool _initDone = false;
        static int _frameCount = 0;
        static bool _menuVisible = false;
        
        // ===== 功能开关 =====
{feature_fields}
        
        // ===== 每帧调用入口 (由 Cecil 注入到 LifecycleManager._Process) =====
        public static void OnFrame()
        {{
            _frameCount++;
            
            if (!_initDone && _frameCount > {delay_frames})
            {{
                Init();
                _initDone = true;
            }}
            
            if (!_initDone) return;
            
            if (_frameCount % 2 == 0) HandleKeys();
            if (_frameCount % 2 == 0) ApplyFeatures();
            if (_frameCount % 30 == 0) RenderMenu();
        }}
        
        // ===== 初始化 =====
        static void Init()
        {{
            try
            {{
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {{
                    foreach (var t in asm.GetTypes())
                    {{
                        if (t.Name == "Player" || t.Name.EndsWith(".Player"))
                        {{
                            _playerType = t;
                            _localPlayerProp = t.GetProperty("LocalPlayer",
                                BindingFlags.Public | BindingFlags.Static);
                            break;
                        }}
                    }}
                    if (_playerType != null) break;
                }}
                
                Console.WriteLine("[NeoForge] Init OK" + 
                    (_playerType != null ? " - Player found" : ""));
                {init_extras}
            }}
            catch (Exception ex)
            {{
                Console.WriteLine("[NeoForge] Init error: " + ex.Message);
            }}
        }}
        
        // ===== 按键处理 (30Hz) =====
        static void HandleKeys()
        {{
            if (IsKeyDown(0x70)) {{ _menuVisible = !_menuVisible; Thread.Sleep(200); }}
{handle_keys}
        }}
        
        // ===== 功能应用 (30Hz) =====
        static void ApplyFeatures()
        {{
            if (_playerType == null) return;
            try
            {{
                var player = _localPlayerProp?.GetValue(null);
                if (player == null) return;
{apply_features}
            }}
            catch {{ }}
        }}
        
{feature_implementations}
        
        // ===== 辅助方法 =====
        static void LogToggle(string name, bool state)
        {{
            Console.WriteLine("[NeoForge] " + name + ": " + (state ? "ON" : "OFF"));
        }}
        
        static Type FindType(string name)
        {{
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                foreach (var t in asm.GetTypes())
                    if (t.Name == name || t.FullName?.EndsWith("." + name) == true)
                        return t;
            return null;
        }}
        
        // ===== 控制台菜单 (每30帧) =====
        static void RenderMenu()
        {{
            if (!_menuVisible) return;
            
            Console.WriteLine();
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("|     NeoForge 修改器 v{mod_version}    |");
            Console.WriteLine("+----------------------------------+");
{menu_items}
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("| F1 = 菜单  |  END = 退出       |");
            Console.WriteLine("+----------------------------------+");
        }}
    }}
}}"""
    
    def __init__(self, config: Dict = None):
        self.config = config or {}
        self.game_name = self.config.get("game_name", "Unknown")
        self.engine_family = self.config.get("engine_family", "godot")
        self.engine_variant = self.config.get("engine_variant", "4_net")
        self.delay_frames = self.config.get("delay_frames", 120)
        self.mod_version = self.config.get("mod_version", "1.0")
    
    def generate(self, features: List[str]) -> str:
        """生成完整的 ModFeatures C# 类"""
        
        feature_fields = []
        handle_keys = []
        apply_features = []
        feature_implementations = []
        menu_items = []
        init_extras = []
        
        for feat_key in features:
            template = self.FEATURE_TEMPLATES.get(feat_key)
            if not template:
                continue
            
            # 提取字段声明
            if "static bool _" in template["code"]:
                # 收集所有静态字段
                feature_fields.append(f"        static bool _{feat_key}Mode = false;")
            
            handle_keys.append(template["handle_key"])
            apply_features.append(f"                if (_{feat_key}Mode) Apply{self._to_pascal(feat_key)}(player);")
            feature_implementations.append(template["code"])
            menu_items.append(template["menu"])
        
        # 特殊初始化
        if "item_spawner" in features:
            init_extras.append("                if (_itemList.Count == 0) InitItemList();")
        
        return self.CLASS_SKELETON.format(
            game_name=self.game_name,
            engine_family=self.engine_family,
            engine_variant=self.engine_variant,
            date=datetime.now().strftime("%Y-%m-%d %H:%M"),
            delay_frames=self.delay_frames,
            mod_version=self.mod_version,
            feature_fields="\n".join(feature_fields) if feature_fields else "        // (no features)",
            handle_keys="\n".join(handle_keys) if handle_keys else "            // (no keybinds)",
            apply_features="\n".join(apply_features) if apply_features else "                // (no features to apply)",
            feature_implementations="\n".join(feature_implementations) if feature_implementations else "",
            menu_items="\n".join(menu_items) if menu_items else '            Console.WriteLine("| (No features enabled)          |");',
            init_extras="\n".join(init_extras),
        )
    
    def save(self, features: List[str], output_path: str):
        """保存到文件"""
        code = self.generate(features)
        Path(output_path).write_text(code, encoding='utf-8')
        return output_path
    
    def _to_pascal(self, snake_key: str) -> str:
        """snake_case → PascalCase"""
        return "".join(word.capitalize() for word in snake_key.split("_"))


class CppTrainerGenerator:
    """C++ DX11 外部 Trainer 代码生成器"""
    
    TRAINER_TEMPLATE = """// NeoForge — C++ DX11 外部覆盖窗 Trainer
// 目标: {game_name} | 引擎: {engine}
// 日期: {date}
// 
// 架构: 独立 EXE — 零注入
// 渲染: D3D11 + ImGui
// 透明方案: LWA_COLORKEY + 品红
// 输入: 全局键盘钩子
//
// 编译: cmake -B build && cmake --build build --config Release

#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#define _CRT_SECURE_NO_WARNINGS

#include <windows.h>
#include <d3d11.h>
#include <dxgi.h>
#include <imgui.h>
#include <imgui_impl_win32.h>
#include <imgui_impl_dx11.h>
#include <atomic>
#include <cstdio>
#include <string>
#include <vector>
#include <thread>

#pragma comment(lib, "d3d11.lib")
#pragma comment(lib, "dxgi.lib")

// DPI Awareness
#ifndef DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
#define DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 ((DPI_AWARENESS_CONTEXT)-4)
#endif

extern IMGUI_IMPL_API LRESULT ImGui_ImplWin32_WndProcHandler(HWND, UINT, WPARAM, LPARAM);

// ===== 全局状态 =====
static FILE* g_log = nullptr;
#define LOG(fmt, ...) do {{ if(g_log) {{ fprintf(g_log, "[%s] " fmt "\\n", __TIME__, ##__VA_ARGS__); fflush(g_log); }} }} while(0)

static HWND             覆盖窗 = nullptr;
static HWND             游戏窗口 = nullptr;
static ID3D11Device*    d3d设备 = nullptr;
static ID3D11DeviceContext* d3d上下文 = nullptr;
static IDXGISwapChain*  交换链 = nullptr;
static ID3D11RenderTargetView* 渲染目标 = nullptr;
static HHOOK            键盘钩子 = nullptr;
static bool             运行中 = true;
static bool             游戏已连接 = false;
static bool             imgui就绪 = false;

// 功能开关
{feature_states}

// ===== D3D11 初始化 =====
static bool InitD3D11(HWND hWnd) {{
    DXGI_SWAP_CHAIN_DESC sd = {{}};
    sd.BufferCount = 2;
    sd.BufferDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM;
    sd.BufferUsage = DXGI_USAGE_RENDER_TARGET_OUTPUT;
    sd.OutputWindow = hWnd;
    sd.SampleDesc.Count = 1;
    sd.Windowed = TRUE;
    sd.SwapEffect = DXGI_SWAP_EFFECT_DISCARD;
    
    D3D_FEATURE_LEVEL featureLevel;
    HRESULT hr = D3D11CreateDeviceAndSwapChain(
        nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr, 0,
        nullptr, 0, D3D11_SDK_VERSION,
        &sd, &交换链, &d3d设备, &featureLevel, &d3d上下文);
    if (FAILED(hr)) return false;
    
    ID3D11Texture2D* backBuffer = nullptr;
    交换链->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&backBuffer);
    d3d设备->CreateRenderTargetView(backBuffer, nullptr, &渲染目标);
    backBuffer->Release();
    
    ImGui_ImplWin32_Init(hWnd);
    ImGui_ImplDX11_Init(d3d设备, d3d上下文);
    
    return true;
}}

// ===== 覆盖窗创建 =====
static HWND CreateOverlayWindow(HINSTANCE hInst) {{
    WNDCLASSEXW wc = {{ sizeof(WNDCLASSEXW) }};
    wc.lpfnWndProc = WndProc;
    wc.hInstance = hInst;
    wc.lpszClassName = L"NeoForgeOverlay";
    RegisterClassExW(&wc);
    
    HWND hWnd = CreateWindowExW(
        WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_TRANSPARENT,
        L"NeoForgeOverlay", L"NeoForge Trainer",
        WS_POPUP, 0, 0, 1920, 1080,
        nullptr, nullptr, hInst, nullptr);
    
    SetLayeredWindowAttributes(hWnd, RGB(255, 0, 255), 0, LWA_COLORKEY);
    return hWnd;
}}

// ===== 窗口过程 =====
static LRESULT CALLBACK WndProc(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam) {{
    if (ImGui_ImplWin32_WndProcHandler(hWnd, msg, wParam, lParam))
        return true;
    
    switch (msg) {{
    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    case WM_LBUTTONDOWN: case WM_RBUTTONDOWN: case WM_MBUTTONDOWN:
    case WM_LBUTTONUP:   case WM_RBUTTONUP:   case WM_MBUTTONUP:
    case WM_MOUSEMOVE:   case WM_MOUSEWHEEL:
        if (ImGui::GetCurrentContext() && ImGui::GetIO().WantCaptureMouse)
            return 0;
        break;
    }}
    return DefWindowProcW(hWnd, msg, wParam, lParam);
}}

// ===== 键盘钩子 =====
static LRESULT CALLBACK KeyboardProc(int nCode, WPARAM wParam, LPARAM lParam) {{
    if (nCode >= 0 && wParam == WM_KEYDOWN) {{
        KBDLLHOOKSTRUCT* kb = (KBDLLHOOKSTRUCT*)lParam;
        {key_handlers}
    }}
    return CallNextHookEx(nullptr, nCode, wParam, lParam);
}}

// ===== 渲染菜单 =====
static void RenderMenu() {{
    if (!菜单可见) return;
    
    ImGui::SetNextWindowSize(ImVec2(380, 520), ImGuiCond_FirstUseEver);
    ImGui::Begin("NeoForge 修改器", nullptr,
        ImGuiWindowFlags_NoResize | ImGuiWindowFlags_NoCollapse);
    
    ImGui::TextColored(ImVec4(1, 1, 0, 1), "NeoForge Trainer v{mod_version}");
    ImGui::SameLine();
    ImGui::TextColored(游戏已连接 ? ImVec4(0,1,0,1) : ImVec4(1,0,0,1),
        " %s", 游戏已连接 ? "Connected" : "Waiting");
    
    ImGui::Separator();
    
    {menu_widgets}
    
    ImGui::End();
}}

// ===== 每帧更新 =====
static void UpdateOverlay() {{
    RECT gameRect;
    if (GetWindowRect(游戏窗口, &gameRect)) {{
        int w = gameRect.right - gameRect.left;
        int h = gameRect.bottom - gameRect.top;
        SetWindowPos(覆盖窗, HWND_TOPMOST,
            gameRect.left, gameRect.top, w, h,
            SWP_NOACTIVATE);
    }}
    
    // 动态切换点击穿透
    bool anyOpen = 菜单可见;
    LONG want = anyOpen
        ? (WS_EX_TOPMOST | WS_EX_LAYERED | WS_EX_TOOLWINDOW)
        : (WS_EX_TOPMOST | WS_EX_TRANSPARENT | WS_EX_LAYERED | WS_EX_TOOLWINDOW);
    SetWindowLongW(覆盖窗, GWL_EXSTYLE, want);
    SetLayeredWindowAttributes(覆盖窗, RGB(255,0,255), 0, LWA_COLORKEY);
    
    RECT cr; GetClientRect(覆盖窗, &cr);
    ImGui::GetIO().DisplaySize = ImVec2((float)(cr.right-cr.left), (float)(cr.bottom-cr.top));
}}

// ===== 进程检测 =====
static bool FindGameWindow() {{
    游戏窗口 = FindWindowW(nullptr, L"{window_title}");
    if (!游戏窗口) {{
        EnumWindows([](HWND hWnd, LPARAM lp) -> BOOL {{
            wchar_t title[256];
            GetWindowTextW(hWnd, title, 256);
            if (wcsstr(title, L"{window_title_part}")) {{
                *(HWND*)lp = hWnd;
                return FALSE;
            }}
            return TRUE;
        }}, (LPARAM)&游戏窗口);
    }}
    return 游戏窗口 != nullptr;
}}

// ===== 主入口 =====
int WINAPI WinMain(HINSTANCE hInst, HINSTANCE, LPSTR, int nShow) {{
    // DPI
    HMODULE hUser32 = GetModuleHandleW(L"user32.dll");
    auto pDPI = (BOOL(WINAPI*)(DPI_AWARENESS_CONTEXT))
        GetProcAddress(hUser32, "SetProcessDpiAwarenessContext");
    if (pDPI) pDPI(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
    else SetProcessDPIAware();
    
    // 日志
    g_log = fopen("neoforge_trainer.log", "w");
    LOG("NeoForge Trainer started");
    
    // 覆盖窗
    覆盖窗 = CreateOverlayWindow(hInst);
    if (!InitD3D11(覆盖窗)) {{
        LOG("D3D11 init failed");
        return 1;
    }}
    
    // 键盘钩子
    键盘钩子 = SetWindowsHookExW(WH_KEYBOARD_LL, KeyboardProc, hInst, 0);
    
    // ImGui 配置
    ImGui::GetIO().IniFilename = nullptr;
    ImGui::StyleColorsDark();
    
    LOG("Trainer initialized — waiting for game...");
    
    // 主循环
    MSG msg = {{}};
    while (运行中) {{
        while (PeekMessageW(&msg, nullptr, 0, 0, PM_REMOVE)) {{
            TranslateMessage(&msg);
            DispatchMessageW(&msg);
            if (msg.message == WM_QUIT) 运行中 = false;
        }}
        
        if (!运行中) break;
        
        // 检测游戏
        if (!游戏已连接) {{
            游戏已连接 = FindGameWindow();
            if (!游戏已连接) {{
                std::this_thread::sleep_for(std::chrono::milliseconds(500));
                continue;
            }}
            LOG("Game found");
        }}
        
        // 检查游戏退出
        if (!IsWindow(游戏窗口)) {{
            游戏已连接 = false;
            菜单可见 = false;
            LOG("Game closed");
            continue;
        }}
        
        // 更新覆盖窗位置
        UpdateOverlay();
        
        // 渲染
        ImGui_ImplDX11_NewFrame();
        ImGui_ImplWin32_NewFrame();
        ImGui::NewFrame();
        
        RenderMenu();
        
        ImGui::Render();
        float clearColor[4] = {{ 1.0f, 0.0f, 1.0f, 1.0f }};  // 品红 = 透明
        d3d上下文->OMSetRenderTargets(1, &渲染目标, nullptr);
        d3d上下文->ClearRenderTargetView(渲染目标, clearColor);
        ImGui_ImplDX11_RenderDrawData(ImGui::GetDrawData());
        
        交换链->Present(1, 0);  // VSync
        
        std::this_thread::sleep_for(std::chrono::milliseconds(1));
    }}
    
    // 清理
    if (键盘钩子) UnhookWindowsHookEx(键盘钩子);
    ImGui_ImplDX11_Shutdown();
    ImGui_ImplWin32_Shutdown();
    if (渲染目标) 渲染目标->Release();
    if (交换链) 交换链->Release();
    if (d3d上下文) d3d上下文->Release();
    if (d3d设备) d3d设备->Release();
    DestroyWindow(覆盖窗);
    if (g_log) fclose(g_log);
    
    return 0;
}}
"""
    
    def generate(self, features: List[str], game_name: str = "Unknown",
                 window_title: str = "", mod_version: str = "1.0") -> str:
        """生成 C++ Trainer"""
        
        feature_states = self._generate_feature_states(features)
        key_handlers = self._generate_key_handlers(features)
        menu_widgets = self._generate_menu_widgets(features)
        
        return self.TRAINER_TEMPLATE.format(
            game_name=game_name,
            engine="Godot 4 .NET",
            date=datetime.now().strftime("%Y-%m-%d"),
            mod_version=mod_version,
            window_title=window_title or game_name,
            window_title_part=game_name[:8] if game_name else "Game",
            feature_states=feature_states,
            key_handlers=key_handlers,
            menu_widgets=menu_widgets,
        )
    
    def _generate_feature_states(self, features: List[str]) -> str:
        lines = ["static std::atomic<bool> 菜单可见{ false };"]
        for f in features:
            key = f.replace(" ", "")
            lines.append(f"static std::atomic<bool> {key}{{ false }};")
        return "\n".join(lines)
    
    def _generate_key_handlers(self, features: List[str]) -> str:
        lines = [
            'if (kb->vkCode == VK_F1) { 菜单可见 = !菜单可见; }',
        ]
        for i, f in enumerate(features):
            vk = f"VK_F{i+2}"
            key = f.replace(" ", "")
            lines.append(f"if (kb->vkCode == {vk}) {{ {key} = !{key}; LOG(\"{f}: %s\", {key} ? \"ON\" : \"OFF\"); }}")
        return "\n        ".join(lines)
    
    def _generate_menu_widgets(self, features: List[str]) -> str:
        lines = []
        for i, f in enumerate(features):
            key = f.replace(" ", "")
            vk = f"F{i+2}"
            lines.append(f'    ImGui::Checkbox("{vk} {f}", (bool*)&{key});')
        return "\n".join(lines)
