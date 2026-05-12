using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BatEatComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BatEatComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName CanBite = "CanBite";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName Eat = "Eat";

		public static readonly StringName OnTargetChange = "OnTargetChange";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName EatSound = "EatSound";

		public static readonly StringName BreakSound = "BreakSound";

		public static readonly StringName EatDelay = "EatDelay";

		public static readonly StringName EatRadius = "EatRadius";

		public static readonly StringName MinDistanceToTarget = "MinDistanceToTarget";

		public static readonly StringName EatCooldown = "EatCooldown";

		public static readonly StringName _lastEatTime = "_lastEatTime";

		public static readonly StringName targetEatPosition = "targetEatPosition";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioClip EatSound;

	[Export(PropertyHint.None, "")]
	public AudioClip BreakSound;

	[Export(PropertyHint.None, "")]
	public float EatDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float EatRadius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToTarget = 0.6f;

	[Export(PropertyHint.None, "")]
	public float EatCooldown = 2f;

	private double _lastEatTime;

	private Vector3 targetEatPosition;

	private NetworkVarBool _isEating = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isEating);
		_isEating.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
				EatSound.Play(entity.GlobalPosition);
			}
		};
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			GetEntity<RigidBody3DEntity>().Freeze = false;
		});
		BatFlyingMovementComponent batFlyingMovementComponent = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent.ShouldFollowTarget = (Func<bool>)Delegate.Combine(batFlyingMovementComponent.ShouldFollowTarget, (Func<bool>)(() => CanBite()));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private bool CanBite()
	{
		return (double)Time.GetTicksMsec() - _lastEatTime > (double)(EatCooldown * 1000f);
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 140)
		{
			RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
			BreakSound.Play(entity.GlobalPosition);
		}
	}

	public void OnStart()
	{
		BatFlyingMovementComponent batFlyingMovementComponent = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent.OnTargetChange = (Action<Node3D>)Delegate.Combine(batFlyingMovementComponent.OnTargetChange, new Action<Node3D>(OnTargetChange));
		BatFlyingMovementComponent batFlyingMovementComponent2 = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent2.IsValidTarget = (Func<Node3D, bool>)Delegate.Combine(batFlyingMovementComponent2.IsValidTarget, (Func<Node3D, bool>)((Node3D node3D) => node3D is Player player && player.FirstPersonMovementComponent.IsGrounded));
		BatFlyingMovementComponent batFlyingMovementComponent3 = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent3.OnGetTargetPosition = (Func<Node3D, Vector3>)Delegate.Combine(batFlyingMovementComponent3.OnGetTargetPosition, (Func<Node3D, Vector3>)((Node3D node) => targetEatPosition));
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (Entity.BatFlyingMovementComponent.HasTarget && Entity.BatFlyingMovementComponent.Target is Player player && player.IsValid() && player.FirstPersonMovementComponent.IsValid() && player.FirstPersonMovementComponent.IsGrounded)
		{
			targetEatPosition = player.GlobalPosition;
		}
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!Entity.BatFlyingMovementComponent.HasTarget || _isEating.Value || !CanBite() || !(root.GlobalPosition.DistanceSquaredTo(targetEatPosition) < MinDistanceToTarget * MinDistanceToTarget))
		{
			return;
		}
		_isEating.Value = true;
		Entity.BatFlyingMovementComponent.MovementEnabled = false;
		root.Freeze = true;
		WaitJob.Create(delegate
		{
			if (root.IsValid() && !Entity.DeathComponent.IsDead())
			{
				Eat();
			}
		}, EatDelay);
	}

	private void Eat()
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		_isEating.Value = false;
		Entity.BatFlyingMovementComponent.MovementEnabled = true;
		entity.Freeze = false;
		_lastEatTime = Time.GetTicksMsec();
		Entity.NetworkComponent.SendEvent(140, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdBatEat");
		BreakSound.Play(entity.GlobalPosition);
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(entity.GlobalPosition, Vector3.Down, out var materialId);
		ExplosionManager.Instance.DoShovel(entity.GlobalPosition, Vector3.Up, materialId, EatRadius, spawnChunk: false);
	}

	private void OnTargetChange(Node3D obj)
	{
		if (obj.IsValid())
		{
			targetEatPosition = obj.GlobalPosition;
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanBite, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Eat, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnTargetChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CanBite && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanBite());
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Eat && args.Count == 0)
		{
			Eat();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnTargetChange && args.Count == 1)
		{
			OnTargetChange(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.CanBite)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.Eat)
		{
			return true;
		}
		if (method == MethodName.OnTargetChange)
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
		if (name == PropertyName.EatSound)
		{
			EatSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.BreakSound)
		{
			BreakSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.EatDelay)
		{
			EatDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EatRadius)
		{
			EatRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinDistanceToTarget)
		{
			MinDistanceToTarget = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EatCooldown)
		{
			EatCooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastEatTime)
		{
			_lastEatTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.targetEatPosition)
		{
			targetEatPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.EatSound)
		{
			value = VariantUtils.CreateFrom(in EatSound);
			return true;
		}
		if (name == PropertyName.BreakSound)
		{
			value = VariantUtils.CreateFrom(in BreakSound);
			return true;
		}
		if (name == PropertyName.EatDelay)
		{
			value = VariantUtils.CreateFrom(in EatDelay);
			return true;
		}
		if (name == PropertyName.EatRadius)
		{
			value = VariantUtils.CreateFrom(in EatRadius);
			return true;
		}
		if (name == PropertyName.MinDistanceToTarget)
		{
			value = VariantUtils.CreateFrom(in MinDistanceToTarget);
			return true;
		}
		if (name == PropertyName.EatCooldown)
		{
			value = VariantUtils.CreateFrom(in EatCooldown);
			return true;
		}
		if (name == PropertyName._lastEatTime)
		{
			value = VariantUtils.CreateFrom(in _lastEatTime);
			return true;
		}
		if (name == PropertyName.targetEatPosition)
		{
			value = VariantUtils.CreateFrom(in targetEatPosition);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.EatSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BreakSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EatDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EatRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDistanceToTarget, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EatCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastEatTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.targetEatPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EatSound, Variant.From(in EatSound));
		info.AddProperty(PropertyName.BreakSound, Variant.From(in BreakSound));
		info.AddProperty(PropertyName.EatDelay, Variant.From(in EatDelay));
		info.AddProperty(PropertyName.EatRadius, Variant.From(in EatRadius));
		info.AddProperty(PropertyName.MinDistanceToTarget, Variant.From(in MinDistanceToTarget));
		info.AddProperty(PropertyName.EatCooldown, Variant.From(in EatCooldown));
		info.AddProperty(PropertyName._lastEatTime, Variant.From(in _lastEatTime));
		info.AddProperty(PropertyName.targetEatPosition, Variant.From(in targetEatPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EatSound, out var value))
		{
			EatSound = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.BreakSound, out var value2))
		{
			BreakSound = value2.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.EatDelay, out var value3))
		{
			EatDelay = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EatRadius, out var value4))
		{
			EatRadius = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinDistanceToTarget, out var value5))
		{
			MinDistanceToTarget = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EatCooldown, out var value6))
		{
			EatCooldown = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastEatTime, out var value7))
		{
			_lastEatTime = value7.As<double>();
		}
		if (info.TryGetProperty(PropertyName.targetEatPosition, out var value8))
		{
			targetEatPosition = value8.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BatEatComponent;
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
