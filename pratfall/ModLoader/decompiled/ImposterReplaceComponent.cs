using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ImposterReplaceComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ImposterReplaceComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnChunkImposterLoaded = "OnChunkImposterLoaded";

		public static readonly StringName HandleChunkIdImposterLoaded = "HandleChunkIdImposterLoaded";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Scene = "Scene";

		public static readonly StringName Networked = "Networked";

		public static readonly StringName Freeze = "Freeze";

		public static readonly StringName _chunkId = "_chunkId";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public bool Networked = true;

	[Export(PropertyHint.None, "")]
	public bool Freeze;

	private Vector3I _chunkId;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		VoxelField3D voxelField = ProceduralCaveComponent.Instance.VoxelField;
		if (voxelField != null)
		{
			voxelField.OnChunkImposterLoaded = (Action<Vector3I>)Delegate.Combine(voxelField.OnChunkImposterLoaded, new Action<Vector3I>(OnChunkImposterLoaded));
			Node3D entity = GetEntity<Node3D>();
			_chunkId = voxelField.GetChunkIdFromWorldPosition(entity.GlobalPosition);
			VoxelChunk3DComponent chunkAtWorldPosition = voxelField.GetChunkAtWorldPosition(entity.GlobalPosition);
			if (chunkAtWorldPosition != null && chunkAtWorldPosition.IsImposterLoaded)
			{
				HandleChunkIdImposterLoaded(chunkAtWorldPosition.ChunkID);
			}
		}
	}

	public void OnDestroy()
	{
		VoxelField3D voxelField = ProceduralCaveComponent.Instance.VoxelField;
		if (voxelField != null)
		{
			voxelField.OnChunkImposterLoaded = (Action<Vector3I>)Delegate.Remove(voxelField.OnChunkImposterLoaded, new Action<Vector3I>(OnChunkImposterLoaded));
		}
	}

	private void OnChunkImposterLoaded(Vector3I chunkId)
	{
		if (chunkId == _chunkId)
		{
			HandleChunkIdImposterLoaded(chunkId);
		}
	}

	private void HandleChunkIdImposterLoaded(Vector3I chunkId)
	{
		Node3D root = GetEntity<Node3D>();
		if (Networked && !LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			root.QueueFree();
		}
		else
		{
			if (!root.IsValid() || !ProceduralCaveComponent.Instance.IsValid())
			{
				return;
			}
			Vector3 euler = root.GlobalBasis.GetEuler(EulerOrder.Yxz);
			euler.X = Mathf.RadToDeg(euler.X);
			euler.Y = Mathf.RadToDeg(euler.Y);
			euler.Z = Mathf.RadToDeg(euler.Z);
			ProceduralCaveComponent.Instance.SpawnProceduralEntity(root.GlobalPosition, Networked, Scene, euler, delegate(Node3D node)
			{
				if (node.IsValid() && Freeze)
				{
					(node as RigidBody3D).Freeze = true;
				}
				if (root.IsValid())
				{
					root.QueueFree();
				}
			});
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnChunkImposterLoaded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "chunkId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleChunkIdImposterLoaded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "chunkId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnChunkImposterLoaded && args.Count == 1)
		{
			OnChunkImposterLoaded(VariantUtils.ConvertTo<Vector3I>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleChunkIdImposterLoaded && args.Count == 1)
		{
			HandleChunkIdImposterLoaded(VariantUtils.ConvertTo<Vector3I>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnChunkImposterLoaded)
		{
			return true;
		}
		if (method == MethodName.HandleChunkIdImposterLoaded)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Scene)
		{
			Scene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			Networked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Freeze)
		{
			Freeze = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._chunkId)
		{
			_chunkId = VariantUtils.ConvertTo<Vector3I>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Scene)
		{
			value = VariantUtils.CreateFrom(in Scene);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			value = VariantUtils.CreateFrom(in Networked);
			return true;
		}
		if (name == PropertyName.Freeze)
		{
			value = VariantUtils.CreateFrom(in Freeze);
			return true;
		}
		if (name == PropertyName._chunkId)
		{
			value = VariantUtils.CreateFrom(in _chunkId);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Scene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Networked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Freeze, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3I, PropertyName._chunkId, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Scene, Variant.From(in Scene));
		info.AddProperty(PropertyName.Networked, Variant.From(in Networked));
		info.AddProperty(PropertyName.Freeze, Variant.From(in Freeze));
		info.AddProperty(PropertyName._chunkId, Variant.From(in _chunkId));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Scene, out var value))
		{
			Scene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Networked, out var value2))
		{
			Networked = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Freeze, out var value3))
		{
			Freeze = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._chunkId, out var value4))
		{
			_chunkId = value4.As<Vector3I>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ImposterReplaceComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
