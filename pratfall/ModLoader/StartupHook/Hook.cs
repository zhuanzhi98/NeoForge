using System;
using System.IO;
using System.Reflection;
using System.Threading;

namespace PratfallModLoader.StartupHook;

/// <summary>
/// .NET Startup Hook - 在游戏进程中加载 Mod
/// 通过 DOTNET_STARTUP_HOOKS 环境变量注入
/// </summary>
public static class Hook
{
    private static bool _initialized;
    private static string? _logPath;

    public static void Initialize()
    {
        if (_initialized) return;
        _initialized = true;

        // 设置日志路径
        string? modLoaderDir = Environment.GetEnvironmentVariable("PRATFALL_MODLOADER_DIR");
        if (!string.IsNullOrEmpty(modLoaderDir))
        {
            _logPath = Path.Combine(modLoaderDir, "hook.log");
        }
        else
        {
            _logPath = Path.Combine(AppContext.BaseDirectory, "hook.log");
        }

        Log("========================================");
        Log("PratfallModHook - Initialize() called!");
        Log($"Process: {System.Diagnostics.Process.GetCurrentProcess().ProcessName}");
        Log($"PID: {System.Diagnostics.Process.GetCurrentProcess().Id}");
        Log($"ModLoader Dir: {modLoaderDir}");
        Log($"Hook Dir: {AppContext.BaseDirectory}");
        Log("========================================");

        // 启动后台线程等待游戏初始化完成后再加载 Mod
        var thread = new Thread(WaitAndLoadMods)
        {
            IsBackground = true,
            Name = "PratfallModLoader"
        };
        thread.Start();
    }

    private static void Log(string message)
    {
        try
        {
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}\n";
            File.AppendAllText(_logPath!, line);
        }
        catch { }
    }

    private static void WaitAndLoadMods()
    {
        try
        {
            Log("WaitAndLoadMods thread started");

            string? modLoaderDir = Environment.GetEnvironmentVariable("PRATFALL_MODLOADER_DIR");
            if (string.IsNullOrEmpty(modLoaderDir))
            {
                Log("ERROR: PRATFALL_MODLOADER_DIR not set");
                return;
            }

            // 等待游戏完全初始化
            Log("Waiting 8 seconds for game to initialize...");
            Thread.Sleep(8000);

            // 列出当前已加载的程序集
            Log("Loaded assemblies:");
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Log($"  - {asm.GetName().Name} v{asm.GetName().Version}");
            }

            // 加载 Harmony
            string harmonyPath = Path.Combine(modLoaderDir, "lib", "0Harmony.dll");
            Log($"Loading Harmony from: {harmonyPath}");
            if (!File.Exists(harmonyPath))
            {
                Log("ERROR: Harmony DLL not found!");
                return;
            }

            Assembly harmonyAsm = Assembly.LoadFrom(harmonyPath);
            Log($"Harmony loaded: {harmonyAsm.GetName().Name} v{harmonyAsm.GetName().Version}");

            Type? harmonyType = harmonyAsm.GetType("HarmonyLib.Harmony");
            if (harmonyType == null)
            {
                Log("ERROR: HarmonyLib.Harmony type not found!");
                return;
            }
            Log("HarmonyLib.Harmony type found");

            // 创建 Harmony 实例
            var harmony = Activator.CreateInstance(harmonyType, "com.pratfall.modloader.injected");
            Log($"Harmony instance created: {harmony}");

            // 加载 ModAPI
            string modApiPath = Path.Combine(modLoaderDir, "lib", "PratfallModAPI.dll");
            Log($"Loading ModAPI from: {modApiPath}");
            if (File.Exists(modApiPath))
            {
                Assembly modApiAsm = Assembly.LoadFrom(modApiPath);
                Log($"ModAPI loaded: {modApiAsm.GetName().Name}");
            }
            else
            {
                Log("WARNING: ModAPI DLL not found!");
            }

            // 加载所有 Mod
            string modsDir = Path.Combine(modLoaderDir, "mods");
            Log($"Loading mods from: {modsDir}");
            if (Directory.Exists(modsDir))
            {
                LoadAllMods(modsDir, harmony);
            }
            else
            {
                Log("WARNING: Mods directory not found!");
            }

            Log("========================================");
            Log("Hook initialization complete!");
            Log("========================================");
        }
        catch (Exception ex)
        {
            Log($"FATAL ERROR: {ex.Message}");
            Log(ex.StackTrace ?? "");
        }
    }

    private static void LoadAllMods(string modsDir, object harmony)
    {
        var modDlls = Directory.GetFiles(modsDir, "*.dll", SearchOption.AllDirectories);
        Log($"Found {modDlls.Length} mod DLL(s)");

        foreach (var dllPath in modDlls)
        {
            try
            {
                LoadMod(dllPath, harmony);
            }
            catch (Exception ex)
            {
                Log($"ERROR loading {Path.GetFileName(dllPath)}: {ex.Message}");
                Log(ex.StackTrace ?? "");
            }
        }
    }

    private static void LoadMod(string dllPath, object harmony)
    {
        string modName = Path.GetFileName(dllPath);
        Log($"Loading mod: {modName}");

        // 加载 Mod 程序集
        Assembly modAssembly = Assembly.LoadFrom(Path.GetFullPath(dllPath));
        Log($"  Assembly loaded: {modAssembly.GetName().Name}");

        // 查找 IMod 接口
        Type? iModType = null;
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            try
            {
                iModType = asm.GetTypes().FirstOrDefault(t => t.FullName == "PratfallModAPI.IMod" && t.IsInterface);
                if (iModType != null)
                {
                    Log($"  IMod interface found in: {asm.GetName().Name}");
                    break;
                }
            }
            catch { }
        }

        if (iModType == null)
        {
            Log("  ERROR: IMod interface not found in any assembly!");
            return;
        }

        // 查找实现类
        var modType = modAssembly.GetTypes()
            .FirstOrDefault(t => iModType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        if (modType == null)
        {
            Log("  ERROR: No IMod implementation found!");
            return;
        }
        Log($"  Mod type: {modType.FullName}");

        // 实例化
        var mod = Activator.CreateInstance(modType);
        if (mod == null)
        {
            Log("  ERROR: Failed to create mod instance!");
            return;
        }

        // 获取 Mod 信息
        var nameProp = modType.GetProperty("Name");
        var versionProp = modType.GetProperty("Version");
        var authorProp = modType.GetProperty("Author");
        string displayName = nameProp?.GetValue(mod)?.ToString() ?? modName;
        string version = versionProp?.GetValue(mod)?.ToString() ?? "1.0.0";
        string author = authorProp?.GetValue(mod)?.ToString() ?? "Unknown";
        Log($"  Mod info: {displayName} v{version} by {author}");

        // 创建 ModContext
        var modContextType = iModType.Assembly.GetTypes().FirstOrDefault(t => t.FullName == "PratfallModAPI.ModContext");
        if (modContextType == null)
        {
            Log("  ERROR: ModContext type not found!");
            return;
        }

        object? context = Activator.CreateInstance(modContextType, harmony, $"com.pratfall.mod.{displayName}");
        if (context == null)
        {
            Log("  ERROR: Failed to create ModContext!");
            return;
        }
        Log($"  ModContext created");

        // 调用 OnLoad
        var onLoadMethod = modType.GetMethod("OnLoad");
        if (onLoadMethod == null)
        {
            Log("  ERROR: OnLoad method not found!");
            return;
        }

        Log("  Calling OnLoad...");
        onLoadMethod.Invoke(mod, new[] { context });
        Log($"  ✓ {displayName} v{version} loaded successfully!");
    }
}
