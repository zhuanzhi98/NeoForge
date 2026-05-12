using System.Reflection;
using System.Runtime.Loader;

namespace PratfallModLoader.Core;

/// <summary>
/// 游戏专用的程序集加载上下文
/// 让 Mod 的 DLL 能正确解析到游戏的类型
/// </summary>
public class GameAssemblyLoadContext : AssemblyLoadContext
{
    private readonly string _gameDir;
    private readonly string _loaderDir;

    public GameAssemblyLoadContext(string gameDir, string loaderDir)
        : base("PratfallMod", isCollectible: false)
    {
        _gameDir = gameDir;
        _loaderDir = loaderDir;
    }

    protected override Assembly? Load(AssemblyName name)
    {
        // 1. 在游戏的 data 目录找（Godot .NET 自包含部署的实际位置）
        string dataPath = Path.Combine(_gameDir, "data_Pratfall_windows_x86_64", $"{name.Name}.dll");
        if (File.Exists(dataPath))
        {
            return LoadFromAssemblyPath(dataPath);
        }

        // 2. 在游戏根目录找
        string gamePath = Path.Combine(_gameDir, $"{name.Name}.dll");
        if (File.Exists(gamePath))
        {
            return LoadFromAssemblyPath(gamePath);
        }

        // 3. 在 .mono 目录找（Godot .NET 可能在这里）
        string monoPath = Path.Combine(_gameDir, ".mono", "assemblies", $"{name.Name}.dll");
        if (File.Exists(monoPath))
        {
            return LoadFromAssemblyPath(monoPath);
        }

        // 4. 在 mod loader 的 lib 目录找（Harmony 等依赖）
        string libPath = Path.Combine(_loaderDir, "lib", $"{name.Name}.dll");
        if (File.Exists(libPath))
        {
            return LoadFromAssemblyPath(libPath);
        }

        // 5. 回退到默认上下文
        return null;
    }

    /// <summary>
    /// 加载游戏主程序集
    /// </summary>
    public Assembly? LoadGameAssembly()
    {
        // Godot C# 游戏的程序集位于 data_Pratfall_windows_x86_64 目录
        string[] candidates = {
            Path.Combine(_gameDir, "data_Pratfall_windows_x86_64", "Pratfall.dll"),
            Path.Combine(_gameDir, "Pratfall.dll"),
            Path.Combine(_gameDir, "Pratfall.exe"),
            Path.Combine(_gameDir, ".mono", "assemblies", "Pratfall.dll"),
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                Console.WriteLine($"[AssemblyContext] Loading game assembly: {candidate}");
                return LoadFromAssemblyPath(candidate);
            }
        }

        // 尝试扫描所有 DLL
        string dataDir = Path.Combine(_gameDir, "data_Pratfall_windows_x86_64");
        if (Directory.Exists(dataDir))
        {
            foreach (var dll in Directory.GetFiles(dataDir, "*.dll"))
            {
                try
                {
                    var name = AssemblyName.GetAssemblyName(dll);
                    if (name.Name == "Pratfall")
                    {
                        Console.WriteLine($"[AssemblyContext] Found game assembly: {dll}");
                        return LoadFromAssemblyPath(dll);
                    }
                }
                catch { }
            }
        }

        Console.WriteLine("[AssemblyContext] WARNING: Game assembly not found!");
        return null;
    }
}
