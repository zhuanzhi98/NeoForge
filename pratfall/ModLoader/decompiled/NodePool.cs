#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/pooling/node_pool/NodePool.cs")]
public class NodePool<T> : RefCounted where T : Node
{
	public new class MethodName : RefCounted.MethodName
	{
		public static readonly StringName Destroy = "Destroy";

		public static readonly StringName Dispose = "Dispose";

		public static readonly StringName IncreaseSize = "IncreaseSize";

		public static readonly StringName ReduceSize = "ReduceSize";

		public static readonly StringName Clear = "Clear";

		public static readonly StringName RegisterLifecycleHandler = "RegisterLifecycleHandler";

		public static readonly StringName UnregisterLifecycleHandler = "UnregisterLifecycleHandler";

		public new static readonly StringName ToString = "ToString";
	}

	public new class PropertyName : RefCounted.PropertyName
	{
		public static readonly StringName _prefab = "_prefab";
	}

	public new class SignalName : RefCounted.SignalName
	{
	}

	private readonly PackedScene _prefab;

	private readonly ObjectPool<NodePoolObject<T>> _pool;

	private readonly List<NodePoolObject<T>> _rentedObjects;

	private NodePool()
	{
	}

	public NodePool(PackedScene prefab, int initialSize = 0)
	{
		_prefab = prefab;
		_rentedObjects = new List<NodePoolObject<T>>(Math.Max(initialSize, 4));
		_pool = new ObjectPool<NodePoolObject<T>>(initialSize, delegate
		{
			T val = _prefab.Instantiate<T>(PackedScene.GenEditState.Disabled);
			val.SetMeta(SharedConstants.PoolMetaName, this);
			return new NodePoolObject<T>
			{
				Target = val
			};
		});
	}

	public void Destroy()
	{
		Clear();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		Clear();
	}

	public T Get(Node parent = null)
	{
		NodePoolObject<T> nodePoolObject = _pool.Get();
		T target = nodePoolObject.Target;
		_rentedObjects.Add(nodePoolObject);
		if (parent.IsValid())
		{
			if (target.GetParent().IsValid())
			{
				target.Reparent(parent);
			}
			else
			{
				parent.AddChild(target, forceReadableName: false, Node.InternalMode.Disabled);
			}
		}
		if (nodePoolObject.UsageCount > 0)
		{
			RegisterLifecycleHandler(target);
		}
		nodePoolObject.UsageCount++;
		return target;
	}

	public bool Return(T node, bool removeFromParent = false)
	{
		if (!node.IsValid())
		{
			return false;
		}
		(int, NodePoolObject<T>) rentedObject = GetRentedObject(node);
		if (rentedObject.Item1 == -1 || !rentedObject.Item2.Target.IsValid())
		{
			Log.Error($"Can't return object, it's not rented or not valid:\n{node}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\pooling\\node_pool\\NodePool.cs", 110);
			return false;
		}
		if (removeFromParent)
		{
			node.GetParent().RemoveChild(node);
		}
		UnregisterLifecycleHandler(rentedObject.Item2.Target);
		_rentedObjects.RemoveAt(rentedObject.Item1);
		_pool.Return(rentedObject.Item2);
		return true;
	}

	public void IncreaseSize(int size)
	{
		_pool.IncreaseSize(size);
	}

	public void ReduceSize(int size)
	{
		if (size < 0)
		{
			return;
		}
		while (_pool.AvailableCount > size)
		{
			NodePoolObject<T> nodePoolObject = _pool.Get();
			if (nodePoolObject.Target.IsValid())
			{
				if (nodePoolObject.Target.IsInsideTree())
				{
					nodePoolObject.Target.QueueFree();
				}
				else
				{
					nodePoolObject.Target.Free();
				}
			}
		}
	}

	public void Clear()
	{
		ReduceSize(0);
		_ = _rentedObjects.Count;
		_ = 0;
	}

	private (int Index, NodePoolObject<T> Object) GetRentedObject(Node node)
	{
		for (int i = 0; i < _rentedObjects.Count; i++)
		{
			NodePoolObject<T> nodePoolObject = _rentedObjects[i];
			if (nodePoolObject.Target == node)
			{
				return (Index: i, Object: nodePoolObject);
			}
		}
		return (Index: -1, Object: null);
	}

	private void RegisterLifecycleHandler(Node root)
	{
		root.FindChildrenRecursive(delegate(ILifecycleHandler handler)
		{
			LifecycleManager.Instance.Register(handler);
			handler.OnReady();
		});
	}

	private void UnregisterLifecycleHandler(Node root)
	{
		root.FindChildrenRecursive(delegate(ILifecycleHandler handler)
		{
			LifecycleManager.Instance.Unregister(handler);
			handler.OnDestroy();
		});
	}

	public override string ToString()
	{
		return $"NodePool<{typeof(T).Name}>, Pool: {_pool}";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.Destroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Dispose, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "disposing", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IncreaseSize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ReduceSize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Clear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RegisterLifecycleHandler, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.UnregisterLifecycleHandler, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Destroy && args.Count == 0)
		{
			Destroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Dispose && args.Count == 1)
		{
			Dispose(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IncreaseSize && args.Count == 1)
		{
			IncreaseSize(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ReduceSize && args.Count == 1)
		{
			ReduceSize(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Clear && args.Count == 0)
		{
			Clear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RegisterLifecycleHandler && args.Count == 1)
		{
			RegisterLifecycleHandler(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnregisterLifecycleHandler && args.Count == 1)
		{
			UnregisterLifecycleHandler(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Destroy)
		{
			return true;
		}
		if (method == MethodName.Dispose)
		{
			return true;
		}
		if (method == MethodName.IncreaseSize)
		{
			return true;
		}
		if (method == MethodName.ReduceSize)
		{
			return true;
		}
		if (method == MethodName.Clear)
		{
			return true;
		}
		if (method == MethodName.RegisterLifecycleHandler)
		{
			return true;
		}
		if (method == MethodName.UnregisterLifecycleHandler)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._prefab)
		{
			value = VariantUtils.CreateFrom(in _prefab);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName._prefab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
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
