using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/localization/PotGenerationConfig.cs")]
public class PotGenerationConfig : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName FindLocalizedStrings = "FindLocalizedStrings";

		public static readonly StringName FindLocalizationScripting = "FindLocalizationScripting";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool FindLocalizedStrings = true;

	[Export(PropertyHint.None, "")]
	public bool FindLocalizationScripting = true;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.FindLocalizedStrings)
		{
			FindLocalizedStrings = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.FindLocalizationScripting)
		{
			FindLocalizationScripting = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.FindLocalizedStrings)
		{
			value = VariantUtils.CreateFrom(in FindLocalizedStrings);
			return true;
		}
		if (name == PropertyName.FindLocalizationScripting)
		{
			value = VariantUtils.CreateFrom(in FindLocalizationScripting);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.FindLocalizedStrings, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.FindLocalizationScripting, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FindLocalizedStrings, Variant.From(in FindLocalizedStrings));
		info.AddProperty(PropertyName.FindLocalizationScripting, Variant.From(in FindLocalizationScripting));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FindLocalizedStrings, out var value))
		{
			FindLocalizedStrings = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.FindLocalizationScripting, out var value2))
		{
			FindLocalizationScripting = value2.As<bool>();
		}
	}
}
