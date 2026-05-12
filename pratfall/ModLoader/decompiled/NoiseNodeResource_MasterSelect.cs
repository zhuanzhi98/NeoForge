using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_MasterSelect.cs")]
public class NoiseNodeResource_MasterSelect : NoiseNodeResource_Master
{
	public new class MethodName : NoiseNodeResource_Master.MethodName
	{
		public new static readonly StringName GetInputCount = "GetInputCount";

		public static readonly StringName GetValue3DSelect = "GetValue3DSelect";

		public new static readonly StringName GetColorForPosition = "GetColorForPosition";
	}

	public new class PropertyName : NoiseNodeResource_Master.PropertyName
	{
		public static readonly StringName ValidRange = "ValidRange";
	}

	public new class SignalName : NoiseNodeResource_Master.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector2 ValidRange = new Vector2(0f, 1f);

	protected override int GetInputCount()
	{
		return 1;
	}

	public NoiseNodeResource_MasterSelect()
	{
		base.TypeName = "Master Select";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		item = Mathf.Clamp(item, -1f, 1f);
		return (item, item2);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		item = Mathf.Clamp(item, -1f, 1f);
		return (item, item2);
	}

	public bool GetValue3DSelect(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float item = GetValue3D(noiseGraph, x, y, z, yBiomeOffset).Item1;
		if (item >= ValidRange.X && item <= ValidRange.Y)
		{
			return true;
		}
		return false;
	}

	protected override Color GetColorForPosition(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		float item = GetValue3D(noiseGraph, x, y, z, 0f).Item1;
		if (item >= ValidRange.X && item <= ValidRange.Y)
		{
			return Colors.Red;
		}
		return Colors.Black.Lerp(Colors.White, item);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.GetInputCount, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetValue3DSelect, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yBiomeOffset", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetColorForPosition, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetInputCount && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetInputCount());
			return true;
		}
		if (method == MethodName.GetValue3DSelect && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<bool>(GetValue3DSelect(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3]), VariantUtils.ConvertTo<float>(in args[4])));
			return true;
		}
		if (method == MethodName.GetColorForPosition && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<Color>(GetColorForPosition(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetInputCount)
		{
			return true;
		}
		if (method == MethodName.GetValue3DSelect)
		{
			return true;
		}
		if (method == MethodName.GetColorForPosition)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ValidRange)
		{
			ValidRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ValidRange)
		{
			value = VariantUtils.CreateFrom(in ValidRange);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2, PropertyName.ValidRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ValidRange, Variant.From(in ValidRange));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ValidRange, out var value))
		{
			ValidRange = value.As<Vector2>();
		}
	}
}
