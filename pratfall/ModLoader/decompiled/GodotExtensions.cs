#define DEBUG
using System;
using System.Runtime.CompilerServices;
using Godot;

public static class GodotExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsValid(this GodotObject godotObject)
	{
		return GodotObject.IsInstanceValid(godotObject);
	}

	public static T FindChild<T>(this Node node, bool includeRoot = true)
	{
		if (includeRoot && node is T)
		{
			return (T)(object)((node is T) ? node : null);
		}
		foreach (Node child in node.GetChildren())
		{
			if (child is T)
			{
				return (T)(object)((child is T) ? child : null);
			}
		}
		return default(T);
	}

	public static T FindChildRecursive<T>(this Node node, bool includeRoot = true)
	{
		if (includeRoot && node is T)
		{
			return (T)(object)((node is T) ? node : null);
		}
		foreach (Node child in node.GetChildren())
		{
			T val = child.FindChildRecursive<T>();
			if (val != null)
			{
				return val;
			}
		}
		return default(T);
	}

	public static void FindChildren<T>(this Node node, Action<T> callback, bool includeRoot = true)
	{
		if (includeRoot && node is T obj)
		{
			callback?.Invoke(obj);
		}
		foreach (Node child in node.GetChildren())
		{
			if (child is T obj2)
			{
				callback?.Invoke(obj2);
			}
		}
	}

	public static void FindChildrenRecursive<T>(this Node node, Action<T> callback, bool includeRoot = true)
	{
		if (includeRoot && node is T obj)
		{
			callback?.Invoke(obj);
		}
		foreach (Node child in node.GetChildren())
		{
			child.FindChildrenRecursive(callback);
		}
	}

	public static Node FindChild(this Node node, Type type, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			return node;
		}
		foreach (Node child in node.GetChildren())
		{
			if (child.GetType() == type)
			{
				return child;
			}
		}
		return null;
	}

	public static Node FindChildRecursive(this Node node, Type type, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			return node;
		}
		foreach (Node child in node.GetChildren())
		{
			Node node2 = child.FindChildRecursive(type);
			if (node2 != null)
			{
				return node2;
			}
		}
		return null;
	}

	public static void FindChildren(this Node node, Type type, Action<Node> callback, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			callback?.Invoke(node);
		}
		foreach (Node child in node.GetChildren())
		{
			if (child.GetType() == type)
			{
				callback?.Invoke(child);
			}
		}
	}

	public static void FindChildrenRecursive(this Node node, Type type, Action<Node> callback, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			callback?.Invoke(node);
		}
		foreach (Node child in node.GetChildren())
		{
			child.FindChildrenRecursive(type, callback);
		}
	}

	public static bool ReturnToPool<T>(this Node node, bool removeFromParent = false) where T : Node
	{
		NodePool<T> nodePool = node.GetMeta(SharedConstants.PoolMetaName).As<NodePool<T>>();
		if (nodePool.IsValid())
		{
			return nodePool.Return(node as T, removeFromParent);
		}
		Log.Error($"Can't return node to pool, pool is not valid:\n{node}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\extensions\\GodotExtensions.cs", 173);
		return false;
	}

	public static NodePool<T> GetPool<T>(this Node node) where T : Node
	{
		return node.GetMeta(SharedConstants.PoolMetaName).As<NodePool<T>>();
	}

	public static Vector3I RoundToVector3I(this Vector3 pos)
	{
		return new Vector3I
		{
			X = Mathf.RoundToInt(pos.X),
			Y = Mathf.RoundToInt(pos.Y),
			Z = Mathf.RoundToInt(pos.Z)
		};
	}
}
