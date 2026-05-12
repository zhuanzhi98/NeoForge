# Pratfall Mod Loader 🎮

基于 **Harmony 运行时补丁** 的 Pratfall 游戏 Mod 框架。

## ✨ 特性

- 🔧 **零修改游戏文件** — 使用 IL 注入 + Harmony 运行时补丁
- 🎯 **精确的方法级补丁** — Prefix/Postfix/Transpiler 全支持
- 🔍 **强大的反射 API** — 访问任何游戏内部字段/方法/属性
- 📦 **简单的 Mod 开发** — 实现 `IMod` 接口即可
- 🎨 **丰富的游戏常量** — 30+ 物品、87 装饰、37 统计 ID
- 🔌 **可叠加** — 多个 Mod 各自 patch 不同方法，互不冲突

## 🚀 快速开始

### 玩家使用

```powershell
# 1. 构建所有项目
./build.ps1

# 2. 注入 Mod Loader 到游戏
./inject.ps1

# 3. 启动游戏（Mod 自动加载）
# 直接运行 Pratfall.exe 即可！
```

### 开发者创建新 Mod

```powershell
# 一键创建新 mod 项目
./create-mod.ps1 -Name "MyCoolMod" -Author "YourName"

# 编辑 MyCoolMod/MyCoolMod.cs
# 构建
dotnet build MyCoolMod/MyCoolMod.csproj -c Release -o build/loader/mods
```

## 📁 项目结构

```
PratfallMod/
├── PratfallMod.sln              # 解决方案
├── build.ps1                    # 构建脚本
├── inject.ps1                   # 注入脚本
├── create-mod.ps1               # 新建 mod 模板
│
├── ModAPI/                      # 共享 API 库
│   ├── IMod.cs                  # Mod 接口
│   ├── ModContext.cs            # 核心 API
│   └── GameAPI.cs               # 游戏常量
│
├── ModLoader/                   # Mod 加载器（注入到游戏）
│   └── ModEntry.cs              # 入口点
│
├── PatchGame/                   # IL 注入工具
│   └── Program.cs               # 修改游戏 DLL
│
├── ExampleMod/                  # 示例 Mod
├── CosmeticUnlocker/            # 装饰解锁器
│
└── build/loader/                # 构建产物
    ├── lib/
    │   ├── 0Harmony.dll
    │   └── PratfallModAPI.dll
    └── mods/
        ├── ExampleMod.dll
        └── CosmeticUnlocker.dll
```

## 📖 Mod 开发指南

### 最小示例

```csharp
using HarmonyLib;
using PratfallModAPI;

public class MyMod : IMod
{
    public string Name => "My Mod";
    public string Version => "1.0.0";
    public string Author => "Me";

    public void OnLoad(ModContext ctx)
    {
        // 按名称 patch 方法
        ctx.Patch("FirstPersonMovementComponent", "Jump",
            postfix: new HarmonyMethod(GetType(), nameof(JumpPostfix)));
    }

    static void JumpPostfix(object __instance)
    {
        // 超级跳跃
        var rb = __instance.GetType()
            .GetField("_rigidBody", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(__instance) as Godot.RigidBody3D;
        rb?.ApplyCentralImpulse(new Godot.Vector3(0, 15f, 0));
    }
}
```

### 核心 API

```csharp
// Patch 方法
ctx.Patch("TypeName", "MethodName", prefix: ..., postfix: ...);

// 反射访问
var health = ctx.GetField<float>(playerInstance, "_currentHealth");
ctx.SetField(playerInstance, "_health", 100f);
ctx.CallMethod(playerInstance, "ResetHealth");

// 查找类型
var type = ctx.FindType("PlayerHealthComponent");

// 游戏常量
string itemId = GameAPI.ItemIds.DrillLauncher;
```

## 🔧 技术架构

### 注入流程

```
Pratfall.exe 启动
    ↓
GameEntry._Ready() 被调用
    ↓
[IL注入] 调用 LoadMods()
    ↓
加载 PratfallItemSpawner.dll
    ↓
ModEntry.Load() 执行
    ↓
初始化 Harmony
    ↓
扫描 mods/ 目录
    ↓
加载每个 Mod DLL
    ↓
调用 IMod.OnLoad()
    ↓
应用 Harmony 补丁
    ↓
游戏运行（Mod 生效）
```

### 关键技术

1. **IL 注入** — 使用 dnlib 修改 `Pratfall.dll`，在 `GameEntry._Ready()` 中注入调用
2. **Harmony 补丁** — 运行时修改游戏方法行为
3. **反射 API** — 访问游戏内部状态
4. **Assembly.LoadFrom** — 动态加载 Mod DLL

## ⚠️ 注意事项

- 注入后会生成 `Pratfall.dll.bak` 备份文件
- 如需恢复原始游戏，删除 `Pratfall.dll` 并将 `.bak` 重命名
- Mod 只影响客户端，不影响多人游戏
- 多个 Mod 可叠加，但避免 patch 同一个方法
- 游戏更新后需要重新注入

## 📄 许可证

MIT License — 自由使用和修改
