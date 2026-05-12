using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Const.cs")]
public class NoiseNodeResource_Const : NoiseNodeResource
{
	public new class MethodName : NoiseNodeResource.MethodName
	{
		public new static readonly StringName SetupGraphNode = "SetupGraphNode";
	}

	public new class PropertyName : NoiseNodeResource.PropertyName
	{
		public static readonly StringName Value = "Value";

		public static readonly StringName EnableCoordCurve = "EnableCoordCurve";

		public static readonly StringName CoordCurveY = "CoordCurveY";
	}

	public new class SignalName : NoiseNodeResource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool EnableCoordCurve;

	[Export(PropertyHint.None, "")]
	public Curve CoordCurveY;

	[Export(PropertyHint.None, "")]
	public float Value { get; set; }

	public NoiseNodeResource_Const()
	{
		base.TypeName = "Const";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		float num = Value;
		if (EnableCoordCurve)
		{
			num *= CoordCurveY.Sample(y);
		}
		return (num, 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float num = Value;
		if (EnableCoordCurve)
		{
			num *= CoordCurveY.Sample(0f - y);
		}
		return (num, 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
		Label label = new Label();
		label.Text = Value.ToString();
		node.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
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
		if (name == PropertyName.Value)
		{
			Value = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EnableCoordCurve)
		{
			EnableCoordCurve = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CoordCurveY)
		{
			CoordCurveY = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Value)
		{
			value = VariantUtils.CreateFrom<float>(Value);
			return true;
		}
		if (name == PropertyName.EnableCoordCurve)
		{
			value = VariantUtils.CreateFrom(in EnableCoordCurve);
			return true;
		}
		if (name == PropertyName.CoordCurveY)
		{
			value = VariantUtils.CreateFrom(in CoordCurveY);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Value, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnableCoordCurve, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CoordCurveY, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Value, Variant.From<float>(Value));
		info.AddProperty(PropertyName.EnableCoordCurve, Variant.From(in EnableCoordCurve));
		info.AddProperty(PropertyName.CoordCurveY, Variant.From(in CoordCurveY));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Value, out var value))
		{
			Value = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EnableCoordCurve, out var value2))
		{
			EnableCoordCurve = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CoordCurveY, out var value3))
		{
			CoordCurveY = value3.As<Curve>();
		}
	}
}
