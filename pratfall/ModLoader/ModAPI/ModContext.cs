using System.Reflection;
using HarmonyLib;

namespace PratfallModAPI;

/// <summary>
/// Mod 上下文 — 提供与游戏交互的核心 API
/// </summary>
public class ModContext
{
    private readonly Harmony _harmony;
    private readonly string _modId;
    private readonly List<Harmony> _patches = new();

    public ModContext(Harmony harmony, string modId)
    {
        _harmony = harmony;
        _modId = modId;
    }

    // ==================== Harmony 补丁 ====================

    /// <summary>
    /// 对指定方法应用 Harmony 补丁
    /// </summary>
    public void Patch(MethodBase original,
        HarmonyMethod? prefix = null,
        HarmonyMethod? postfix = null,
        HarmonyMethod? transpiler = null,
        HarmonyMethod? finalizer = null)
    {
        var h = new Harmony($"{_modId}.{Guid.NewGuid():N}");
        h.Patch(original, prefix, postfix, transpiler, finalizer);
        _patches.Add(h);
    }

    /// <summary>
    /// 通过类型名和方法名 patch（自动查找）
    /// </summary>
    public void Patch(string typeName, string methodName,
        HarmonyMethod? prefix = null,
        HarmonyMethod? postfix = null,
        HarmonyMethod? transpiler = null)
    {
        var type = FindType(typeName);
        if (type == null)
        {
            Console.WriteLine($"[ModAPI] Type not found: {typeName}");
            return;
        }

        var method = type.GetMethod(methodName,
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        if (method == null)
        {
            Console.WriteLine($"[ModAPI] Method not found: {typeName}.{methodName}");
            return;
        }

        Patch(method, prefix, postfix, transpiler);
    }

    /// <summary>
    /// 移除该 mod 的所有补丁
    /// </summary>
    public void UnpatchAll()
    {
        foreach (var h in _patches)
        {
            h.UnpatchAll(h.Id);
        }
        _patches.Clear();
    }

    // ==================== 反射工具 ====================

    /// <summary>
    /// 查找游戏中的类型（按全名）
    /// </summary>
    public Type? FindType(string fullName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a =>
            {
                try { return a.GetTypes(); }
                catch { return Array.Empty<Type>(); }
            })
            .FirstOrDefault(t => t.FullName == fullName || t.Name == fullName);
    }

    /// <summary>
    /// 查找所有匹配名称的类型
    /// </summary>
    public IEnumerable<Type> FindTypes(string namePattern)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a =>
            {
                try { return a.GetTypes(); }
                catch { return Array.Empty<Type>(); }
            })
            .Where(t => t.FullName?.Contains(namePattern) == true || t.Name?.Contains(namePattern) == true);
    }

    /// <summary>
    /// 获取实例字段值
    /// </summary>
    public T? GetField<T>(object instance, string fieldName)
    {
        var field = instance.GetType().GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        if (field == null)
        {
            Console.WriteLine($"[ModAPI] Field not found: {fieldName} on {instance.GetType().FullName}");
            return default;
        }
        return (T?)field.GetValue(instance);
    }

    /// <summary>
    /// 设置实例字段值
    /// </summary>
    public void SetField<T>(object instance, string fieldName, T? value)
    {
        var field = instance.GetType().GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        if (field == null)
        {
            Console.WriteLine($"[ModAPI] Field not found: {fieldName} on {instance.GetType().FullName}");
            return;
        }
        field.SetValue(instance, value);
    }

    /// <summary>
    /// 获取静态字段值
    /// </summary>
    public T? GetStaticField<T>(Type type, string fieldName)
    {
        var field = type.GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
        return field != null ? (T?)field.GetValue(null) : default;
    }

    /// <summary>
    /// 设置静态字段值
    /// </summary>
    public void SetStaticField<T>(Type type, string fieldName, T? value)
    {
        var field = type.GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
        field?.SetValue(null, value);
    }

    /// <summary>
    /// 获取属性值
    /// </summary>
    public T? GetProperty<T>(object instance, string propertyName)
    {
        var prop = instance.GetType().GetProperty(propertyName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        return prop != null ? (T?)prop.GetValue(instance) : default;
    }

    /// <summary>
    /// 设置属性值
    /// </summary>
    public void SetProperty<T>(object instance, string propertyName, T? value)
    {
        var prop = instance.GetType().GetProperty(propertyName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        prop?.SetValue(instance, value);
    }

    /// <summary>
    /// 调用实例方法
    /// </summary>
    public object? CallMethod(object instance, string methodName, params object?[] args)
    {
        var method = instance.GetType().GetMethod(methodName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        if (method == null)
        {
            Console.WriteLine($"[ModAPI] Method not found: {methodName} on {instance.GetType().FullName}");
            return null;
        }
        return method.Invoke(instance, args);
    }

    /// <summary>
    /// 调用静态方法
    /// </summary>
    public object? CallStaticMethod(Type type, string methodName, params object?[] args)
    {
        var method = type.GetMethod(methodName,
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
        if (method == null)
        {
            Console.WriteLine($"[ModAPI] Static method not found: {type.FullName}.{methodName}");
            return null;
        }
        return method.Invoke(null, args);
    }

    /// <summary>
    /// 创建类型的实例
    /// </summary>
    public object? CreateInstance(Type type, params object?[] args)
    {
        return Activator.CreateInstance(type, args);
    }

    /// <summary>
    /// 获取所有已加载程序集
    /// </summary>
    public Assembly[] GetLoadedAssemblies()
    {
        return AppDomain.CurrentDomain.GetAssemblies();
    }

    // ==================== 事件回调 ====================

    /// <summary>
    /// 注册每帧更新回调
    /// </summary>
    public Action? OnFrameUpdate { get; set; }

    /// <summary>
    /// 注册每物理帧回调
    /// </summary>
    public Action? OnPhysicsUpdate { get; set; }
}
