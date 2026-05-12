using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/debug/NodeCounter.cs")]
public class NodeCounter<T> : Node where T : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnNodeAdded = "OnNodeAdded";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Current = "Current";

		public static readonly StringName Count = "Count";

		public static readonly StringName Peak = "Peak";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static NodeCounter<T> Instance;

	public int Current { get; private set; }

	public int Count { get; private set; }

	public int Peak { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		GetTree().NodeAdded += OnNodeAdded;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetTree().NodeAdded -= OnNodeAdded;
	}

	private void OnNodeAdded(Node node)
	{
		Type type = node.GetType();
		if (!(type != typeof(T)) || type.IsSubclassOf(typeof(T)))
		{
			Count++;
			Current++;
			if (Current > Peak)
			{
				Peak = Current;
			}
			node.TreeExiting += delegate
			{
				Current--;
			};
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnNodeAdded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnNodeAdded && args.Count == 1)
		{
			OnNodeAdded(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnNodeAdded)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Current)
		{
			Current = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Count)
		{
			Count = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Peak)
		{
			Peak = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		int from;
		if (name == PropertyName.Current)
		{
			from = Current;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.Count)
		{
			from = Count;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.Peak)
		{
			from = Peak;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.Current, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.Count, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.Peak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Current, Variant.From<int>(Current));
		info.AddProperty(PropertyName.Count, Variant.From<int>(Count));
		info.AddProperty(PropertyName.Peak, Variant.From<int>(Peak));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Current, out var value))
		{
			Current = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Count, out var value2))
		{
			Count = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Peak, out var value3))
		{
			Peak = value3.As<int>();
		}
	}
}
