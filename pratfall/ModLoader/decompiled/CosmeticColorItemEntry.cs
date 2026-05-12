using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/CosmeticColorItemEntry.cs")]
public class CosmeticColorItemEntry : Button
{
	public new class MethodName : Button.MethodName
	{
	}

	public new class PropertyName : Button.PropertyName
	{
		public static readonly StringName SelectedControl = "SelectedControl";

		public static readonly StringName Background = "Background";
	}

	public new class SignalName : Button.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Control SelectedControl;

	[Export(PropertyHint.None, "")]
	public Control Background;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SelectedControl)
		{
			SelectedControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Background)
		{
			Background = VariantUtils.ConvertTo<Control>(in value);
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
		if (name == PropertyName.Background)
		{
			value = VariantUtils.CreateFrom(in Background);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Background, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SelectedControl, Variant.From(in SelectedControl));
		info.AddProperty(PropertyName.Background, Variant.From(in Background));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SelectedControl, out var value))
		{
			SelectedControl = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Background, out var value2))
		{
			Background = value2.As<Control>();
		}
	}
}
