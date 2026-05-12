using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/game/GameEntry.cs")]
public class GameEntry : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnGameSetupCompleted = "OnGameSetupCompleted";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName ClearColor = "ClearColor";

		public static readonly StringName AnalyticsApiKey = "AnalyticsApiKey";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Color ClearColor = Colors.Black;

	[Export(PropertyHint.None, "")]
	public string AnalyticsApiKey;

	private GcTimingListener _gcListener;

	public static bool IsFirstLaunch { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		RenderingServer.SetDefaultClearColor(ClearColor);
		Game.OnQuit = (Action)Delegate.Combine(Game.OnQuit, (Action)delegate
		{
			if (!string.IsNullOrEmpty(GameOverUIController.GifExportPath))
			{
				FileHelper.OpenDirectoryInFileExplorer(Path.GetDirectoryName(ProjectSettings.GlobalizePath(GameOverUIController.GifExportPath)));
			}
			SentryHelper.SetEnabled(isEnabled: false);
			SettingsManager.Shutdown();
		});
		Log.ShouldPrintException = ShouldPrintException;
		uint num = 480u;
		num = 4244510u;
		GameConfig gameConfig = new GameConfig
		{
			LaunchCrashReporter = false,
			AllowUserLocalization = false,
			Steam = new SteamConfig
			{
				AppId = num
			}
		};
		Game.Start(this, gameConfig, OnGameSetupCompleted);
	}

	private void OnGameSetupCompleted()
	{
		Analytics.Setup(new AnalyticsConfig
		{
			UseHeartbeat = true,
			ApiKey = AnalyticsApiKey
		});
		InputActions.Setup();
		Network.SetupConfig(new NetworkConfig());
		NetworkHelper.TriggerFirewallPrompt();
		ByteBufferWriterCache.WarmUp();
		ByteBufferReaderCache.WarmUp();
		DlcHelper.IsSupporterPackInstalled();
		if (WorldEntity.IsOperationsHistoryEnabled)
		{
			HangDebuggerNode hangDebuggerNode = new HangDebuggerNode();
			hangDebuggerNode.IsStart = true;
			hangDebuggerNode.ProcessPriority = int.MinValue;
			hangDebuggerNode.ProcessPhysicsPriority = int.MinValue;
			AddChild(hangDebuggerNode, forceReadableName: false, InternalMode.Disabled);
			HangDebuggerNode hangDebuggerNode2 = new HangDebuggerNode();
			hangDebuggerNode2.IsStart = false;
			hangDebuggerNode2.ProcessPriority = int.MaxValue;
			hangDebuggerNode2.ProcessPhysicsPriority = int.MaxValue;
			AddChild(hangDebuggerNode2, forceReadableName: false, InternalMode.Disabled);
		}
		_gcListener = new GcTimingListener();
		_gcListener.OnGcTiming += delegate(GcTimingListener.GcTiming t)
		{
			double num = t.DurationSeconds * 1000.0;
			if (num > 16.0)
			{
				Log.Always($"GC (gen {t.Generation}) took {num:F3}ms (index {t.Index})", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameEntry.cs", 143);
			}
		};
		SettingsManager.Setup(GetWindow());
		SettingsManager.LoadSettings(applySettings: true, delegate(SettingsFile settings, SettingsFileType settingsFileType)
		{
			IsFirstLaunch = settingsFileType == SettingsFileType.CreatedSettings;
			bool useBinarySerialization = true;
			SavegameManager.Setup(Helper.GetSavegameName(useBinarySerialization), useBinarySerialization, delegate
			{
				WaitFrameJob.Create(delegate
				{
					AddChild(GD.Load<PackedScene>("res://scenes/core/game_controller.tscn").Instantiate(PackedScene.GenEditState.Disabled), forceReadableName: false, InternalMode.Disabled);
				}, 3uL);
			});
		});
	}

	private static bool ShouldPrintException(Exception exception)
	{
		if (Game.IsShuttingDown)
		{
			return false;
		}
		if ((exception is OperationCanceledException || exception is ObjectDisposedException) ? true : false)
		{
			return false;
		}
		if ((exception is HttpRequestException || exception is SocketException) ? true : false)
		{
			return false;
		}
		if (exception is TimeoutException)
		{
			return false;
		}
		if (exception is IOException ex && ex.Message.Contains("Unable to read data from the transport connection: "))
		{
			return false;
		}
		if (exception is WebSocketException ex2 && ex2.Message.Contains("The WebSocket is in an invalid state ('Aborted') for this operation"))
		{
			return false;
		}
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGameSetupCompleted, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGameSetupCompleted && args.Count == 0)
		{
			OnGameSetupCompleted();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.OnGameSetupCompleted)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ClearColor)
		{
			ClearColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.AnalyticsApiKey)
		{
			AnalyticsApiKey = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ClearColor)
		{
			value = VariantUtils.CreateFrom(in ClearColor);
			return true;
		}
		if (name == PropertyName.AnalyticsApiKey)
		{
			value = VariantUtils.CreateFrom(in AnalyticsApiKey);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.ClearColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.AnalyticsApiKey, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ClearColor, Variant.From(in ClearColor));
		info.AddProperty(PropertyName.AnalyticsApiKey, Variant.From(in AnalyticsApiKey));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ClearColor, out var value))
		{
			ClearColor = value.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.AnalyticsApiKey, out var value2))
		{
			AnalyticsApiKey = value2.As<string>();
		}
	}
}
