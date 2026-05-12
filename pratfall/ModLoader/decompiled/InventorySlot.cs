using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/InventorySlot.cs")]
public class InventorySlot : VBoxContainer
{
	public new class MethodName : VBoxContainer.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName SetHighlight = "SetHighlight";
	}

	public new class PropertyName : VBoxContainer.PropertyName
	{
		public static readonly StringName Margin = "Margin";

		public static readonly StringName Panel = "Panel";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName Label = "Label";

		public static readonly StringName HighlightColor = "HighlightColor";

		public static readonly StringName NormalColor = "NormalColor";

		public static readonly StringName HighlightBorderColor = "HighlightBorderColor";

		public static readonly StringName NormalBorderColor = "NormalBorderColor";

		public static readonly StringName HighlightIconColor = "HighlightIconColor";

		public static readonly StringName HighlightPanelSize = "HighlightPanelSize";

		public static readonly StringName NormalPanelSize = "NormalPanelSize";

		public static readonly StringName _styleBox = "_styleBox";
	}

	public new class SignalName : VBoxContainer.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MarginContainer Margin;

	[Export(PropertyHint.None, "")]
	public Panel Panel;

	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Label Label;

	[Export(PropertyHint.None, "")]
	public Color HighlightColor;

	[Export(PropertyHint.None, "")]
	public Color NormalColor;

	[Export(PropertyHint.None, "")]
	public Color HighlightBorderColor;

	[Export(PropertyHint.None, "")]
	public Color NormalBorderColor;

	[Export(PropertyHint.None, "")]
	public bool HighlightIconColor;

	[Export(PropertyHint.None, "")]
	public float HighlightPanelSize;

	[Export(PropertyHint.None, "")]
	public float NormalPanelSize;

	private StyleBoxFlat _styleBox;

	private readonly TaskQueue _tasks = new TaskQueue();

	public override void _Ready()
	{
		base._Ready();
		StyleBox themeStylebox = Panel.GetThemeStylebox(Constants.PanelName);
		_styleBox = themeStylebox as StyleBoxFlat;
		_styleBox = (StyleBoxFlat)_styleBox.Duplicate();
		Panel.AddThemeStyleboxOverride(Constants.PanelName, _styleBox);
	}

	public void SetHighlight(bool highlight)
	{
		Margin.CustomMinimumSize = (highlight ? new Vector2(HighlightPanelSize, HighlightPanelSize) : new Vector2(NormalPanelSize, NormalPanelSize));
		_styleBox.BgColor = (highlight ? HighlightColor : NormalColor);
		_styleBox.BorderColor = (highlight ? HighlightBorderColor : NormalBorderColor);
		Label.Visible = highlight;
		if (HighlightIconColor)
		{
			Icon.SelfModulate = (highlight ? HighlightColor : NormalColor);
			if (highlight)
			{
				_tasks.Clear();
				_tasks.Add(CommonTasks.Scale(Icon, Vector2.One * 1f, Vector2.One * 1.2f, 0.20000000298023224));
				_tasks.Add(CommonTasks.Scale(Icon, Vector2.One * 1.2f, Vector2.One * 1f, 0.20000000298023224));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetHighlight, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "highlight", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.SetHighlight && args.Count == 1)
		{
			SetHighlight(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.SetHighlight)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Margin)
		{
			Margin = VariantUtils.ConvertTo<MarginContainer>(in value);
			return true;
		}
		if (name == PropertyName.Panel)
		{
			Panel = VariantUtils.ConvertTo<Panel>(in value);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.Label)
		{
			Label = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.HighlightColor)
		{
			HighlightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.NormalColor)
		{
			NormalColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.HighlightBorderColor)
		{
			HighlightBorderColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.NormalBorderColor)
		{
			NormalBorderColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.HighlightIconColor)
		{
			HighlightIconColor = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HighlightPanelSize)
		{
			HighlightPanelSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NormalPanelSize)
		{
			NormalPanelSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._styleBox)
		{
			_styleBox = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Margin)
		{
			value = VariantUtils.CreateFrom(in Margin);
			return true;
		}
		if (name == PropertyName.Panel)
		{
			value = VariantUtils.CreateFrom(in Panel);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
			return true;
		}
		if (name == PropertyName.Label)
		{
			value = VariantUtils.CreateFrom(in Label);
			return true;
		}
		if (name == PropertyName.HighlightColor)
		{
			value = VariantUtils.CreateFrom(in HighlightColor);
			return true;
		}
		if (name == PropertyName.NormalColor)
		{
			value = VariantUtils.CreateFrom(in NormalColor);
			return true;
		}
		if (name == PropertyName.HighlightBorderColor)
		{
			value = VariantUtils.CreateFrom(in HighlightBorderColor);
			return true;
		}
		if (name == PropertyName.NormalBorderColor)
		{
			value = VariantUtils.CreateFrom(in NormalBorderColor);
			return true;
		}
		if (name == PropertyName.HighlightIconColor)
		{
			value = VariantUtils.CreateFrom(in HighlightIconColor);
			return true;
		}
		if (name == PropertyName.HighlightPanelSize)
		{
			value = VariantUtils.CreateFrom(in HighlightPanelSize);
			return true;
		}
		if (name == PropertyName.NormalPanelSize)
		{
			value = VariantUtils.CreateFrom(in NormalPanelSize);
			return true;
		}
		if (name == PropertyName._styleBox)
		{
			value = VariantUtils.CreateFrom(in _styleBox);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Margin, PropertyHint.NodeType, "MarginContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Panel, PropertyHint.NodeType, "Panel", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Label, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.HighlightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.NormalColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.HighlightBorderColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.NormalBorderColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HighlightIconColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HighlightPanelSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NormalPanelSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._styleBox, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Margin, Variant.From(in Margin));
		info.AddProperty(PropertyName.Panel, Variant.From(in Panel));
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.Label, Variant.From(in Label));
		info.AddProperty(PropertyName.HighlightColor, Variant.From(in HighlightColor));
		info.AddProperty(PropertyName.NormalColor, Variant.From(in NormalColor));
		info.AddProperty(PropertyName.HighlightBorderColor, Variant.From(in HighlightBorderColor));
		info.AddProperty(PropertyName.NormalBorderColor, Variant.From(in NormalBorderColor));
		info.AddProperty(PropertyName.HighlightIconColor, Variant.From(in HighlightIconColor));
		info.AddProperty(PropertyName.HighlightPanelSize, Variant.From(in HighlightPanelSize));
		info.AddProperty(PropertyName.NormalPanelSize, Variant.From(in NormalPanelSize));
		info.AddProperty(PropertyName._styleBox, Variant.From(in _styleBox));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Margin, out var value))
		{
			Margin = value.As<MarginContainer>();
		}
		if (info.TryGetProperty(PropertyName.Panel, out var value2))
		{
			Panel = value2.As<Panel>();
		}
		if (info.TryGetProperty(PropertyName.Icon, out var value3))
		{
			Icon = value3.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.Label, out var value4))
		{
			Label = value4.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.HighlightColor, out var value5))
		{
			HighlightColor = value5.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.NormalColor, out var value6))
		{
			NormalColor = value6.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.HighlightBorderColor, out var value7))
		{
			HighlightBorderColor = value7.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.NormalBorderColor, out var value8))
		{
			NormalBorderColor = value8.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.HighlightIconColor, out var value9))
		{
			HighlightIconColor = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HighlightPanelSize, out var value10))
		{
			HighlightPanelSize = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NormalPanelSize, out var value11))
		{
			NormalPanelSize = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName._styleBox, out var value12))
		{
			_styleBox = value12.As<StyleBoxFlat>();
		}
	}
}
