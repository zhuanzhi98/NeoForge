using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Clamp.cs")]
public class NoiseNodeResource_Clamp : NoiseNodeResource_OneInputOneOutput
{
	public new class MethodName : NoiseNodeResource_OneInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_OneInputOneOutput.PropertyName
	{
		public static readonly StringName Min = "Min";

		public static readonly StringName Max = "Max";
	}

	public new class SignalName : NoiseNodeResource_OneInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Min;

	[Export(PropertyHint.None, "")]
	public float Max = 1f;

	public NoiseNodeResource_Clamp()
	{
		base.TypeName = "Clamp";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (Mathf.Clamp(value, Min, Max), item);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (value, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return (Mathf.Clamp(value, Min, Max), item);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Min)
		{
			Min = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Max)
		{
			Max = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Min)
		{
			value = VariantUtils.CreateFrom(in Min);
			return true;
		}
		if (name == PropertyName.Max)
		{
			value = VariantUtils.CreateFrom(in Max);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Min, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Max, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Min, Variant.From(in Min));
		info.AddProperty(PropertyName.Max, Variant.From(in Max));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Min, out var value))
		{
			Min = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Max, out var value2))
		{
			Max = value2.As<float>();
		}
	}
}
