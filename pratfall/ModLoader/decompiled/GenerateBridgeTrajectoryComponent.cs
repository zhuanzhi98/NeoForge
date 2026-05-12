using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/GenerateBridgeTrajectoryComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GenerateBridgeTrajectoryComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName GenerateBridge = "GenerateBridge";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Material = "Material";

		public static readonly StringName BridgeRadius = "BridgeRadius";

		public static readonly StringName Velocity = "Velocity";

		public static readonly StringName MinTravelDistance = "MinTravelDistance";

		public static readonly StringName MaxTravelDistance = "MaxTravelDistance";

		public static readonly StringName MaxDuration = "MaxDuration";

		public static readonly StringName SpawnDelay = "SpawnDelay";

		public static readonly StringName StartGrowDelay = "StartGrowDelay";

		public static readonly StringName GrowYOffset = "GrowYOffset";

		public static readonly StringName LightPointScene = "LightPointScene";

		public static readonly StringName MinDistanceToStart = "MinDistanceToStart";

		public static readonly StringName LeafAmountRange = "LeafAmountRange";

		public static readonly StringName LeafMeshes = "LeafMeshes";

		public static readonly StringName LeafLerpDuration = "LeafLerpDuration";

		public static readonly StringName LeafScaleCurve = "LeafScaleCurve";

		public static readonly StringName LeafBaseScale = "LeafBaseScale";

		public static readonly StringName LeafRadiusPercent = "LeafRadiusPercent";

		public static readonly StringName _trailMesh = "_trailMesh";

		public static readonly StringName _immediateMesh = "_immediateMesh";

		public static readonly StringName _lastPosition = "_lastPosition";

		public static readonly StringName _currentTravelDistance = "_currentTravelDistance";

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
	public float BridgeRadius = 1f;

	[Export(PropertyHint.None, "")]
	public float Velocity = 10f;

	[Export(PropertyHint.None, "")]
	public float MinTravelDistance = 1f;

	[Export(PropertyHint.None, "")]
	public float MaxTravelDistance = 20f;

	[Export(PropertyHint.None, "")]
	public float MaxDuration = 6f;

	[Export(PropertyHint.None, "")]
	public float SpawnDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float StartGrowDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float GrowYOffset;

	[Export(PropertyHint.None, "")]
	public PackedScene LightPointScene;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToStart = 1f;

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

	private MeshInstance3D _trailMesh;

	private ImmediateMesh _immediateMesh;

	private List<Vector3> _trailPoints = new List<Vector3>();

	private List<Vector3> _bridgePositions = new List<Vector3>();

	private Vector3 _lastPosition;

	private float _currentTravelDistance;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private List<(Mesh, Vector3, int)> _spawnedLeafs = new List<(Mesh, Vector3, int)>();

	private PlayerMonitorComponent _playerMonitor;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isActive.Value = true;
					Entity.NetworkComponent.CanChangeOwner = false;
				}
				Interactable.IsInteractable = false;
				RigidBody3D entity = GetEntity<RigidBody3D>();
				_lastPosition = entity.GlobalPosition;
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		_immediateMesh = new ImmediateMesh();
		_trailMesh = new MeshInstance3D
		{
			Mesh = _immediateMesh,
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color(1f, 1f, 1f),
				Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
				ShadingMode = BaseMaterial3D.ShadingModeEnum.PerVertex
			}
		};
		GetParent().GetParent().AddChild(_trailMesh, forceReadableName: false, InternalMode.Disabled);
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (_trailMesh.IsValid())
		{
			_trailMesh.QueueFree();
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 127)
		{
			NetworkEvent<Vector3, Vector3> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, Vector3>>();
			GenerateBridge(networkEvent.Value1, networkEvent.Value2);
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (!_isActive)
		{
			return;
		}
		_isActive.Value = false;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				GenerateBridge();
			}
		}, StartGrowDelay);
	}

	public void OnPhysicsUpdate(double delta)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority() && (bool)_isActive && entity.GlobalPosition.DistanceSquaredTo(_lastPosition) >= MinTravelDistance * MinTravelDistance)
		{
			float num = entity.GlobalPosition.DistanceTo(_lastPosition);
			_currentTravelDistance += num;
			if (_currentTravelDistance >= MinTravelDistance)
			{
				_bridgePositions.Add(_lastPosition + Vector3.Up * GrowYOffset);
			}
			if (_currentTravelDistance >= MaxTravelDistance)
			{
				GenerateBridge();
				_isActive.Value = false;
			}
			else
			{
				_lastPosition = entity.GlobalPosition;
			}
		}
	}

	private void GenerateBridge()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Node3D lightNode = Network.ComponentManager.SpawnNetworkPrefab(LightPointScene).RootNode as Node3D;
		int num = 0;
		if (_bridgePositions.Count > 0)
		{
			lightNode.GlobalPosition = _bridgePositions[0];
			Vector3 to = _bridgePositions[0];
			for (int num2 = _bridgePositions.Count - 1; num2 >= 0; num2--)
			{
				Vector3 pos = _bridgePositions[num2];
				if (!(pos.DistanceSquaredTo(to) < MinDistanceToStart * MinDistanceToStart))
				{
					Vector3 nextPos = _bridgePositions[Mathf.Max(0, num2 - 1)];
					Vector3 normal = (nextPos - pos).Normalized();
					if (normal.IsZeroApprox() && _bridgePositions.Count > 1)
					{
						List<Vector3> bridgePositions = _bridgePositions;
						Vector3 vector = bridgePositions[bridgePositions.Count - 1];
						List<Vector3> bridgePositions2 = _bridgePositions;
						normal = (vector - bridgePositions2[bridgePositions2.Count - 2]).Normalized();
					}
					WaitJob.Create(delegate
					{
						if (this.IsValid())
						{
							if (!normal.IsZeroApprox())
							{
								GenerateBridge(pos, normal);
								Entity.NetworkComponent.SendEvent(127, new NetworkEvent<Vector3, Vector3>(pos, normal), NetworkMessageSendOption.Reliable, "Constants.EventIdGenerateBranch");
							}
							LerpJob.Create(delegate(LerpJob lerpJob, float p)
							{
								if (lightNode.IsValid())
								{
									lightNode.GlobalPosition = pos.Lerp(nextPos, p);
									if (lightNode.GlobalPosition.DistanceSquaredTo(nextPos) > 0.0001f)
									{
										lightNode.LookAtSafe(nextPos, Vector3.Up);
									}
								}
							}, delegate
							{
							}, SpawnDelay);
						}
					}, (float)num * SpawnDelay);
					num++;
				}
			}
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				root.QueueFree();
			}
			if (lightNode.IsValid())
			{
				lightNode.QueueFree();
			}
		}, (float)num * SpawnDelay);
	}

	private void GenerateBridge(Vector3 pos, Vector3 normal)
	{
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, BridgeRadius, Material);
		LeafGrowerHelper.GrowLeafs(pos, normal, LeafMeshes, LeafAmountRange, BridgeRadius * LeafRadiusPercent, LeafLerpDuration, LeafScaleCurve, ref _spawnedLeafs, ref _playerMonitor, LeafBaseScale);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GenerateBridge, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GenerateBridge, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateBridge && args.Count == 0)
		{
			GenerateBridge();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateBridge && args.Count == 2)
		{
			GenerateBridge(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]));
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
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.GenerateBridge)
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
		if (name == PropertyName.BridgeRadius)
		{
			BridgeRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Velocity)
		{
			Velocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinTravelDistance)
		{
			MinTravelDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxTravelDistance)
		{
			MaxTravelDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxDuration)
		{
			MaxDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnDelay)
		{
			SpawnDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.StartGrowDelay)
		{
			StartGrowDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.GrowYOffset)
		{
			GrowYOffset = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightPointScene)
		{
			LightPointScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.MinDistanceToStart)
		{
			MinDistanceToStart = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName._trailMesh)
		{
			_trailMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName._immediateMesh)
		{
			_immediateMesh = VariantUtils.ConvertTo<ImmediateMesh>(in value);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			_lastPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._currentTravelDistance)
		{
			_currentTravelDistance = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.BridgeRadius)
		{
			value = VariantUtils.CreateFrom(in BridgeRadius);
			return true;
		}
		if (name == PropertyName.Velocity)
		{
			value = VariantUtils.CreateFrom(in Velocity);
			return true;
		}
		if (name == PropertyName.MinTravelDistance)
		{
			value = VariantUtils.CreateFrom(in MinTravelDistance);
			return true;
		}
		if (name == PropertyName.MaxTravelDistance)
		{
			value = VariantUtils.CreateFrom(in MaxTravelDistance);
			return true;
		}
		if (name == PropertyName.MaxDuration)
		{
			value = VariantUtils.CreateFrom(in MaxDuration);
			return true;
		}
		if (name == PropertyName.SpawnDelay)
		{
			value = VariantUtils.CreateFrom(in SpawnDelay);
			return true;
		}
		if (name == PropertyName.StartGrowDelay)
		{
			value = VariantUtils.CreateFrom(in StartGrowDelay);
			return true;
		}
		if (name == PropertyName.GrowYOffset)
		{
			value = VariantUtils.CreateFrom(in GrowYOffset);
			return true;
		}
		if (name == PropertyName.LightPointScene)
		{
			value = VariantUtils.CreateFrom(in LightPointScene);
			return true;
		}
		if (name == PropertyName.MinDistanceToStart)
		{
			value = VariantUtils.CreateFrom(in MinDistanceToStart);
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
		if (name == PropertyName._trailMesh)
		{
			value = VariantUtils.CreateFrom(in _trailMesh);
			return true;
		}
		if (name == PropertyName._immediateMesh)
		{
			value = VariantUtils.CreateFrom(in _immediateMesh);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			value = VariantUtils.CreateFrom(in _lastPosition);
			return true;
		}
		if (name == PropertyName._currentTravelDistance)
		{
			value = VariantUtils.CreateFrom(in _currentTravelDistance);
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
			new PropertyInfo(Variant.Type.Float, PropertyName.BridgeRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Velocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinTravelDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxTravelDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.StartGrowDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GrowYOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightPointScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDistanceToStart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.LeafAmountRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.LeafMeshes, PropertyHint.TypeString, "24/17:Mesh", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LeafLerpDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeafScaleCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LeafBaseScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LeafRadiusPercent, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._trailMesh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._immediateMesh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTravelDistance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._playerMonitor, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.BridgeRadius, Variant.From(in BridgeRadius));
		info.AddProperty(PropertyName.Velocity, Variant.From(in Velocity));
		info.AddProperty(PropertyName.MinTravelDistance, Variant.From(in MinTravelDistance));
		info.AddProperty(PropertyName.MaxTravelDistance, Variant.From(in MaxTravelDistance));
		info.AddProperty(PropertyName.MaxDuration, Variant.From(in MaxDuration));
		info.AddProperty(PropertyName.SpawnDelay, Variant.From(in SpawnDelay));
		info.AddProperty(PropertyName.StartGrowDelay, Variant.From(in StartGrowDelay));
		info.AddProperty(PropertyName.GrowYOffset, Variant.From(in GrowYOffset));
		info.AddProperty(PropertyName.LightPointScene, Variant.From(in LightPointScene));
		info.AddProperty(PropertyName.MinDistanceToStart, Variant.From(in MinDistanceToStart));
		info.AddProperty(PropertyName.LeafAmountRange, Variant.From(in LeafAmountRange));
		StringName leafMeshes = PropertyName.LeafMeshes;
		GodotObject[] leafMeshes2 = LeafMeshes;
		info.AddProperty(leafMeshes, Variant.CreateFrom(leafMeshes2));
		info.AddProperty(PropertyName.LeafLerpDuration, Variant.From(in LeafLerpDuration));
		info.AddProperty(PropertyName.LeafScaleCurve, Variant.From(in LeafScaleCurve));
		info.AddProperty(PropertyName.LeafBaseScale, Variant.From(in LeafBaseScale));
		info.AddProperty(PropertyName.LeafRadiusPercent, Variant.From(in LeafRadiusPercent));
		info.AddProperty(PropertyName._trailMesh, Variant.From(in _trailMesh));
		info.AddProperty(PropertyName._immediateMesh, Variant.From(in _immediateMesh));
		info.AddProperty(PropertyName._lastPosition, Variant.From(in _lastPosition));
		info.AddProperty(PropertyName._currentTravelDistance, Variant.From(in _currentTravelDistance));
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
		if (info.TryGetProperty(PropertyName.BridgeRadius, out var value3))
		{
			BridgeRadius = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Velocity, out var value4))
		{
			Velocity = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinTravelDistance, out var value5))
		{
			MinTravelDistance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxTravelDistance, out var value6))
		{
			MaxTravelDistance = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxDuration, out var value7))
		{
			MaxDuration = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnDelay, out var value8))
		{
			SpawnDelay = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.StartGrowDelay, out var value9))
		{
			StartGrowDelay = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GrowYOffset, out var value10))
		{
			GrowYOffset = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightPointScene, out var value11))
		{
			LightPointScene = value11.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.MinDistanceToStart, out var value12))
		{
			MinDistanceToStart = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LeafAmountRange, out var value13))
		{
			LeafAmountRange = value13.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.LeafMeshes, out var value14))
		{
			LeafMeshes = value14.AsGodotObjectArray<Mesh>();
		}
		if (info.TryGetProperty(PropertyName.LeafLerpDuration, out var value15))
		{
			LeafLerpDuration = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LeafScaleCurve, out var value16))
		{
			LeafScaleCurve = value16.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.LeafBaseScale, out var value17))
		{
			LeafBaseScale = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LeafRadiusPercent, out var value18))
		{
			LeafRadiusPercent = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName._trailMesh, out var value19))
		{
			_trailMesh = value19.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName._immediateMesh, out var value20))
		{
			_immediateMesh = value20.As<ImmediateMesh>();
		}
		if (info.TryGetProperty(PropertyName._lastPosition, out var value21))
		{
			_lastPosition = value21.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._currentTravelDistance, out var value22))
		{
			_currentTravelDistance = value22.As<float>();
		}
		if (info.TryGetProperty(PropertyName._playerMonitor, out var value23))
		{
			_playerMonitor = value23.As<PlayerMonitorComponent>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GenerateBridgeTrajectoryComponent;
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
