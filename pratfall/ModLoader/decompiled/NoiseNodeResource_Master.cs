using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Master.cs")]
public class NoiseNodeResource_Master : NoiseNodeResource
{
	public new class MethodName : NoiseNodeResource.MethodName
	{
		public new static readonly StringName GetInputCount = "GetInputCount";

		public new static readonly StringName SetupGraphNode = "SetupGraphNode";
	}

	public new class PropertyName : NoiseNodeResource.PropertyName
	{
		public static readonly StringName SmoothValue = "SmoothValue";
	}

	public new class SignalName : NoiseNodeResource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool SmoothValue = true;

	protected override int GetInputCount()
	{
		return 1;
	}

	public NoiseNodeResource_Master()
	{
		base.TypeName = "Master";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		float item;
		float num;
		(num, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		if (SmoothValue)
		{
			num = Mathf.Clamp(num, -1f, 1f);
			num = (num + 1f) * 0.5f;
			num = Mathf.SmoothStep(0.1f, 0.9f, num);
			num -= 0.5f;
		}
		return (num, item);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float item;
		float num;
		(num, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		if (SmoothValue)
		{
			num *= -1f;
			num = Mathf.Clamp(num, -1f, 1f);
			num = (num + 1f) * 0.5f;
			num = Mathf.SmoothStep(0.1f, 0.9f, num);
			num -= 0.5f;
		}
		return (num, item);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: true, 0, Colors.White, enableRightPort: false, 0, Colors.White);
		AddPinSpacer(node);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.GetInputCount, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.GetInputCount && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetInputCount());
			return true;
		}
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
		if (method == MethodName.GetInputCount)
		{
			return true;
		}
		if (method == MethodName.SetupGraphNode)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SmoothValue)
		{
			SmoothValue = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SmoothValue)
		{
			value = VariantUtils.CreateFrom(in SmoothValue);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.SmoothValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SmoothValue, Variant.From(in SmoothValue));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SmoothValue, out var value))
		{
			SmoothValue = value.As<bool>();
		}
	}
}
