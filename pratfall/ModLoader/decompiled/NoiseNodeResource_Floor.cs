using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Floor.cs")]
public class NoiseNodeResource_Floor : NoiseNodeResource
{
	public new class MethodName : NoiseNodeResource.MethodName
	{
		public new static readonly StringName SetupGraphNode = "SetupGraphNode";
	}

	public new class PropertyName : NoiseNodeResource.PropertyName
	{
		public static readonly StringName Range = "Range";

		public static readonly StringName InsideRangeValue = "InsideRangeValue";

		public static readonly StringName OutsideRangeValue = "OutsideRangeValue";
	}

	public new class SignalName : NoiseNodeResource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector2 Range;

	[Export(PropertyHint.None, "")]
	public float InsideRangeValue = 1f;

	[Export(PropertyHint.None, "")]
	public float OutsideRangeValue = -1f;

	public NoiseNodeResource_Floor()
	{
		base.TypeName = "Floor";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		return (0f, 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		y = 0f - y - yBiomeOffset;
		if (y >= Range.X && y <= Range.Y)
		{
			return (InsideRangeValue, 0f);
		}
		return (OutsideRangeValue, 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.SetupGraphNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphNode"), exported: false),
				new PropertyInfo(Variant.Type.Object, "graph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphEdit"), exported: false),
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SetupGraphNode && args.Count == 4)
		{
			SetupGraphNode(VariantUtils.ConvertTo<GraphNode>(in args[0]), VariantUtils.ConvertTo<GraphEdit>(in args[1]), VariantUtils.ConvertTo<NoiseGraphResource>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.SetupGraphNode)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Range)
		{
			Range = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.InsideRangeValue)
		{
			InsideRangeValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.OutsideRangeValue)
		{
			OutsideRangeValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Range)
		{
			value = VariantUtils.CreateFrom(in Range);
			return true;
		}
		if (name == PropertyName.InsideRangeValue)
		{
			value = VariantUtils.CreateFrom(in InsideRangeValue);
			return true;
		}
		if (name == PropertyName.OutsideRangeValue)
		{
			value = VariantUtils.CreateFrom(in OutsideRangeValue);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2, PropertyName.Range, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InsideRangeValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.OutsideRangeValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Range, Variant.From(in Range));
		info.AddProperty(PropertyName.InsideRangeValue, Variant.From(in InsideRangeValue));
		info.AddProperty(PropertyName.OutsideRangeValue, Variant.From(in OutsideRangeValue));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Range, out var value))
		{
			Range = value.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.InsideRangeValue, out var value2))
		{
			InsideRangeValue = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.OutsideRangeValue, out var value3))
		{
			OutsideRangeValue = value3.As<float>();
		}
	}
}
