using System.Reflection;
using System.Runtime.Loader;
using PratfallModLoader.Core;

namespace PratfallModLoader;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("  Pratfall Mod Loader v1.0.0");
        Console.WriteLine("  Powered by Harmony");
        Console.WriteLine("========================================");
        Console.WriteLine();

        // 1. 查找游戏目录
        string? gameDir = GameLocator.FindGameDirectory();
        if (gameDir == null)
        {
            Console.WriteLine("ERROR: Pratfall not found!");
            Console.WriteLine("Please set PRATFALL_DIR environment variable or");
            Console.WriteLine("place the ModLoader in the same directory as Pratfall.exe");
            return;
        }

        Console.WriteLine($"[Loader] Game directory: {gameDir}");
        string loaderDir = AppContext.BaseDirectory;
        Console.WriteLine($"[Loader] Loader directory: {loaderDir}");

        // 2. 验证游戏 DLL 存在
        string gameDllPath = Path.Combine(gameDir, "data_Pratfall_windows_x86_64", "Pratfall.dll");
        if (!File.Exists(gameDllPath))
        {
            Console.WriteLine($"ERROR: Game assembly not found at: {gameDllPath}");
            Console.WriteLine("Please verify the game installation.");
            return;
        }
        Console.WriteLine($"[Loader] Game assembly found: {gameDllPath}");

        // 3. 验证 Harmony DLL（多路径搜索）
        string? harmonyPath = FindFile(loaderDir, gameDir, "lib", "0Harmony.dll");
        if (harmonyPath == null)
        {
            Console.WriteLine("ERROR: Harmony DLL (0Harmony.dll) not found!");
            Console.WriteLine("Searched in:");
            Console.WriteLine($"  - {Path.Combine(loaderDir, "lib")}");
            Console.WriteLine($"  - {Path.Combine(gameDir, "ModLoader", "lib")}");
            Console.WriteLine($"  - {Path.Combine(gameDir, "ModLoader", "build", "loader", "lib")}");
            return;
        }
        Console.WriteLine($"[Loader] Harmony found: {harmonyPath}");

        // 4. 创建游戏程序集加载上下文
        var gameContext = new GameAssemblyLoadContext(gameDir, loaderDir);

        // 5. 加载 Harmony（同时加载到默认上下文和游戏上下文）
        try
        {
            Assembly.LoadFrom(Path.GetFullPath(harmonyPath));
            Console.WriteLine("[Loader] Harmony loaded into default context");
            gameContext.LoadFromAssemblyPath(Path.GetFullPath(harmonyPath));
            Console.WriteLine("[Loader] Harmony loaded into game context");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WARNING: Failed to load Harmony: {ex.Message}");
            try
            {
                Assembly.LoadFrom(harmonyPath);
                Console.WriteLine("[Loader] Harmony loaded via fallback");
            }
            catch (Exception ex2)
            {
                Console.WriteLine($"ERROR: Cannot load Harmony: {ex2.Message}");
                return;
            }
        }

        // 6. 加载游戏程序集（用于类型查找和 Harmony patching）
        Console.WriteLine("[Loader] Loading game assembly for patching...");
        var gameAssembly = gameContext.LoadGameAssembly();
        if (gameAssembly != null)
        {
            Console.WriteLine($"[Loader] Game assembly loaded: {gameAssembly.GetName().Name}");

            // 列出游戏依赖的关键程序集
            var refAssemblies = gameAssembly.GetReferencedAssemblies();
            Console.WriteLine($"[Loader] Game references {refAssemblies.Length} assemblies:");
            foreach (var refAsm in refAssemblies.Take(10))
            {
                Console.WriteLine($"  - {refAsm.Name} v{refAsm.Version}");
            }
            if (refAssemblies.Length > 10)
                Console.WriteLine($"  ... and {refAssemblies.Length - 10} more");
        }
        else
        {
            Console.WriteLine("[Loader] WARNING: Game assembly not found, mods may not work correctly");
        }

        // 7. 加载 ModAPI 程序集（Mod 依赖它）
        string modApiPath = FindFile(loaderDir, gameDir, "lib", "PratfallModAPI.dll");
        if (modApiPath != null)
        {
            try
            {
                // 加载到游戏上下文（让 Mod 能访问）
                gameContext.LoadFromAssemblyPath(Path.GetFullPath(modApiPath));
                // 也加载到默认上下文（让 ModManager 能访问）
                Assembly.LoadFrom(Path.GetFullPath(modApiPath));
                Console.WriteLine($"[Loader] ModAPI loaded: {modApiPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"WARNING: Failed to load ModAPI: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("WARNING: PratfallModAPI.dll not found in lib/");
        }

        // 8. 扫描并加载 Mods
        string modsDir = Path.Combine(loaderDir, "mods");
        var modManager = new ModManager(modsDir);
        modManager.LoadAllMods(gameContext);

        // 8. 应用 Harmony 补丁
        modManager.ApplyAllPatches();

        // 9. 显示加载结果
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("  Loaded Mods:");
        Console.WriteLine(modManager.GetModSummary());
        Console.WriteLine("========================================");
        Console.WriteLine();

        // 10. 启动游戏
        Console.WriteLine("[Loader] Starting Pratfall...");
        Console.WriteLine();

        try
        {
            StartGame(gameDir, gameAssembly, args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR starting game: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
        finally
        {
            Console.WriteLine("[Loader] Game exited, unloading mods...");
            modManager.UnloadAllMods();
        }
    }

    /// <summary>
    /// 在多个路径中查找文件
    /// </summary>
    static string? FindFile(string loaderDir, string gameDir, string subDir, string fileName)
    {
        string[] candidates = {
            Path.Combine(loaderDir, subDir, fileName),
            Path.Combine(gameDir, "ModLoader", subDir, fileName),
            Path.Combine(gameDir, "ModLoader", "build", "loader", subDir, fileName),
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    /// <summary>
    /// 启动游戏
    /// </summary>
    static void StartGame(string gameDir, Assembly? gameAssembly, string[] args)
    {
        // 方式 1: 直接运行游戏 EXE
        string gameExe = Path.Combine(gameDir, "Pratfall.exe");
        if (File.Exists(gameExe))
        {
            Console.WriteLine("[Loader] Launching game via Pratfall.exe...");
            Console.WriteLine("[Loader] DLL injection mode enabled.");

            // 设置环境变量（子进程会继承）
            string loaderDir = AppContext.BaseDirectory;
            string hookDll = Path.Combine(loaderDir, "PratfallModHook.dll");

            Environment.SetEnvironmentVariable("PRATFALL_MODLOADER", "1");
            Environment.SetEnvironmentVariable("PRATFALL_MODLOADER_DIR", loaderDir);

            if (File.Exists(hookDll))
            {
                Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS", hookDll);
                Console.WriteLine($"[Loader] Startup hook: {hookDll}");
            }
            else
            {
                Console.WriteLine($"[Loader] WARNING: Hook DLL not found: {hookDll}");
            }

            // UseShellExecute=true 避免控制台继承问题
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = gameExe,
                WorkingDirectory = gameDir,
                UseShellExecute = true
            };

            foreach (var arg in args)
            {
                psi.ArgumentList.Add(arg);
            }

            var process = System.Diagnostics.Process.Start(psi);
            if (process != null)
            {
                Console.WriteLine($"[Loader] Game process started (PID: {process.Id})");
                process.WaitForExit();
                Console.WriteLine($"[Loader] Game exited with code: {process.ExitCode}");
            }
            return;
        }

        // 方式 2: 通过反射调用游戏入口（用于测试/调试）
        if (gameAssembly != null)
        {
            Console.WriteLine("[Loader] Trying to invoke game entry point via reflection...");

            string[] entryCandidates = {
                "GameEntry",
                "Pratfall.GameEntry",
                "Pratfall.Program",
                "Program"
            };

            foreach (var candidate in entryCandidates)
            {
                var type = gameAssembly.GetType(candidate);
                if (type != null)
                {
                    var mainMethod = type.GetMethod("Main",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (mainMethod != null)
                    {
                        Console.WriteLine($"[Loader] Found entry: {candidate}.Main");
                        var parameters = mainMethod.GetParameters();
                        if (parameters.Length > 0)
                            mainMethod.Invoke(null, new object[] { args });
                        else
                            mainMethod.Invoke(null, null);
                        return;
                    }
                }
            }

            Console.WriteLine("[Loader] No suitable entry point found in game assembly.");
        }

        Console.WriteLine("[Loader] ERROR: Cannot start game. Pratfall.exe not found.");
    }
}
