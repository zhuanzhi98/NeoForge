using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/CosmeticItemEntry.cs")]
public class CosmeticItemEntry : Button
{
	public new class MethodName : Button.MethodName
	{
	}

	public new class PropertyName : Button.PropertyName
	{
		public static readonly StringName SelectedControl = "SelectedControl";

		public static readonly StringName NewControl = "NewControl";

		public static readonly StringName CosmeticConfig = "CosmeticConfig";

		public static readonly StringName LockedIcon = "LockedIcon";

		public static readonly StringName SpecialMarker = "SpecialMarker";
	}

	public new class SignalName : Button.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Control SelectedControl;

	[Export(PropertyHint.None, "")]
	public Control NewControl;

	[Export(PropertyHint.None, "")]
	public CosmeticConfig CosmeticConfig;

	[Export(PropertyHint.None, "")]
	public Texture2D LockedIcon;

	[Export(PropertyHint.None, "")]
	public Control SpecialMarker;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SelectedControl)
		{
			SelectedControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.NewControl)
		{
			NewControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticConfig)
		{
			CosmeticConfig = VariantUtils.ConvertTo<CosmeticConfig>(in value);
			return true;
		}
		if (name == PropertyName.LockedIcon)
		{
			LockedIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.SpecialMarker)
		{
			SpecialMarker = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SelectedControl)
		{
			value = VariantUtils.CreateFrom(in SelectedControl);
			return true;
		}
		if (name == PropertyName.NewControl)
		{
			value = VariantUtils.CreateFrom(in NewControl);
			return true;
		}
		if (name == PropertyName.CosmeticConfig)
		{
			value = VariantUtils.CreateFrom(in CosmeticConfig);
			return true;
		}
		if (name == PropertyName.LockedIcon)
		{
			value = VariantUtils.CreateFrom(in LockedIcon);
			return true;
		}
		if (name == PropertyName.SpecialMarker)
		{
			value = VariantUtils.CreateFrom(in SpecialMarker);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.SelectedControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NewControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticConfig, PropertyHint.ResourceType, "CosmeticConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LockedIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpecialMarker, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SelectedControl, Variant.From(in SelectedControl));
		info.AddProperty(PropertyName.NewControl, Variant.From(in NewControl));
		info.AddProperty(PropertyName.CosmeticConfig, Variant.From(in CosmeticConfig));
		info.AddProperty(PropertyName.LockedIcon, Variant.From(in LockedIcon));
		info.AddProperty(PropertyName.SpecialMarker, Variant.From(in SpecialMarker));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SelectedControl, out var value))
		{
			SelectedControl = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.NewControl, out var value2))
		{
			NewControl = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticConfig, out var value3))
		{
			CosmeticConfig = value3.As<CosmeticConfig>();
		}
		if (info.TryGetProperty(PropertyName.LockedIcon, out var value4))
		{
			LockedIcon = value4.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.SpecialMarker, out var value5))
		{
			SpecialMarker = value5.As<Control>();
		}
	}
}
