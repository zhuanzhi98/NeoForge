using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using PratfallModAPI;

namespace CosmeticUnlocker;

/// <summary>
/// 装饰解锁器 — 解锁所有装饰品
/// </summary>
public class Mod : IMod
{
    public string Name => "Cosmetic Unlocker";
    public string Version => "1.0.0";
    public string Author => "PratfallModTeam";

    public void OnLoad(ModContext ctx)
    {
        Console.WriteLine("[CosmeticUnlocker] Initializing...");

        // 补丁: 解锁装饰检查
        TryPatchCosmeticCheck(ctx);

        Console.WriteLine("[CosmeticUnlocker] Loaded!");
    }

    public void OnUnload() { }

    private void TryPatchCosmeticCheck(ModContext ctx)
    {
        try
        {
            // 查找 PlayerCosmeticsComponent
            var type = ctx.FindType("PlayerCosmeticsComponent");
            if (type == null)
            {
                Console.WriteLine("[CosmeticUnlocker] PlayerCosmeticsComponent not found");
                return;
            }

            // 查找 CheckCosmeticsForUnlocked 方法
            var method = type.GetMethod("CheckCosmeticsForUnlocked",
                BindingFlags.Public | BindingFlags.Instance);

            if (method != null)
            {
                ctx.Patch(method,
                    prefix: new HarmonyMethod(typeof(CosmeticPatches), nameof(CosmeticPatches.UnlockAll)));
                Console.WriteLine($"[CosmeticUnlocker] Patched: CheckCosmeticsForUnlocked");
            }
            else
            {
                Console.WriteLine("[CosmeticUnlocker] CheckCosmeticsForUnlocked not found");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CosmeticUnlocker] Error: {ex.Message}");
        }
    }
}

/// <summary>
/// 装饰补丁 — 解锁所有
/// </summary>
public static class CosmeticPatches
{
    // 跳过装饰检查，直接解锁
    public static bool UnlockAll()
    {
        return false; // 跳过原方法
    }
}
