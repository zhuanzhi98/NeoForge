using System;
using System.Text.Json.Serialization;
using Godot;

public class VideoSettings
{
	private static readonly VideoSettings _defaults = new VideoSettings();

	public static Action OnBrightnessChanged;

	private JobHandle _applyHandle;

	private bool _isInitialApply;

	private bool _hasOverridenWindowMode;

	private WindowMode _overridenWindowMode;

	[JsonIgnore]
	public VideoSettings Defaults => _defaults;

	public WindowMode WindowMode { get; set; }

	public bool VSync { get; set; } = true;

	public int MaxFps { get; set; } = 60;

	public float ResolutionScaleFactor { get; set; } = 1f;

	public bool DynamicResolution { get; set; }

	public float UIScale { get; set; } = Game.Platform.IsHandheld() ? 1.3f : 1f;

	public float Brightness { get; set; } = 1f;

	public ShadowQuality ShadowQuality { get; set; } = ShadowQuality.Medium;

	public Antialiasing Antialiasing { get; set; } = Antialiasing.Fxaa;

	public FoliageDensity FoliageDensity { get; set; } = Game.Platform.IsHandheld() ? FoliageDensity.Medium : FoliageDensity.High;

	public void Apply(bool isInitialApply = false)
	{
		_isInitialApply = isInitialApply;
		if (_isInitialApply)
		{
			ReadCommandLineArgs();
			if (SystemArguments.HasFlag("--qh-skip-video-settings"))
			{
				return;
			}
		}
		Job.Cancel(ref _applyHandle);
		_applyHandle = WaitFrameJob.Create(delegate
		{
			ApplyWindowMode();
			ApplyVSync();
			ApplyResolutionScaleFactor();
			ApplyDynamicResolution();
			ApplyUIScale();
			ApplyBrightness();
			ApplyAntialiasing();
		}, 1uL);
	}

	public void ApplyWindowMode()
	{
		WindowMode windowMode = (_hasOverridenWindowMode ? _overridenWindowMode : WindowMode);
		Window rootWindow = SettingsManager.RootWindow;
		int primaryScreen = DisplayServer.GetPrimaryScreen();
		Vector2I position = DisplayServer.ScreenGetPosition(primaryScreen);
		Vector2I size = DisplayServer.ScreenGetSize(primaryScreen);
		switch (windowMode)
		{
		case WindowMode.Borderless:
			rootWindow.Borderless = true;
			rootWindow.Size = size;
			rootWindow.Position = position;
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
			break;
		case WindowMode.Window:
			rootWindow.Borderless = false;
			rootWindow.Size = new Vector2I(size.X - 200, size.Y - 200);
			rootWindow.Position = new Vector2I(position.X + 100, position.Y + 100);
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
			break;
		default:
			rootWindow.Position = position;
			rootWindow.Size = size;
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
			break;
		}
	}

	public void ApplyVSync()
	{
		if (VSync)
		{
			DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Enabled);
			Engine.MaxFps = 0;
		}
		else
		{
			DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
			Engine.MaxFps = MaxFps;
		}
		if (DynamicResolution)
		{
			UpdateDynamicResolutionTargetFrameMs();
		}
	}

	public void ApplyResolutionScaleFactor()
	{
		GetViewport().Scaling3DScale = ResolutionScaleFactor;
	}

	public void ApplyDynamicResolution()
	{
		if (DynamicResolutionManager.Instance.IsValid())
		{
			if (DynamicResolution)
			{
				UpdateDynamicResolutionTargetFrameMs();
				DynamicResolutionManager.Instance.Enable();
			}
			else
			{
				DynamicResolutionManager.Instance.Disable();
			}
		}
	}

	public void ApplyUIScale()
	{
		Window rootWindow = SettingsManager.RootWindow;
		if (rootWindow.IsValid())
		{
			rootWindow.ContentScaleFactor = UIScale;
		}
	}

	public void ApplyBrightness()
	{
		OnBrightnessChanged?.Invoke();
	}

	public void ApplyAntialiasing()
	{
		Viewport viewport = GetViewport();
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
		{
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			return;
		}
		Antialiasing = Antialiasing.Fxaa;
		switch (Antialiasing)
		{
		case Antialiasing.Fxaa:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Fxaa);
			break;
		case Antialiasing.Msaa2X:
			viewport.SetMsaa3D(Viewport.Msaa.Msaa2X);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Msaa4X:
			viewport.SetMsaa3D(Viewport.Msaa.Msaa4X);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Msaa8X:
			viewport.SetMsaa3D(Viewport.Msaa.Msaa8X);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Taa:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = true;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Snaa:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Smaa);
			break;
		default:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		}
	}

	public void ApplyShadowQuality()
	{
		Viewport viewport = GetViewport();
		switch (ShadowQuality)
		{
		case ShadowQuality.VeryLow:
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(1024, is16Bits: true);
			RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.Hard);
			viewport.SetPositionalShadowAtlasSize(1024);
			break;
		case ShadowQuality.Low:
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(2048, is16Bits: true);
			RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftVeryLow);
			viewport.SetPositionalShadowAtlasSize(2048);
			break;
		case ShadowQuality.Medium:
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
			RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftLow);
			viewport.SetPositionalShadowAtlasSize(4096);
			break;
		case ShadowQuality.High:
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
			RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftMedium);
			viewport.SetPositionalShadowAtlasSize(4096);
			break;
		case ShadowQuality.VeryHigh:
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
			RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftHigh);
			viewport.SetPositionalShadowAtlasSize(4096);
			break;
		case ShadowQuality.Ultra:
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
			RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftUltra);
			viewport.SetPositionalShadowAtlasSize(4096);
			break;
		}
	}

	public void UpdateDynamicResolutionTargetFrameMs()
	{
		if (DynamicResolutionManager.Instance.IsValid())
		{
			DynamicResolutionManager.Instance.TargetFrameMs = 1000f / GetCurrentTargetFramerate();
		}
	}

	public float GetCurrentTargetFramerate()
	{
		float num = MaxFps;
		if (VSync)
		{
			num = DisplayServer.ScreenGetRefreshRate(SettingsManager.RootWindow.CurrentScreen);
		}
		if (num <= 0f)
		{
			num = 60f;
		}
		return num;
	}

	public Vector2I GetRenderResolution()
	{
		Vector2I vector2I = DisplayServer.WindowGetSize();
		return new Vector2I(Mathf.RoundToInt((float)vector2I.X * ResolutionScaleFactor), Mathf.RoundToInt((float)vector2I.Y * ResolutionScaleFactor));
	}

	private static Viewport GetViewport()
	{
		return SettingsManager.RootWindow.GetViewport();
	}

	private void ReadCommandLineArgs()
	{
		string[] commandLineArgs = System.Environment.GetCommandLineArgs();
		foreach (string text in commandLineArgs)
		{
			if (text == "-f")
			{
				_hasOverridenWindowMode = true;
				_overridenWindowMode = WindowMode.Fullscreen;
			}
			else if (text == "-w")
			{
				_hasOverridenWindowMode = true;
				_overridenWindowMode = WindowMode.Window;
			}
		}
	}
}
