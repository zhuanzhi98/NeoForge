using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Lerp.cs")]
public class NoiseNodeResource_Lerp : NoiseNodeResource_TwoInputOneOutput
{
	public new class MethodName : NoiseNodeResource_TwoInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_TwoInputOneOutput.PropertyName
	{
		public static readonly StringName LerpFrom = "LerpFrom";

		public static readonly StringName LerpTo = "LerpTo";
	}

	public new class SignalName : NoiseNodeResource_TwoInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float LerpFrom = 50f;

	[Export(PropertyHint.None, "")]
	public float LerpTo = 60f;

	public NoiseNodeResource_Lerp()
	{
		base.TypeName = "Lerp";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (num, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (num2, item2) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		if (!(0f - y < LerpFrom))
		{
			if (!(0f - y > LerpTo))
			{
				return (Mathf.Lerp(num, num2, (y - LerpFrom) / (LerpTo - LerpFrom)), item);
			}
			return (num2, item2);
		}
		return (num, item);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		(float, float) value3DOfInputIndex2 = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		float item3 = value3DOfInputIndex2.Item1;
		float item4 = value3DOfInputIndex2.Item2;
		float weight = (0f - y - LerpFrom) / (LerpTo - LerpFrom);
		if (!(0f - y < LerpFrom))
		{
			if (!(0f - y > LerpTo))
			{
				return (Mathf.Lerp(item, item3, weight), item2);
			}
			return (item3, item4);
		}
		return (item, item2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.LerpFrom)
		{
			LerpFrom = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LerpTo)
		{
			LerpTo = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LerpFrom)
		{
			value = VariantUtils.CreateFrom(in LerpFrom);
			return true;
		}
		if (name == PropertyName.LerpTo)
		{
			value = VariantUtils.CreateFrom(in LerpTo);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.LerpFrom, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LerpTo, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LerpFrom, Variant.From(in LerpFrom));
		info.AddProperty(PropertyName.LerpTo, Variant.From(in LerpTo));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LerpFrom, out var value))
		{
			LerpFrom = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LerpTo, out var value2))
		{
			LerpTo = value2.As<float>();
		}
	}
}
