using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/audio/AudioClip.cs")]
public class AudioClip : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName AudioStreams = "AudioStreams";

		public static readonly StringName UnitSize = "UnitSize";

		public static readonly StringName Volume = "Volume";

		public static readonly StringName BusName = "BusName";

		public static readonly StringName MaxDB = "MaxDB";

		public static readonly StringName PitchRange = "PitchRange";

		public static readonly StringName PanningStrength = "PanningStrength";

		public static readonly StringName Is1D = "Is1D";

		public static readonly StringName lastIndex = "lastIndex";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioStream[] AudioStreams;

	[Export(PropertyHint.None, "")]
	public float UnitSize = 10f;

	[Export(PropertyHint.None, "")]
	public float Volume = 1f;

	[Export(PropertyHint.None, "")]
	public StringName BusName = new StringName("Effects");

	[Export(PropertyHint.None, "")]
	public float MaxDB = 3f;

	[Export(PropertyHint.None, "")]
	public Vector2 PitchRange = new Vector2(1f, 1f);

	[Export(PropertyHint.None, "")]
	public float PanningStrength = 1f;

	[Export(PropertyHint.None, "")]
	public bool Is1D;

	public int lastIndex;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.AudioStreams)
		{
			AudioStreams = VariantUtils.ConvertToSystemArrayOfGodotObject<AudioStream>(in value);
			return true;
		}
		if (name == PropertyName.UnitSize)
		{
			UnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Volume)
		{
			Volume = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BusName)
		{
			BusName = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.MaxDB)
		{
			MaxDB = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PitchRange)
		{
			PitchRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.PanningStrength)
		{
			PanningStrength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Is1D)
		{
			Is1D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.lastIndex)
		{
			lastIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AudioStreams)
		{
			GodotObject[] audioStreams = AudioStreams;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(audioStreams);
			return true;
		}
		if (name == PropertyName.UnitSize)
		{
			value = VariantUtils.CreateFrom(in UnitSize);
			return true;
		}
		if (name == PropertyName.Volume)
		{
			value = VariantUtils.CreateFrom(in Volume);
			return true;
		}
		if (name == PropertyName.BusName)
		{
			value = VariantUtils.CreateFrom(in BusName);
			return true;
		}
		if (name == PropertyName.MaxDB)
		{
			value = VariantUtils.CreateFrom(in MaxDB);
			return true;
		}
		if (name == PropertyName.PitchRange)
		{
			value = VariantUtils.CreateFrom(in PitchRange);
			return true;
		}
		if (name == PropertyName.PanningStrength)
		{
			value = VariantUtils.CreateFrom(in PanningStrength);
			return true;
		}
		if (name == PropertyName.Is1D)
		{
			value = VariantUtils.CreateFrom(in Is1D);
			return true;
		}
		if (name == PropertyName.lastIndex)
		{
			value = VariantUtils.CreateFrom(in lastIndex);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.AudioStreams, PropertyHint.TypeString, "24/17:AudioStream", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.UnitSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Volume, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.StringName, PropertyName.BusName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDB, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.PitchRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PanningStrength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Is1D, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.lastIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName audioStreams = PropertyName.AudioStreams;
		GodotObject[] audioStreams2 = AudioStreams;
		info.AddProperty(audioStreams, Variant.CreateFrom(audioStreams2));
		info.AddProperty(PropertyName.UnitSize, Variant.From(in UnitSize));
		info.AddProperty(PropertyName.Volume, Variant.From(in Volume));
		info.AddProperty(PropertyName.BusName, Variant.From(in BusName));
		info.AddProperty(PropertyName.MaxDB, Variant.From(in MaxDB));
		info.AddProperty(PropertyName.PitchRange, Variant.From(in PitchRange));
		info.AddProperty(PropertyName.PanningStrength, Variant.From(in PanningStrength));
		info.AddProperty(PropertyName.Is1D, Variant.From(in Is1D));
		info.AddProperty(PropertyName.lastIndex, Variant.From(in lastIndex));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AudioStreams, out var value))
		{
			AudioStreams = value.AsGodotObjectArray<AudioStream>();
		}
		if (info.TryGetProperty(PropertyName.UnitSize, out var value2))
		{
			UnitSize = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Volume, out var value3))
		{
			Volume = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BusName, out var value4))
		{
			BusName = value4.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.MaxDB, out var value5))
		{
			MaxDB = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PitchRange, out var value6))
		{
			PitchRange = value6.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.PanningStrength, out var value7))
		{
			PanningStrength = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Is1D, out var value8))
		{
			Is1D = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.lastIndex, out var value9))
		{
			lastIndex = value9.As<int>();
		}
	}
}
