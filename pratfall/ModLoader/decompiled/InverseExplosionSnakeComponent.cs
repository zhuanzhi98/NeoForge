using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InverseExplosionSnakeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InverseExplosionSnakeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName GenerateBranches = "GenerateBranches";

		public static readonly StringName GenerateBranch = "GenerateBranch";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Material = "Material";

		public static readonly StringName Branches = "Branches";

		public static readonly StringName UseCustomGameSettingsForMaterial = "UseCustomGameSettingsForMaterial";

		public static readonly StringName BranchLength = "BranchLength";

		public static readonly StringName BranchRadius = "BranchRadius";

		public static readonly StringName BranchSpawnStepLength = "BranchSpawnStepLength";

		public static readonly StringName BranchSpawnDelay = "BranchSpawnDelay";

		public static readonly StringName BranchRandomness = "BranchRandomness";

		public static readonly StringName GenerationDelay = "GenerationDelay";

		public static readonly StringName SpawnLights = "SpawnLights";

		public static readonly StringName LightPointScene = "LightPointScene";

		public static readonly StringName GrowLeafs = "GrowLeafs";

		public static readonly StringName LeafAmountRange = "LeafAmountRange";

		public static readonly StringName LeafMeshes = "LeafMeshes";

		public static readonly StringName LeafLerpDuration = "LeafLerpDuration";

		public static readonly StringName LeafScaleCurve = "LeafScaleCurve";

		public static readonly StringName LeafBaseScale = "LeafBaseScale";

		public static readonly StringName LeafRadiusPercent = "LeafRadiusPercent";

		public static readonly StringName _isActivated = "_isActivated";

		public static readonly StringName _isGenerating = "_isGenerating";

		public static readonly StringName _playerMonitor = "_playerMonitor";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int Branches = 3;

	[Export(PropertyHint.None, "")]
	public bool UseCustomGameSettingsForMaterial = true;

	[Export(PropertyHint.None, "")]
	public float BranchLength = 10f;

	[Export(PropertyHint.None, "")]
	public float BranchRadius = 0.5f;

	[Export(PropertyHint.None, "")]
	public float BranchSpawnStepLength = 1f;

	[Export(PropertyHint.None, "")]
	public float BranchSpawnDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float BranchRandomness = 0.4f;

	[Export(PropertyHint.None, "")]
	public float GenerationDelay = 1f;

	[Export(PropertyHint.None, "")]
	public bool SpawnLights;

	[Export(PropertyHint.None, "")]
	public PackedScene LightPointScene;

	[Export(PropertyHint.None, "")]
	public bool GrowLeafs = true;

	[Export(PropertyHint.None, "")]
	public Vector2I LeafAmountRange = new Vector2I(0, 3);

	[Export(PropertyHint.None, "")]
	public Mesh[] LeafMeshes;

	[Export(PropertyHint.None, "")]
	public float LeafLerpDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public Curve LeafScaleCurve;

	[Export(PropertyHint.None, "")]
	public float LeafBaseScale = 1f;

	[Export(PropertyHint.None, "")]
	public float LeafRadiusPercent = 0.7f;

	public Action OnBeforeSpawnBranches;

	private bool _isActivated;

	private bool _isGenerating;

	private List<(Mesh, Vector3, int)> _spawnedLeafs = new List<(Mesh, Vector3, int)>();

	private PlayerMonitorComponent _playerMonitor;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isActivated = true;
					Entity.NetworkComponent.CanChangeOwner = false;
				}
				Interactable.IsInteractable = false;
			}
		});
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (!_isActivated || _isGenerating)
		{
			return;
		}
		_isGenerating = true;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				GenerateBranches();
			}
		}, GenerationDelay);
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 127)
		{
			NetworkEvent<Vector3, Vector3, byte> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, Vector3, byte>>();
			GenerateBranch(networkEvent.Value1, networkEvent.Value2, networkEvent.Value3);
		}
	}

	private void GenerateBranches()
	{
		OnBeforeSpawnBranches?.Invoke();
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Pcg32 random = new Pcg32(0uL);
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			random = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(root.GlobalPosition.RoundToVector3I()));
		}
		for (int i = 0; i < Branches; i++)
		{
			Vector3 globalPosition = root.GlobalPosition;
			(globalPosition - ProceduralCaveComponent.Instance.VoxelField.WorldOffset).RoundToVector3I();
			Vector3 vector = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(globalPosition.X, globalPosition.Y, globalPosition.Z);
			if (vector.IsZeroApprox())
			{
				vector = Vector3.Up;
			}
			Node3D lightNode = null;
			if (SpawnLights)
			{
				lightNode = Network.ComponentManager.SpawnNetworkPrefab(LightPointScene).RootNode as Node3D;
				lightNode.GlobalPosition = globalPosition;
				(lightNode as IEntity).AudioPlayerComponent.TargetTrackIndex = i;
			}
			for (int j = 0; (float)j < BranchLength; j++)
			{
				Vector3 target = globalPosition;
				Vector3 branchNormal = vector;
				WaitJob.Create(delegate
				{
					if (Entity.IsEntityValid())
					{
						GenerateBranch(target, branchNormal, Material.MaterialId);
						Entity.NetworkComponent.SendEvent(127, new NetworkEvent<Vector3, Vector3, byte>(target, branchNormal, Material.MaterialId), NetworkMessageSendOption.Reliable, "Constants.EventIdGenerateBranch");
					}
				}, BranchSpawnDelay * (float)(j + 1));
				vector = (vector + RandomDirection(ref random) * BranchRandomness).Normalized();
				if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, globalPosition, globalPosition + vector * BranchSpawnStepLength, out var _, out var normal, out var _))
				{
					vector = vector.Bounce(normal);
				}
				globalPosition += vector * BranchSpawnStepLength;
				if (!SpawnLights)
				{
					continue;
				}
				Vector3 from = target;
				Vector3 to = globalPosition;
				WaitJob.Create(delegate
				{
					LerpJob.Create(delegate(LerpJob lerpJob, float p)
					{
						if (lightNode.IsValid())
						{
							lightNode.GlobalPosition = from.Lerp(to, p);
							lightNode.LookAtSafe(to, Vector3.Up);
						}
					}, delegate
					{
					}, BranchSpawnDelay);
				}, BranchSpawnDelay * (float)j);
			}
			if (!SpawnLights)
			{
				continue;
			}
			WaitJob.Create(delegate
			{
				if (lightNode.IsValid())
				{
					lightNode.QueueFree();
				}
			}, (BranchLength + 1f) * BranchSpawnDelay);
		}
		WaitJob.Create(delegate
		{
			if (root.IsValid())
			{
				root.QueueFree();
			}
		}, (BranchLength + 2f) * BranchSpawnDelay);
	}

	private void GenerateBranch(Vector3 pos, Vector3 normal, byte materialId)
	{
		MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, BranchRadius, materialForId, cut: false, null, isSetup: false, null, UseCustomGameSettingsForMaterial);
		if (GrowLeafs)
		{
			LeafGrowerHelper.GrowLeafs(pos, normal, LeafMeshes, LeafAmountRange, BranchRadius * LeafRadiusPercent, LeafLerpDuration, LeafScaleCurve, ref _spawnedLeafs, ref _playerMonitor, LeafBaseScale);
		}
	}

	private Vector3 RandomDirection(ref Pcg32 random)
	{
		Vector3 zero = Vector3.Zero;
		zero.X = random.Next(-1f, 1f);
		zero.Y = random.Next(-1f, 1f);
		zero.Z = random.Next(-1f, 1f);
		return zero.Normalized();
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
			new MethodInfo(MethodName.GenerateBranches, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GenerateBranch, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.GenerateBranches && args.Count == 0)
		{
			GenerateBranches();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateBranch && args.Count == 3)
		{
			GenerateBranch(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<byte>(in args[2]));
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
		if (method == MethodName.GenerateBranches)
		{
			return true;
		}
		if (method == MethodName.GenerateBranch)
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
		if (name == PropertyName.Interactable)
		{
			Interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.Branches)
		{
			Branches = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.UseCustomGameSettingsForMaterial)
		{
			UseCustomGameSettingsForMaterial = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.BranchSpawnStepLength)
		{
			BranchSpawnStepLength = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.GenerationDelay)
		{
			GenerationDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnLights)
		{
			SpawnLights = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LightPointScene)
		{
			LightPointScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.GrowLeafs)
		{
			GrowLeafs = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LeafAmountRange)
		{
			LeafAmountRange = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.LeafMeshes)
		{
			LeafMeshes = VariantUtils.ConvertToSystemArrayOfGodotObject<Mesh>(in value);
			return true;
		}
		if (name == PropertyName.LeafLerpDuration)
		{
			LeafLerpDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LeafScaleCurve)
		{
			LeafScaleCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.LeafBaseScale)
		{
			LeafBaseScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LeafRadiusPercent)
		{
			LeafRadiusPercent = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isActivated)
		{
			_isActivated = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isGenerating)
		{
			_isGenerating = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._playerMonitor)
		{
			_playerMonitor = VariantUtils.ConvertTo<PlayerMonitorComponent>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Interactable)
		{
			value = VariantUtils.CreateFrom(in Interactable);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.Branches)
		{
			value = VariantUtils.CreateFrom(in Branches);
			return true;
		}
		if (name == PropertyName.UseCustomGameSettingsForMaterial)
		{
			value = VariantUtils.CreateFrom(in UseCustomGameSettingsForMaterial);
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
		if (name == PropertyName.BranchSpawnStepLength)
		{
			value = VariantUtils.CreateFrom(in BranchSpawnStepLength);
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
		if (name == PropertyName.GenerationDelay)
		{
			value = VariantUtils.CreateFrom(in GenerationDelay);
			return true;
		}
		if (name == PropertyName.SpawnLights)
		{
			value = VariantUtils.CreateFrom(in SpawnLights);
			return true;
		}
		if (name == PropertyName.LightPointScene)
		{
			value = VariantUtils.CreateFrom(in LightPointScene);
			return true;
		}
		if (name == PropertyName.GrowLeafs)
		{
			value = VariantUtils.CreateFrom(in GrowLeafs);
			return true;
		}
		if (name == PropertyName.LeafAmountRange)
		{
			value = VariantUtils.CreateFrom(in LeafAmountRange);
			return true;
		}
		if (name == PropertyName.LeafMeshes)
		{
			GodotObject[] leafMeshes = LeafMeshes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(leafMeshes);
			return true;
		}
		if (name == PropertyName.LeafLerpDuration)
		{
			value = VariantUtils.CreateFrom(in LeafLerpDuration);
			return true;
		}
		if (name == PropertyName.LeafScaleCurve)
		{
			value = VariantUtils.CreateFrom(in LeafScaleCurve);
			return true;
		}
		if (name == PropertyName.LeafBaseScale)
		{
			value = VariantUtils.CreateFrom(in LeafBaseScale);
			return true;
		}
		if (name == PropertyName.LeafRadiusPercent)
		{
			value = VariantUtils.CreateFrom(in LeafRadiusPercent);
			return true;
		}
		if (name == PropertyName._isActivated)
		{
			value = VariantUtils.CreateFrom(in _isActivated);
			return true;
		}
		if (name == PropertyName._isGenerating)
		{
			value = VariantUtils.CreateFrom(in _isGenerating);
			return true;
		}
		if (name == PropertyName._playerMonitor)
		{
			value = VariantUtils.CreateFrom(in _playerMonitor);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Branches, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UseCustomGameSettingsForMaterial, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchLength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchSpawnStepLength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchSpawnDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BranchRandomness, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GenerationDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SpawnLights, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightPointScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.GrowLeafs, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.LeafAmountRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.LeafMeshes, PropertyHint.TypeString, "24/17:Mesh", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LeafLerpDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeafScaleCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LeafBaseScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LeafRadiusPercent, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isActivated, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isGenerating, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._playerMonitor, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.Branches, Variant.From(in Branches));
		info.AddProperty(PropertyName.UseCustomGameSettingsForMaterial, Variant.From(in UseCustomGameSettingsForMaterial));
		info.AddProperty(PropertyName.BranchLength, Variant.From(in BranchLength));
		info.AddProperty(PropertyName.BranchRadius, Variant.From(in BranchRadius));
		info.AddProperty(PropertyName.BranchSpawnStepLength, Variant.From(in BranchSpawnStepLength));
		info.AddProperty(PropertyName.BranchSpawnDelay, Variant.From(in BranchSpawnDelay));
		info.AddProperty(PropertyName.BranchRandomness, Variant.From(in BranchRandomness));
		info.AddProperty(PropertyName.GenerationDelay, Variant.From(in GenerationDelay));
		info.AddProperty(PropertyName.SpawnLights, Variant.From(in SpawnLights));
		info.AddProperty(PropertyName.LightPointScene, Variant.From(in LightPointScene));
		info.AddProperty(PropertyName.GrowLeafs, Variant.From(in GrowLeafs));
		info.AddProperty(PropertyName.LeafAmountRange, Variant.From(in LeafAmountRange));
		StringName leafMeshes = PropertyName.LeafMeshes;
		GodotObject[] leafMeshes2 = LeafMeshes;
		info.AddProperty(leafMeshes, Variant.CreateFrom(leafMeshes2));
		info.AddProperty(PropertyName.LeafLerpDuration, Variant.From(in LeafLerpDuration));
		info.AddProperty(PropertyName.LeafScaleCurve, Variant.From(in LeafScaleCurve));
		info.AddProperty(PropertyName.LeafBaseScale, Variant.From(in LeafBaseScale));
		info.AddProperty(PropertyName.LeafRadiusPercent, Variant.From(in LeafRadiusPercent));
		info.AddProperty(PropertyName._isActivated, Variant.From(in _isActivated));
		info.AddProperty(PropertyName._isGenerating, Variant.From(in _isGenerating));
		info.AddProperty(PropertyName._playerMonitor, Variant.From(in _playerMonitor));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value2))
		{
			Material = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.Branches, out var value3))
		{
			Branches = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.UseCustomGameSettingsForMaterial, out var value4))
		{
			UseCustomGameSettingsForMaterial = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BranchLength, out var value5))
		{
			BranchLength = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchRadius, out var value6))
		{
			BranchRadius = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchSpawnStepLength, out var value7))
		{
			BranchSpawnStepLength = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchSpawnDelay, out var value8))
		{
			BranchSpawnDelay = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BranchRandomness, out var value9))
		{
			BranchRandomness = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GenerationDelay, out var value10))
		{
			GenerationDelay = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnLights, out var value11))
		{
			SpawnLights = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LightPointScene, out var value12))
		{
			LightPointScene = value12.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.GrowLeafs, out var value13))
		{
			GrowLeafs = value13.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LeafAmountRange, out var value14))
		{
			LeafAmountRange = value14.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.LeafMeshes, out var value15))
		{
			LeafMeshes = value15.AsGodotObjectArray<Mesh>();
		}
		if (info.TryGetProperty(PropertyName.LeafLerpDuration, out var value16))
		{
			LeafLerpDuration = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LeafScaleCurve, out var value17))
		{
			LeafScaleCurve = value17.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.LeafBaseScale, out var value18))
		{
			LeafBaseScale = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LeafRadiusPercent, out var value19))
		{
			LeafRadiusPercent = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isActivated, out var value20))
		{
			_isActivated = value20.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isGenerating, out var value21))
		{
			_isGenerating = value21.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._playerMonitor, out var value22))
		{
			_playerMonitor = value22.As<PlayerMonitorComponent>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InverseExplosionSnakeComponent;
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
