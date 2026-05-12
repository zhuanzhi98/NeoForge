using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[ScriptPath("res://scripts/gameplay/procedural/NoiseGraphResource.cs")]
public class NoiseGraphResource : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetMasterNode = "GetMasterNode";

		public static readonly StringName CreateDuplicate = "CreateDuplicate";

		public static readonly StringName AddNode = "AddNode";

		public static readonly StringName RemoveNode = "RemoveNode";

		public static readonly StringName AddConnection = "AddConnection";

		public static readonly StringName DoesConnectionExist = "DoesConnectionExist";

		public static readonly StringName RemoveConnection = "RemoveConnection";

		public static readonly StringName GetNode = "GetNode";

		public static readonly StringName GetConnectedNodeInput = "GetConnectedNodeInput";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Nodes = "Nodes";

		public static readonly StringName Connections = "Connections";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Array<NoiseNodeResource> Nodes { get; set; } = new Array<NoiseNodeResource>();

	[Export(PropertyHint.None, "")]
	public Array Connections { get; set; } = new Array();

	public NoiseNodeResource_Master GetMasterNode()
	{
		foreach (NoiseNodeResource node in Nodes)
		{
			if (node is NoiseNodeResource_Master)
			{
				return (NoiseNodeResource_Master)node;
			}
		}
		return null;
	}

	public NoiseGraphResource CreateDuplicate()
	{
		NoiseGraphResource noiseGraphResource = (NoiseGraphResource)Duplicate();
		noiseGraphResource.Nodes = new Array<NoiseNodeResource>();
		noiseGraphResource.Connections = Connections;
		foreach (NoiseNodeResource node in Nodes)
		{
			noiseGraphResource.Nodes.Add((NoiseNodeResource)node.Duplicate(deep: true));
		}
		return noiseGraphResource;
	}

	public void AddNode(NoiseNodeResource node)
	{
		Nodes.Add(node);
		EmitChanged();
	}

	public void RemoveNode(string nodeId)
	{
		for (int i = 0; i < Nodes.Count; i++)
		{
			if (Nodes[i].Id == nodeId)
			{
				Nodes.RemoveAt(i--);
			}
		}
		Array array = new Array();
		foreach (Variant connection in Connections)
		{
			Dictionary dictionary = (Dictionary)connection;
			if ((string)dictionary["from"] == nodeId || (string)dictionary["to"] == nodeId)
			{
				array.Add(dictionary);
			}
		}
		foreach (Variant item in array)
		{
			Connections.Remove(item);
		}
		EmitChanged();
	}

	public void AddConnection(string fromId, string fromSlot, string toId, string toSlot)
	{
		if (!DoesConnectionExist(fromId, fromSlot, toId, toSlot))
		{
			Dictionary dictionary = new Dictionary();
			dictionary["from"] = fromId;
			dictionary["from_slot"] = fromSlot;
			dictionary["to"] = toId;
			dictionary["to_slot"] = toSlot;
			Connections.Add(dictionary);
			EmitChanged();
		}
	}

	private bool DoesConnectionExist(string fromId, string fromSlot, string toId, string toSlot)
	{
		foreach (Variant connection in Connections)
		{
			Dictionary dictionary = (Dictionary)connection;
			if ((string)dictionary["from"] == fromId && (string)dictionary["from_slot"] == fromSlot && (string)dictionary["to"] == toId && (string)dictionary["to_slot"] == toSlot)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveConnection(Dictionary conn)
	{
		Connections.Remove(conn);
		EmitChanged();
	}

	public NoiseNodeResource GetNode(string nodeId)
	{
		foreach (NoiseNodeResource node in Nodes)
		{
			if (node.Id == nodeId)
			{
				return node;
			}
		}
		return null;
	}

	public NoiseNodeResource GetConnectedNodeInput(string nodeId, int slot)
	{
		foreach (Variant connection in Connections)
		{
			Dictionary dictionary = (Dictionary)connection;
			if ((string)dictionary["to"] == nodeId && (int)dictionary["to_slot"] == slot)
			{
				return GetNode((string)dictionary["from"]);
			}
		}
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.GetMasterNode, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CreateDuplicate, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.RemoveNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "nodeId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AddConnection, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "fromId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "fromSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "toId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "toSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DoesConnectionExist, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "fromId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "fromSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "toId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "toSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RemoveConnection, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Dictionary, "conn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetNode, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "nodeId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetConnectedNodeInput, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "nodeId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetMasterNode && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<NoiseNodeResource_Master>(GetMasterNode());
			return true;
		}
		if (method == MethodName.CreateDuplicate && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<NoiseGraphResource>(CreateDuplicate());
			return true;
		}
		if (method == MethodName.AddNode && args.Count == 1)
		{
			AddNode(VariantUtils.ConvertTo<NoiseNodeResource>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RemoveNode && args.Count == 1)
		{
			RemoveNode(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddConnection && args.Count == 4)
		{
			AddConnection(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoesConnectionExist && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<bool>(DoesConnectionExist(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.RemoveConnection && args.Count == 1)
		{
			RemoveConnection(VariantUtils.ConvertTo<Dictionary>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetNode && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<NoiseNodeResource>(GetNode(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.GetConnectedNodeInput && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<NoiseNodeResource>(GetConnectedNodeInput(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetMasterNode)
		{
			return true;
		}
		if (method == MethodName.CreateDuplicate)
		{
			return true;
		}
		if (method == MethodName.AddNode)
		{
			return true;
		}
		if (method == MethodName.RemoveNode)
		{
			return true;
		}
		if (method == MethodName.AddConnection)
		{
			return true;
		}
		if (method == MethodName.DoesConnectionExist)
		{
			return true;
		}
		if (method == MethodName.RemoveConnection)
		{
			return true;
		}
		if (method == MethodName.GetNode)
		{
			return true;
		}
		if (method == MethodName.GetConnectedNodeInput)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Nodes)
		{
			Nodes = VariantUtils.ConvertToArray<NoiseNodeResource>(in value);
			return true;
		}
		if (name == PropertyName.Connections)
		{
			Connections = VariantUtils.ConvertTo<Array>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Nodes)
		{
			value = VariantUtils.CreateFromArray(Nodes);
			return true;
		}
		if (name == PropertyName.Connections)
		{
			value = VariantUtils.CreateFrom<Array>(Connections);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Nodes, PropertyHint.TypeString, "24/17:Resource", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Connections, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Nodes, Variant.CreateFrom(Nodes));
		info.AddProperty(PropertyName.Connections, Variant.From<Array>(Connections));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Nodes, out var value))
		{
			Nodes = value.AsGodotArray<NoiseNodeResource>();
		}
		if (info.TryGetProperty(PropertyName.Connections, out var value2))
		{
			Connections = value2.As<Array>();
		}
	}
}
