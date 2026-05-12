using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_TwoInputOneOutput.cs")]
public abstract class NoiseNodeResource_TwoInputOneOutput : NoiseNodeResource
{
	public new class MethodName : NoiseNodeResource.MethodName
	{
		public new static readonly StringName GetInputCount = "GetInputCount";

		public new static readonly StringName SetupGraphNode = "SetupGraphNode";
	}

	public new class PropertyName : NoiseNodeResource.PropertyName
	{
	}

	public new class SignalName : NoiseNodeResource.SignalName
	{
	}

	protected override int GetInputCount()
	{
		return 2;
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: true, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
		node.SetSlot(1, enableLeftPort: true, 0, Colors.White, enableRightPort: false, 0, Colors.White);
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
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
