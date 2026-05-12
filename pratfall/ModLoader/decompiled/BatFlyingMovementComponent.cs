using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BatFlyingMovementComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BatFlyingMovementComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName HandlePickaxeHit = "HandlePickaxeHit";

		public static readonly StringName KnockbackAndStun = "KnockbackAndStun";

		public static readonly StringName DisableMovement = "DisableMovement";

		public static readonly StringName HandleBatHitWithObject = "HandleBatHitWithObject";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName CheckForTarget = "CheckForTarget";

		public static readonly StringName SetTarget = "SetTarget";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName HasTarget = "HasTarget";

		public static readonly StringName Target = "Target";

		public static readonly StringName Force = "Force";

		public static readonly StringName MovementEnabled = "MovementEnabled";

		public static readonly StringName CanLooseTarget = "CanLooseTarget";

		public static readonly StringName MaxSpeedIdle = "MaxSpeedIdle";

		public static readonly StringName MaxSpeedAggro = "MaxSpeedAggro";

		public static readonly StringName RandomMovementAxisMultiplier = "RandomMovementAxisMultiplier";

		public static readonly StringName RandomDirectionFactor = "RandomDirectionFactor";

		public static readonly StringName TargetingFactor = "TargetingFactor";

		public static readonly StringName LooseTargetDistance = "LooseTargetDistance";

		public static readonly StringName AggroDistance = "AggroDistance";

		public static readonly StringName AggroCheckInterval = "AggroCheckInterval";

		public static readonly StringName HitKnockbackForce = "HitKnockbackForce";

		public static readonly StringName KnockbackStunDuration = "KnockbackStunDuration";

		public static readonly StringName HitWithObjectStunDuration = "HitWithObjectStunDuration";

		public static readonly StringName BarkSound = "BarkSound";

		public static readonly StringName AggroSound = "AggroSound";

		public static readonly StringName AggroParticles = "AggroParticles";

		public static readonly StringName BarkDelay = "BarkDelay";

		public static readonly StringName AnimationPlayer = "AnimationPlayer";

		public static readonly StringName FlyingAudioPlayer = "FlyingAudioPlayer";

		public static readonly StringName AnimationScaleIdle = "AnimationScaleIdle";

		public static readonly StringName AnimationScaleAggro = "AnimationScaleAggro";

		public static readonly StringName LookAtLerp = "LookAtLerp";

		public static readonly StringName FlyingMode = "FlyingMode";

		public static readonly StringName HitWithPickaxeSound = "HitWithPickaxeSound";

		public static readonly StringName HitParticleScene = "HitParticleScene";

		public static readonly StringName Meshes = "Meshes";

		public static readonly StringName Material = "Material";

		public static readonly StringName HitFlashDuration = "HitFlashDuration";

		public static readonly StringName DamageOnHitWithObject = "DamageOnHitWithObject";

		public static readonly StringName FlyingAnimationName = "FlyingAnimationName";

		public static readonly StringName TargetNode = "TargetNode";

		public static readonly StringName _aggroCheckTimer = "_aggroCheckTimer";

		public static readonly StringName _barkTimer = "_barkTimer";

		public static readonly StringName _movementWasEnabled = "_movementWasEnabled";

		public static readonly StringName _isStunned = "_isStunned";

		public static readonly StringName _instancedMaterial = "_instancedMaterial";

		public static readonly StringName _lastHitTime = "_lastHitTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Force = 1f;

	[Export(PropertyHint.None, "")]
	public bool MovementEnabled = true;

	[Export(PropertyHint.None, "")]
	public bool CanLooseTarget = true;

	[Export(PropertyHint.None, "")]
	public float MaxSpeedIdle = 1f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeedAggro = 2f;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomMovementAxisMultiplier = new Vector3(1f, 0.2f, 1f);

	[Export(PropertyHint.None, "")]
	public float RandomDirectionFactor = 2f;

	[Export(PropertyHint.None, "")]
	public float TargetingFactor = 2f;

	[Export(PropertyHint.None, "")]
	public float LooseTargetDistance = 10f;

	[Export(PropertyHint.None, "")]
	public float AggroDistance = 4f;

	[Export(PropertyHint.None, "")]
	public float AggroCheckInterval = 1f;

	[Export(PropertyHint.None, "")]
	public float HitKnockbackForce = 20f;

	[Export(PropertyHint.None, "")]
	public float KnockbackStunDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public float HitWithObjectStunDuration = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip BarkSound;

	[Export(PropertyHint.None, "")]
	public AudioClip AggroSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D AggroParticles;

	[Export(PropertyHint.None, "")]
	public Vector2 BarkDelay = new Vector2(3f, 8f);

	[Export(PropertyHint.None, "")]
	public AnimationPlayer AnimationPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D FlyingAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float AnimationScaleIdle = 2f;

	[Export(PropertyHint.None, "")]
	public float AnimationScaleAggro = 3f;

	[Export(PropertyHint.None, "")]
	public float LookAtLerp = 10f;

	[Export(PropertyHint.None, "")]
	public BatFlyingMode FlyingMode;

	[Export(PropertyHint.None, "")]
	public AudioClip HitWithPickaxeSound;

	[Export(PropertyHint.None, "")]
	public PackedScene HitParticleScene;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] Meshes;

	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public float HitFlashDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public ushort DamageOnHitWithObject = 20;

	[Export(PropertyHint.None, "")]
	public StringName FlyingAnimationName = new StringName("Flying");

	public Action<Node3D> OnTargetChange;

	public Func<Node3D, bool> IsValidTarget;

	public Func<Node3D, Vector3> OnGetTargetPosition;

	public Func<bool> ShouldFollowTarget;

	public Node3D TargetNode;

	private float _aggroCheckTimer;

	private float _barkTimer;

	private bool _movementWasEnabled;

	private bool _isStunned;

	private JobHandle _stunJob;

	private static StringName HitFlashMixShaderParam = new StringName("hit_flash_mix");

	private static StringName HangAnimation = new StringName("Hang");

	private readonly NetworkVarBool _hasTarget = new NetworkVarBool();

	private readonly NetworkVarBool _playFlyingAnimation = new NetworkVarBool();

	private ShaderMaterial _instancedMaterial;

	private double _lastHitTime = -100.0;

	private IEntity __internalEntity;

	public bool HasTarget => _hasTarget.Value;

	public Node3D Target => TargetNode;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_instancedMaterial = (ShaderMaterial)Material.Duplicate();
		MeshInstance3D[] meshes = Meshes;
		for (int i = 0; i < meshes.Length; i++)
		{
			meshes[i].SetMaterialOverlay(_instancedMaterial);
		}
		Entity.NetworkComponent.RegisterVar(_hasTarget);
		Entity.NetworkComponent.RegisterVar(_playFlyingAnimation);
		_hasTarget.OnValueChanged += delegate(bool b)
		{
			AnimationPlayer.SpeedScale = (b ? AnimationScaleAggro : AnimationScaleIdle);
			if (b)
			{
				Node3D entity = GetEntity<Node3D>();
				AggroSound.Play(entity.GlobalPosition);
				AggroParticles.Emitting = true;
			}
		};
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate(Vector3 hitPoint, IEntity player)
		{
			if (player.NetworkComponent.HasAuthority())
			{
				Vector3 z = player.InteractableHolderComponent.HoldTransform.GlobalTransform.Basis.Z;
				Entity.NetworkComponent.SendEvent(143, new NetworkEvent<Vector3, NetworkId>(z, player.NetworkComponent.NetworkId), NetworkMessageSendOption.Reliable, "Constants.EventIdKnockBat");
				HandlePickaxeHit(z, player.NetworkComponent);
			}
		});
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				DisableMovement();
			}
			AnimationPlayer.Play(HangAnimation);
		});
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate
		{
			_lastHitTime = Time.GetTicksMsec();
		});
		_playFlyingAnimation.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				AnimationPlayer.Play(FlyingAnimationName);
			}
			else if (Entity.DeathComponent.IsDead())
			{
				AnimationPlayer.Play(HangAnimation);
			}
			else
			{
				AnimationPlayer.Stop();
			}
			if (b && !FlyingAudioPlayer.IsPlaying())
			{
				FlyingAudioPlayer.Play();
			}
			else if (!b && FlyingAudioPlayer.IsPlaying())
			{
				FlyingAudioPlayer.Stop();
			}
		};
		_barkTimer = (float)GD.RandRange(BarkDelay.X, BarkDelay.Y);
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 143)
		{
			NetworkEvent<Vector3, NetworkId> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, NetworkId>>();
			HandlePickaxeHit(networkEvent.Value1, Network.ComponentManager.GetNetworkComponent(networkEvent.Value2));
		}
		if (eventId == 150)
		{
			HandleBatHitWithObject(eventData.GetEvent<NetworkEvent<Vector3>>().Value, sendEvent: false);
		}
	}

	private void HandlePickaxeHit(Vector3 dir, NetworkComponent origin)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			KnockbackAndStun(dir, KnockbackStunDuration);
			if (!HasTarget && origin.IsValid())
			{
				SetTarget(origin.Entity as Node3D);
			}
		}
		Node3D entity = GetEntity<Node3D>();
		HitWithPickaxeSound.Play(entity.GlobalPosition);
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Node3D node3D = HitParticleScene.Instantiate(PackedScene.GenEditState.Disabled) as Node3D;
			worldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			node3D.GlobalPosition = entity.GlobalPosition;
		}
	}

	private void KnockbackAndStun(Vector3 dir, float duration)
	{
		GetEntity<RigidBody3DEntity>().ApplyCentralImpulseSafe(dir * HitKnockbackForce);
		_isStunned = true;
		Job.Cancel(ref _stunJob);
		_stunJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				_isStunned = false;
			}
		}, duration);
	}

	public void DisableMovement()
	{
		MovementEnabled = false;
		GetEntity<RigidBody3DEntity>().GravityScale = 1f;
		_playFlyingAnimation.Value = false;
	}

	private void OnNewContact(PhysicsContact obj)
	{
		GetEntity<RigidBody3DEntity>();
		if (obj.Body is RigidBody3DEntity rigidBody3DEntity && rigidBody3DEntity.NetworkComponent.IsValid() && rigidBody3DEntity.NetworkComponent.HasAuthority() && rigidBody3DEntity.ProjectileRagdollComponent.IsValid() && !rigidBody3DEntity.ProjectileRagdollComponent.IsRested && rigidBody3DEntity.ProjectileRagdollComponent.IsEnabled)
		{
			HandleBatHitWithObject(obj.Normal, sendEvent: true);
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Bat_Hit, new GameEvent());
		}
	}

	private void HandleBatHitWithObject(Vector3 normal, bool sendEvent)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.HitPointsComponent.TakeDamage(DamageOnHitWithObject);
		}
		else if (sendEvent)
		{
			Entity.NetworkComponent.SendEvent(150, new NetworkEvent<Vector3>(normal), NetworkMessageSendOption.Reliable, "Constants.EventIdBatHitWithObject");
		}
		HandlePickaxeHit(normal, null);
	}

	public void OnPhysicsUpdate(double delta)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (!Entity.DeathComponent.IsDead())
		{
			_barkTimer -= (float)delta;
			if (_barkTimer <= 0f)
			{
				_barkTimer = (float)GD.RandRange(BarkDelay.X, BarkDelay.Y);
				BarkSound.Play(entity.GlobalPosition);
			}
		}
		if ((double)Time.GetTicksMsec() - _lastHitTime < (double)(HitFlashDuration * 1000f))
		{
			float value = (float)((double)Time.GetTicksMsec() - _lastHitTime) / 1000f / HitFlashDuration;
			value = 1f - Mathf.Clamp(value, 0f, 1f);
			_instancedMaterial.SetShaderParameter(HitFlashMixShaderParam, value);
		}
		else if (!Mathf.IsEqualApprox(_lastHitTime, -100.0))
		{
			_lastHitTime = -100.0;
			_instancedMaterial.SetShaderParameter(HitFlashMixShaderParam, 0);
		}
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		bool flag = MovementEnabled && !Entity.DeathComponent.IsDead();
		if (_playFlyingAnimation.Value != flag)
		{
			_playFlyingAnimation.Value = flag;
		}
		if (!MovementEnabled)
		{
			return;
		}
		if (HasTarget && TargetNode is IEntity entity2 && entity2.IsEntityValid() && entity2.DeathComponent.IsValid() && entity2.DeathComponent.IsDead())
		{
			SetTarget(null);
		}
		if (!HasTarget)
		{
			_aggroCheckTimer += (float)delta;
			if (_aggroCheckTimer >= AggroCheckInterval)
			{
				_aggroCheckTimer = 0f;
				CheckForTarget();
			}
		}
		Vector3 vector = default(Vector3);
		vector.X = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.X;
		vector.Y = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Y;
		vector.Z = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Z;
		vector = vector.Normalized();
		Vector3 vector2 = entity.LinearVelocity.Normalized();
		if (FlyingMode == BatFlyingMode.Random)
		{
			vector2 += vector * RandomDirectionFactor;
		}
		if (TargetNode.IsValid() && (ShouldFollowTarget == null || ShouldFollowTarget()))
		{
			Vector3 vector3 = TargetNode.GlobalPosition;
			if (OnGetTargetPosition != null)
			{
				vector3 = OnGetTargetPosition(TargetNode);
			}
			Vector3 vector4 = vector3 - entity.GlobalPosition;
			if (CanLooseTarget && vector4.LengthSquared() > LooseTargetDistance * LooseTargetDistance)
			{
				SetTarget(null);
			}
			else
			{
				vector2 += vector4.Normalized() * TargetingFactor;
			}
		}
		vector2 = vector2.Normalized();
		vector2 *= Force;
		if (_isStunned)
		{
			return;
		}
		entity.ApplyCentralForceSafe(vector2);
		float num = (HasTarget ? MaxSpeedAggro : MaxSpeedIdle);
		if (entity.LinearVelocity.LengthSquared() > num * num)
		{
			entity.LinearVelocity = entity.LinearVelocity.Normalized() * num;
		}
		if (entity.LinearVelocity.Length() > 0.01f)
		{
			Basis target = Basis.Identity.LookingAtSafe(Vector3.Zero, -entity.LinearVelocity.Normalized(), Vector3.Up);
			Basis globalBasis = entity.GlobalBasis.Slerp(target, LookAtLerp * (float)delta);
			if (globalBasis.IsFinite())
			{
				entity.GlobalBasis = globalBasis;
			}
		}
	}

	private void CheckForTarget()
	{
		float distance;
		Player closestPlayer = PhysicsHelper.GetClosestPlayer(GetEntity<RigidBody3DEntity>().GlobalPosition, AggroDistance, out distance, delegate(Player player)
		{
			if (IsValidTarget != null && !IsValidTarget(player))
			{
				return false;
			}
			return !player.DeathComponent.IsDead();
		});
		if (closestPlayer.IsValid())
		{
			SetTarget(closestPlayer);
		}
	}

	public void SetTarget(Node3D target)
	{
		TargetNode = target;
		_hasTarget.Value = target.IsValid();
		OnTargetChange?.Invoke(target);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HandlePickaxeHit, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "origin", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.KnockbackAndStun, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DisableMovement, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HandleBatHitWithObject, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sendEvent", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckForTarget, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetTarget, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "target", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.HandlePickaxeHit && args.Count == 2)
		{
			HandlePickaxeHit(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<NetworkComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.KnockbackAndStun && args.Count == 2)
		{
			KnockbackAndStun(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DisableMovement && args.Count == 0)
		{
			DisableMovement();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleBatHitWithObject && args.Count == 2)
		{
			HandleBatHitWithObject(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckForTarget && args.Count == 0)
		{
			CheckForTarget();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetTarget && args.Count == 1)
		{
			SetTarget(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.HandlePickaxeHit)
		{
			return true;
		}
		if (method == MethodName.KnockbackAndStun)
		{
			return true;
		}
		if (method == MethodName.DisableMovement)
		{
			return true;
		}
		if (method == MethodName.HandleBatHitWithObject)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.CheckForTarget)
		{
			return true;
		}
		if (method == MethodName.SetTarget)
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
		if (name == PropertyName.Force)
		{
			Force = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MovementEnabled)
		{
			MovementEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanLooseTarget)
		{
			CanLooseTarget = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MaxSpeedIdle)
		{
			MaxSpeedIdle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxSpeedAggro)
		{
			MaxSpeedAggro = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RandomMovementAxisMultiplier)
		{
			RandomMovementAxisMultiplier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.RandomDirectionFactor)
		{
			RandomDirectionFactor = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.TargetingFactor)
		{
			TargetingFactor = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LooseTargetDistance)
		{
			LooseTargetDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AggroDistance)
		{
			AggroDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AggroCheckInterval)
		{
			AggroCheckInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HitKnockbackForce)
		{
			HitKnockbackForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.KnockbackStunDuration)
		{
			KnockbackStunDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HitWithObjectStunDuration)
		{
			HitWithObjectStunDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BarkSound)
		{
			BarkSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.AggroSound)
		{
			AggroSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.AggroParticles)
		{
			AggroParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.BarkDelay)
		{
			BarkDelay = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.AnimationPlayer)
		{
			AnimationPlayer = VariantUtils.ConvertTo<AnimationPlayer>(in value);
			return true;
		}
		if (name == PropertyName.FlyingAudioPlayer)
		{
			FlyingAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.AnimationScaleIdle)
		{
			AnimationScaleIdle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AnimationScaleAggro)
		{
			AnimationScaleAggro = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LookAtLerp)
		{
			LookAtLerp = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FlyingMode)
		{
			FlyingMode = VariantUtils.ConvertTo<BatFlyingMode>(in value);
			return true;
		}
		if (name == PropertyName.HitWithPickaxeSound)
		{
			HitWithPickaxeSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.HitParticleScene)
		{
			HitParticleScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Meshes)
		{
			Meshes = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName.HitFlashDuration)
		{
			HitFlashDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DamageOnHitWithObject)
		{
			DamageOnHitWithObject = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.FlyingAnimationName)
		{
			FlyingAnimationName = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.TargetNode)
		{
			TargetNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._aggroCheckTimer)
		{
			_aggroCheckTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._barkTimer)
		{
			_barkTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._movementWasEnabled)
		{
			_movementWasEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isStunned)
		{
			_isStunned = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._instancedMaterial)
		{
			_instancedMaterial = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == PropertyName._lastHitTime)
		{
			_lastHitTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HasTarget)
		{
			value = VariantUtils.CreateFrom<bool>(HasTarget);
			return true;
		}
		if (name == PropertyName.Target)
		{
			value = VariantUtils.CreateFrom<Node3D>(Target);
			return true;
		}
		if (name == PropertyName.Force)
		{
			value = VariantUtils.CreateFrom(in Force);
			return true;
		}
		if (name == PropertyName.MovementEnabled)
		{
			value = VariantUtils.CreateFrom(in MovementEnabled);
			return true;
		}
		if (name == PropertyName.CanLooseTarget)
		{
			value = VariantUtils.CreateFrom(in CanLooseTarget);
			return true;
		}
		if (name == PropertyName.MaxSpeedIdle)
		{
			value = VariantUtils.CreateFrom(in MaxSpeedIdle);
			return true;
		}
		if (name == PropertyName.MaxSpeedAggro)
		{
			value = VariantUtils.CreateFrom(in MaxSpeedAggro);
			return true;
		}
		if (name == PropertyName.RandomMovementAxisMultiplier)
		{
			value = VariantUtils.CreateFrom(in RandomMovementAxisMultiplier);
			return true;
		}
		if (name == PropertyName.RandomDirectionFactor)
		{
			value = VariantUtils.CreateFrom(in RandomDirectionFactor);
			return true;
		}
		if (name == PropertyName.TargetingFactor)
		{
			value = VariantUtils.CreateFrom(in TargetingFactor);
			return true;
		}
		if (name == PropertyName.LooseTargetDistance)
		{
			value = VariantUtils.CreateFrom(in LooseTargetDistance);
			return true;
		}
		if (name == PropertyName.AggroDistance)
		{
			value = VariantUtils.CreateFrom(in AggroDistance);
			return true;
		}
		if (name == PropertyName.AggroCheckInterval)
		{
			value = VariantUtils.CreateFrom(in AggroCheckInterval);
			return true;
		}
		if (name == PropertyName.HitKnockbackForce)
		{
			value = VariantUtils.CreateFrom(in HitKnockbackForce);
			return true;
		}
		if (name == PropertyName.KnockbackStunDuration)
		{
			value = VariantUtils.CreateFrom(in KnockbackStunDuration);
			return true;
		}
		if (name == PropertyName.HitWithObjectStunDuration)
		{
			value = VariantUtils.CreateFrom(in HitWithObjectStunDuration);
			return true;
		}
		if (name == PropertyName.BarkSound)
		{
			value = VariantUtils.CreateFrom(in BarkSound);
			return true;
		}
		if (name == PropertyName.AggroSound)
		{
			value = VariantUtils.CreateFrom(in AggroSound);
			return true;
		}
		if (name == PropertyName.AggroParticles)
		{
			value = VariantUtils.CreateFrom(in AggroParticles);
			return true;
		}
		if (name == PropertyName.BarkDelay)
		{
			value = VariantUtils.CreateFrom(in BarkDelay);
			return true;
		}
		if (name == PropertyName.AnimationPlayer)
		{
			value = VariantUtils.CreateFrom(in AnimationPlayer);
			return true;
		}
		if (name == PropertyName.FlyingAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in FlyingAudioPlayer);
			return true;
		}
		if (name == PropertyName.AnimationScaleIdle)
		{
			value = VariantUtils.CreateFrom(in AnimationScaleIdle);
			return true;
		}
		if (name == PropertyName.AnimationScaleAggro)
		{
			value = VariantUtils.CreateFrom(in AnimationScaleAggro);
			return true;
		}
		if (name == PropertyName.LookAtLerp)
		{
			value = VariantUtils.CreateFrom(in LookAtLerp);
			return true;
		}
		if (name == PropertyName.FlyingMode)
		{
			value = VariantUtils.CreateFrom(in FlyingMode);
			return true;
		}
		if (name == PropertyName.HitWithPickaxeSound)
		{
			value = VariantUtils.CreateFrom(in HitWithPickaxeSound);
			return true;
		}
		if (name == PropertyName.HitParticleScene)
		{
			value = VariantUtils.CreateFrom(in HitParticleScene);
			return true;
		}
		if (name == PropertyName.Meshes)
		{
			GodotObject[] meshes = Meshes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(meshes);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.HitFlashDuration)
		{
			value = VariantUtils.CreateFrom(in HitFlashDuration);
			return true;
		}
		if (name == PropertyName.DamageOnHitWithObject)
		{
			value = VariantUtils.CreateFrom(in DamageOnHitWithObject);
			return true;
		}
		if (name == PropertyName.FlyingAnimationName)
		{
			value = VariantUtils.CreateFrom(in FlyingAnimationName);
			return true;
		}
		if (name == PropertyName.TargetNode)
		{
			value = VariantUtils.CreateFrom(in TargetNode);
			return true;
		}
		if (name == PropertyName._aggroCheckTimer)
		{
			value = VariantUtils.CreateFrom(in _aggroCheckTimer);
			return true;
		}
		if (name == PropertyName._barkTimer)
		{
			value = VariantUtils.CreateFrom(in _barkTimer);
			return true;
		}
		if (name == PropertyName._movementWasEnabled)
		{
			value = VariantUtils.CreateFrom(in _movementWasEnabled);
			return true;
		}
		if (name == PropertyName._isStunned)
		{
			value = VariantUtils.CreateFrom(in _isStunned);
			return true;
		}
		if (name == PropertyName._instancedMaterial)
		{
			value = VariantUtils.CreateFrom(in _instancedMaterial);
			return true;
		}
		if (name == PropertyName._lastHitTime)
		{
			value = VariantUtils.CreateFrom(in _lastHitTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Force, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.MovementEnabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanLooseTarget, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSpeedIdle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSpeedAggro, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomMovementAxisMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RandomDirectionFactor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TargetingFactor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LooseTargetDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AggroDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AggroCheckInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HitKnockbackForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.KnockbackStunDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HitWithObjectStunDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BarkSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AggroSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AggroParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.BarkDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AnimationPlayer, PropertyHint.NodeType, "AnimationPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlyingAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AnimationScaleIdle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AnimationScaleAggro, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LookAtLerp, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.FlyingMode, PropertyHint.Enum, "Random,Straight", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitWithPickaxeSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitParticleScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Meshes, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HitFlashDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DamageOnHitWithObject, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.StringName, PropertyName.FlyingAnimationName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasTarget, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.Target, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._aggroCheckTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._barkTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._movementWasEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isStunned, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._instancedMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastHitTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Force, Variant.From(in Force));
		info.AddProperty(PropertyName.MovementEnabled, Variant.From(in MovementEnabled));
		info.AddProperty(PropertyName.CanLooseTarget, Variant.From(in CanLooseTarget));
		info.AddProperty(PropertyName.MaxSpeedIdle, Variant.From(in MaxSpeedIdle));
		info.AddProperty(PropertyName.MaxSpeedAggro, Variant.From(in MaxSpeedAggro));
		info.AddProperty(PropertyName.RandomMovementAxisMultiplier, Variant.From(in RandomMovementAxisMultiplier));
		info.AddProperty(PropertyName.RandomDirectionFactor, Variant.From(in RandomDirectionFactor));
		info.AddProperty(PropertyName.TargetingFactor, Variant.From(in TargetingFactor));
		info.AddProperty(PropertyName.LooseTargetDistance, Variant.From(in LooseTargetDistance));
		info.AddProperty(PropertyName.AggroDistance, Variant.From(in AggroDistance));
		info.AddProperty(PropertyName.AggroCheckInterval, Variant.From(in AggroCheckInterval));
		info.AddProperty(PropertyName.HitKnockbackForce, Variant.From(in HitKnockbackForce));
		info.AddProperty(PropertyName.KnockbackStunDuration, Variant.From(in KnockbackStunDuration));
		info.AddProperty(PropertyName.HitWithObjectStunDuration, Variant.From(in HitWithObjectStunDuration));
		info.AddProperty(PropertyName.BarkSound, Variant.From(in BarkSound));
		info.AddProperty(PropertyName.AggroSound, Variant.From(in AggroSound));
		info.AddProperty(PropertyName.AggroParticles, Variant.From(in AggroParticles));
		info.AddProperty(PropertyName.BarkDelay, Variant.From(in BarkDelay));
		info.AddProperty(PropertyName.AnimationPlayer, Variant.From(in AnimationPlayer));
		info.AddProperty(PropertyName.FlyingAudioPlayer, Variant.From(in FlyingAudioPlayer));
		info.AddProperty(PropertyName.AnimationScaleIdle, Variant.From(in AnimationScaleIdle));
		info.AddProperty(PropertyName.AnimationScaleAggro, Variant.From(in AnimationScaleAggro));
		info.AddProperty(PropertyName.LookAtLerp, Variant.From(in LookAtLerp));
		info.AddProperty(PropertyName.FlyingMode, Variant.From(in FlyingMode));
		info.AddProperty(PropertyName.HitWithPickaxeSound, Variant.From(in HitWithPickaxeSound));
		info.AddProperty(PropertyName.HitParticleScene, Variant.From(in HitParticleScene));
		StringName meshes = PropertyName.Meshes;
		GodotObject[] meshes2 = Meshes;
		info.AddProperty(meshes, Variant.CreateFrom(meshes2));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.HitFlashDuration, Variant.From(in HitFlashDuration));
		info.AddProperty(PropertyName.DamageOnHitWithObject, Variant.From(in DamageOnHitWithObject));
		info.AddProperty(PropertyName.FlyingAnimationName, Variant.From(in FlyingAnimationName));
		info.AddProperty(PropertyName.TargetNode, Variant.From(in TargetNode));
		info.AddProperty(PropertyName._aggroCheckTimer, Variant.From(in _aggroCheckTimer));
		info.AddProperty(PropertyName._barkTimer, Variant.From(in _barkTimer));
		info.AddProperty(PropertyName._movementWasEnabled, Variant.From(in _movementWasEnabled));
		info.AddProperty(PropertyName._isStunned, Variant.From(in _isStunned));
		info.AddProperty(PropertyName._instancedMaterial, Variant.From(in _instancedMaterial));
		info.AddProperty(PropertyName._lastHitTime, Variant.From(in _lastHitTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Force, out var value))
		{
			Force = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MovementEnabled, out var value2))
		{
			MovementEnabled = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanLooseTarget, out var value3))
		{
			CanLooseTarget = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MaxSpeedIdle, out var value4))
		{
			MaxSpeedIdle = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxSpeedAggro, out var value5))
		{
			MaxSpeedAggro = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RandomMovementAxisMultiplier, out var value6))
		{
			RandomMovementAxisMultiplier = value6.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RandomDirectionFactor, out var value7))
		{
			RandomDirectionFactor = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.TargetingFactor, out var value8))
		{
			TargetingFactor = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LooseTargetDistance, out var value9))
		{
			LooseTargetDistance = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AggroDistance, out var value10))
		{
			AggroDistance = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AggroCheckInterval, out var value11))
		{
			AggroCheckInterval = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HitKnockbackForce, out var value12))
		{
			HitKnockbackForce = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.KnockbackStunDuration, out var value13))
		{
			KnockbackStunDuration = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HitWithObjectStunDuration, out var value14))
		{
			HitWithObjectStunDuration = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BarkSound, out var value15))
		{
			BarkSound = value15.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.AggroSound, out var value16))
		{
			AggroSound = value16.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.AggroParticles, out var value17))
		{
			AggroParticles = value17.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.BarkDelay, out var value18))
		{
			BarkDelay = value18.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.AnimationPlayer, out var value19))
		{
			AnimationPlayer = value19.As<AnimationPlayer>();
		}
		if (info.TryGetProperty(PropertyName.FlyingAudioPlayer, out var value20))
		{
			FlyingAudioPlayer = value20.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.AnimationScaleIdle, out var value21))
		{
			AnimationScaleIdle = value21.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AnimationScaleAggro, out var value22))
		{
			AnimationScaleAggro = value22.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LookAtLerp, out var value23))
		{
			LookAtLerp = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FlyingMode, out var value24))
		{
			FlyingMode = value24.As<BatFlyingMode>();
		}
		if (info.TryGetProperty(PropertyName.HitWithPickaxeSound, out var value25))
		{
			HitWithPickaxeSound = value25.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.HitParticleScene, out var value26))
		{
			HitParticleScene = value26.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Meshes, out var value27))
		{
			Meshes = value27.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value28))
		{
			Material = value28.As<Material>();
		}
		if (info.TryGetProperty(PropertyName.HitFlashDuration, out var value29))
		{
			HitFlashDuration = value29.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DamageOnHitWithObject, out var value30))
		{
			DamageOnHitWithObject = value30.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.FlyingAnimationName, out var value31))
		{
			FlyingAnimationName = value31.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.TargetNode, out var value32))
		{
			TargetNode = value32.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._aggroCheckTimer, out var value33))
		{
			_aggroCheckTimer = value33.As<float>();
		}
		if (info.TryGetProperty(PropertyName._barkTimer, out var value34))
		{
			_barkTimer = value34.As<float>();
		}
		if (info.TryGetProperty(PropertyName._movementWasEnabled, out var value35))
		{
			_movementWasEnabled = value35.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isStunned, out var value36))
		{
			_isStunned = value36.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._instancedMaterial, out var value37))
		{
			_instancedMaterial = value37.As<ShaderMaterial>();
		}
		if (info.TryGetProperty(PropertyName._lastHitTime, out var value38))
		{
			_lastHitTime = value38.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BatFlyingMovementComponent;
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
