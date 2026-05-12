using System.Reflection;
using System.Runtime.Loader;
using HarmonyLib;
using PratfallModAPI;

namespace PratfallModLoader.Core;

/// <summary>
/// Mod 管理器 — 扫描、加载、管理所有 Mod
/// </summary>
public class ModManager
{
    private readonly string _modsDir;
    private readonly Harmony _harmony;
    private readonly List<LoadedMod> _loadedMods = new();
    private readonly List<IMod> _modInstances = new();
    private GameAssemblyLoadContext? _gameContext;

    public ModManager(string modsDir)
    {
        _modsDir = modsDir;
        _harmony = new Harmony("com.pratfall.modloader");
    }

    /// <summary>
    /// 已加载的 Mod 列表
    /// </summary>
    public IReadOnlyList<LoadedMod> LoadedMods => _loadedMods.AsReadOnly();

    /// <summary>
    /// 扫描 mods/ 目录并加载所有 Mod DLL
    /// </summary>
    public void LoadAllMods(GameAssemblyLoadContext gameContext)
    {
        _gameContext = gameContext;

        if (!Directory.Exists(_modsDir))
        {
            Console.WriteLine($"[ModManager] Mods directory not found, creating: {_modsDir}");
            Directory.CreateDirectory(_modsDir);
            return;
        }

        var modDlls = Directory.GetFiles(_modsDir, "*.dll", SearchOption.AllDirectories);
        Console.WriteLine($"[ModManager] Found {modDlls.Length} DLL(s) in mods/");

        foreach (var dllPath in modDlls)
        {
            try
            {
                LoadMod(dllPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ModManager] Failed to load {Path.GetFileName(dllPath)}: {ex.Message}");
            }
        }

        Console.WriteLine($"[ModManager] Loaded {_loadedMods.Count} mod(s) successfully");
    }

    private void LoadMod(string dllPath)
    {
        Console.WriteLine($"[ModManager] Loading: {Path.GetFileName(dllPath)}");

        // Mod 在默认上下文中加载，通过 ModContext 的反射 API 访问游戏类型
        Assembly modAssembly = Assembly.LoadFrom(Path.GetFullPath(dllPath));

        // 查找实现 IMod 接口的类型
        var modType = modAssembly.GetTypes()
            .FirstOrDefault(t => typeof(IMod).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        if (modType == null)
        {
            Console.WriteLine($"[ModManager] No IMod implementation found in {Path.GetFileName(dllPath)}");
            return;
        }

        // 实例化 Mod
        var mod = (IMod)Activator.CreateInstance(modType)!;

        // 创建 Mod 上下文
        var context = new ModContext(_harmony, $"com.pratfall.mod.{mod.Name}");

        // 调用 OnLoad
        mod.OnLoad(context);

        var loadedMod = new LoadedMod
        {
            Mod = mod,
            Context = context,
            AssemblyPath = dllPath,
            Assembly = modAssembly
        };

        _loadedMods.Add(loadedMod);
        _modInstances.Add(mod);

        Console.WriteLine($"[ModManager] ✓ {mod.Name} v{mod.Version} by {mod.Author} loaded");
    }

    /// <summary>
    /// 应用所有 Mod 的 Harmony 补丁
    /// </summary>
    public void ApplyAllPatches()
    {
        Console.WriteLine("[ModManager] Applying Harmony patches...");

        // Harmony 会在 Mod 的 OnLoad 中通过 context.Patch() 自动应用
        // 这里做一些后处理
        int patchCount = _harmony.GetPatchedMethods().Count();
        Console.WriteLine($"[ModManager] Total patched methods: {patchCount}");
    }

    /// <summary>
    /// 卸载所有 Mod
    /// </summary>
    public void UnloadAllMods()
    {
        Console.WriteLine("[ModManager] Unloading all mods...");

        foreach (var loaded in _loadedMods)
        {
            try
            {
                loaded.Context.UnpatchAll();
                loaded.Mod.OnUnload();
                Console.WriteLine($"[ModManager] ✓ Unloaded: {loaded.Mod.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ModManager] Error unloading {loaded.Mod.Name}: {ex.Message}");
            }
        }

        _loadedMods.Clear();
        _modInstances.Clear();

        // 移除所有 Harmony 补丁
        _harmony.UnpatchAll("com.pratfall.modloader");
    }

    /// <summary>
    /// 通知所有 Mod 执行帧更新
    /// </summary>
    public void NotifyUpdate()
    {
        foreach (var mod in _modInstances)
        {
            try
            {
                mod.OnUpdate();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ModManager] Error in OnUpdate for {mod.Name}: {ex.Message}");
            }
        }

        foreach (var loaded in _loadedMods)
        {
            try
            {
                loaded.Context.OnFrameUpdate?.Invoke();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ModManager] Error in frame callback: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 通知所有 Mod 执行物理帧更新
    /// </summary>
    public void NotifyPhysicsUpdate()
    {
        foreach (var mod in _modInstances)
        {
            try
            {
                mod.OnPhysicsUpdate();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ModManager] Error in OnPhysicsUpdate for {mod.Name}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 获取 Mod 信息摘要
    /// </summary>
    public string GetModSummary()
    {
        if (_loadedMods.Count == 0)
            return "No mods loaded.";

        return string.Join("\n", _loadedMods.Select(m =>
            $"  [{m.Mod.Name}] v{m.Mod.Version} by {m.Mod.Author}"));
    }
}

/// <summary>
/// 已加载的 Mod 信息
/// </summary>
public class LoadedMod
{
    public required IMod Mod { get; init; }
    public required ModContext Context { get; init; }
    public required string AssemblyPath { get; init; }
    public required Assembly Assembly { get; init; }
}
