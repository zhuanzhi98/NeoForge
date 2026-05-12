using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_SetMaterial.cs")]
public class NoiseNodeResource_SetMaterial : NoiseNodeResource_TwoInputOneOutput
{
	public new class MethodName : NoiseNodeResource_TwoInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_TwoInputOneOutput.PropertyName
	{
		public static readonly StringName Material = "Material";

		public static readonly StringName MinThreshold = "MinThreshold";
	}

	public new class SignalName : NoiseNodeResource_TwoInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Material;

	[Export(PropertyHint.None, "")]
	public float MinThreshold;

	public NoiseNodeResource_SetMaterial()
	{
		base.TypeName = "Set Material";
	}

	private (float, float) ApplyOperation(float a, float matA, float b, float matB)
	{
		if (b >= MinThreshold)
		{
			return (a, Material);
		}
		return (a, matA);
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		return ApplyOperation(a, matA, b, matB);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		return ApplyOperation(a, matA, b, matB);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinThreshold)
		{
			MinThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.MinThreshold)
		{
			value = VariantUtils.CreateFrom(in MinThreshold);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Material, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.MinThreshold, Variant.From(in MinThreshold));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Material, out var value))
		{
			Material = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinThreshold, out var value2))
		{
			MinThreshold = value2.As<float>();
		}
	}
}
