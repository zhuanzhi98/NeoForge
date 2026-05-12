using Godot;

public static class GodotHelper
{
	public static readonly StringName ProjectNameSettingsPath = new StringName("application/config/name");

	public static readonly StringName ProjectVersionSettingsPath = new StringName("application/config/version");

	private static readonly StringName AudioBusLayoutPath = new StringName("audio/buses/default_bus_layout");

	private static string _cachedProjectName;

	private static string _cachedRendererMethod;

	private static GodotRenderer _cachedRenderer;

	public static string ProjectName
	{
		get
		{
			if (string.IsNullOrEmpty(_cachedProjectName))
			{
				_cachedProjectName = ProjectSettings.GetSettingWithOverride(ProjectNameSettingsPath).AsString();
			}
			return _cachedProjectName;
		}
	}

	public static GodotRenderer GetRenderer()
	{
		if (string.IsNullOrEmpty(_cachedRendererMethod))
		{
			_cachedRendererMethod = RenderingServer.GetCurrentRenderingMethod();
			switch (_cachedRendererMethod)
			{
			case "forward_plus":
				_cachedRenderer = GodotRenderer.ForwardPlus;
				break;
			case "mobile":
				_cachedRenderer = GodotRenderer.Mobile;
				break;
			case "gl_compatibility":
				_cachedRenderer = GodotRenderer.Compatibility;
				break;
			}
		}
		return _cachedRenderer;
	}

	public static void ReloadAudioBusLayout()
	{
	}
}
