using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Multiply.cs")]
public class NoiseNodeResource_Multiply : NoiseNodeResource_TwoInputOneOutput
{
	public new class MethodName : NoiseNodeResource_TwoInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_TwoInputOneOutput.PropertyName
	{
		public static readonly StringName MultiplierA = "MultiplierA";

		public static readonly StringName MultiplierB = "MultiplierB";
	}

	public new class SignalName : NoiseNodeResource_TwoInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float MultiplierA = 1f;

	[Export(PropertyHint.None, "")]
	public float MultiplierB = 1f;

	public NoiseNodeResource_Multiply()
	{
		base.TypeName = "Multiply";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		float item3 = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f).Item1;
		return (item * MultiplierA * item3 * MultiplierB, item2);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		float item3 = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset).Item1;
		return (item * MultiplierA * item3 * MultiplierB, item2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MultiplierA)
		{
			MultiplierA = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MultiplierB)
		{
			MultiplierB = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MultiplierA)
		{
			value = VariantUtils.CreateFrom(in MultiplierA);
			return true;
		}
		if (name == PropertyName.MultiplierB)
		{
			value = VariantUtils.CreateFrom(in MultiplierB);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MultiplierA, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MultiplierB, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MultiplierA, Variant.From(in MultiplierA));
		info.AddProperty(PropertyName.MultiplierB, Variant.From(in MultiplierB));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MultiplierA, out var value))
		{
			MultiplierA = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MultiplierB, out var value2))
		{
			MultiplierB = value2.As<float>();
		}
	}
}
