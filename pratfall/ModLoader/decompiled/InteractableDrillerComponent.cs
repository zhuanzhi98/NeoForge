using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableDrillerComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableDrillerComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName StartDrilling = "StartDrilling";

		public static readonly StringName CheckInitialFlying = "CheckInitialFlying";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName DealDamageToObjects = "DealDamageToObjects";

		public static readonly StringName SpawnRandomParticle = "SpawnRandomParticle";

		public static readonly StringName GetBiomeMaterialAt = "GetBiomeMaterialAt";

		public static readonly StringName Drill = "Drill";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Material = "Material";

		public static readonly StringName AutoStart = "AutoStart";

		public static readonly StringName RotationLerpSpeed = "RotationLerpSpeed";

		public static readonly StringName DrillSpeed = "DrillSpeed";

		public static readonly StringName FlySpeed = "FlySpeed";

		public static readonly StringName DrillDuration = "DrillDuration";

		public static readonly StringName DrillRadius = "DrillRadius";

		public static readonly StringName DrillDistance = "DrillDistance";

		public static readonly StringName DrillHitWallDelay = "DrillHitWallDelay";

		public static readonly StringName DrillDamage = "DrillDamage";

		public static readonly StringName LimitDistance = "LimitDistance";

		public static readonly StringName MaxDistance = "MaxDistance";

		public static readonly StringName DrillTipCast = "DrillTipCast";

		public static readonly StringName FlyCheckCast = "FlyCheckCast";

		public static readonly StringName DrillPosition = "DrillPosition";

		public static readonly StringName DrillAudio = "DrillAudio";

		public static readonly StringName DrillWallAudio = "DrillWallAudio";

		public static readonly StringName HitWallAudio = "HitWallAudio";

		public static readonly StringName Light = "Light";

		public static readonly StringName HittingWallParticles = "HittingWallParticles";

		public static readonly StringName DynamicParticles = "DynamicParticles";

		public static readonly StringName NumParticlesWall = "NumParticlesWall";

		public static readonly StringName NumParticlesDrilling = "NumParticlesDrilling";

		public static readonly StringName NumParticlesBreakThrough = "NumParticlesBreakThrough";

		public static readonly StringName SpawnDynamicParticleInterval = "SpawnDynamicParticleInterval";

		public static readonly StringName BreakThroughSound = "BreakThroughSound";

		public static readonly StringName _lastDrillPosition = "_lastDrillPosition";

		public static readonly StringName _currentDrillTime = "_currentDrillTime";

		public static readonly StringName _dynamicParticleTime = "_dynamicParticleTime";

		public static readonly StringName _startPosition = "_startPosition";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public bool AutoStart;

	[Export(PropertyHint.None, "")]
	public float RotationLerpSpeed = 1f;

	[Export(PropertyHint.None, "")]
	public float DrillSpeed = 4f;

	[Export(PropertyHint.None, "")]
	public float FlySpeed = 10f;

	[Export(PropertyHint.None, "")]
	public float DrillDuration = 10f;

	[Export(PropertyHint.None, "")]
	public float DrillRadius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float DrillDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public float DrillHitWallDelay = 1f;

	[Export(PropertyHint.None, "")]
	public ushort DrillDamage = 50;

	[Export(PropertyHint.None, "")]
	public bool LimitDistance;

	[Export(PropertyHint.None, "")]
	public float MaxDistance = 20f;

	[Export(PropertyHint.None, "")]
	public RayCast3D DrillTipCast;

	[Export(PropertyHint.None, "")]
	public RayCast3D FlyCheckCast;

	[Export(PropertyHint.None, "")]
	public Node3D DrillPosition;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D DrillAudio;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D DrillWallAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip HitWallAudio;

	[Export(PropertyHint.None, "")]
	public SpotLight3D Light;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D HittingWallParticles;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem DynamicParticles;

	[Export(PropertyHint.None, "")]
	public int NumParticlesWall = 2;

	[Export(PropertyHint.None, "")]
	public int NumParticlesDrilling = 5;

	[Export(PropertyHint.None, "")]
	public int NumParticlesBreakThrough = 20;

	[Export(PropertyHint.None, "")]
	public float SpawnDynamicParticleInterval = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip BreakThroughSound;

	private NetworkVarBool _isDrilling = new NetworkVarBool();

	private NetworkVarBool _isFlying = new NetworkVarBool();

	private NetworkVarBool _isHittingWall = new NetworkVarBool();

	private NetworkVarVector3 _drillDirection = new NetworkVarVector3();

	private JobHandle _hitWallDelayJob;

	private Vector3 _lastDrillPosition;

	private float _currentDrillTime;

	private float _dynamicParticleTime;

	private Vector3 _startPosition;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isDrilling);
		Entity.NetworkComponent.RegisterVar(_drillDirection);
		Entity.NetworkComponent.RegisterVar(_isFlying);
		Entity.NetworkComponent.RegisterVar(_isHittingWall);
		_isDrilling.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Light.Visible = true;
			}
		};
		_isHittingWall.OnValueChanged += delegate(bool b)
		{
			HittingWallParticles.Emitting = b;
			if (b)
			{
				DrillWallAudio.Play();
				HitWallAudio.Play(DrillPosition.GlobalPosition);
			}
			else
			{
				DrillWallAudio.Stop();
			}
		};
		_isFlying.OnValueChanged += delegate(bool b)
		{
			Entity.ShakeComponent.Enabled = !b;
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Node3D entity = GetEntity<Node3D>();
		_startPosition = entity.GlobalPosition;
		if (AutoStart)
		{
			StartDrilling();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			Drill(eventData.GetEvent<NetworkEvent<Vector3>>().Value);
		}
	}

	public void StartDrilling()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			_lastDrillPosition = entity.GlobalPosition;
			_isDrilling.Value = true;
			_drillDirection.Value = entity.GlobalBasis.Z;
			CheckInitialFlying();
		}
		DrillAudio.Play();
	}

	private void CheckInitialFlying()
	{
		_isFlying.Value = true;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		Vector3 vector = entity.GlobalPosition - entity.GlobalBasis.Z;
		Vector3 to = entity.GlobalPosition + entity.GlobalBasis.Z;
		if (PhysicsHelper.RaycastGround(entity.GetWorld3D().DirectSpaceState, vector, to, out var _, out var _, out var _))
		{
			_isFlying.Value = false;
			Drill(entity.GlobalPosition);
			Entity.NetworkComponent.SendEvent(113, new NetworkEvent<Vector3>(entity.GlobalPosition), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
		}
	}

	public void OnPhysicsUpdate(double delta)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!_isDrilling)
		{
			return;
		}
		if (!_isFlying)
		{
			_dynamicParticleTime += (float)delta;
			if (_dynamicParticleTime >= SpawnDynamicParticleInterval)
			{
				_dynamicParticleTime -= SpawnDynamicParticleInterval;
				DynamicParticles.NumParticles = (_isHittingWall ? NumParticlesWall : NumParticlesDrilling);
				SpawnRandomParticle(root.GlobalPosition);
			}
		}
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (!_isFlying && !FlyCheckCast.IsColliding())
		{
			_isFlying.Value = true;
			Job.Cancel(ref _hitWallDelayJob);
			_isHittingWall.Value = false;
		}
		if (DrillTipCast.IsColliding() && (bool)_isFlying)
		{
			_isFlying.Value = false;
			if (!_hitWallDelayJob.IsValid())
			{
				_isHittingWall.Value = true;
				_hitWallDelayJob = WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						_isHittingWall.Value = false;
						DynamicParticles.NumParticles = NumParticlesBreakThrough;
						SpawnRandomParticle(root.GlobalPosition);
						BreakThroughSound.Play(root.GlobalPosition);
					}
				}, DrillHitWallDelay);
			}
		}
		float num = (_isFlying ? FlySpeed : DrillSpeed);
		if ((bool)_isHittingWall)
		{
			num = 0f;
		}
		root.GlobalPosition += _drillDirection.Value * num * (float)delta;
		_currentDrillTime += (float)delta;
		if (!_isHittingWall && _lastDrillPosition.DistanceSquaredTo(root.GlobalPosition) >= DrillDistance * DrillDistance)
		{
			Drill(_lastDrillPosition);
			Entity.NetworkComponent.SendEvent(113, new NetworkEvent<Vector3>(_lastDrillPosition), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
			DealDamageToObjects(_lastDrillPosition);
			_lastDrillPosition = root.GlobalPosition;
		}
		if (LimitDistance)
		{
			if (_startPosition.DistanceSquaredTo(root.GlobalPosition) >= MaxDistance * MaxDistance)
			{
				root.QueueFree();
			}
		}
		else if (_currentDrillTime >= DrillDuration)
		{
			root.QueueFree();
		}
	}

	private void DealDamageToObjects(Vector3 pos)
	{
		ExplosionManager.Instance.IterateEntitiesInRadius(pos, DrillRadius, delegate(IEntity entity)
		{
			if (!(entity is Player) && entity.HitPointsComponent.IsValid())
			{
				entity.HitPointsComponent.RequestDamage(DrillDamage);
			}
		});
	}

	private void SpawnRandomParticle(Vector3 pos)
	{
		StandardMaterial3D obj = (StandardMaterial3D)DynamicParticles.Material;
		MaterialConfig biomeMaterialAt = GetBiomeMaterialAt(pos);
		obj.AlbedoColor = biomeMaterialAt.ParticleColor;
		DynamicParticleManager.Instance.SpawnParticleSystem(DynamicParticles, pos);
	}

	private MaterialConfig GetBiomeMaterialAt(Vector3 pos)
	{
		int materialId = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).materialId;
		return ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
	}

	private void Drill(Vector3 pos)
	{
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, DrillRadius, Material, cut: true);
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(pos, DrillRadius + 1f);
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
			new MethodInfo(MethodName.StartDrilling, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CheckInitialFlying, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DealDamageToObjects, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnRandomParticle, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetBiomeMaterialAt, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Drill, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.StartDrilling && args.Count == 0)
		{
			StartDrilling();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckInitialFlying && args.Count == 0)
		{
			CheckInitialFlying();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DealDamageToObjects && args.Count == 1)
		{
			DealDamageToObjects(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnRandomParticle && args.Count == 1)
		{
			SpawnRandomParticle(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetBiomeMaterialAt && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<MaterialConfig>(GetBiomeMaterialAt(VariantUtils.ConvertTo<Vector3>(in args[0])));
			return true;
		}
		if (method == MethodName.Drill && args.Count == 1)
		{
			Drill(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.StartDrilling)
		{
			return true;
		}
		if (method == MethodName.CheckInitialFlying)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.DealDamageToObjects)
		{
			return true;
		}
		if (method == MethodName.SpawnRandomParticle)
		{
			return true;
		}
		if (method == MethodName.GetBiomeMaterialAt)
		{
			return true;
		}
		if (method == MethodName.Drill)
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
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.AutoStart)
		{
			AutoStart = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RotationLerpSpeed)
		{
			RotationLerpSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillSpeed)
		{
			DrillSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FlySpeed)
		{
			FlySpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillDuration)
		{
			DrillDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillRadius)
		{
			DrillRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillDistance)
		{
			DrillDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillHitWallDelay)
		{
			DrillHitWallDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillDamage)
		{
			DrillDamage = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.LimitDistance)
		{
			LimitDistance = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MaxDistance)
		{
			MaxDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrillTipCast)
		{
			DrillTipCast = VariantUtils.ConvertTo<RayCast3D>(in value);
			return true;
		}
		if (name == PropertyName.FlyCheckCast)
		{
			FlyCheckCast = VariantUtils.ConvertTo<RayCast3D>(in value);
			return true;
		}
		if (name == PropertyName.DrillPosition)
		{
			DrillPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DrillAudio)
		{
			DrillAudio = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.DrillWallAudio)
		{
			DrillWallAudio = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.HitWallAudio)
		{
			HitWallAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.Light)
		{
			Light = VariantUtils.ConvertTo<SpotLight3D>(in value);
			return true;
		}
		if (name == PropertyName.HittingWallParticles)
		{
			HittingWallParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DynamicParticles)
		{
			DynamicParticles = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.NumParticlesWall)
		{
			NumParticlesWall = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.NumParticlesDrilling)
		{
			NumParticlesDrilling = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.NumParticlesBreakThrough)
		{
			NumParticlesBreakThrough = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpawnDynamicParticleInterval)
		{
			SpawnDynamicParticleInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BreakThroughSound)
		{
			BreakThroughSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._lastDrillPosition)
		{
			_lastDrillPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._currentDrillTime)
		{
			_currentDrillTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._dynamicParticleTime)
		{
			_dynamicParticleTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startPosition)
		{
			_startPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.AutoStart)
		{
			value = VariantUtils.CreateFrom(in AutoStart);
			return true;
		}
		if (name == PropertyName.RotationLerpSpeed)
		{
			value = VariantUtils.CreateFrom(in RotationLerpSpeed);
			return true;
		}
		if (name == PropertyName.DrillSpeed)
		{
			value = VariantUtils.CreateFrom(in DrillSpeed);
			return true;
		}
		if (name == PropertyName.FlySpeed)
		{
			value = VariantUtils.CreateFrom(in FlySpeed);
			return true;
		}
		if (name == PropertyName.DrillDuration)
		{
			value = VariantUtils.CreateFrom(in DrillDuration);
			return true;
		}
		if (name == PropertyName.DrillRadius)
		{
			value = VariantUtils.CreateFrom(in DrillRadius);
			return true;
		}
		if (name == PropertyName.DrillDistance)
		{
			value = VariantUtils.CreateFrom(in DrillDistance);
			return true;
		}
		if (name == PropertyName.DrillHitWallDelay)
		{
			value = VariantUtils.CreateFrom(in DrillHitWallDelay);
			return true;
		}
		if (name == PropertyName.DrillDamage)
		{
			value = VariantUtils.CreateFrom(in DrillDamage);
			return true;
		}
		if (name == PropertyName.LimitDistance)
		{
			value = VariantUtils.CreateFrom(in LimitDistance);
			return true;
		}
		if (name == PropertyName.MaxDistance)
		{
			value = VariantUtils.CreateFrom(in MaxDistance);
			return true;
		}
		if (name == PropertyName.DrillTipCast)
		{
			value = VariantUtils.CreateFrom(in DrillTipCast);
			return true;
		}
		if (name == PropertyName.FlyCheckCast)
		{
			value = VariantUtils.CreateFrom(in FlyCheckCast);
			return true;
		}
		if (name == PropertyName.DrillPosition)
		{
			value = VariantUtils.CreateFrom(in DrillPosition);
			return true;
		}
		if (name == PropertyName.DrillAudio)
		{
			value = VariantUtils.CreateFrom(in DrillAudio);
			return true;
		}
		if (name == PropertyName.DrillWallAudio)
		{
			value = VariantUtils.CreateFrom(in DrillWallAudio);
			return true;
		}
		if (name == PropertyName.HitWallAudio)
		{
			value = VariantUtils.CreateFrom(in HitWallAudio);
			return true;
		}
		if (name == PropertyName.Light)
		{
			value = VariantUtils.CreateFrom(in Light);
			return true;
		}
		if (name == PropertyName.HittingWallParticles)
		{
			value = VariantUtils.CreateFrom(in HittingWallParticles);
			return true;
		}
		if (name == PropertyName.DynamicParticles)
		{
			value = VariantUtils.CreateFrom(in DynamicParticles);
			return true;
		}
		if (name == PropertyName.NumParticlesWall)
		{
			value = VariantUtils.CreateFrom(in NumParticlesWall);
			return true;
		}
		if (name == PropertyName.NumParticlesDrilling)
		{
			value = VariantUtils.CreateFrom(in NumParticlesDrilling);
			return true;
		}
		if (name == PropertyName.NumParticlesBreakThrough)
		{
			value = VariantUtils.CreateFrom(in NumParticlesBreakThrough);
			return true;
		}
		if (name == PropertyName.SpawnDynamicParticleInterval)
		{
			value = VariantUtils.CreateFrom(in SpawnDynamicParticleInterval);
			return true;
		}
		if (name == PropertyName.BreakThroughSound)
		{
			value = VariantUtils.CreateFrom(in BreakThroughSound);
			return true;
		}
		if (name == PropertyName._lastDrillPosition)
		{
			value = VariantUtils.CreateFrom(in _lastDrillPosition);
			return true;
		}
		if (name == PropertyName._currentDrillTime)
		{
			value = VariantUtils.CreateFrom(in _currentDrillTime);
			return true;
		}
		if (name == PropertyName._dynamicParticleTime)
		{
			value = VariantUtils.CreateFrom(in _dynamicParticleTime);
			return true;
		}
		if (name == PropertyName._startPosition)
		{
			value = VariantUtils.CreateFrom(in _startPosition);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AutoStart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RotationLerpSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DrillSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FlySpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DrillDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DrillRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DrillDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DrillHitWallDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DrillDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LimitDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillTipCast, PropertyHint.NodeType, "RayCast3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlyCheckCast, PropertyHint.NodeType, "RayCast3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillAudio, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillWallAudio, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitWallAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Light, PropertyHint.NodeType, "SpotLight3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HittingWallParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DynamicParticles, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticlesWall, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticlesDrilling, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticlesBreakThrough, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnDynamicParticleInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BreakThroughSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastDrillPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDrillTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._dynamicParticleTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._startPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.AutoStart, Variant.From(in AutoStart));
		info.AddProperty(PropertyName.RotationLerpSpeed, Variant.From(in RotationLerpSpeed));
		info.AddProperty(PropertyName.DrillSpeed, Variant.From(in DrillSpeed));
		info.AddProperty(PropertyName.FlySpeed, Variant.From(in FlySpeed));
		info.AddProperty(PropertyName.DrillDuration, Variant.From(in DrillDuration));
		info.AddProperty(PropertyName.DrillRadius, Variant.From(in DrillRadius));
		info.AddProperty(PropertyName.DrillDistance, Variant.From(in DrillDistance));
		info.AddProperty(PropertyName.DrillHitWallDelay, Variant.From(in DrillHitWallDelay));
		info.AddProperty(PropertyName.DrillDamage, Variant.From(in DrillDamage));
		info.AddProperty(PropertyName.LimitDistance, Variant.From(in LimitDistance));
		info.AddProperty(PropertyName.MaxDistance, Variant.From(in MaxDistance));
		info.AddProperty(PropertyName.DrillTipCast, Variant.From(in DrillTipCast));
		info.AddProperty(PropertyName.FlyCheckCast, Variant.From(in FlyCheckCast));
		info.AddProperty(PropertyName.DrillPosition, Variant.From(in DrillPosition));
		info.AddProperty(PropertyName.DrillAudio, Variant.From(in DrillAudio));
		info.AddProperty(PropertyName.DrillWallAudio, Variant.From(in DrillWallAudio));
		info.AddProperty(PropertyName.HitWallAudio, Variant.From(in HitWallAudio));
		info.AddProperty(PropertyName.Light, Variant.From(in Light));
		info.AddProperty(PropertyName.HittingWallParticles, Variant.From(in HittingWallParticles));
		info.AddProperty(PropertyName.DynamicParticles, Variant.From(in DynamicParticles));
		info.AddProperty(PropertyName.NumParticlesWall, Variant.From(in NumParticlesWall));
		info.AddProperty(PropertyName.NumParticlesDrilling, Variant.From(in NumParticlesDrilling));
		info.AddProperty(PropertyName.NumParticlesBreakThrough, Variant.From(in NumParticlesBreakThrough));
		info.AddProperty(PropertyName.SpawnDynamicParticleInterval, Variant.From(in SpawnDynamicParticleInterval));
		info.AddProperty(PropertyName.BreakThroughSound, Variant.From(in BreakThroughSound));
		info.AddProperty(PropertyName._lastDrillPosition, Variant.From(in _lastDrillPosition));
		info.AddProperty(PropertyName._currentDrillTime, Variant.From(in _currentDrillTime));
		info.AddProperty(PropertyName._dynamicParticleTime, Variant.From(in _dynamicParticleTime));
		info.AddProperty(PropertyName._startPosition, Variant.From(in _startPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Material, out var value))
		{
			Material = value.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.AutoStart, out var value2))
		{
			AutoStart = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RotationLerpSpeed, out var value3))
		{
			RotationLerpSpeed = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillSpeed, out var value4))
		{
			DrillSpeed = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FlySpeed, out var value5))
		{
			FlySpeed = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillDuration, out var value6))
		{
			DrillDuration = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillRadius, out var value7))
		{
			DrillRadius = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillDistance, out var value8))
		{
			DrillDistance = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillHitWallDelay, out var value9))
		{
			DrillHitWallDelay = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillDamage, out var value10))
		{
			DrillDamage = value10.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.LimitDistance, out var value11))
		{
			LimitDistance = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MaxDistance, out var value12))
		{
			MaxDistance = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrillTipCast, out var value13))
		{
			DrillTipCast = value13.As<RayCast3D>();
		}
		if (info.TryGetProperty(PropertyName.FlyCheckCast, out var value14))
		{
			FlyCheckCast = value14.As<RayCast3D>();
		}
		if (info.TryGetProperty(PropertyName.DrillPosition, out var value15))
		{
			DrillPosition = value15.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DrillAudio, out var value16))
		{
			DrillAudio = value16.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.DrillWallAudio, out var value17))
		{
			DrillWallAudio = value17.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.HitWallAudio, out var value18))
		{
			HitWallAudio = value18.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.Light, out var value19))
		{
			Light = value19.As<SpotLight3D>();
		}
		if (info.TryGetProperty(PropertyName.HittingWallParticles, out var value20))
		{
			HittingWallParticles = value20.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DynamicParticles, out var value21))
		{
			DynamicParticles = value21.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.NumParticlesWall, out var value22))
		{
			NumParticlesWall = value22.As<int>();
		}
		if (info.TryGetProperty(PropertyName.NumParticlesDrilling, out var value23))
		{
			NumParticlesDrilling = value23.As<int>();
		}
		if (info.TryGetProperty(PropertyName.NumParticlesBreakThrough, out var value24))
		{
			NumParticlesBreakThrough = value24.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpawnDynamicParticleInterval, out var value25))
		{
			SpawnDynamicParticleInterval = value25.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BreakThroughSound, out var value26))
		{
			BreakThroughSound = value26.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._lastDrillPosition, out var value27))
		{
			_lastDrillPosition = value27.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._currentDrillTime, out var value28))
		{
			_currentDrillTime = value28.As<float>();
		}
		if (info.TryGetProperty(PropertyName._dynamicParticleTime, out var value29))
		{
			_dynamicParticleTime = value29.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startPosition, out var value30))
		{
			_startPosition = value30.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableDrillerComponent;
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
