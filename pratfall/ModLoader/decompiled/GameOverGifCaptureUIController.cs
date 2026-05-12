using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/GameOverGifCaptureUIController.cs")]
public class GameOverGifCaptureUIController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName SubViewport = "SubViewport";

		public static readonly StringName LoadingOverlay = "LoadingOverlay";

		public static readonly StringName LoadingOverlayRoot = "LoadingOverlayRoot";

		public static readonly StringName GifRecorder = "GifRecorder";

		public static readonly StringName JourneyGraph = "JourneyGraph";

		public static readonly StringName LogoTexture = "LogoTexture";

		public static readonly StringName LogoTextures = "LogoTextures";

		public static readonly StringName _isCapturing = "_isCapturing";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static GameOverGifCaptureUIController Instance;

	[Export(PropertyHint.None, "")]
	public SubViewport SubViewport;

	[Export(PropertyHint.None, "")]
	public CanvasLayer LoadingOverlay;

	[Export(PropertyHint.None, "")]
	public Control LoadingOverlayRoot;

	[Export(PropertyHint.None, "")]
	public GifRecorder GifRecorder;

	[Export(PropertyHint.None, "")]
	public PlayerJourneyGraph JourneyGraph;

	[Export(PropertyHint.None, "")]
	public TextureRect LogoTexture;

	[Export(PropertyHint.None, "")]
	public Godot.Collections.Dictionary<string, Texture2D> LogoTextures;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isCapturing;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		SubViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
		LoadingOverlay.Visible = false;
		JourneyGraph.PlayAudio = false;
	}

	public void Capture(Action<string> onComplete = null)
	{
		if (_isCapturing)
		{
			return;
		}
		_isCapturing = true;
		Texture2D texture = LogoTextures["en"];
		if (LogoTextures.TryGetValue(SettingsManager.Current.General.Locale, out var value))
		{
			texture = value;
		}
		LogoTexture.Texture = texture;
		Analytics.Track("GifCapture");
		SubViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
		LoadingOverlay.Visible = true;
		LoadingOverlayRoot.Modulate = Colors.Transparent;
		_tasks.Add(CommonTasks.FadeIn(LoadingOverlayRoot, 0.2));
		GifRecorder.StartRecording();
		JourneyGraph.Load(delegate
		{
			GifRecorder.StopRecording(onComplete);
			_tasks.Add(CommonTasks.FadeOut(LoadingOverlayRoot, 0.2));
			_tasks.Add(CommonTasks.Execute(delegate
			{
				LoadingOverlay.Visible = false;
				_isCapturing = false;
			}));
			SubViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SubViewport)
		{
			SubViewport = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == PropertyName.LoadingOverlay)
		{
			LoadingOverlay = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == PropertyName.LoadingOverlayRoot)
		{
			LoadingOverlayRoot = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.GifRecorder)
		{
			GifRecorder = VariantUtils.ConvertTo<GifRecorder>(in value);
			return true;
		}
		if (name == PropertyName.JourneyGraph)
		{
			JourneyGraph = VariantUtils.ConvertTo<PlayerJourneyGraph>(in value);
			return true;
		}
		if (name == PropertyName.LogoTexture)
		{
			LogoTexture = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.LogoTextures)
		{
			LogoTextures = VariantUtils.ConvertToDictionary<string, Texture2D>(in value);
			return true;
		}
		if (name == PropertyName._isCapturing)
		{
			_isCapturing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SubViewport)
		{
			value = VariantUtils.CreateFrom(in SubViewport);
			return true;
		}
		if (name == PropertyName.LoadingOverlay)
		{
			value = VariantUtils.CreateFrom(in LoadingOverlay);
			return true;
		}
		if (name == PropertyName.LoadingOverlayRoot)
		{
			value = VariantUtils.CreateFrom(in LoadingOverlayRoot);
			return true;
		}
		if (name == PropertyName.GifRecorder)
		{
			value = VariantUtils.CreateFrom(in GifRecorder);
			return true;
		}
		if (name == PropertyName.JourneyGraph)
		{
			value = VariantUtils.CreateFrom(in JourneyGraph);
			return true;
		}
		if (name == PropertyName.LogoTexture)
		{
			value = VariantUtils.CreateFrom(in LogoTexture);
			return true;
		}
		if (name == PropertyName.LogoTextures)
		{
			value = VariantUtils.CreateFromDictionary(LogoTextures);
			return true;
		}
		if (name == PropertyName._isCapturing)
		{
			value = VariantUtils.CreateFrom(in _isCapturing);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.SubViewport, PropertyHint.NodeType, "SubViewport", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LoadingOverlay, PropertyHint.NodeType, "CanvasLayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LoadingOverlayRoot, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GifRecorder, PropertyHint.NodeType, "GifRecorder", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.JourneyGraph, PropertyHint.NodeType, "PlayerJourneyGraph", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LogoTexture, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName.LogoTextures, PropertyHint.TypeString, "4/0:;24/17:Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isCapturing, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SubViewport, Variant.From(in SubViewport));
		info.AddProperty(PropertyName.LoadingOverlay, Variant.From(in LoadingOverlay));
		info.AddProperty(PropertyName.LoadingOverlayRoot, Variant.From(in LoadingOverlayRoot));
		info.AddProperty(PropertyName.GifRecorder, Variant.From(in GifRecorder));
		info.AddProperty(PropertyName.JourneyGraph, Variant.From(in JourneyGraph));
		info.AddProperty(PropertyName.LogoTexture, Variant.From(in LogoTexture));
		info.AddProperty(PropertyName.LogoTextures, Variant.CreateFrom(LogoTextures));
		info.AddProperty(PropertyName._isCapturing, Variant.From(in _isCapturing));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SubViewport, out var value))
		{
			SubViewport = value.As<SubViewport>();
		}
		if (info.TryGetProperty(PropertyName.LoadingOverlay, out var value2))
		{
			LoadingOverlay = value2.As<CanvasLayer>();
		}
		if (info.TryGetProperty(PropertyName.LoadingOverlayRoot, out var value3))
		{
			LoadingOverlayRoot = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.GifRecorder, out var value4))
		{
			GifRecorder = value4.As<GifRecorder>();
		}
		if (info.TryGetProperty(PropertyName.JourneyGraph, out var value5))
		{
			JourneyGraph = value5.As<PlayerJourneyGraph>();
		}
		if (info.TryGetProperty(PropertyName.LogoTexture, out var value6))
		{
			LogoTexture = value6.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.LogoTextures, out var value7))
		{
			LogoTextures = value7.AsGodotDictionary<string, Texture2D>();
		}
		if (info.TryGetProperty(PropertyName._isCapturing, out var value8))
		{
			_isCapturing = value8.As<bool>();
		}
	}
}
