using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerPickaxeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerPickaxeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName IsCloseToDecal = "IsCloseToDecal";

		public static readonly StringName SpawnParticles = "SpawnParticles";

		public static readonly StringName SpawnHitParticles = "SpawnHitParticles";

		public static readonly StringName SpawnDecal = "SpawnDecal";

		public static readonly StringName TriggerPrimaryAction = "TriggerPrimaryAction";

		public static readonly StringName GetHoldDuration = "GetHoldDuration";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsSwingingPickaxe = "IsSwingingPickaxe";

		public static readonly StringName Range = "Range";

		public static readonly StringName GameplayTag = "GameplayTag";

		public static readonly StringName DamagePerHit = "DamagePerHit";

		public static readonly StringName DecalScene = "DecalScene";

		public static readonly StringName DecalDuration = "DecalDuration";

		public static readonly StringName HitToDecalDistance = "HitToDecalDistance";

		public static readonly StringName DiggableRadius = "DiggableRadius";

		public static readonly StringName NumParticlesOnDecal = "NumParticlesOnDecal";

		public static readonly StringName NumParticlesOnDig = "NumParticlesOnDig";

		public static readonly StringName ParticleSystem = "ParticleSystem";

		public static readonly StringName HitParticleScene = "HitParticleScene";

		public static readonly StringName HoldDuration = "HoldDuration";

		public static readonly StringName HitSound = "HitSound";

		public static readonly StringName SwingSound = "SwingSound";

		public static readonly StringName ForcePickaxeUse = "ForcePickaxeUse";

		public static readonly StringName _lastPriamryActionTicks = "_lastPriamryActionTicks";

		public static readonly StringName _holdDuration = "_holdDuration";

		public static readonly StringName _wasRightClicking = "_wasRightClicking";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public int Range = 2;

	[Export(PropertyHint.None, "")]
	public GameplayTagFilter GameplayTag;

	[Export(PropertyHint.None, "")]
	public ushort DamagePerHit = 20;

	[Export(PropertyHint.None, "")]
	public PackedScene DecalScene;

	[Export(PropertyHint.None, "")]
	public float DecalDuration = 5f;

	[Export(PropertyHint.None, "")]
	public float HitToDecalDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public float DiggableRadius = 1f;

	[Export(PropertyHint.None, "")]
	public int NumParticlesOnDecal = 5;

	[Export(PropertyHint.None, "")]
	public int NumParticlesOnDig = 20;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public PackedScene HitParticleScene;

	[Export(PropertyHint.None, "")]
	public float HoldDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public AudioClip SwingSound;

	public bool ForcePickaxeUse;

	public Action OnPickaxeUsed;

	private List<Vector3> _decalPositions = new List<Vector3>();

	private ulong _lastPriamryActionTicks;

	private float _holdDuration;

	private bool _wasRightClicking;

	private JobHandle _swingJob;

	private NetworkVarBool _isSwingingPickaxe = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsSwingingPickaxe => _isSwingingPickaxe.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isSwingingPickaxe);
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		ForcePickaxeUse = false;
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void NetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 125)
		{
			TriggerPrimaryAction();
		}
	}

	private bool IsCloseToDecal(Vector3 pos, int neededAmount)
	{
		int num = 0;
		foreach (Vector3 decalPosition in _decalPositions)
		{
			if (decalPosition.DistanceSquaredTo(pos) < HitToDecalDistance * HitToDecalDistance)
			{
				num++;
			}
		}
		return num >= neededAmount - 1;
	}

	private void SpawnParticles(int num, Vector3 pos, byte materialId)
	{
		MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		((StandardMaterial3D)ParticleSystem.Material).AlbedoColor = materialForId.ParticleColor;
		ParticleSystem.NumParticles = num;
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos);
	}

	private void SpawnHitParticles(Vector3 pos, Vector3 normal)
	{
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Node3D node3D = (Node3D)HitParticleScene.Instantiate(PackedScene.GenEditState.Disabled);
			worldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			node3D.GlobalPosition = pos;
			node3D.LookAtSafe(pos + normal.Cross(Vector3.Up), normal);
		}
	}

	private void SpawnDecal(Vector3 pos, Vector3 normal, bool spawnParticles, byte materialId)
	{
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		Node3D decal = DecalScene.Instantiate(PackedScene.GenEditState.Disabled) as Node3D;
		worldRoot.AddChild(decal, forceReadableName: false, InternalMode.Disabled);
		decal.GlobalPosition = pos;
		decal.LookAtSafe(pos + normal, Vector3.Up);
		_decalPositions.Add(pos);
		if (spawnParticles)
		{
			SpawnParticles(NumParticlesOnDecal, pos, materialId);
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				_decalPositions.Remove(pos);
			}
			if (decal.IsValid())
			{
				decal.QueueFree();
			}
		}, DecalDuration);
	}

	private Node3D RaycastForTarget(out Vector3 hitPoint, out Vector3 hitNormal)
	{
		Player entity = GetEntity<Player>();
		PhysicsDirectSpaceState3D directSpaceState = GetEntity<Node3D>().GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D parameters = new PhysicsRayQueryParameters3D
		{
			From = entity.CameraForward.GlobalPosition,
			To = entity.CameraForward.GlobalPosition + entity.CameraForward.GlobalBasis.Z * Range,
			CollisionMask = 5u
		};
		Dictionary dictionary = directSpaceState.IntersectRay(parameters);
		if (dictionary.Count > 0)
		{
			hitPoint = (Vector3)dictionary[Constants.PositionKey];
			hitNormal = (Vector3)dictionary[Constants.NormalKey];
			return dictionary[Constants.ColliderKey].Obj as Node3D;
		}
		hitPoint = Vector3.Zero;
		hitNormal = Vector3.Zero;
		return null;
	}

	private void TriggerPrimaryAction()
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		OnPickaxeUsed?.Invoke();
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(125, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdPickaxeAction");
		}
		Entity.PlayerAnimationComponent.SetSwingingPickaxe(isSwinging: true);
		Job.Cancel(ref _swingJob);
		float num = 0.33f;
		num *= (CustomGameManager.GetGameSettings(CustomGameSettings.HighSpeedPickaxe, defaultValue: false) ? CustomGameManager.HighSpeedPickaxeCooldownMultiplier : 1f);
		_swingJob = WaitJob.Create(delegate
		{
			if (Entity.IsEntityValid() && Entity.PlayerAnimationComponent.IsValid())
			{
				Entity.PlayerAnimationComponent.SetSwingingPickaxe(isSwinging: false);
			}
		}, num);
		Node3D entity = GetEntity<Node3D>();
		SwingSound.Play(entity.GlobalPosition);
		Vector3 hitPoint;
		Vector3 hitNormal;
		Node3D node3D = RaycastForTarget(out hitPoint, out hitNormal);
		if (!node3D.IsValid())
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		byte materialId;
		bool flag4 = ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(hitPoint + hitNormal * 0.05f, -hitNormal * 0.05f, out materialId);
		if (node3D is IEntity entity2 && entity2.PickaxeHittableComponent.IsValid())
		{
			entity2.PickaxeHittableComponent.HitSound.Play(hitPoint);
			flag3 = !entity2.PickaxeHittableComponent.CanBreak;
			flag = true;
			entity2.PickaxeHittableComponent.TriggerHit(hitPoint, Entity);
			flag2 = entity2.PickaxeHittableComponent.SkipDecalOnHit;
			if (entity2.PickaxeHittableComponent.UseOverrideMaterial)
			{
				materialId = entity2.PickaxeHittableComponent.OverrideMaterial.MaterialId;
			}
		}
		MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		if (!flag)
		{
			materialForId.HitClip.Play(hitPoint);
		}
		bool flag5 = materialForId.HitsNeededToBreak <= 1;
		bool flag6 = materialForId.DestructibleByPickaxe;
		if (Helper.GetParentOfType<ProceduralCaveComponent>(node3D) == null || ProceduralCaveComponent.Instance == null || flag3)
		{
			flag6 = false;
		}
		if (!flag5 && IsCloseToDecal(hitPoint, materialForId.HitsNeededToBreak))
		{
			flag5 = true;
		}
		if (node3D is IEntity entity3 && GameplayTag.IsMatch(entity3.GameplayTagComponent) && !flag3)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				entity3.HitPointsComponent.RequestDamage(DamagePerHit, Entity.NetworkComponent);
			}
			if (!flag2)
			{
				SpawnDecal(hitPoint, -hitNormal, spawnParticles: true, materialId);
			}
		}
		else if (flag5 && flag6)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				float diggableRadius = DiggableRadius;
				diggableRadius *= CustomGameManager.GetGameSettings(CustomGameSettings.DiggingStrength, 1f);
				ExplosionManager.Instance.DoShovel(hitPoint, hitNormal, materialId, diggableRadius, spawnChunk: true);
			}
		}
		else if (!flag2)
		{
			if (flag4 && flag6)
			{
				SpawnDecal(hitPoint, -hitNormal, flag6, materialId);
			}
			else
			{
				SpawnHitParticles(hitPoint, hitNormal);
			}
		}
	}

	private float GetHoldDuration()
	{
		return HoldDuration * (CustomGameManager.GetGameSettings(CustomGameSettings.HighSpeedPickaxe, defaultValue: false) ? CustomGameManager.HighSpeedPickaxeCooldownMultiplier : 1f);
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || InputManager.IsCursorVisible || Entity.PlayerUnconsciousComponent.IsUnconscious || Entity.PlayerCatchComponent.IsCatching || CustomGameManager.GetGameSettings(CustomGameSettings.DisablePickaxe, defaultValue: false))
		{
			return;
		}
		if (Input.IsActionPressed(InputActions.UsePickaxe) || ForcePickaxeUse)
		{
			Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.PickaxeSlot);
			bool flag = !_wasRightClicking;
			_wasRightClicking = true;
			_isSwingingPickaxe.Value = true;
			float holdDuration = GetHoldDuration();
			if (_holdDuration < holdDuration)
			{
				if (flag)
				{
					TriggerPrimaryAction();
				}
				_holdDuration += (float)delta;
				PlayerHudController.Instance.PrimaryActionProgressBar.Value = _holdDuration / holdDuration;
				if (_holdDuration >= holdDuration)
				{
					TriggerPrimaryAction();
					_holdDuration -= holdDuration;
				}
			}
		}
		else if (_holdDuration > 0f)
		{
			float holdDuration2 = GetHoldDuration();
			_holdDuration += (float)delta;
			if (_holdDuration >= holdDuration2)
			{
				_wasRightClicking = false;
				_isSwingingPickaxe.Value = false;
				_holdDuration = 0f;
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsCloseToDecal, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "neededAmount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnParticles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "num", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnHitParticles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnDecal, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "spawnParticles", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerPrimaryAction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetHoldDuration, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsCloseToDecal && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<bool>(IsCloseToDecal(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		if (method == MethodName.SpawnParticles && args.Count == 3)
		{
			SpawnParticles(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<byte>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnHitParticles && args.Count == 2)
		{
			SpawnHitParticles(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnDecal && args.Count == 4)
		{
			SpawnDecal(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]), VariantUtils.ConvertTo<byte>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerPrimaryAction && args.Count == 0)
		{
			TriggerPrimaryAction();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetHoldDuration && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetHoldDuration());
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.IsCloseToDecal)
		{
			return true;
		}
		if (method == MethodName.SpawnParticles)
		{
			return true;
		}
		if (method == MethodName.SpawnHitParticles)
		{
			return true;
		}
		if (method == MethodName.SpawnDecal)
		{
			return true;
		}
		if (method == MethodName.TriggerPrimaryAction)
		{
			return true;
		}
		if (method == MethodName.GetHoldDuration)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.Range)
		{
			Range = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.GameplayTag)
		{
			GameplayTag = VariantUtils.ConvertTo<GameplayTagFilter>(in value);
			return true;
		}
		if (name == PropertyName.DamagePerHit)
		{
			DamagePerHit = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.DecalScene)
		{
			DecalScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DecalDuration)
		{
			DecalDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HitToDecalDistance)
		{
			HitToDecalDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DiggableRadius)
		{
			DiggableRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NumParticlesOnDecal)
		{
			NumParticlesOnDecal = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.NumParticlesOnDig)
		{
			NumParticlesOnDig = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			ParticleSystem = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.HitParticleScene)
		{
			HitParticleScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.HoldDuration)
		{
			HoldDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HitSound)
		{
			HitSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.SwingSound)
		{
			SwingSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ForcePickaxeUse)
		{
			ForcePickaxeUse = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastPriamryActionTicks)
		{
			_lastPriamryActionTicks = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName._holdDuration)
		{
			_holdDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._wasRightClicking)
		{
			_wasRightClicking = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsSwingingPickaxe)
		{
			value = VariantUtils.CreateFrom<bool>(IsSwingingPickaxe);
			return true;
		}
		if (name == PropertyName.Range)
		{
			value = VariantUtils.CreateFrom(in Range);
			return true;
		}
		if (name == PropertyName.GameplayTag)
		{
			value = VariantUtils.CreateFrom(in GameplayTag);
			return true;
		}
		if (name == PropertyName.DamagePerHit)
		{
			value = VariantUtils.CreateFrom(in DamagePerHit);
			return true;
		}
		if (name == PropertyName.DecalScene)
		{
			value = VariantUtils.CreateFrom(in DecalScene);
			return true;
		}
		if (name == PropertyName.DecalDuration)
		{
			value = VariantUtils.CreateFrom(in DecalDuration);
			return true;
		}
		if (name == PropertyName.HitToDecalDistance)
		{
			value = VariantUtils.CreateFrom(in HitToDecalDistance);
			return true;
		}
		if (name == PropertyName.DiggableRadius)
		{
			value = VariantUtils.CreateFrom(in DiggableRadius);
			return true;
		}
		if (name == PropertyName.NumParticlesOnDecal)
		{
			value = VariantUtils.CreateFrom(in NumParticlesOnDecal);
			return true;
		}
		if (name == PropertyName.NumParticlesOnDig)
		{
			value = VariantUtils.CreateFrom(in NumParticlesOnDig);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			value = VariantUtils.CreateFrom(in ParticleSystem);
			return true;
		}
		if (name == PropertyName.HitParticleScene)
		{
			value = VariantUtils.CreateFrom(in HitParticleScene);
			return true;
		}
		if (name == PropertyName.HoldDuration)
		{
			value = VariantUtils.CreateFrom(in HoldDuration);
			return true;
		}
		if (name == PropertyName.HitSound)
		{
			value = VariantUtils.CreateFrom(in HitSound);
			return true;
		}
		if (name == PropertyName.SwingSound)
		{
			value = VariantUtils.CreateFrom(in SwingSound);
			return true;
		}
		if (name == PropertyName.ForcePickaxeUse)
		{
			value = VariantUtils.CreateFrom(in ForcePickaxeUse);
			return true;
		}
		if (name == PropertyName._lastPriamryActionTicks)
		{
			value = VariantUtils.CreateFrom(in _lastPriamryActionTicks);
			return true;
		}
		if (name == PropertyName._holdDuration)
		{
			value = VariantUtils.CreateFrom(in _holdDuration);
			return true;
		}
		if (name == PropertyName._wasRightClicking)
		{
			value = VariantUtils.CreateFrom(in _wasRightClicking);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.Range, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GameplayTag, PropertyHint.ResourceType, "GameplayTagFilter", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DamagePerHit, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DecalScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DecalDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HitToDecalDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DiggableRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticlesOnDecal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticlesOnDig, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticleSystem, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitParticleScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HoldDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SwingSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ForcePickaxeUse, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsSwingingPickaxe, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastPriamryActionTicks, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._holdDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasRightClicking, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Range, Variant.From(in Range));
		info.AddProperty(PropertyName.GameplayTag, Variant.From(in GameplayTag));
		info.AddProperty(PropertyName.DamagePerHit, Variant.From(in DamagePerHit));
		info.AddProperty(PropertyName.DecalScene, Variant.From(in DecalScene));
		info.AddProperty(PropertyName.DecalDuration, Variant.From(in DecalDuration));
		info.AddProperty(PropertyName.HitToDecalDistance, Variant.From(in HitToDecalDistance));
		info.AddProperty(PropertyName.DiggableRadius, Variant.From(in DiggableRadius));
		info.AddProperty(PropertyName.NumParticlesOnDecal, Variant.From(in NumParticlesOnDecal));
		info.AddProperty(PropertyName.NumParticlesOnDig, Variant.From(in NumParticlesOnDig));
		info.AddProperty(PropertyName.ParticleSystem, Variant.From(in ParticleSystem));
		info.AddProperty(PropertyName.HitParticleScene, Variant.From(in HitParticleScene));
		info.AddProperty(PropertyName.HoldDuration, Variant.From(in HoldDuration));
		info.AddProperty(PropertyName.HitSound, Variant.From(in HitSound));
		info.AddProperty(PropertyName.SwingSound, Variant.From(in SwingSound));
		info.AddProperty(PropertyName.ForcePickaxeUse, Variant.From(in ForcePickaxeUse));
		info.AddProperty(PropertyName._lastPriamryActionTicks, Variant.From(in _lastPriamryActionTicks));
		info.AddProperty(PropertyName._holdDuration, Variant.From(in _holdDuration));
		info.AddProperty(PropertyName._wasRightClicking, Variant.From(in _wasRightClicking));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Range, out var value))
		{
			Range = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.GameplayTag, out var value2))
		{
			GameplayTag = value2.As<GameplayTagFilter>();
		}
		if (info.TryGetProperty(PropertyName.DamagePerHit, out var value3))
		{
			DamagePerHit = value3.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.DecalScene, out var value4))
		{
			DecalScene = value4.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DecalDuration, out var value5))
		{
			DecalDuration = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HitToDecalDistance, out var value6))
		{
			HitToDecalDistance = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DiggableRadius, out var value7))
		{
			DiggableRadius = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NumParticlesOnDecal, out var value8))
		{
			NumParticlesOnDecal = value8.As<int>();
		}
		if (info.TryGetProperty(PropertyName.NumParticlesOnDig, out var value9))
		{
			NumParticlesOnDig = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSystem, out var value10))
		{
			ParticleSystem = value10.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.HitParticleScene, out var value11))
		{
			HitParticleScene = value11.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.HoldDuration, out var value12))
		{
			HoldDuration = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HitSound, out var value13))
		{
			HitSound = value13.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.SwingSound, out var value14))
		{
			SwingSound = value14.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ForcePickaxeUse, out var value15))
		{
			ForcePickaxeUse = value15.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastPriamryActionTicks, out var value16))
		{
			_lastPriamryActionTicks = value16.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName._holdDuration, out var value17))
		{
			_holdDuration = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName._wasRightClicking, out var value18))
		{
			_wasRightClicking = value18.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerPickaxeComponent;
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
