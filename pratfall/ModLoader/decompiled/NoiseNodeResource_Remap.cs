using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Remap.cs")]
public class NoiseNodeResource_Remap : NoiseNodeResource_OneInputOneOutput
{
	public new class MethodName : NoiseNodeResource_OneInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_OneInputOneOutput.PropertyName
	{
		public static readonly StringName FromMin = "FromMin";

		public static readonly StringName FromMax = "FromMax";

		public static readonly StringName ToMin = "ToMin";

		public static readonly StringName ToMax = "ToMax";
	}

	public new class SignalName : NoiseNodeResource_OneInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float FromMin;

	[Export(PropertyHint.None, "")]
	public float FromMax = 1f;

	[Export(PropertyHint.None, "")]
	public float ToMin;

	[Export(PropertyHint.None, "")]
	public float ToMax = 1f;

	public NoiseNodeResource_Remap()
	{
		base.TypeName = "Remap";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (Mathf.Remap(value, FromMin, FromMax, ToMin, ToMax), item);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (value, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return (Mathf.Remap(value, FromMin, FromMax, ToMin, ToMax), item);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.FromMin)
		{
			FromMin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FromMax)
		{
			FromMax = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ToMin)
		{
			ToMin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ToMax)
		{
			ToMax = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.FromMin)
		{
			value = VariantUtils.CreateFrom(in FromMin);
			return true;
		}
		if (name == PropertyName.FromMax)
		{
			value = VariantUtils.CreateFrom(in FromMax);
			return true;
		}
		if (name == PropertyName.ToMin)
		{
			value = VariantUtils.CreateFrom(in ToMin);
			return true;
		}
		if (name == PropertyName.ToMax)
		{
			value = VariantUtils.CreateFrom(in ToMax);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.FromMin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FromMax, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ToMin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ToMax, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FromMin, Variant.From(in FromMin));
		info.AddProperty(PropertyName.FromMax, Variant.From(in FromMax));
		info.AddProperty(PropertyName.ToMin, Variant.From(in ToMin));
		info.AddProperty(PropertyName.ToMax, Variant.From(in ToMax));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FromMin, out var value))
		{
			FromMin = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FromMax, out var value2))
		{
			FromMax = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ToMin, out var value3))
		{
			ToMin = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ToMax, out var value4))
		{
			ToMax = value4.As<float>();
		}
	}
}
