using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Coordinate.cs")]
public class NoiseNodeResource_Coordinate : NoiseNodeResource
{
	public new class MethodName : NoiseNodeResource.MethodName
	{
		public new static readonly StringName SetupGraphNode = "SetupGraphNode";
	}

	public new class PropertyName : NoiseNodeResource.PropertyName
	{
		public static readonly StringName CoordinateX = "CoordinateX";

		public static readonly StringName CoordinateY = "CoordinateY";

		public static readonly StringName CoordinateZ = "CoordinateZ";
	}

	public new class SignalName : NoiseNodeResource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool CoordinateX { get; set; }

	[Export(PropertyHint.None, "")]
	public bool CoordinateY { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public bool CoordinateZ { get; set; }

	public NoiseNodeResource_Coordinate()
	{
		base.TypeName = "Coordinate";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		return (0f + (CoordinateX ? x : 0f) + (CoordinateY ? y : 0f) + (CoordinateZ ? z : 0f), 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		return (0f + (CoordinateX ? x : 0f) + (CoordinateY ? y : 0f) + (CoordinateZ ? z : 0f), 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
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
		if (name == PropertyName.CoordinateX)
		{
			CoordinateX = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CoordinateY)
		{
			CoordinateY = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CoordinateZ)
		{
			CoordinateZ = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.CoordinateX)
		{
			from = CoordinateX;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.CoordinateY)
		{
			from = CoordinateY;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.CoordinateZ)
		{
			from = CoordinateZ;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.CoordinateX, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CoordinateY, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CoordinateZ, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CoordinateX, Variant.From<bool>(CoordinateX));
		info.AddProperty(PropertyName.CoordinateY, Variant.From<bool>(CoordinateY));
		info.AddProperty(PropertyName.CoordinateZ, Variant.From<bool>(CoordinateZ));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CoordinateX, out var value))
		{
			CoordinateX = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CoordinateY, out var value2))
		{
			CoordinateY = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CoordinateZ, out var value3))
		{
			CoordinateZ = value3.As<bool>();
		}
	}
}
