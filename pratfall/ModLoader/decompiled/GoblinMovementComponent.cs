using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/GoblinMovementComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GoblinMovementComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName DoHop = "DoHop";

		public static readonly StringName GetHopCooldown = "GetHopCooldown";

		public static readonly StringName GetForce = "GetForce";

		public static readonly StringName GetAwayFromPlayersDirection = "GetAwayFromPlayersDirection";

		public static readonly StringName IsPlayerInRange = "IsPlayerInRange";

		public static readonly StringName DigDown = "DigDown";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Mode = "Mode";

		public static readonly StringName RandomMovementAxisMultiplier = "RandomMovementAxisMultiplier";

		public static readonly StringName RandomDirectionFactor = "RandomDirectionFactor";

		public static readonly StringName AwayFromPlayersFactor = "AwayFromPlayersFactor";

		public static readonly StringName ForceIdle = "ForceIdle";

		public static readonly StringName ForceRandom = "ForceRandom";

		public static readonly StringName ForceRunAway = "ForceRunAway";

		public static readonly StringName MaxSpeedIdle = "MaxSpeedIdle";

		public static readonly StringName LookAtLerp = "LookAtLerp";

		public static readonly StringName HopCooldownIdle = "HopCooldownIdle";

		public static readonly StringName HopCooldownRandom = "HopCooldownRandom";

		public static readonly StringName HopCooldownRunAway = "HopCooldownRunAway";

		public static readonly StringName HopFactor = "HopFactor";

		public static readonly StringName PlayerCheckRange = "PlayerCheckRange";

		public static readonly StringName MovementCheckInterval = "MovementCheckInterval";

		public static readonly StringName DurationRandomMovement = "DurationRandomMovement";

		public static readonly StringName DurationIdleMovement = "DurationIdleMovement";

		public static readonly StringName AlertSound = "AlertSound";

		public static readonly StringName DigNoProgressDuration = "DigNoProgressDuration";

		public static readonly StringName DigDownRadius = "DigDownRadius";

		public static readonly StringName DigSound = "DigSound";

		public static readonly StringName _mode = "_mode";

		public static readonly StringName _hopTimer = "_hopTimer";

		public static readonly StringName _movementCheckTimer = "_movementCheckTimer";

		public static readonly StringName _durationUntilNextMovement = "_durationUntilNextMovement";

		public static readonly StringName _lastMaxDepth = "_lastMaxDepth";

		public static readonly StringName _noProgressDuration = "_noProgressDuration";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector3 RandomMovementAxisMultiplier = new Vector3(1f, 0f, 1f);

	[Export(PropertyHint.None, "")]
	public float RandomDirectionFactor = 1f;

	[Export(PropertyHint.None, "")]
	public float AwayFromPlayersFactor = 1f;

	[Export(PropertyHint.None, "")]
	public float ForceIdle = 3f;

	[Export(PropertyHint.None, "")]
	public float ForceRandom = 5f;

	[Export(PropertyHint.None, "")]
	public float ForceRunAway = 5f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeedIdle = 10f;

	[Export(PropertyHint.None, "")]
	public float LookAtLerp = 10f;

	[Export(PropertyHint.None, "")]
	public float HopCooldownIdle = 5f;

	[Export(PropertyHint.None, "")]
	public float HopCooldownRandom = 2f;

	[Export(PropertyHint.None, "")]
	public float HopCooldownRunAway = 1f;

	[Export(PropertyHint.None, "")]
	public float HopFactor = 0.5f;

	[Export(PropertyHint.None, "")]
	public float PlayerCheckRange = 5f;

	[Export(PropertyHint.None, "")]
	public float MovementCheckInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public Vector2 DurationRandomMovement = new Vector2(5f, 10f);

	[Export(PropertyHint.None, "")]
	public Vector2 DurationIdleMovement = new Vector2(5f, 10f);

	[Export(PropertyHint.None, "")]
	public AudioClip AlertSound;

	[Export(PropertyHint.None, "")]
	public float DigNoProgressDuration = 6f;

	[Export(PropertyHint.None, "")]
	public float DigDownRadius = 2f;

	[Export(PropertyHint.None, "")]
	public AudioClip DigSound;

	private GoblinMovementMode _mode;

	private float _hopTimer;

	private float _movementCheckTimer;

	private float _durationUntilNextMovement;

	private float _lastMaxDepth;

	private float _noProgressDuration;

	private NetworkVarBool _isAlerted = new NetworkVarBool();

	private IEntity __internalEntity;

	public GoblinMovementMode Mode => _mode;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isAlerted);
		_isAlerted.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Node3D entity = GetEntity<Node3D>();
				AlertSound.Play(entity.GlobalPosition);
				Entity.HudMarkerComponent.Enabled = true;
				PlayerHudController.Instance.BossHealthBar.SetTargetEntity(Entity);
				PlayerHudController.Instance.BossHealthBar.Visible = true;
				PlayerHudController.Instance.BossHealthBar.Label.Text = Localization.EnemyGoblin;
			}
		};
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			ToastUIController.Instance.Show("Killed a goblin!");
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		PlayerHudController.Instance.BossHealthBar.Visible = false;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 140)
		{
			DigDown(eventData.GetEvent<NetworkEvent<Vector3>>().Value);
		}
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_mode == GoblinMovementMode.RunAway)
		{
			Node3D entity = GetEntity<Node3D>();
			if (_lastMaxDepth < 0f - entity.GlobalPosition.Y)
			{
				_lastMaxDepth = 0f - entity.GlobalPosition.Y;
				_noProgressDuration = 0f;
			}
			else
			{
				_noProgressDuration += (float)delta;
				if (_noProgressDuration >= DigNoProgressDuration)
				{
					_noProgressDuration = 0f;
					DigDown(entity.GlobalPosition);
				}
			}
		}
		_movementCheckTimer += (float)delta;
		if (_movementCheckTimer >= MovementCheckInterval)
		{
			_movementCheckTimer = 0f;
			if (_mode != GoblinMovementMode.RunAway && IsPlayerInRange())
			{
				_mode = GoblinMovementMode.RunAway;
				_isAlerted.Value = true;
			}
		}
		_durationUntilNextMovement -= (float)delta;
		if (_durationUntilNextMovement <= 0f && _mode != GoblinMovementMode.RunAway)
		{
			if (_mode == GoblinMovementMode.Idle)
			{
				_mode = GoblinMovementMode.Random;
				_durationUntilNextMovement = (float)GD.RandRange(DurationRandomMovement.X, DurationRandomMovement.Y);
			}
			else
			{
				_mode = GoblinMovementMode.Idle;
				_durationUntilNextMovement = (float)GD.RandRange(DurationIdleMovement.X, DurationIdleMovement.Y);
			}
		}
		_hopTimer -= (float)delta;
		if (_hopTimer <= 0f)
		{
			DoHop(delta);
		}
	}

	private void DoHop(double delta)
	{
		_hopTimer = GetHopCooldown();
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 vector = default(Vector3);
		vector.X = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.X;
		vector.Y = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Y;
		vector.Z = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Z;
		vector = vector.Normalized();
		Vector3 vector2 = entity.LinearVelocity.Normalized();
		vector2 += vector * RandomDirectionFactor;
		if (_mode == GoblinMovementMode.RunAway)
		{
			vector2 += GetAwayFromPlayersDirection() * AwayFromPlayersFactor;
		}
		vector2 = vector2.Normalized();
		vector2.Y = HopFactor;
		vector2 = vector2.Normalized();
		vector2 *= GetForce();
		entity.ApplyCentralImpulseSafe(vector2);
		float maxSpeedIdle = MaxSpeedIdle;
		if (entity.LinearVelocity.LengthSquared() > maxSpeedIdle * maxSpeedIdle)
		{
			entity.LinearVelocity = entity.LinearVelocity.Normalized() * maxSpeedIdle;
		}
		if (entity.LinearVelocity.Length() > 0.01f)
		{
			Transform3D identity = Transform3D.Identity;
			identity = identity.LookingAtSafe(-entity.LinearVelocity.Normalized(), Vector3.Up);
			entity.GlobalBasis = entity.GlobalBasis.Slerp(identity.Basis, LookAtLerp * (float)delta);
		}
	}

	private float GetHopCooldown()
	{
		if (_mode == GoblinMovementMode.Idle)
		{
			return HopCooldownIdle;
		}
		if (_mode == GoblinMovementMode.Random)
		{
			return HopCooldownRandom;
		}
		return HopCooldownRunAway;
	}

	private float GetForce()
	{
		if (_mode == GoblinMovementMode.Idle)
		{
			return ForceIdle;
		}
		if (_mode == GoblinMovementMode.Random)
		{
			return ForceRandom;
		}
		return ForceRunAway;
	}

	private Vector3 GetAwayFromPlayersDirection()
	{
		Node3D entity = GetEntity<Node3D>();
		Vector3 zero = Vector3.Zero;
		int num = 0;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			Vector3 vector = entity.GlobalPosition - item.GlobalPosition;
			if (vector.LengthSquared() < PlayerCheckRange * PlayerCheckRange)
			{
				zero += vector.Normalized();
				num++;
			}
		}
		if (num > 0)
		{
			zero /= (float)num;
		}
		return zero;
	}

	private bool IsPlayerInRange()
	{
		Node3D entity = GetEntity<Node3D>();
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if ((entity.GlobalPosition - item.GlobalPosition).LengthSquared() < PlayerCheckRange * PlayerCheckRange)
			{
				return true;
			}
		}
		return false;
	}

	private void DigDown(Vector3 pos)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(140, new NetworkEvent<Vector3>(pos), NetworkMessageSendOption.Reliable, "Constants.EventIdBatEat");
		}
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(pos, Vector3.Down, out var materialId);
		ExplosionManager.Instance.DoShovel(pos, Vector3.Up, materialId, DigDownRadius, spawnChunk: false);
		DigSound.Play(pos);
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
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DoHop, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetHopCooldown, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetForce, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetAwayFromPlayersDirection, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsPlayerInRange, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DigDown, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoHop && args.Count == 1)
		{
			DoHop(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetHopCooldown && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetHopCooldown());
			return true;
		}
		if (method == MethodName.GetForce && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetForce());
			return true;
		}
		if (method == MethodName.GetAwayFromPlayersDirection && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetAwayFromPlayersDirection());
			return true;
		}
		if (method == MethodName.IsPlayerInRange && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsPlayerInRange());
			return true;
		}
		if (method == MethodName.DigDown && args.Count == 1)
		{
			DigDown(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.DoHop)
		{
			return true;
		}
		if (method == MethodName.GetHopCooldown)
		{
			return true;
		}
		if (method == MethodName.GetForce)
		{
			return true;
		}
		if (method == MethodName.GetAwayFromPlayersDirection)
		{
			return true;
		}
		if (method == MethodName.IsPlayerInRange)
		{
			return true;
		}
		if (method == MethodName.DigDown)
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
		if (name == PropertyName.AwayFromPlayersFactor)
		{
			AwayFromPlayersFactor = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ForceIdle)
		{
			ForceIdle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ForceRandom)
		{
			ForceRandom = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ForceRunAway)
		{
			ForceRunAway = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxSpeedIdle)
		{
			MaxSpeedIdle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LookAtLerp)
		{
			LookAtLerp = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HopCooldownIdle)
		{
			HopCooldownIdle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HopCooldownRandom)
		{
			HopCooldownRandom = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HopCooldownRunAway)
		{
			HopCooldownRunAway = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HopFactor)
		{
			HopFactor = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PlayerCheckRange)
		{
			PlayerCheckRange = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MovementCheckInterval)
		{
			MovementCheckInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DurationRandomMovement)
		{
			DurationRandomMovement = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.DurationIdleMovement)
		{
			DurationIdleMovement = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.AlertSound)
		{
			AlertSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DigNoProgressDuration)
		{
			DigNoProgressDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DigDownRadius)
		{
			DigDownRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DigSound)
		{
			DigSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._mode)
		{
			_mode = VariantUtils.ConvertTo<GoblinMovementMode>(in value);
			return true;
		}
		if (name == PropertyName._hopTimer)
		{
			_hopTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._movementCheckTimer)
		{
			_movementCheckTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._durationUntilNextMovement)
		{
			_durationUntilNextMovement = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastMaxDepth)
		{
			_lastMaxDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._noProgressDuration)
		{
			_noProgressDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Mode)
		{
			value = VariantUtils.CreateFrom<GoblinMovementMode>(Mode);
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
		if (name == PropertyName.AwayFromPlayersFactor)
		{
			value = VariantUtils.CreateFrom(in AwayFromPlayersFactor);
			return true;
		}
		if (name == PropertyName.ForceIdle)
		{
			value = VariantUtils.CreateFrom(in ForceIdle);
			return true;
		}
		if (name == PropertyName.ForceRandom)
		{
			value = VariantUtils.CreateFrom(in ForceRandom);
			return true;
		}
		if (name == PropertyName.ForceRunAway)
		{
			value = VariantUtils.CreateFrom(in ForceRunAway);
			return true;
		}
		if (name == PropertyName.MaxSpeedIdle)
		{
			value = VariantUtils.CreateFrom(in MaxSpeedIdle);
			return true;
		}
		if (name == PropertyName.LookAtLerp)
		{
			value = VariantUtils.CreateFrom(in LookAtLerp);
			return true;
		}
		if (name == PropertyName.HopCooldownIdle)
		{
			value = VariantUtils.CreateFrom(in HopCooldownIdle);
			return true;
		}
		if (name == PropertyName.HopCooldownRandom)
		{
			value = VariantUtils.CreateFrom(in HopCooldownRandom);
			return true;
		}
		if (name == PropertyName.HopCooldownRunAway)
		{
			value = VariantUtils.CreateFrom(in HopCooldownRunAway);
			return true;
		}
		if (name == PropertyName.HopFactor)
		{
			value = VariantUtils.CreateFrom(in HopFactor);
			return true;
		}
		if (name == PropertyName.PlayerCheckRange)
		{
			value = VariantUtils.CreateFrom(in PlayerCheckRange);
			return true;
		}
		if (name == PropertyName.MovementCheckInterval)
		{
			value = VariantUtils.CreateFrom(in MovementCheckInterval);
			return true;
		}
		if (name == PropertyName.DurationRandomMovement)
		{
			value = VariantUtils.CreateFrom(in DurationRandomMovement);
			return true;
		}
		if (name == PropertyName.DurationIdleMovement)
		{
			value = VariantUtils.CreateFrom(in DurationIdleMovement);
			return true;
		}
		if (name == PropertyName.AlertSound)
		{
			value = VariantUtils.CreateFrom(in AlertSound);
			return true;
		}
		if (name == PropertyName.DigNoProgressDuration)
		{
			value = VariantUtils.CreateFrom(in DigNoProgressDuration);
			return true;
		}
		if (name == PropertyName.DigDownRadius)
		{
			value = VariantUtils.CreateFrom(in DigDownRadius);
			return true;
		}
		if (name == PropertyName.DigSound)
		{
			value = VariantUtils.CreateFrom(in DigSound);
			return true;
		}
		if (name == PropertyName._mode)
		{
			value = VariantUtils.CreateFrom(in _mode);
			return true;
		}
		if (name == PropertyName._hopTimer)
		{
			value = VariantUtils.CreateFrom(in _hopTimer);
			return true;
		}
		if (name == PropertyName._movementCheckTimer)
		{
			value = VariantUtils.CreateFrom(in _movementCheckTimer);
			return true;
		}
		if (name == PropertyName._durationUntilNextMovement)
		{
			value = VariantUtils.CreateFrom(in _durationUntilNextMovement);
			return true;
		}
		if (name == PropertyName._lastMaxDepth)
		{
			value = VariantUtils.CreateFrom(in _lastMaxDepth);
			return true;
		}
		if (name == PropertyName._noProgressDuration)
		{
			value = VariantUtils.CreateFrom(in _noProgressDuration);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomMovementAxisMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RandomDirectionFactor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AwayFromPlayersFactor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ForceIdle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ForceRandom, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ForceRunAway, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSpeedIdle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LookAtLerp, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HopCooldownIdle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HopCooldownRandom, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HopCooldownRunAway, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HopFactor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PlayerCheckRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MovementCheckInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.DurationRandomMovement, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.DurationIdleMovement, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AlertSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DigNoProgressDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DigDownRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DigSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._mode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._hopTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._movementCheckTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._durationUntilNextMovement, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastMaxDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._noProgressDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.Mode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RandomMovementAxisMultiplier, Variant.From(in RandomMovementAxisMultiplier));
		info.AddProperty(PropertyName.RandomDirectionFactor, Variant.From(in RandomDirectionFactor));
		info.AddProperty(PropertyName.AwayFromPlayersFactor, Variant.From(in AwayFromPlayersFactor));
		info.AddProperty(PropertyName.ForceIdle, Variant.From(in ForceIdle));
		info.AddProperty(PropertyName.ForceRandom, Variant.From(in ForceRandom));
		info.AddProperty(PropertyName.ForceRunAway, Variant.From(in ForceRunAway));
		info.AddProperty(PropertyName.MaxSpeedIdle, Variant.From(in MaxSpeedIdle));
		info.AddProperty(PropertyName.LookAtLerp, Variant.From(in LookAtLerp));
		info.AddProperty(PropertyName.HopCooldownIdle, Variant.From(in HopCooldownIdle));
		info.AddProperty(PropertyName.HopCooldownRandom, Variant.From(in HopCooldownRandom));
		info.AddProperty(PropertyName.HopCooldownRunAway, Variant.From(in HopCooldownRunAway));
		info.AddProperty(PropertyName.HopFactor, Variant.From(in HopFactor));
		info.AddProperty(PropertyName.PlayerCheckRange, Variant.From(in PlayerCheckRange));
		info.AddProperty(PropertyName.MovementCheckInterval, Variant.From(in MovementCheckInterval));
		info.AddProperty(PropertyName.DurationRandomMovement, Variant.From(in DurationRandomMovement));
		info.AddProperty(PropertyName.DurationIdleMovement, Variant.From(in DurationIdleMovement));
		info.AddProperty(PropertyName.AlertSound, Variant.From(in AlertSound));
		info.AddProperty(PropertyName.DigNoProgressDuration, Variant.From(in DigNoProgressDuration));
		info.AddProperty(PropertyName.DigDownRadius, Variant.From(in DigDownRadius));
		info.AddProperty(PropertyName.DigSound, Variant.From(in DigSound));
		info.AddProperty(PropertyName._mode, Variant.From(in _mode));
		info.AddProperty(PropertyName._hopTimer, Variant.From(in _hopTimer));
		info.AddProperty(PropertyName._movementCheckTimer, Variant.From(in _movementCheckTimer));
		info.AddProperty(PropertyName._durationUntilNextMovement, Variant.From(in _durationUntilNextMovement));
		info.AddProperty(PropertyName._lastMaxDepth, Variant.From(in _lastMaxDepth));
		info.AddProperty(PropertyName._noProgressDuration, Variant.From(in _noProgressDuration));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RandomMovementAxisMultiplier, out var value))
		{
			RandomMovementAxisMultiplier = value.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RandomDirectionFactor, out var value2))
		{
			RandomDirectionFactor = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AwayFromPlayersFactor, out var value3))
		{
			AwayFromPlayersFactor = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ForceIdle, out var value4))
		{
			ForceIdle = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ForceRandom, out var value5))
		{
			ForceRandom = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ForceRunAway, out var value6))
		{
			ForceRunAway = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxSpeedIdle, out var value7))
		{
			MaxSpeedIdle = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LookAtLerp, out var value8))
		{
			LookAtLerp = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HopCooldownIdle, out var value9))
		{
			HopCooldownIdle = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HopCooldownRandom, out var value10))
		{
			HopCooldownRandom = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HopCooldownRunAway, out var value11))
		{
			HopCooldownRunAway = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HopFactor, out var value12))
		{
			HopFactor = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PlayerCheckRange, out var value13))
		{
			PlayerCheckRange = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MovementCheckInterval, out var value14))
		{
			MovementCheckInterval = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DurationRandomMovement, out var value15))
		{
			DurationRandomMovement = value15.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.DurationIdleMovement, out var value16))
		{
			DurationIdleMovement = value16.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.AlertSound, out var value17))
		{
			AlertSound = value17.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DigNoProgressDuration, out var value18))
		{
			DigNoProgressDuration = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DigDownRadius, out var value19))
		{
			DigDownRadius = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DigSound, out var value20))
		{
			DigSound = value20.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._mode, out var value21))
		{
			_mode = value21.As<GoblinMovementMode>();
		}
		if (info.TryGetProperty(PropertyName._hopTimer, out var value22))
		{
			_hopTimer = value22.As<float>();
		}
		if (info.TryGetProperty(PropertyName._movementCheckTimer, out var value23))
		{
			_movementCheckTimer = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName._durationUntilNextMovement, out var value24))
		{
			_durationUntilNextMovement = value24.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastMaxDepth, out var value25))
		{
			_lastMaxDepth = value25.As<float>();
		}
		if (info.TryGetProperty(PropertyName._noProgressDuration, out var value26))
		{
			_noProgressDuration = value26.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GoblinMovementComponent;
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
