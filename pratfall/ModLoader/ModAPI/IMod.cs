namespace PratfallModAPI;

/// <summary>
/// 所有 Mod 必须实现此接口
/// </summary>
public interface IMod
{
    /// <summary>Mod 名称</summary>
    string Name { get; }

    /// <summary>Mod 版本</summary>
    string Version { get; }

    /// <summary>Mod 作者</summary>
    string Author { get; }

    /// <summary>Mod 描述</summary>
    string Description => "";

    /// <summary>
    /// Mod 加载时调用，在这里注册 Harmony 补丁
    /// </summary>
    void OnLoad(ModContext context);

    /// <summary>
    /// Mod 卸载时调用，清理资源
    /// </summary>
    void OnUnload();

    /// <summary>
    /// 每帧更新（可选，由 ModLoader 驱动）
    /// </summary>
    void OnUpdate() { }

    /// <summary>
    /// 每物理帧更新（可选）
    /// </summary>
    void OnPhysicsUpdate() { }
}
