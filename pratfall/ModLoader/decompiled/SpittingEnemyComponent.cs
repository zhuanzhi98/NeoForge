using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/SpittingEnemyComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class SpittingEnemyComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName CanSeeTarget = "CanSeeTarget";

		public static readonly StringName Shoot = "Shoot";

		public static readonly StringName LookAtTarget = "LookAtTarget";

		public static readonly StringName IsValidPlayer = "IsValidPlayer";

		public static readonly StringName GetTargetPosition = "GetTargetPosition";

		public static readonly StringName UpdateTarget = "UpdateTarget";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName LookParent = "LookParent";

		public static readonly StringName AggroRadius = "AggroRadius";

		public static readonly StringName AggroCheckInterval = "AggroCheckInterval";

		public static readonly StringName ShootInterval = "ShootInterval";

		public static readonly StringName ShootPower = "ShootPower";

		public static readonly StringName ShootDelay = "ShootDelay";

		public static readonly StringName ProjectileScene = "ProjectileScene";

		public static readonly StringName ProjectileOrigin = "ProjectileOrigin";

		public static readonly StringName ShootAudio = "ShootAudio";

		public static readonly StringName AlertAudio = "AlertAudio";

		public static readonly StringName AggroVisual = "AggroVisual";

		public static readonly StringName _aggroTimer = "_aggroTimer";

		public static readonly StringName _shootTimer = "_shootTimer";

		public static readonly StringName _target = "_target";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D LookParent;

	[Export(PropertyHint.None, "")]
	public float AggroRadius = 15f;

	[Export(PropertyHint.None, "")]
	public float AggroCheckInterval = 1f;

	[Export(PropertyHint.None, "")]
	public float ShootInterval = 1f;

	[Export(PropertyHint.None, "")]
	public float ShootPower = 10f;

	[Export(PropertyHint.None, "")]
	public float ShootDelay = 3f;

	[Export(PropertyHint.None, "")]
	public PackedScene ProjectileScene;

	[Export(PropertyHint.None, "")]
	public Node3D ProjectileOrigin;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip AlertAudio;

	[Export(PropertyHint.None, "")]
	public Node3D AggroVisual;

	private float _aggroTimer;

	private float _shootTimer;

	private Player _target;

	private NetworkVarBool _hasTarget = new NetworkVarBool();

	private NetworkVarVector3 _rotation = new NetworkVarVector3();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Entity.NetworkComponent.RegisterVar(_hasTarget);
		Entity.NetworkComponent.RegisterVar(_rotation);
		_hasTarget.OnValueChanged += delegate(bool b)
		{
			AggroVisual.Visible = b;
		};
		_rotation.OnRemoteValueChanged += delegate(Vector3 rotation)
		{
			LookParent.GlobalRotation = rotation;
		};
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 126)
		{
			Shoot();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		_aggroTimer += (float)delta;
		if (_aggroTimer >= AggroCheckInterval)
		{
			_aggroTimer = 0f;
			UpdateTarget();
		}
		bool flag = IsValidPlayer(_target);
		_hasTarget.Value = flag;
		if (flag)
		{
			LookAtTarget();
			_shootTimer += (float)delta;
			if (_shootTimer >= ShootInterval)
			{
				_shootTimer -= ShootInterval;
				Shoot();
			}
		}
		else
		{
			_shootTimer = 0f - ShootDelay;
		}
	}

	private bool CanSeeTarget(Player player)
	{
		Node3D entity = GetEntity<Node3D>();
		Vector3 vector = player.GlobalPosition + Vector3.Up * player.PlayerHeight * 0.5f;
		if (entity.GlobalBasis.Y.Dot((vector - ProjectileOrigin.GlobalPosition).Normalized()) < 0f)
		{
			return false;
		}
		if (PhysicsHelper.RaycastGround(entity.GetWorld3D().DirectSpaceState, ProjectileOrigin.GlobalPosition, vector, out var _, out var _, out var _))
		{
			return false;
		}
		return true;
	}

	private void Shoot()
	{
		Node3D entity = GetEntity<Node3D>();
		if (!Entity.NetworkComponent.HasAuthority() || CanSeeTarget(_target))
		{
			ShootAudio.Play(ProjectileOrigin.GlobalPosition);
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.SendEvent(126, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdEnemySpit");
				RigidBody3DEntity obj = Network.ComponentManager.SpawnNetworkPrefab(ProjectileScene).RootNode as RigidBody3DEntity;
				obj.GlobalPosition = ProjectileOrigin.GlobalPosition;
				obj.AddCollisionExceptionWith(entity);
				obj.LookAtSafe(GetTargetPosition(), Vector3.Up);
				obj.LinearVelocity = -obj.GlobalBasis.Z * ShootPower;
			}
		}
	}

	private void LookAtTarget()
	{
		LookParent.LookAtSafe(GetTargetPosition(), Vector3.Up);
		_rotation.Value = LookParent.GlobalRotation;
	}

	private bool IsValidPlayer(Player player, bool lineOfSight = false)
	{
		if (!player.IsValid())
		{
			return false;
		}
		if (player.DeathComponent.IsDead())
		{
			return false;
		}
		if (lineOfSight && !CanSeeTarget(player))
		{
			return false;
		}
		return true;
	}

	private Vector3 GetTargetPosition()
	{
		if (_target.IsValid())
		{
			return _target.GlobalPosition + Vector3.Up * _target.PlayerHeight * 0.5f;
		}
		return Vector3.Zero;
	}

	private void UpdateTarget()
	{
		bool flag = IsValidPlayer(_target);
		float sqrDistance;
		Player closestPlayer = GetClosestPlayer(out sqrDistance);
		if (closestPlayer != null && sqrDistance < AggroRadius * AggroRadius)
		{
			_target = closestPlayer;
			if (IsValidPlayer(_target) && !flag)
			{
				AlertAudio.Play(ProjectileOrigin.GlobalPosition);
			}
		}
		else
		{
			_target = null;
		}
	}

	private Player GetClosestPlayer(out float sqrDistance)
	{
		Node3D entity = GetEntity<Node3D>();
		float num = float.MaxValue;
		Player result = null;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (IsValidPlayer(item, lineOfSight: true))
			{
				float num2 = item.GlobalPosition.DistanceSquaredTo(entity.GlobalPosition);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		sqrDistance = num;
		return result;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CanSeeTarget, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.Shoot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LookAtTarget, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsValidPlayer, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "lineOfSight", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetTargetPosition, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateTarget, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CanSeeTarget && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(CanSeeTarget(VariantUtils.ConvertTo<Player>(in args[0])));
			return true;
		}
		if (method == MethodName.Shoot && args.Count == 0)
		{
			Shoot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LookAtTarget && args.Count == 0)
		{
			LookAtTarget();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsValidPlayer && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<bool>(IsValidPlayer(VariantUtils.ConvertTo<Player>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1])));
			return true;
		}
		if (method == MethodName.GetTargetPosition && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetTargetPosition());
			return true;
		}
		if (method == MethodName.UpdateTarget && args.Count == 0)
		{
			UpdateTarget();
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
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.CanSeeTarget)
		{
			return true;
		}
		if (method == MethodName.Shoot)
		{
			return true;
		}
		if (method == MethodName.LookAtTarget)
		{
			return true;
		}
		if (method == MethodName.IsValidPlayer)
		{
			return true;
		}
		if (method == MethodName.GetTargetPosition)
		{
			return true;
		}
		if (method == MethodName.UpdateTarget)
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
		if (name == PropertyName.LookParent)
		{
			LookParent = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.AggroRadius)
		{
			AggroRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AggroCheckInterval)
		{
			AggroCheckInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShootInterval)
		{
			ShootInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShootPower)
		{
			ShootPower = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShootDelay)
		{
			ShootDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ProjectileScene)
		{
			ProjectileScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.ProjectileOrigin)
		{
			ProjectileOrigin = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ShootAudio)
		{
			ShootAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.AlertAudio)
		{
			AlertAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.AggroVisual)
		{
			AggroVisual = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._aggroTimer)
		{
			_aggroTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._shootTimer)
		{
			_shootTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._target)
		{
			_target = VariantUtils.ConvertTo<Player>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LookParent)
		{
			value = VariantUtils.CreateFrom(in LookParent);
			return true;
		}
		if (name == PropertyName.AggroRadius)
		{
			value = VariantUtils.CreateFrom(in AggroRadius);
			return true;
		}
		if (name == PropertyName.AggroCheckInterval)
		{
			value = VariantUtils.CreateFrom(in AggroCheckInterval);
			return true;
		}
		if (name == PropertyName.ShootInterval)
		{
			value = VariantUtils.CreateFrom(in ShootInterval);
			return true;
		}
		if (name == PropertyName.ShootPower)
		{
			value = VariantUtils.CreateFrom(in ShootPower);
			return true;
		}
		if (name == PropertyName.ShootDelay)
		{
			value = VariantUtils.CreateFrom(in ShootDelay);
			return true;
		}
		if (name == PropertyName.ProjectileScene)
		{
			value = VariantUtils.CreateFrom(in ProjectileScene);
			return true;
		}
		if (name == PropertyName.ProjectileOrigin)
		{
			value = VariantUtils.CreateFrom(in ProjectileOrigin);
			return true;
		}
		if (name == PropertyName.ShootAudio)
		{
			value = VariantUtils.CreateFrom(in ShootAudio);
			return true;
		}
		if (name == PropertyName.AlertAudio)
		{
			value = VariantUtils.CreateFrom(in AlertAudio);
			return true;
		}
		if (name == PropertyName.AggroVisual)
		{
			value = VariantUtils.CreateFrom(in AggroVisual);
			return true;
		}
		if (name == PropertyName._aggroTimer)
		{
			value = VariantUtils.CreateFrom(in _aggroTimer);
			return true;
		}
		if (name == PropertyName._shootTimer)
		{
			value = VariantUtils.CreateFrom(in _shootTimer);
			return true;
		}
		if (name == PropertyName._target)
		{
			value = VariantUtils.CreateFrom(in _target);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.LookParent, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AggroRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AggroCheckInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShootInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShootPower, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShootDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ProjectileScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ProjectileOrigin, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AlertAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AggroVisual, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._aggroTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._shootTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._target, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LookParent, Variant.From(in LookParent));
		info.AddProperty(PropertyName.AggroRadius, Variant.From(in AggroRadius));
		info.AddProperty(PropertyName.AggroCheckInterval, Variant.From(in AggroCheckInterval));
		info.AddProperty(PropertyName.ShootInterval, Variant.From(in ShootInterval));
		info.AddProperty(PropertyName.ShootPower, Variant.From(in ShootPower));
		info.AddProperty(PropertyName.ShootDelay, Variant.From(in ShootDelay));
		info.AddProperty(PropertyName.ProjectileScene, Variant.From(in ProjectileScene));
		info.AddProperty(PropertyName.ProjectileOrigin, Variant.From(in ProjectileOrigin));
		info.AddProperty(PropertyName.ShootAudio, Variant.From(in ShootAudio));
		info.AddProperty(PropertyName.AlertAudio, Variant.From(in AlertAudio));
		info.AddProperty(PropertyName.AggroVisual, Variant.From(in AggroVisual));
		info.AddProperty(PropertyName._aggroTimer, Variant.From(in _aggroTimer));
		info.AddProperty(PropertyName._shootTimer, Variant.From(in _shootTimer));
		info.AddProperty(PropertyName._target, Variant.From(in _target));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LookParent, out var value))
		{
			LookParent = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.AggroRadius, out var value2))
		{
			AggroRadius = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AggroCheckInterval, out var value3))
		{
			AggroCheckInterval = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShootInterval, out var value4))
		{
			ShootInterval = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShootPower, out var value5))
		{
			ShootPower = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShootDelay, out var value6))
		{
			ShootDelay = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ProjectileScene, out var value7))
		{
			ProjectileScene = value7.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.ProjectileOrigin, out var value8))
		{
			ProjectileOrigin = value8.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ShootAudio, out var value9))
		{
			ShootAudio = value9.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.AlertAudio, out var value10))
		{
			AlertAudio = value10.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.AggroVisual, out var value11))
		{
			AggroVisual = value11.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._aggroTimer, out var value12))
		{
			_aggroTimer = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._shootTimer, out var value13))
		{
			_shootTimer = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName._target, out var value14))
		{
			_target = value14.As<Player>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.SpittingEnemyComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
