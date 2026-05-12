using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/CustomGamePreset.cs")]
public class CustomGamePreset : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Name = "Name";

		public static readonly StringName Settings = "Settings";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public CustomGamePresetEntry[] Settings;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.Settings)
		{
			Settings = VariantUtils.ConvertToSystemArrayOfGodotObject<CustomGamePresetEntry>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.Settings)
		{
			GodotObject[] settings = Settings;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(settings);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Name, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Settings, PropertyHint.TypeString, "24/17:CustomGamePresetEntry", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		StringName settings = PropertyName.Settings;
		GodotObject[] settings2 = Settings;
		info.AddProperty(settings, Variant.CreateFrom(settings2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Name, out var value))
		{
			Name = value.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.Settings, out var value2))
		{
			Settings = value2.AsGodotObjectArray<CustomGamePresetEntry>();
		}
	}
}
