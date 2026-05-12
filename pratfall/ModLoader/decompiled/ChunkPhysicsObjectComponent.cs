using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ChunkPhysicsObjectComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ChunkPhysicsObjectComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName Unfreeze = "Unfreeze";

		public static readonly StringName AddRandomImpulse = "AddRandomImpulse";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName IsCurrentlyWaitingForLoad = "IsCurrentlyWaitingForLoad";

		public static readonly StringName _isOutOfBounds = "_isOutOfBounds";

		public static readonly StringName _lastLinearVelocity = "_lastLinearVelocity";

		public static readonly StringName _lastAngularVelocity = "_lastAngularVelocity";

		public static readonly StringName _lastChunkPos = "_lastChunkPos";

		public static readonly StringName _root = "_root";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	public static bool GlobalChunksLoaded = true;

	public bool IsCurrentlyWaitingForLoad;

	private bool _isOutOfBounds;

	private Vector3 _lastLinearVelocity;

	private Vector3 _lastAngularVelocity;

	private JobHandle _backInBoundsJob;

	private JobHandle _boundsTimeoutJob;

	private Vector3I _lastChunkPos;

	private RigidBody3D _root;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_root = GetEntity<RigidBody3D>();
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		Vector3I chunkIdFromWorldPosition = ProceduralCaveComponent.Instance.VoxelField.GetChunkIdFromWorldPosition(_root.GlobalPosition);
		bool flag = ProceduralCaveComponent.Instance.VoxelField.IsChunkLoadedAndHasCollider(chunkIdFromWorldPosition);
		if (!GlobalChunksLoaded)
		{
			flag = false;
		}
		if (!flag)
		{
			if (_lastChunkPos != chunkIdFromWorldPosition)
			{
				_lastChunkPos = chunkIdFromWorldPosition;
				Job.Cancel(ref _boundsTimeoutJob);
				_boundsTimeoutJob = WaitJob.Create(delegate
				{
					Unfreeze();
					_boundsTimeoutJob = JobHandle.Invalid;
				}, 5.0);
			}
			Job.Cancel(ref _backInBoundsJob);
			_root.Freeze = true;
			if (!_isOutOfBounds)
			{
				_isOutOfBounds = true;
				IsCurrentlyWaitingForLoad = true;
				_lastLinearVelocity = _root.LinearVelocity;
				_lastAngularVelocity = _root.AngularVelocity;
			}
			return;
		}
		Job.Cancel(ref _boundsTimeoutJob);
		if (!_isOutOfBounds)
		{
			return;
		}
		_isOutOfBounds = false;
		IsCurrentlyWaitingForLoad = false;
		if (_backInBoundsJob.IsValid())
		{
			return;
		}
		_backInBoundsJob = WaitJob.Create(delegate
		{
			if (_root.IsValid())
			{
				Unfreeze();
			}
		}, 1.0);
	}

	private void Unfreeze()
	{
		if (this.IsValid())
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			entity.Freeze = false;
			entity.LinearVelocity = _lastLinearVelocity;
			entity.AngularVelocity = _lastAngularVelocity;
			_backInBoundsJob = JobHandle.Invalid;
			_isOutOfBounds = false;
		}
	}

	[DebugAction("ChunkObject")]
	private void AddRandomImpulse()
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 vector = default(Vector3);
		vector.X = (float)GD.RandRange(-1.0, 1.0);
		vector.Y = (float)GD.RandRange(0.0, 1.0);
		vector.Z = (float)GD.RandRange(-1.0, 1.0);
		entity.ApplyCentralImpulseSafe(vector * 100000f);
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
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Unfreeze, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddRandomImpulse, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Unfreeze && args.Count == 0)
		{
			Unfreeze();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddRandomImpulse && args.Count == 0)
		{
			AddRandomImpulse();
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
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.Unfreeze)
		{
			return true;
		}
		if (method == MethodName.AddRandomImpulse)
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
		if (name == PropertyName.IsCurrentlyWaitingForLoad)
		{
			IsCurrentlyWaitingForLoad = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isOutOfBounds)
		{
			_isOutOfBounds = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastLinearVelocity)
		{
			_lastLinearVelocity = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._lastAngularVelocity)
		{
			_lastAngularVelocity = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._lastChunkPos)
		{
			_lastChunkPos = VariantUtils.ConvertTo<Vector3I>(in value);
			return true;
		}
		if (name == PropertyName._root)
		{
			_root = VariantUtils.ConvertTo<RigidBody3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsCurrentlyWaitingForLoad)
		{
			value = VariantUtils.CreateFrom(in IsCurrentlyWaitingForLoad);
			return true;
		}
		if (name == PropertyName._isOutOfBounds)
		{
			value = VariantUtils.CreateFrom(in _isOutOfBounds);
			return true;
		}
		if (name == PropertyName._lastLinearVelocity)
		{
			value = VariantUtils.CreateFrom(in _lastLinearVelocity);
			return true;
		}
		if (name == PropertyName._lastAngularVelocity)
		{
			value = VariantUtils.CreateFrom(in _lastAngularVelocity);
			return true;
		}
		if (name == PropertyName._lastChunkPos)
		{
			value = VariantUtils.CreateFrom(in _lastChunkPos);
			return true;
		}
		if (name == PropertyName._root)
		{
			value = VariantUtils.CreateFrom(in _root);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsCurrentlyWaitingForLoad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isOutOfBounds, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastLinearVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastAngularVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3I, PropertyName._lastChunkPos, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._root, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsCurrentlyWaitingForLoad, Variant.From(in IsCurrentlyWaitingForLoad));
		info.AddProperty(PropertyName._isOutOfBounds, Variant.From(in _isOutOfBounds));
		info.AddProperty(PropertyName._lastLinearVelocity, Variant.From(in _lastLinearVelocity));
		info.AddProperty(PropertyName._lastAngularVelocity, Variant.From(in _lastAngularVelocity));
		info.AddProperty(PropertyName._lastChunkPos, Variant.From(in _lastChunkPos));
		info.AddProperty(PropertyName._root, Variant.From(in _root));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsCurrentlyWaitingForLoad, out var value))
		{
			IsCurrentlyWaitingForLoad = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isOutOfBounds, out var value2))
		{
			_isOutOfBounds = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastLinearVelocity, out var value3))
		{
			_lastLinearVelocity = value3.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._lastAngularVelocity, out var value4))
		{
			_lastAngularVelocity = value4.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._lastChunkPos, out var value5))
		{
			_lastChunkPos = value5.As<Vector3I>();
		}
		if (info.TryGetProperty(PropertyName._root, out var value6))
		{
			_root = value6.As<RigidBody3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ChunkPhysicsObjectComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.PhysicUpdate;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
