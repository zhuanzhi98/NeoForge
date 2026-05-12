using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Select.cs")]
public class NoiseNodeResource_Select : NoiseNodeResource_TwoInputOneOutput
{
	public new class MethodName : NoiseNodeResource_TwoInputOneOutput.MethodName
	{
		public static readonly StringName ApplyOperation = "ApplyOperation";
	}

	public new class PropertyName : NoiseNodeResource_TwoInputOneOutput.PropertyName
	{
		public static readonly StringName SelectMultiplier = "SelectMultiplier";

		public static readonly StringName NotSelectValue = "NotSelectValue";

		public static readonly StringName MinThreshold = "MinThreshold";
	}

	public new class SignalName : NoiseNodeResource_TwoInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float SelectMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public float NotSelectValue;

	[Export(PropertyHint.None, "")]
	public float MinThreshold;

	public NoiseNodeResource_Select()
	{
		base.TypeName = "Select";
	}

	private float ApplyOperation(float a, float b)
	{
		if (b > MinThreshold)
		{
			return a * SelectMultiplier;
		}
		return NotSelectValue;
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		float item3 = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f).Item1;
		return (ApplyOperation(item, item3), item2);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		float item3 = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset).Item1;
		return (ApplyOperation(item, item3), item2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.ApplyOperation, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.ApplyOperation && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<float>(ApplyOperation(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.ApplyOperation)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SelectMultiplier)
		{
			SelectMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NotSelectValue)
		{
			NotSelectValue = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.SelectMultiplier)
		{
			value = VariantUtils.CreateFrom(in SelectMultiplier);
			return true;
		}
		if (name == PropertyName.NotSelectValue)
		{
			value = VariantUtils.CreateFrom(in NotSelectValue);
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
			new PropertyInfo(Variant.Type.Float, PropertyName.SelectMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NotSelectValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SelectMultiplier, Variant.From(in SelectMultiplier));
		info.AddProperty(PropertyName.NotSelectValue, Variant.From(in NotSelectValue));
		info.AddProperty(PropertyName.MinThreshold, Variant.From(in MinThreshold));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SelectMultiplier, out var value))
		{
			SelectMultiplier = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NotSelectValue, out var value2))
		{
			NotSelectValue = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinThreshold, out var value3))
		{
			MinThreshold = value3.As<float>();
		}
	}
}
