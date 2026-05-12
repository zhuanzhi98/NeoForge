using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/helper/NodeInstanceRegistry.cs")]
public class NodeInstanceRegistry : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName RegisterNode = "RegisterNode";

		public static readonly StringName UnregisterNode = "UnregisterNode";
	}

	public new class PropertyName : Node.PropertyName
	{
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static NodeInstanceRegistry Instance;

	private Dictionary<Type, List<Node>> _instancesDict = new Dictionary<Type, List<Node>>(16);

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public void RegisterNode(Node node)
	{
		Type type = node.GetType();
		if (!_instancesDict.TryGetValue(type, out var value))
		{
			value = new List<Node>();
			_instancesDict[type] = value;
		}
		value.Add(node);
	}

	public void UnregisterNode(Node node)
	{
		if (_instancesDict.TryGetValue(node.GetType(), out var value))
		{
			value.Remove(node);
		}
	}

	public List<Node> GetInstances(Type type)
	{
		if (!_instancesDict.TryGetValue(type, out var value))
		{
			value = new List<Node>();
			_instancesDict[type] = value;
		}
		return value;
	}

	public void GetInstances<T>(Action<T> callback) where T : Node
	{
		if (!_instancesDict.TryGetValue(typeof(T), out var value))
		{
			return;
		}
		foreach (Node item in value)
		{
			callback((T)item);
		}
	}

	public Dictionary<Type, List<Node>> GetInstancesDict()
	{
		return _instancesDict;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RegisterNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.UnregisterNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RegisterNode && args.Count == 1)
		{
			RegisterNode(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnregisterNode && args.Count == 1)
		{
			UnregisterNode(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.RegisterNode)
		{
			return true;
		}
		if (method == MethodName.UnregisterNode)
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
