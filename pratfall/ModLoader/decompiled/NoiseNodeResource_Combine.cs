using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Combine.cs")]
public class NoiseNodeResource_Combine : NoiseNodeResource_TwoInputOneOutput
{
	public new class MethodName : NoiseNodeResource_TwoInputOneOutput.MethodName
	{
		public static readonly StringName ApplyOperation = "ApplyOperation";

		public static readonly StringName ApplyMaterialOperation = "ApplyMaterialOperation";
	}

	public new class PropertyName : NoiseNodeResource_TwoInputOneOutput.PropertyName
	{
		public static readonly StringName Operation = "Operation";

		public static readonly StringName MaterialOperation = "MaterialOperation";

		public static readonly StringName MultiplierA = "MultiplierA";

		public static readonly StringName MultiplierB = "MultiplierB";
	}

	public new class SignalName : NoiseNodeResource_TwoInputOneOutput.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public NodeCombineOperation Operation;

	[Export(PropertyHint.None, "")]
	public NodeCombineMaterialOperation MaterialOperation = NodeCombineMaterialOperation.Higher;

	[Export(PropertyHint.None, "")]
	public float MultiplierA = 1f;

	[Export(PropertyHint.None, "")]
	public float MultiplierB = 1f;

	public NoiseNodeResource_Combine()
	{
		base.TypeName = "Combine";
	}

	private float ApplyOperation(float a, float b)
	{
		a *= MultiplierA;
		b *= MultiplierB;
		if (Operation == NodeCombineOperation.Add)
		{
			return a + b;
		}
		if (Operation == NodeCombineOperation.Subtract)
		{
			return a - b;
		}
		if (Operation == NodeCombineOperation.Multiply)
		{
			return a * b;
		}
		if (Operation == NodeCombineOperation.Min)
		{
			return Mathf.Min(a, b);
		}
		if (Operation == NodeCombineOperation.Max)
		{
			return Mathf.Max(a, b);
		}
		return 0f;
	}

	private float ApplyMaterialOperation(float a, float matA, float b, float matB)
	{
		if (MaterialOperation == NodeCombineMaterialOperation.A)
		{
			return matA;
		}
		if (MaterialOperation == NodeCombineMaterialOperation.B)
		{
			return matB;
		}
		if (MaterialOperation == NodeCombineMaterialOperation.Higher)
		{
			if (!(a > b))
			{
				return matB;
			}
			return matA;
		}
		if (MaterialOperation == NodeCombineMaterialOperation.Smaller)
		{
			if (!(a < b))
			{
				return matB;
			}
			return matA;
		}
		return 0f;
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		return (ApplyOperation(a, b), ApplyMaterialOperation(a, matA, b, matB));
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		return (ApplyOperation(a, b), ApplyMaterialOperation(a, matA, b, matB));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.ApplyOperation, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyMaterialOperation, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "matA", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "matB", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.ApplyMaterialOperation && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(ApplyMaterialOperation(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3])));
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
		if (method == MethodName.ApplyMaterialOperation)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Operation)
		{
			Operation = VariantUtils.ConvertTo<NodeCombineOperation>(in value);
			return true;
		}
		if (name == PropertyName.MaterialOperation)
		{
			MaterialOperation = VariantUtils.ConvertTo<NodeCombineMaterialOperation>(in value);
			return true;
		}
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
		if (name == PropertyName.Operation)
		{
			value = VariantUtils.CreateFrom(in Operation);
			return true;
		}
		if (name == PropertyName.MaterialOperation)
		{
			value = VariantUtils.CreateFrom(in MaterialOperation);
			return true;
		}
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
			new PropertyInfo(Variant.Type.Int, PropertyName.Operation, PropertyHint.Enum, "Add,Subtract,Multiply,Min,Max", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaterialOperation, PropertyHint.Enum, "A,B,Higher,Smaller", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MultiplierA, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MultiplierB, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Operation, Variant.From(in Operation));
		info.AddProperty(PropertyName.MaterialOperation, Variant.From(in MaterialOperation));
		info.AddProperty(PropertyName.MultiplierA, Variant.From(in MultiplierA));
		info.AddProperty(PropertyName.MultiplierB, Variant.From(in MultiplierB));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Operation, out var value))
		{
			Operation = value.As<NodeCombineOperation>();
		}
		if (info.TryGetProperty(PropertyName.MaterialOperation, out var value2))
		{
			MaterialOperation = value2.As<NodeCombineMaterialOperation>();
		}
		if (info.TryGetProperty(PropertyName.MultiplierA, out var value3))
		{
			MultiplierA = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MultiplierB, out var value4))
		{
			MultiplierB = value4.As<float>();
		}
	}
}
