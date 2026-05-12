using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/DiggingMineComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class DiggingMineComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnBodyEntered = "OnBodyEntered";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName TriggerBranch = "TriggerBranch";

		public static readonly StringName GenerateBranch = "GenerateBranch";

		public static readonly StringName SpawnBubble = "SpawnBubble";

		public static readonly StringName SpawnRandomParticle = "SpawnRandomParticle";

		public static readonly StringName GetBiomeMaterialAt = "GetBiomeMaterialAt";

		public static readonly StringName RandomDirection = "RandomDirection";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName BounceFromWalls = "BounceFromWalls";

		public static readonly StringName DisableVisualsOnTrigger = "DisableVisualsOnTrigger";

		public static readonly StringName TriggerOnDeath = "TriggerOnDeath";

		public static readonly StringName StartDirIsNormal = "StartDirIsNormal";

		public static readonly StringName StartDirModifier = "StartDirModifier";

		public static readonly StringName StartDirMultiplier = "StartDirMultiplier";

		public static readonly StringName DetonateOnVoxelChange = "DetonateOnVoxelChange";

		public static readonly StringName BranchLength = "BranchLength";

		public static readonly StringName BranchRadius = "BranchRadius";

		public static readonly StringName BranchSpawnDelay = "BranchSpawnDelay";

		public static readonly StringName BranchRandomness = "BranchRandomness";

		public static readonly StringName TriggerDelay = "TriggerDelay";

		public static readonly StringName DirectionModifier = "DirectionModifier";

		public static readonly StringName HorizontalAdjust = "HorizontalAdjust";

		public static readonly StringName Cut = "Cut";

		public static readonly StringName BranchMaterial = "BranchMaterial";

		public static readonly StringName SetMaterialAround = "SetMaterialAround";

		public static readonly StringName SetMaterialAroundRadius = "SetMaterialAroundRadius";

		public static readonly StringName LightPointScene = "LightPointScene";

		public static readonly StringName BreakAudio = "BreakAudio";

		public static readonly StringName TriggerAudio = "TriggerAudio";

		public static readonly StringName BubbleScene = "BubbleScene";

		public static readonly StringName BubbleSceneIsSelf = "BubbleSceneIsSelf";

		public static readonly StringName BubbleChance = "BubbleChance";

		public static readonly StringName UseGroundMaterialForFirstVoxel = "UseGroundMaterialForFirstVoxel";

		public static readonly StringName GroundMaterialToUseOnFirstVoxel = "GroundMaterialToUseOnFirstVoxel";

		public static readonly StringName ParticlesOnTrigger = "ParticlesOnTrigger";

		public static readonly StringName DynamicParticles = "DynamicParticles";

		public static readonly StringName DiggingPlayer = "DiggingPlayer";

		public static readonly StringName _currentDensity = "_currentDensity";

		public static readonly StringName _isActivated = "_isActivated";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public bool BounceFromWalls;

	[Export(PropertyHint.None, "")]
	public bool DisableVisualsOnTrigger = true;

	[Export(PropertyHint.None, "")]
	public bool TriggerOnDeath;

	[Export(PropertyHint.None, "")]
	public bool StartDirIsNormal;

	[Export(PropertyHint.None, "")]
	public Vector3 StartDirModifier = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public float StartDirMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public bool DetonateOnVoxelChange;

	[Export(PropertyHint.None, "")]
	public float BranchLength = 10f;

	[Export(PropertyHint.None, "")]
	public float BranchRadius = 0.5f;

	[Export(PropertyHint.None, "")]
	public float BranchSpawnDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float BranchRandomness = 0.4f;

	[Export(PropertyHint.None, "")]
	public float TriggerDelay = -1f;

	[Export(PropertyHint.None, "")]
	public Vector3 DirectionModifier = new Vector3(0f, -0.2f, 0f);

	[Export(PropertyHint.None, "")]
	public float HorizontalAdjust = -1f;

	[Export(PropertyHint.None, "")]
	public bool Cut = true;

	[Export(PropertyHint.None, "")]
	public MaterialConfig BranchMaterial;

	[Export(PropertyHint.None, "")]
	public bool SetMaterialAround;

	[Export(PropertyHint.None, "")]
	public float SetMaterialAroundRadius;

	[Export(PropertyHint.None, "")]
	public PackedScene LightPointScene;

	[Export(PropertyHint.None, "")]
	public AudioClip BreakAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip TriggerAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene BubbleScene;

	[Export(PropertyHint.None, "")]
	public bool BubbleSceneIsSelf;

	[Export(PropertyHint.None, "")]
	public float BubbleChance = -1f;

	[Export(PropertyHint.None, "")]
	public bool UseGroundMaterialForFirstVoxel;

	[Export(PropertyHint.None, "")]
	public MaterialConfig GroundMaterialToUseOnFirstVoxel;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesOnTrigger;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem DynamicParticles;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D DiggingPlayer;

	private float _currentDensity;

	private bool _isActivated;

	private Pcg32 _random;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			Node3D entity = GetEntity<Node3D>();
			_random = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(entity.GlobalPosition.RoundToVector3I()));
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (Trigger.IsValid())
		{
			Trigger.BodyEntered += OnBodyEntered;
		}
		if (TriggerOnDeath)
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
			{
				_isActivated = true;
				TriggerBranch();
			});
		}
		if (DetonateOnVoxelChange)
		{
			Vector3I vector3I = GetEntity<Node3D>().GlobalPosition.RoundToVector3I();
			ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(vector3I, 1, OnVoxelChanged);
			_currentDensity = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(vector3I).density;
		}
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is RigidBody3D { Freeze: false } && !_isActivated)
		{
			_isActivated = true;
			TriggerBranch();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (DetonateOnVoxelChange)
		{
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
	}

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		if (value.density > 0f && value.density > _currentDensity && !_isActivated)
		{
			_isActivated = true;
			TriggerBranch();
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			NetworkEvent<Vector3, Vector3, int> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, Vector3, int>>();
			GenerateBranch(networkEvent.Value1, networkEvent.Value2, networkEvent.Value3);
			GetEntity<Node3D>().Visible = false;
		}
	}

	private void TriggerBranch()
	{
		if (TriggerDelay <= 0f)
		{
			GenerateBranch();
			return;
		}
		if (Entity.LightBlinkComponent.IsValid())
		{
			Entity.LightBlinkComponent.StartBlinking();
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				if (Entity.LightBlinkComponent.IsValid())
				{
					Entity.LightBlinkComponent.StopBlinking();
				}
				GenerateBranch();
			}
		}, TriggerDelay);
	}

	private void GenerateBranch()
	{
		Node3D root = GetEntity<Node3D>();
		if (ParticlesOnTrigger.IsValid())
		{
			ParticlesOnTrigger.Reparent(root.GetParent());
			ParticlesOnTrigger.Emitting = true;
			WaitJob.Create(delegate
			{
				if (ParticlesOnTrigger.IsValid())
				{
					ParticlesOnTrigger.QueueFree();
				}
			}, 1.0);
		}
		if (DisableVisualsOnTrigger)
		{
			root.Visible = false;
		}
		TriggerAudio.Play(root.GlobalPosition);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Vector3 globalPosition = root.GlobalPosition;
		(globalPosition - ProceduralCaveComponent.Instance.VoxelField.WorldOffset).RoundToVector3I();
		Vector3 vector = RandomDirection();
		if (StartDirIsNormal)
		{
			vector = -root.GlobalBasis.Y * StartDirMultiplier;
		}
		if (!StartDirModifier.IsZeroApprox())
		{
			vector = (vector + StartDirModifier).Normalized();
		}
		Node3D lightNode = null;
		lightNode = Network.ComponentManager.SpawnNetworkPrefab(LightPointScene).RootNode as Node3D;
		lightNode.GlobalPosition = globalPosition;
		for (int num = 0; (float)num < BranchLength; num++)
		{
			int index = num;
			vector += RandomDirection() * BranchRandomness;
			if (BounceFromWalls && PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, globalPosition, globalPosition + vector, out var _, out var normal, out var _))
			{
				vector = vector.Bounce(normal);
			}
			vector = (vector + DirectionModifier).Normalized();
			if (HorizontalAdjust > 0f)
			{
				vector.Y *= HorizontalAdjust;
				vector = vector.Normalized();
			}
			Vector3 target = globalPosition;
			Vector3 branchNormal = vector;
			WaitJob.Create(delegate
			{
				if (Entity.IsEntityValid())
				{
					GenerateBranch(target, branchNormal, index);
					Entity.NetworkComponent.SendEvent(113, new NetworkEvent<Vector3, Vector3, int>(target, branchNormal, index), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
				}
			}, BranchSpawnDelay * (float)(num + 1));
			globalPosition += vector;
			Vector3 from = target;
			Vector3 to = globalPosition;
			WaitJob.Create(delegate
			{
				LerpJob.Create(delegate(LerpJob j2, float p)
				{
					if (lightNode.IsValid())
					{
						lightNode.GlobalPosition = from.Lerp(to, p);
						if (!DisableVisualsOnTrigger && root.IsValid())
						{
							root.GlobalPosition = lightNode.GlobalPosition;
							Vector3 up = (from - to).Normalized();
							root.LookAtSafe(root.GlobalPosition - up.Cross(root.GlobalBasis.X).Normalized(), up);
						}
					}
				}, delegate
				{
				}, BranchSpawnDelay);
			}, BranchSpawnDelay * (float)num);
		}
		WaitJob.Create(delegate
		{
			if (lightNode.IsValid())
			{
				lightNode.QueueFree();
			}
			if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
			{
				GetEntity<Node3D>().QueueFree();
			}
		}, (BranchLength + 1f) * BranchSpawnDelay);
	}

	private void SpawnBubble(Vector3 pos, Vector3 normal, float radius)
	{
		float angle = _random.Next(0, 360);
		Vector3 vector = new Basis(normal, angle) * normal.Cross(Vector3.Up).Normalized() * radius;
		Vector3 euler = default(Transform3D).LookingAtSafe(vector + normal, vector).Basis.GetEuler(EulerOrder.Yxz);
		euler.X = Mathf.RadToDeg(euler.X);
		euler.Y = Mathf.RadToDeg(euler.Y);
		euler.Z = Mathf.RadToDeg(euler.Z);
		PackedScene scene = BubbleScene;
		if (BubbleSceneIsSelf)
		{
			NetworkPrefabsConfigItem prefab = Network.PrefabManager.GetPrefab(Entity.NetworkComponent.PrefabIndex);
			if (prefab.IsValid())
			{
				scene = prefab.Prefab;
			}
		}
		ProceduralCaveComponent.Instance.SpawnProceduralEntity(pos + vector, networked: true, scene, euler);
	}

	private void GenerateBranch(Vector3 pos, Vector3 normal, int index)
	{
		if (Entity.NetworkComponent.HasAuthority() && BubbleChance > 0f)
		{
			ulong positionSeed = ProceduralCaveComponent.Instance.GetPositionSeed(pos.RoundToVector3I());
			if ((float)new Pcg32(positionSeed).Next(0, 100) < BubbleChance)
			{
				SpawnBubble(pos, normal, BranchRadius + 0.2f);
			}
		}
		if (DiggingPlayer.IsValid() && !DiggingPlayer.IsPlaying())
		{
			DiggingPlayer.Play();
		}
		BreakAudio.Play(pos);
		MaterialConfig material = BranchMaterial;
		if (UseGroundMaterialForFirstVoxel && index <= 2 && ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).materialId == GroundMaterialToUseOnFirstVoxel.MaterialId)
		{
			material = GroundMaterialToUseOnFirstVoxel;
		}
		if (DynamicParticles.IsValid() && Player.LocalPlayer.IsValid() && Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition().DistanceSquaredTo(pos) < 20f)
		{
			SpawnRandomParticle(pos);
		}
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, BranchRadius, material, Cut);
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(pos, BranchRadius + 1f);
		if (SetMaterialAround)
		{
			ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, SetMaterialAroundRadius, material);
		}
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

	private Vector3 RandomDirection()
	{
		Vector3 zero = Vector3.Zero;
		zero.X = _random.Next(-1f, 1f);
		zero.Y = _random.Next(-1f, 1f);
		zero.Z = _random.Next(-1f, 1f);
		return zero.Normalized();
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnBodyEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerBranch, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GenerateBranch, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnBubble, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GenerateBranch, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnRandomParticle, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetBiomeMaterialAt, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RandomDirection, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnBodyEntered && args.Count == 1)
		{
			OnBodyEntered(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerBranch && args.Count == 0)
		{
			TriggerBranch();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateBranch && args.Count == 0)
		{
			GenerateBranch();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnBubble && args.Count == 3)
		{
			SpawnBubble(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateBranch && args.Count == 3)
		{
			GenerateBranch(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<int>(in args[2]));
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
		if (method == MethodName.RandomDirection && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(RandomDirection());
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
		if (method == MethodName.OnBodyEntered)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.TriggerBranch)
		{
			return true;
		}
		if (method == MethodName.GenerateBranch)
		{
			return true;
		}
		if (method == MethodName.SpawnBubble)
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
		if (method == MethodName.RandomDirection)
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
		if (name == PropertyName.Trigger)
		{
			Trigger = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.BounceFromWalls)
		{
			BounceFromWalls = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DisableVisualsOnTrigger)
		{
			DisableVisualsOnTrigger = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.TriggerOnDeath)
		{
			TriggerOnDeath = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.StartDirIsNormal)
		{
			StartDirIsNormal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.StartDirModifier)
		{
			StartDirModifier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.StartDirMultiplier)
		{
			StartDirMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DetonateOnVoxelChange)
		{
			DetonateOnVoxelChange = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BranchLength)
		{
			BranchLength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BranchRadius)
		{
			BranchRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BranchSpawnDelay)
		{
			BranchSpawnDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BranchRandomness)
		{
			BranchRandomness = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.TriggerDelay)
		{
			TriggerDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DirectionModifier)
		{
			DirectionModifier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.HorizontalAdjust)
		{
			HorizontalAdjust = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Cut)
		{
			Cut = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BranchMaterial)
		{
			BranchMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.SetMaterialAround)
		{
			SetMaterialAround = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SetMaterialAroundRadius)
		{
			SetMaterialAroundRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightPointScene)
		{
			LightPointScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.BreakAudio)
		{
			BreakAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.TriggerAudio)
		{
			TriggerAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.BubbleScene)
		{
			BubbleScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.BubbleSceneIsSelf)
		{
			BubbleSceneIsSelf = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BubbleChance)
		{
			BubbleChance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.UseGroundMaterialForFirstVoxel)
		{
			UseGroundMaterialForFirstVoxel = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.GroundMaterialToUseOnFirstVoxel)
		{
			GroundMaterialToUseOnFirstVoxel = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.ParticlesOnTrigger)
		{
			ParticlesOnTrigger = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DynamicParticles)
		{
			DynamicParticles = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.DiggingPlayer)
		{
			DiggingPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName._currentDensity)
		{
			_currentDensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isActivated)
		{
			_isActivated = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Trigger)
		{
			value = VariantUtils.CreateFrom(in Trigger);
			return true;
		}
		if (name == PropertyName.BounceFromWalls)
		{
			value = VariantUtils.CreateFrom(in BounceFromWalls);
			return true;
		}
		if (name == PropertyName.DisableVisualsOnTrigger)
		{
			value = VariantUtils.CreateFrom(in DisableVisualsOnTrigger);
			return true;
		}
		if (name == PropertyName.TriggerOnDeath)
		{
			value = VariantUtils.CreateFrom(in TriggerOnDeath);
			return true;
		}
		if (name == PropertyName.StartDirIsNormal)
		{
			value = VariantUtils.CreateFrom(in StartDirIsNormal);
			return true;
		}
		if (name == PropertyName.StartDirModifier)
		{
			value = VariantUtils.CreateFrom(in StartDirModifier);
			return true;
		}
		if (name == PropertyName.StartDirMultiplier)
		{
			value = VariantUtils.CreateFrom(in StartDirMultiplier);
			return true;
		}
		if (name == PropertyName.DetonateOnVoxelChange)
		{
			value = VariantUtils.CreateFrom(in DetonateOnVoxelChange);
			return true;
		}
		if (name == PropertyName.BranchLength)
		{
			value = VariantUtils.CreateFrom(in BranchLength);
			return true;
		}
		if (name == PropertyName.BranchRadius)
		{
			value = VariantUtils.CreateFrom(in BranchRadius);
			return true;
		}
		if (name == PropertyName.BranchSpawnDelay)
		{
			value = VariantUtils.CreateFrom(in BranchSpawnDelay);
			return true;
		}
		if (name == PropertyName.BranchRandomness)
		{
			value = VariantUtils.CreateFrom(in BranchRandomness);
			return true;
		}
		if (name == PropertyName.TriggerDelay)
		{
			value = VariantUtils.CreateFrom(in TriggerDelay);
			return true;
		}
		if (name == PropertyName.DirectionModifier)
		{
			value = VariantUtils.CreateFrom(in DirectionModifier);
			return true;
		}
		if (name == PropertyName.HorizontalAdjust)
		{
			value = VariantUtils.CreateFrom(in HorizontalAdjust);
			return true;
		}
		if (name == PropertyName.Cut)
		{
			value = VariantUtils.CreateFrom(in Cut);
			return true;
		}
		if (name == PropertyName.BranchMaterial)
		{
			value = VariantUtils.CreateFrom(in BranchMaterial);
			return true;
		}
		if (name == PropertyName.SetMaterialAround)
		{
			value = VariantUtils.CreateFrom(in SetMaterialAround);
			return true;
		}
		if (name == PropertyName.SetMaterialAroundRadius)
		{
			value = VariantUtils.CreateFrom(in SetMaterialAroundRadius);
			return true;
		}
		if (name == PropertyName.LightPointScene)
		{
			value = VariantUtils.CreateFrom(in LightPointScene);
			return true;
		}
		if (name == PropertyName.BreakAudio)
		{
			value = VariantUtils.CreateFrom(in BreakAudio);
			return true;
		}
		if (name == PropertyName.TriggerAudio)
		{
			value = VariantUtils.CreateFrom(in TriggerAudio);
			return true;
		}
		if (name == PropertyName.BubbleScene)
		{
			value = VariantUtils.CreateFrom(in BubbleScene);
			return true;
		}
		if (name == PropertyName.BubbleSceneIsSelf)
		{
			value = VariantUtils.CreateFrom(in BubbleSceneIsSelf);
			return true;
		}
		if (name == PropertyName.BubbleChance)
		{
			value = VariantUtils.CreateFrom(in BubbleChance);
			return true;
		}
		if (name == PropertyName.UseGroundMaterialForFirstVoxel)
		{
			value = VariantUtils.CreateFrom(in UseGroundMaterialForFirstVoxel);
			return true;
		}
		if (name == PropertyName.GroundMaterialToUseOnFirstVoxel)
		{
			value = VariantUtils.CreateFrom(in GroundMaterialToUseOnFirstVoxel);
			return true;
		}
		if (name == PropertyName.ParticlesOnTrigger)
		{
			value = VariantUtils.CreateFrom(in ParticlesOnTrigger);
			return true;
		}
		if (name == PropertyName.DynamicParticles)
		{
			value = VariantUtils.CreateFrom(in DynamicParticles);
			return true;
		}
		if (name == PropertyName.DiggingPlayer)
		{
			value = VariantUtils.CreateFrom(in DiggingPlayer);
			return true;
		}
		if (name == PropertyName._currentDensity)
		{
			value = VariantUtils.CreateFrom(in _currentDensity);
			return true;
		}
		if (name == PropertyName._isActivated)
		{
			value = VariantUtils.CreateFrom(in _isActivated);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Trigger, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.BounceFromWalls, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DisableVisualsOnTrigger, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.TriggerOnDeath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.StartDirIsNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.StartDirModifier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.StartDirMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DetonateOnVoxelChange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchLength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchSpawnDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchRandomness, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TriggerDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.DirectionModifier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HorizontalAdjust, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Cut, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BranchMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SetMaterialAround, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SetMaterialAroundRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightPointScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BreakAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TriggerAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BubbleScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.BubbleSceneIsSelf, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BubbleChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UseGroundMaterialForFirstVoxel, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GroundMaterialToUseOnFirstVoxel, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticlesOnTrigger, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DynamicParticles, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DiggingPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDensity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isActivated, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Trigger, Variant.From(in Trigger));
		info.AddProperty(PropertyName.BounceFromWalls, Variant.From(in BounceFromWalls));
		info.AddProperty(PropertyName.DisableVisualsOnTrigger, Variant.From(in DisableVisualsOnTrigger));
		info.AddProperty(PropertyName.TriggerOnDeath, Variant.From(in TriggerOnDeath));
		info.AddProperty(PropertyName.StartDirIsNormal, Variant.From(in StartDirIsNormal));
		info.AddProperty(PropertyName.StartDirModifier, Variant.From(in StartDirModifier));
		info.AddProperty(PropertyName.StartDirMultiplier, Variant.From(in StartDirMultiplier));
		info.AddProperty(PropertyName.DetonateOnVoxelChange, Variant.From(in DetonateOnVoxelChange));
		info.AddProperty(PropertyName.BranchLength, Variant.From(in BranchLength));
		info.AddProperty(PropertyName.BranchRadius, Variant.From(in BranchRadius));
		info.AddProperty(PropertyName.BranchSpawnDelay, Variant.From(in BranchSpawnDelay));
		info.AddProperty(PropertyName.BranchRandomness, Variant.From(in BranchRandomness));
		info.AddProperty(PropertyName.TriggerDelay, Variant.From(in TriggerDelay));
		info.AddProperty(PropertyName.DirectionModifier, Variant.From(in DirectionModifier));
		info.AddProperty(PropertyName.HorizontalAdjust, Variant.From(in HorizontalAdjust));
		info.AddProperty(PropertyName.Cut, Variant.From(in Cut));
		info.AddProperty(PropertyName.BranchMaterial, Variant.From(in BranchMaterial));
		info.AddProperty(PropertyName.SetMaterialAround, Variant.From(in SetMaterialAround));
		info.AddProperty(PropertyName.SetMaterialAroundRadius, Variant.From(in SetMaterialAroundRadius));
		info.AddProperty(PropertyName.LightPointScene, Variant.From(in LightPointScene));
		info.AddProperty(PropertyName.BreakAudio, Variant.From(in BreakAudio));
		info.AddProperty(PropertyName.TriggerAudio, Variant.From(in TriggerAudio));
		info.AddProperty(PropertyName.BubbleScene, Variant.From(in BubbleScene));
		info.AddProperty(PropertyName.BubbleSceneIsSelf, Variant.From(in BubbleSceneIsSelf));
		info.AddProperty(PropertyName.BubbleChance, Variant.From(in BubbleChance));
		info.AddProperty(PropertyName.UseGroundMaterialForFirstVoxel, Variant.From(in UseGroundMaterialForFirstVoxel));
		info.AddProperty(PropertyName.GroundMaterialToUseOnFirstVoxel, Variant.From(in GroundMaterialToUseOnFirstVoxel));
		info.AddProperty(PropertyName.ParticlesOnTrigger, Variant.From(in ParticlesOnTrigger));
		info.AddProperty(PropertyName.DynamicParticles, Variant.From(in DynamicParticles));
		info.AddProperty(PropertyName.DiggingPlayer, Variant.From(in DiggingPlayer));
		info.AddProperty(PropertyName._currentDensity, Variant.From(in _currentDensity));
		info.AddProperty(PropertyName._isActivated, Variant.From(in _isActivated));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Trigger, out var value))
		{
			Trigger = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.BounceFromWalls, out var value2))
		{
			BounceFromWalls = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DisableVisualsOnTrigger, out var value3))
		{
			DisableVisualsOnTrigger = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.TriggerOnDeath, out var value4))
		{
			TriggerOnDeath = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.StartDirIsNormal, out var value5))
		{
			StartDirIsNormal = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.StartDirModifier, out var value6))
		{
			StartDirModifier = value6.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.StartDirMultiplier, out var value7))
		{
			StartDirMultiplier = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DetonateOnVoxelChange, out var value8))
		{
			DetonateOnVoxelChange = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BranchLength, out var value9))
		{
			BranchLength = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchRadius, out var value10))
		{
			BranchRadius = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchSpawnDelay, out var value11))
		{
			BranchSpawnDelay = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchRandomness, out var value12))
		{
			BranchRandomness = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.TriggerDelay, out var value13))
		{
			TriggerDelay = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DirectionModifier, out var value14))
		{
			DirectionModifier = value14.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.HorizontalAdjust, out var value15))
		{
			HorizontalAdjust = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Cut, out var value16))
		{
			Cut = value16.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BranchMaterial, out var value17))
		{
			BranchMaterial = value17.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.SetMaterialAround, out var value18))
		{
			SetMaterialAround = value18.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SetMaterialAroundRadius, out var value19))
		{
			SetMaterialAroundRadius = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightPointScene, out var value20))
		{
			LightPointScene = value20.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.BreakAudio, out var value21))
		{
			BreakAudio = value21.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.TriggerAudio, out var value22))
		{
			TriggerAudio = value22.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.BubbleScene, out var value23))
		{
			BubbleScene = value23.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.BubbleSceneIsSelf, out var value24))
		{
			BubbleSceneIsSelf = value24.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BubbleChance, out var value25))
		{
			BubbleChance = value25.As<float>();
		}
		if (info.TryGetProperty(PropertyName.UseGroundMaterialForFirstVoxel, out var value26))
		{
			UseGroundMaterialForFirstVoxel = value26.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.GroundMaterialToUseOnFirstVoxel, out var value27))
		{
			GroundMaterialToUseOnFirstVoxel = value27.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.ParticlesOnTrigger, out var value28))
		{
			ParticlesOnTrigger = value28.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DynamicParticles, out var value29))
		{
			DynamicParticles = value29.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.DiggingPlayer, out var value30))
		{
			DiggingPlayer = value30.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName._currentDensity, out var value31))
		{
			_currentDensity = value31.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isActivated, out var value32))
		{
			_isActivated = value32.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DiggingMineComponent;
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
