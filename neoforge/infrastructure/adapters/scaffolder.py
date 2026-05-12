"""
NeoForge 项目脚手架生成器

自动生成完整的 Mod 项目目录结构:
- Godot .NET Cecil 注入项目
- C++ Native Trainer 项目
- Harmony Mod 项目
"""

from __future__ import annotations
from pathlib import Path
from typing import Dict, List, Optional, Any
import os
import shutil
from datetime import datetime


class ProjectScaffolder:
    """项目脚手架生成器"""
    
    def __init__(self, output_dir: str = "/data/neoforge/output"):
        self.output_dir = Path(output_dir)
        self.output_dir.mkdir(parents=True, exist_ok=True)
    
    def scaffold_cecil_injector(self, game_name: str, 
                                 game_dll: str = "game.dll") -> Path:
        """生成 Cecil 注入器项目"""
        proj_dir = self.output_dir / f"{game_name}_cecil_injector"
        proj_dir.mkdir(parents=True, exist_ok=True)
        
        # .csproj
        csproj = proj_dir / f"{game_name}Injector.csproj"
        csproj.write_text(self._cecil_csproj_template())
        
        # Program.cs
        program = proj_dir / "Program.cs"
        program.write_text(self._cecil_program_template())
        
        # Injector.cs
        injector = proj_dir / "Injector.cs"
        injector.write_text(self._cecil_injector_class_template(game_name))
        
        # ModFeatures.cs
        features = proj_dir / "ModFeatures.cs"
        features.write_text(self._modfeatures_template(game_name))
        
        # README
        readme = proj_dir / "README.md"
        readme.write_text(self._readme_template(game_name, "cecil"))
        
        # build script
        build = proj_dir / "build.bat"
        build.write_text(self._build_bat_template(game_name))
        
        return proj_dir
    
    def scaffold_native_trainer(self, game_name: str,
                                 window_title: str = "") -> Path:
        """生成 C++ Native Trainer 项目"""
        proj_dir = self.output_dir / f"{game_name}_trainer"
        src_dir = proj_dir / "src"
        src_dir.mkdir(parents=True, exist_ok=True)
        
        # CMakeLists.txt
        cmake = proj_dir / "CMakeLists.txt"
        cmake.write_text(self._cmake_template(game_name))
        
        # main.cpp
        main_cpp = src_dir / "main.cpp"
        main_cpp.write_text(self._trainer_main_template(game_name, window_title))
        
        # memory.h / memory.cpp
        memory_h = src_dir / "memory.h"
        memory_h.write_text(self._memory_h_template())
        
        memory_cpp = src_dir / "memory.cpp"
        memory_cpp.write_text(self._memory_cpp_template())
        
        # overlay.h / overlay.cpp
        overlay_h = src_dir / "overlay.h"
        overlay_h.write_text(self._overlay_h_template())
        
        overlay_cpp = src_dir / "overlay.cpp"
        overlay_cpp.write_text(self._overlay_cpp_template())
        
        # features.h / features.cpp
        features_h = src_dir / "features.h"
        features_h.write_text(self._features_h_template())
        
        features_cpp = src_dir / "features.cpp"
        features_cpp.write_text(self._features_cpp_template())
        
        # README
        readme = proj_dir / "README.md"
        readme.write_text(self._readme_template(game_name, "trainer"))
        
        return proj_dir
    
    def scaffold_harmony_mod(self, game_name: str) -> Path:
        """生成 Harmony Mod 项目"""
        proj_dir = self.output_dir / f"{game_name}_harmony"
        proj_dir.mkdir(parents=True, exist_ok=True)
        
        csproj = proj_dir / f"{game_name}Mod.csproj"
        csproj.write_text(self._harmony_csproj_template(game_name))
        
        plugin = proj_dir / "Plugin.cs"
        plugin.write_text(self._harmony_plugin_template(game_name))
        
        patches = proj_dir / "Patches.cs"
        patches.write_text(self._harmony_patches_template(game_name))
        
        readme = proj_dir / "README.md"
        readme.write_text(self._readme_template(game_name, "harmony"))
        
        return proj_dir
    
    # ═══════════════════════════════════════════════════════════
    # 模板方法
    # ═══════════════════════════════════════════════════════════
    
    def _cecil_csproj_template(self) -> str:
        return '''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Mono.Cecil" Version="0.11.6" />
  </ItemGroup>
</Project>'''
    
    def _cecil_program_template(self) -> str:
        return '''using System;
using Mono.Cecil;
using Mono.Cecil.Cil;

Console.WriteLine("=== NeoForge Cecil Injector ===");
Console.WriteLine();

if (args.Length < 1)
{
    Console.Error.WriteLine("Usage: injector <game.dll>");
    return 1;
}

var dllPath = args[0];
Console.WriteLine($"Target: {dllPath}");

try
{
    var injector = new Injector(dllPath);
    injector.Run();
    Console.WriteLine();
    Console.WriteLine("[OK] Injection complete!");
    Console.WriteLine($"Backup: {injector.BackupPath}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"[FAIL] {ex.Message}");
    return 1;
}'''
    
    def _cecil_injector_class_template(self, game_name: str) -> str:
        return f'''using Mono.Cecil;
using Mono.Cecil.Cil;

public class Injector
{{
    private readonly string _dllPath;
    private AssemblyDefinition _assembly;
    
    public string BackupPath {{ get; private set; }}
    
    public Injector(string dllPath)
    {{
        _dllPath = dllPath;
    }}
    
    public void Run()
    {{
        // 1. Backup
        BackupPath = _dllPath + ".neoforge_backup";
        if (!File.Exists(BackupPath))
            File.Copy(_dllPath, BackupPath);
        Console.WriteLine($"[1/4] Backup: {{Path.GetFileName(BackupPath)}}");
        
        // 2. Load
        _assembly = AssemblyDefinition.ReadAssembly(_dllPath,
            new ReaderParameters {{ ReadWrite = true }});
        Console.WriteLine("[2/4] DLL loaded");
        
        // 3. Clone ModFeatures
        CloneModFeatures();
        Console.WriteLine("[3/4] ModFeatures cloned");
        
        // 4. Inject call
        InjectProcessHook();
        Console.WriteLine("[4/4] call injected");
        
        // Save
        _assembly.Write();
        Console.WriteLine("Saved!");
    }}
    
    private void CloneModFeatures()
    {{
        // Clone the ModFeatures type from our assembly
        var sourceType = typeof(ModFeatures);
        var sourceAsm = AssemblyDefinition.ReadAssembly(
            sourceType.Assembly.Location);
        
        var sourceTypeDef = sourceAsm.MainModule.Types
            .First(t => t.Name == "ModFeatures");
        
        // Deep clone
        var cloned = CloneType(sourceTypeDef, _assembly.MainModule);
        _assembly.MainModule.Types.Add(cloned);
    }}
    
    private TypeDefinition CloneType(TypeDefinition source, ModuleDefinition targetModule)
    {{
        var result = new TypeDefinition(
            source.Namespace, source.Name,
            source.Attributes,
            targetModule.ImportReference(source.BaseType));
        
        // Clone fields
        foreach (var field in source.Fields)
        {{
            var newField = new FieldDefinition(
                field.Name, field.Attributes,
                targetModule.ImportReference(field.FieldType));
            result.Fields.Add(newField);
        }}
        
        // Clone methods
        foreach (var method in source.Methods)
        {{
            if (method.IsConstructor) continue;
            var newMethod = new MethodDefinition(
                method.Name, method.Attributes,
                targetModule.ImportReference(method.ReturnType));
            
            foreach (var param in method.Parameters)
            {{
                newMethod.Parameters.Add(new ParameterDefinition(
                    targetModule.ImportReference(param.ParameterType)));
            }}
            
            // Clone IL body
            if (method.HasBody)
            {{
                newMethod.Body = new MethodBody(newMethod);
                var ilMap = new Dictionary<Instruction, Instruction>();
                
                foreach (var inst in method.Body.Instructions)
                {{
                    var newInst = CloneInstruction(inst, targetModule, ilMap);
                    newMethod.Body.Instructions.Add(newInst);
                    ilMap[inst] = newInst;
                }}
                
                // Remap branches
                foreach (var inst in newMethod.Body.Instructions)
                {{
                    if (inst.Operand is Instruction target && ilMap.ContainsKey(target))
                        inst.Operand = ilMap[target];
                }}
            }}
            
            result.Methods.Add(newMethod);
        }}
        
        return result;
    }}
    
    private Instruction CloneInstruction(Instruction inst, ModuleDefinition mod,
                                          Dictionary<Instruction, Instruction> map)
    {{
        var op = inst.OpCode;
        var operand = inst.Operand;
        
        if (operand == null)
            return Instruction.Create(op);
        
        if (operand is TypeReference tr)
            return Instruction.Create(op, mod.ImportReference(tr));
        if (operand is MethodReference mr)
            return Instruction.Create(op, mod.ImportReference(mr));
        if (operand is FieldReference fr)
            return Instruction.Create(op, mod.ImportReference(fr));
        if (operand is string s)
            return Instruction.Create(op, s);
        if (operand is int i)
            return Instruction.Create(op, i);
        if (operand is long l)
            return Instruction.Create(op, l);
        if (operand is float f)
            return Instruction.Create(op, f);
        if (operand is double d)
            return Instruction.Create(op, d);
        
        // Preserve instruction references (will be remapped later)
        return Instruction.Create(op, inst);
    }}
    
    private void InjectProcessHook()
    {{
        var lifecycleType = _assembly.MainModule.Types
            .FirstOrDefault(t => t.Name == "LifecycleManager");
        
        if (lifecycleType == null)
        {{
            Console.WriteLine("Warning: LifecycleManager not found");
            return;
        }}
        
        var processMethod = lifecycleType.Methods
            .FirstOrDefault(m => m.Name == "_Process");
        
        if (processMethod == null)
        {{
            Console.WriteLine("Warning: _Process not found");
            return;
        }}
        
        var modFeatures = _assembly.MainModule.Types
            .First(t => t.Name == "ModFeatures");
        var onFrame = modFeatures.Methods
            .First(m => m.Name == "OnFrame");
        
        var il = processMethod.Body.GetILProcessor();
        var first = processMethod.Body.Instructions[0];
        
        il.InsertBefore(first,
            Instruction.Create(OpCodes.Call,
            _assembly.MainModule.ImportReference(onFrame)));
        
        Console.WriteLine("  -> Injected at IL_0000");
    }}
}}'''
    
    def _modfeatures_template(self, game_name: str) -> str:
        return f'''// ModFeatures for {game_name}
// Auto-generated by NeoForge Scaffolder

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

public static class ModFeatures
{{
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int vKey);
    static bool IsKeyDown(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;

    static bool _godMode = false;
    static bool _superJump = false;
    static bool _zeroGravity = false;
    static bool _menuVisible = false;
    
    static Type _playerType = null;
    static PropertyInfo _localPlayerProp = null;
    static bool _initDone = false;
    static int _frameCount = 0;

    public static void OnFrame()
    {{
        _frameCount++;
        if (!_initDone && _frameCount > 120) {{ Init(); _initDone = true; }}
        if (!_initDone) return;
        if (_frameCount % 2 == 0) HandleKeys();
        if (_frameCount % 2 == 0) ApplyFeatures();
        if (_frameCount % 30 == 0) RenderMenu();
    }}

    static void Init()
    {{
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            foreach (var t in asm.GetTypes())
                if (t.Name == "Player")
                {{
                    _playerType = t;
                    _localPlayerProp = t.GetProperty("LocalPlayer",
                        BindingFlags.Public | BindingFlags.Static);
                    break;
                }}
    }}

    static void HandleKeys()
    {{
        if (IsKeyDown(0x70)) {{ _menuVisible = !_menuVisible; Thread.Sleep(200); }}
        if (IsKeyDown(0x71)) {{ _godMode = !_godMode; Thread.Sleep(200); }}
        if (IsKeyDown(0x72)) {{ _superJump = !_superJump; Thread.Sleep(200); }}
        if (IsKeyDown(0x73)) {{ _zeroGravity = !_zeroGravity; Thread.Sleep(200); }}
    }}

    static void ApplyFeatures()
    {{
        if (_playerType == null) return;
        var player = _localPlayerProp?.GetValue(null);
        if (player == null) return;
    }}

    static void RenderMenu()
    {{
        if (!_menuVisible) return;
        Console.WriteLine("=== ModFeatures Menu ===");
        Console.WriteLine($"God: {{(_godMode ? "ON" : "OFF")}}");
        Console.WriteLine($"Jump: {{(_superJump ? "ON" : "OFF")}}");
        Console.WriteLine($"Gravity: {{(_zeroGravity ? "ON" : "OFF")}}");
    }}
}}'''
    
    def _readme_template(self, game_name: str, project_type: str) -> str:
        build_cmd = "dotnet build" if project_type in ("cecil", "harmony") else "cmake --build"
        return f'''# {game_name} {project_type.title()} Mod

Generated by NeoForge Scaffolder.

## Build
```bash
{build_cmd}
```

## Usage
{give_usage(project_type, game_name)}

## Features
- God Mode (F2)
- Super Jump (F3)
- Zero Gravity (F4)
'''
    
    def _build_bat_template(self, game_name: str) -> str:
        return f'''@echo off
echo Building {game_name} Cecil Injector...
dotnet build -c Release
if %ERRORLEVEL% EQU 0 (
    echo Build successful!
    echo Run: dotnet run -- game.dll
) else (
    echo Build failed!
)
pause
'''
    
    def _cmake_template(self, game_name: str) -> str:
        return f'''cmake_minimum_required(VERSION 3.16)
project({game_name}Trainer)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

add_executable({game_name}Trainer WIN32
    src/main.cpp
    src/memory.cpp
    src/overlay.cpp
    src/features.cpp
)

target_include_directories({game_name}Trainer PRIVATE src)

target_link_libraries({game_name}Trainer PRIVATE
    d3d11
    dxgi
)
'''
    
    def _trainer_main_template(self, game_name: str, window_title: str) -> str:
        title = window_title or game_name
        return f'''// {game_name} Native Trainer
#include "memory.h"
#include "overlay.h"
#include "features.h"

int WINAPI WinMain(HINSTANCE hInst, HINSTANCE, LPSTR, int)
{{
    Overlay overlay("{title}");
    if (!overlay.Initialize()) return 1;
    overlay.Run();
    return 0;
}}
'''
    
    def _memory_h_template(self) -> str:
        return '''#pragma once
#include <windows.h>
#include <vector>

class Memory {
public:
    static bool OpenProcess(const wchar_t* name);
    static bool Read(uintptr_t addr, void* buf, size_t size);
    static bool Write(uintptr_t addr, void* buf, size_t size);
    static uintptr_t FindPattern(const char* pattern, const char* mask);
    static void Close();
private:
    static HANDLE hProcess;
    static uintptr_t baseAddress;
    static size_t moduleSize;
};
'''
    
    def _memory_cpp_template(self) -> str:
        return '''#include "memory.h"
#include <tlhelp32.h>

HANDLE Memory::hProcess = nullptr;
uintptr_t Memory::baseAddress = 0;
size_t Memory::moduleSize = 0;

bool Memory::OpenProcess(const wchar_t* name) {
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snap == INVALID_HANDLE_VALUE) return false;
    
    PROCESSENTRY32W pe = { sizeof(pe) };
    bool found = false;
    DWORD pid = 0;
    
    if (Process32FirstW(snap, &pe)) {
        do {
            if (wcscmp(pe.szExeFile, name) == 0) {
                pid = pe.th32ProcessID;
                found = true;
                break;
            }
        } while (Process32NextW(snap, &pe));
    }
    CloseHandle(snap);
    
    if (!found) return false;
    
    hProcess = OpenProcess(
        PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_VM_OPERATION,
        FALSE, pid);
    
    return hProcess != nullptr;
}

bool Memory::Read(uintptr_t addr, void* buf, size_t size) {
    SIZE_T read;
    return ReadProcessMemory(hProcess, (LPCVOID)addr, buf, size, &read);
}

bool Memory::Write(uintptr_t addr, void* buf, size_t size) {
    SIZE_T written;
    return WriteProcessMemory(hProcess, (LPVOID)addr, buf, size, &written);
}

void Memory::Close() {
    if (hProcess) { CloseHandle(hProcess); hProcess = nullptr; }
}
'''
    
    def _overlay_h_template(self) -> str:
        return '''#pragma once
#include <windows.h>
#include <d3d11.h>

class Overlay {
public:
    Overlay(const char* title);
    ~Overlay();
    bool Initialize();
    void Run();
private:
    const char* title;
    HWND hWnd;
    ID3D11Device* device;
    ID3D11DeviceContext* context;
    IDXGISwapChain* swapchain;
    ID3D11RenderTargetView* rtv;
    bool running;
    
    bool InitWindow();
    bool InitD3D11();
    void Render();
    static LRESULT CALLBACK WndProc(HWND, UINT, WPARAM, LPARAM);
};
'''
    
    def _overlay_cpp_template(self) -> str:
        return '''#include "overlay.h"

Overlay::Overlay(const char* t) : title(t), hWnd(nullptr),
    device(nullptr), context(nullptr), swapchain(nullptr),
    rtv(nullptr), running(false) {}

Overlay::~Overlay() {
    if (rtv) rtv->Release();
    if (swapchain) swapchain->Release();
    if (context) context->Release();
    if (device) device->Release();
}

bool Overlay::Initialize() {
    return InitWindow() && InitD3D11();
}

bool Overlay::InitWindow() {
    WNDCLASSEX wc = {sizeof(WNDCLASSEX)};
    wc.lpfnWndProc = WndProc;
    wc.lpszClassName = L"NFTrainer";
    RegisterClassEx(&wc);
    hWnd = CreateWindowEx(WS_EX_TOPMOST|WS_EX_TOOLWINDOW|WS_EX_LAYERED|WS_EX_TRANSPARENT,
        L"NFTrainer", L"", WS_POPUP, 0,0,1920,1080, nullptr,nullptr,nullptr,nullptr);
    SetLayeredWindowAttributes(hWnd, RGB(255,0,255), 0, LWA_COLORKEY);
    return hWnd != nullptr;
}

bool Overlay::InitD3D11() { return true; }
void Overlay::Run() { running = true; MSG msg; while(running) {
    while(PeekMessage(&msg,nullptr,0,0,PM_REMOVE)){TranslateMessage(&msg);DispatchMessage(&msg);}
    Render(); Sleep(1);
}}
void Overlay::Render() {}
LRESULT CALLBACK Overlay::WndProc(HWND h, UINT m, WPARAM w, LPARAM l)
{ return DefWindowProc(h,m,w,l); }
'''
    
    def _features_h_template(self) -> str:
        return '''#pragma once

namespace Features {
    void ToggleGodMode();
    void ToggleSuperJump();
    void ToggleZeroGravity();
    void ApplyAll();
}
'''
    
    def _features_cpp_template(self) -> str:
        return '''#include "features.h"

namespace Features {
    static bool godMode = false;
    static bool superJump = false;
    static bool zeroGravity = false;
    
    void ToggleGodMode() { godMode = !godMode; }
    void ToggleSuperJump() { superJump = !superJump; }
    void ToggleZeroGravity() { zeroGravity = !zeroGravity; }
    void ApplyAll() { /* apply features */ }
}
'''
    
    def _harmony_csproj_template(self, game_name: str) -> str:
        return f'''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="HarmonyX" Version="2.13.0" />
  </ItemGroup>
</Project>'''
    
    def _harmony_plugin_template(self, game_name: str) -> str:
        return f'''using HarmonyLib;

namespace {game_name}Mod;

public class Plugin
{{
    private static Harmony harmony;
    
    public static void Load()
    {{
        harmony = new Harmony("{game_name}.mod");
        harmony.PatchAll();
    }}
    
    public static void Unload()
    {{
        harmony?.UnpatchAll();
    }}
}}
'''
    
    def _harmony_patches_template(self, game_name: str) -> str:
        return f'''using HarmonyLib;

namespace {game_name}Mod;

[HarmonyPatch]
public class GamePatches
{{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(Player), "TakeDamage")]
    static bool GodMode() => !Features.GodMode;
}}

public static class Features
{{
    public static bool GodMode = false;
    public static bool SuperJump = false;
}}
'''


def give_usage(project_type: str, game_name: str) -> str:
    """生成使用说明"""
    if project_type == "cecil":
        return "# Build and run: dotnet build -c Release && dotnet run -- game.dll"
    elif project_type == "trainer":
        return "# Build: mkdir build && cd build && cmake .. && cmake --build . --config Release"
    else:
        return "# Build: dotnet build -c Release"
