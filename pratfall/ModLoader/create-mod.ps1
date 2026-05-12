# 创建新 Mod 项目脚本 🦐
param(
    [Parameter(Mandatory=$true)]
    [string]$Name,
    
    [Parameter(Mandatory=$true)]
    [string]$Author,
    
    [string]$Description = "A Pratfall mod"
)

Write-Host "╔══════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║  🦐 创建新 Mod 项目                          ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

$modRoot = "D:\Steam\steamapps\common\Pratfall\ModLoader"
$modDir = "$modRoot\$Name"

# 检查目录是否已存在
if (Test-Path $modDir) {
    Write-Host "❌ Mod 目录已存在: $modDir" -ForegroundColor Red
    exit 1
}

# 创建目录
New-Item -Path $modDir -ItemType Directory | Out-Null
Write-Host "📁 创建目录: $modDir" -ForegroundColor Gray

# 创建 .csproj 文件
$csproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <AssemblyName>$Name</AssemblyName>
    <RootNamespace>$Name</RootNamespace>
    <OutputType>Library</OutputType>
    <EnableDynamicLoading>true</EnableDynamicLoading>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\ModAPI\ModAPI.csproj" />
  </ItemGroup>
</Project>
"@

$csproj | Set-Content "$modDir\$Name.csproj" -Encoding UTF8
Write-Host "📄 创建: $Name.csproj" -ForegroundColor Gray

# 创建 Mod 主文件
$modCode = @"
using HarmonyLib;
using PratfallModAPI;

namespace $Name;

/// <summary>
/// $Description
/// Author: $Author
/// </summary>
public class Mod : IMod
{
    public string Name => "$Name";
    public string Version => "1.0.0";
    public string Author => "$Author";

    public void OnLoad(ModContext ctx)
    {
        Console.WriteLine("[$Name] Initializing...");

        // TODO: 在这里添加你的 Harmony 补丁
        
        // 示例: 按名称 patch 方法
        // ctx.Patch("FirstPersonMovementComponent", "Jump",
        //     postfix: new HarmonyMethod(GetType(), nameof(JumpPostfix)));
        
        Console.WriteLine("[$Name] Loaded!");
    }

    public void OnUnload()
    {
        Console.WriteLine("[$Name] Unloaded");
    }

    // 示例: 补丁方法
    // static void JumpPostfix(object __instance)
    // {
    //     var rb = __instance.GetType()
    //         .GetField("_rigidBody", BindingFlags.NonPublic | BindingFlags.Instance)
    //         ?.GetValue(__instance) as Godot.RigidBody3D;
    //     rb?.ApplyCentralImpulse(new Godot.Vector3(0, 15f, 0));
    // }
}
"@

$modCode | Set-Content "$modDir\Mod.cs" -Encoding UTF8
Write-Host "📄 创建: Mod.cs" -ForegroundColor Gray

Write-Host ""
Write-Host "╔══════════════════════════════════════════════╗" -ForegroundColor Green
Write-Host "║  ✅ Mod 项目创建成功！                        ║" -ForegroundColor Green
Write-Host "║                                              ║" -ForegroundColor Green
Write-Host "║  项目位置: $modDir" -ForegroundColor Green
Write-Host "║                                              ║" -ForegroundColor Green
Write-Host "║  下一步:                                     ║" -ForegroundColor Green
Write-Host "║  1. 编辑 $modDir\Mod.cs" -ForegroundColor Green
Write-Host "║  2. 运行 build_and_inject.ps1 构建并注入      ║" -ForegroundColor Green
Write-Host "║  3. 启动游戏测试！                            ║" -ForegroundColor Green
Write-Host "╚══════════════════════════════════════════════╝" -ForegroundColor Green
