using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/scenes/loading_screen/LoadingScreenManager.cs")]
public class LoadingScreenManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName HideLoadingScreen = "HideLoadingScreen";

		public static readonly StringName SetLoadingScreenTextVisible = "SetLoadingScreenTextVisible";

		public static readonly StringName SetLoadingScreenText = "SetLoadingScreenText";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsVisible = "IsVisible";

		public static readonly StringName CanvasLayer = "CanvasLayer";

		public static readonly StringName Root = "Root";

		public static readonly StringName TextLabel = "TextLabel";

		public static readonly StringName FadeTime = "FadeTime";

		public static readonly StringName TextScaleTime = "TextScaleTime";

		public static readonly StringName TextLabelScale = "TextLabelScale";

		public static readonly StringName TextChangeFadeTime = "TextChangeFadeTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static LoadingScreenManager Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer CanvasLayer;

	[Export(PropertyHint.None, "")]
	public Control Root;

	[Export(PropertyHint.None, "")]
	public Label TextLabel;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeTime = 0.4;

	[Export(PropertyHint.None, "")]
	public double TextScaleTime = 0.6;

	[Export(PropertyHint.None, "")]
	public Vector2 TextLabelScale = Vector2.One * 2f;

	[Export(PropertyHint.None, "")]
	public double TextChangeFadeTime = 0.3;

	private readonly TaskQueue _tasks = new TaskQueue();

	public bool IsVisible { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		CanvasLayer.Visible = false;
	}

	public void ShowLoadingScreen(bool animated, Action onComplete = null)
	{
		if (IsVisible)
		{
			onComplete?.Invoke();
			return;
		}
		IsVisible = true;
		if (CanvasLayer.IsValid())
		{
			CanvasLayer.Visible = true;
		}
		TextLabel.PivotOffset = TextLabel.Size / 2f;
		SetLoadingScreenText(Tr(Localization.LoadingText));
		if (animated)
		{
			Root.Modulate = Colors.Transparent;
			_tasks.Add(CommonTasks.FadeIn(Root, FadeTime), CommonTasks.FadeIn(TextLabel, FadeTime), CommonTasks.Scale(TextLabel, TextLabelScale, Vector2.One, TextScaleTime));
			_tasks.Add(CommonTasks.Execute(onComplete));
		}
		else
		{
			Root.Modulate = Colors.White;
			onComplete?.Invoke();
		}
	}

	public void HideLoadingScreen(bool animated)
	{
		if (!IsVisible)
		{
			return;
		}
		IsVisible = false;
		if (animated)
		{
			_tasks.Add(CommonTasks.FadeOut(Root, FadeTime), CommonTasks.FadeOut(TextLabel, FadeTime), CommonTasks.Scale(TextLabel, Vector2.One, TextLabelScale, TextScaleTime));
			_tasks.Add(CommonTasks.Execute(delegate
			{
				if (CanvasLayer.IsValid())
				{
					CanvasLayer.Visible = false;
				}
				SetLoadingScreenTextVisible(visible: true);
			}));
		}
		else
		{
			if (CanvasLayer.IsValid())
			{
				CanvasLayer.Visible = false;
			}
			SetLoadingScreenTextVisible(visible: true);
		}
	}

	public void SetLoadingScreenTextVisible(bool visible)
	{
		TextLabel.Visible = visible;
	}

	public void SetLoadingScreenText(string text, bool animated = false)
	{
		if (animated)
		{
			_tasks.Add(CommonTasks.FadeTextChange(TextLabel, text, TextChangeFadeTime));
		}
		else
		{
			TextLabel.Text = text;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HideLoadingScreen, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animated", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetLoadingScreenTextVisible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetLoadingScreenText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "animated", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.HideLoadingScreen && args.Count == 1)
		{
			HideLoadingScreen(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLoadingScreenTextVisible && args.Count == 1)
		{
			SetLoadingScreenTextVisible(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLoadingScreenText && args.Count == 2)
		{
			SetLoadingScreenText(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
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
		if (method == MethodName.HideLoadingScreen)
		{
			return true;
		}
		if (method == MethodName.SetLoadingScreenTextVisible)
		{
			return true;
		}
		if (method == MethodName.SetLoadingScreenText)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.IsVisible)
		{
			IsVisible = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanvasLayer)
		{
			CanvasLayer = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == PropertyName.Root)
		{
			Root = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.TextLabel)
		{
			TextLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.FadeTime)
		{
			FadeTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.TextScaleTime)
		{
			TextScaleTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.TextLabelScale)
		{
			TextLabelScale = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.TextChangeFadeTime)
		{
			TextChangeFadeTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsVisible)
		{
			value = VariantUtils.CreateFrom<bool>(IsVisible);
			return true;
		}
		if (name == PropertyName.CanvasLayer)
		{
			value = VariantUtils.CreateFrom(in CanvasLayer);
			return true;
		}
		if (name == PropertyName.Root)
		{
			value = VariantUtils.CreateFrom(in Root);
			return true;
		}
		if (name == PropertyName.TextLabel)
		{
			value = VariantUtils.CreateFrom(in TextLabel);
			return true;
		}
		if (name == PropertyName.FadeTime)
		{
			value = VariantUtils.CreateFrom(in FadeTime);
			return true;
		}
		if (name == PropertyName.TextScaleTime)
		{
			value = VariantUtils.CreateFrom(in TextScaleTime);
			return true;
		}
		if (name == PropertyName.TextLabelScale)
		{
			value = VariantUtils.CreateFrom(in TextLabelScale);
			return true;
		}
		if (name == PropertyName.TextChangeFadeTime)
		{
			value = VariantUtils.CreateFrom(in TextChangeFadeTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CanvasLayer, PropertyHint.NodeType, "CanvasLayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Root, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TextLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TextScaleTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.TextLabelScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TextChangeFadeTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsVisible, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsVisible, Variant.From<bool>(IsVisible));
		info.AddProperty(PropertyName.CanvasLayer, Variant.From(in CanvasLayer));
		info.AddProperty(PropertyName.Root, Variant.From(in Root));
		info.AddProperty(PropertyName.TextLabel, Variant.From(in TextLabel));
		info.AddProperty(PropertyName.FadeTime, Variant.From(in FadeTime));
		info.AddProperty(PropertyName.TextScaleTime, Variant.From(in TextScaleTime));
		info.AddProperty(PropertyName.TextLabelScale, Variant.From(in TextLabelScale));
		info.AddProperty(PropertyName.TextChangeFadeTime, Variant.From(in TextChangeFadeTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsVisible, out var value))
		{
			IsVisible = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanvasLayer, out var value2))
		{
			CanvasLayer = value2.As<CanvasLayer>();
		}
		if (info.TryGetProperty(PropertyName.Root, out var value3))
		{
			Root = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.TextLabel, out var value4))
		{
			TextLabel = value4.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.FadeTime, out var value5))
		{
			FadeTime = value5.As<double>();
		}
		if (info.TryGetProperty(PropertyName.TextScaleTime, out var value6))
		{
			TextScaleTime = value6.As<double>();
		}
		if (info.TryGetProperty(PropertyName.TextLabelScale, out var value7))
		{
			TextLabelScale = value7.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.TextChangeFadeTime, out var value8))
		{
			TextChangeFadeTime = value8.As<double>();
		}
	}
}
