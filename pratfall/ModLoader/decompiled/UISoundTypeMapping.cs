using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/sounds/UISoundTypeMapping.cs")]
public class UISoundTypeMapping : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName SoundType = "SoundType";

		public static readonly StringName Volume = "Volume";

		public static readonly StringName AudioStream = "AudioStream";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public UISoundType SoundType;

	[Export(PropertyHint.Range, "0,1")]
	public float Volume = 1f;

	[Export(PropertyHint.None, "")]
	public AudioStream AudioStream;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SoundType)
		{
			SoundType = VariantUtils.ConvertTo<UISoundType>(in value);
			return true;
		}
		if (name == PropertyName.Volume)
		{
			Volume = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AudioStream)
		{
			AudioStream = VariantUtils.ConvertTo<AudioStream>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SoundType)
		{
			value = VariantUtils.CreateFrom(in SoundType);
			return true;
		}
		if (name == PropertyName.Volume)
		{
			value = VariantUtils.CreateFrom(in Volume);
			return true;
		}
		if (name == PropertyName.AudioStream)
		{
			value = VariantUtils.CreateFrom(in AudioStream);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.SoundType, PropertyHint.Enum, "Hover,Click,Cancel", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Volume, PropertyHint.Range, "0,1", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioStream, PropertyHint.ResourceType, "AudioStream", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SoundType, Variant.From(in SoundType));
		info.AddProperty(PropertyName.Volume, Variant.From(in Volume));
		info.AddProperty(PropertyName.AudioStream, Variant.From(in AudioStream));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SoundType, out var value))
		{
			SoundType = value.As<UISoundType>();
		}
		if (info.TryGetProperty(PropertyName.Volume, out var value2))
		{
			Volume = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AudioStream, out var value3))
		{
			AudioStream = value3.As<AudioStream>();
		}
	}
}
