using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using PratfallModAPI;

namespace ExampleMod;

/// <summary>
/// 示例 Mod — 安全的本地修改，不影响联机
/// </summary>
public class Mod : IMod
{
    public string Name => "Example Mod";
    public string Version => "1.0.0";
    public string Author => "PratfallModTeam";

    public void OnLoad(ModContext ctx)
    {
        Console.WriteLine("[ExampleMod] Initializing...");

        // 补丁 1: 跳跃日志（只记录，不修改）
        TryPatchJumpLog(ctx);

        // 补丁 2: 修改鼠标灵敏度（本地设置）
        TryPatchMouseSensitivity(ctx);

        Console.WriteLine("[ExampleMod] Loaded!");
    }

    public void OnUnload() { }

    private void TryPatchJumpLog(ModContext ctx)
    {
        try
        {
            var type = ctx.FindType("FirstPersonMovementComponent");
            if (type == null)
            {
                Console.WriteLine("[ExampleMod] FirstPersonMovementComponent not found");
                return;
            }

            var method = type.GetMethod("Jump", BindingFlags.Public | BindingFlags.Instance);
            if (method != null)
            {
                ctx.Patch(method,
                    postfix: new HarmonyMethod(typeof(JumpPatches), nameof(JumpPatches.LogJump)));
                Console.WriteLine("[ExampleMod] Patched: Jump (logging only)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExampleMod] Jump patch failed: {ex.Message}");
        }
    }

    private void TryPatchMouseSensitivity(ModContext ctx)
    {
        try
        {
            var type = ctx.FindType("FirstPersonMovementComponent");
            if (type == null) return;

            // 查找 OnStart 方法来修改初始化后的值
            var method = type.GetMethod("OnStart", BindingFlags.Public | BindingFlags.Instance);
            if (method != null)
            {
                ctx.Patch(method,
                    postfix: new HarmonyMethod(typeof(SensitivityPatches), nameof(SensitivityPatches.SetSensitivity)));
                Console.WriteLine("[ExampleMod] Patched: OnStart (mouse sensitivity)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExampleMod] Sensitivity patch failed: {ex.Message}");
        }
    }
}

/// <summary>
/// 跳跃日志补丁 — 只记录，不修改游戏状态
/// </summary>
public static class JumpPatches
{
    public static void LogJump(object __instance)
    {
        Console.WriteLine("[ExampleMod] Player jumped!");
    }
}

/// <summary>
/// 鼠标灵敏度补丁 — 修改本地设置
/// </summary>
public static class SensitivityPatches
{
    public static void SetSensitivity(object __instance)
    {
        try
        {
            // 修改鼠标灵敏度（本地设置，不影响联机）
            var field = __instance.GetType().GetField("MouseSensitivity",
                BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
            {
                float original = (float)field.GetValue(__instance);
                field.SetValue(__instance, original * 1.5f); // 增加 50% 灵敏度
                Console.WriteLine($"[ExampleMod] Mouse sensitivity: {original} -> {original * 1.5f}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExampleMod] Sensitivity error: {ex.Message}");
        }
    }
}
