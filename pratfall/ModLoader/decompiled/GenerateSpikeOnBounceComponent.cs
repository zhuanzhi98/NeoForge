using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/GenerateSpikeOnBounceComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GenerateSpikeOnBounceComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName Activate = "Activate";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName SpawnNextSpike = "SpawnNextSpike";

		public static readonly StringName GenerateSpike = "GenerateSpike";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Material = "Material";

		public static readonly StringName MaxBounceCount = "MaxBounceCount";

		public static readonly StringName SpikeLength = "SpikeLength";

		public static readonly StringName SpikeRadius = "SpikeRadius";

		public static readonly StringName Velocity = "Velocity";

		public static readonly StringName SpikeDelay = "SpikeDelay";

		public static readonly StringName MinContactDistance = "MinContactDistance";

		public static readonly StringName AutoActivate = "AutoActivate";

		public static readonly StringName ChangeMaterialOnly = "ChangeMaterialOnly";

		public static readonly StringName SpawnAfterSeconds = "SpawnAfterSeconds";

		public static readonly StringName OnlyChangeMaterial = "OnlyChangeMaterial";

		public static readonly StringName _bounceCount = "_bounceCount";

		public static readonly StringName _lastContactPosition = "_lastContactPosition";

		public static readonly StringName _activationSpawnTimer = "_activationSpawnTimer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int MaxBounceCount = 5;

	[Export(PropertyHint.None, "")]
	public float SpikeLength = 5f;

	[Export(PropertyHint.None, "")]
	public float SpikeRadius = 1f;

	[Export(PropertyHint.None, "")]
	public float Velocity = 6f;

	[Export(PropertyHint.None, "")]
	public float SpikeDelay = 2f;

	[Export(PropertyHint.None, "")]
	public float MinContactDistance = 1f;

	[Export(PropertyHint.None, "")]
	public bool AutoActivate;

	[Export(PropertyHint.None, "")]
	public bool ChangeMaterialOnly;

	[Export(PropertyHint.None, "")]
	public float SpawnAfterSeconds = -1f;

	[Export(PropertyHint.None, "")]
	public MaterialConfig OnlyChangeMaterial;

	private int _bounceCount;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private Vector3 _lastContactPosition;

	private float _activationSpawnTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
		_isActive.OnValueChanged += delegate
		{
			Interactable.IsInteractable = false;
		};
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		if (AutoActivate && Entity.NetworkComponent.HasAuthority())
		{
			Activate();
		}
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				Activate();
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void Activate()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActive.Value = true;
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
			NetworkEvent<Vector3, Vector3> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, Vector3>>();
			GenerateSpike(networkEvent.Value1, networkEvent.Value2);
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if ((bool)_isActive && !(_lastContactPosition.DistanceSquaredTo(contact.Position) < MinContactDistance * MinContactDistance))
		{
			_lastContactPosition = contact.Position;
			SpawnNextSpike(contact.Position, contact.Normal);
		}
	}

	private void SpawnNextSpike(Vector3 pos, Vector3 normal)
	{
		_bounceCount++;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.LinearVelocity = entity.LinearVelocity.Normalized() * Velocity;
		if (_bounceCount > MaxBounceCount || !LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		OmniLight3D light = new OmniLight3D();
		light.OmniRange = 4f;
		light.LightColor = Colors.Green;
		worldRoot.AddChild(light, forceReadableName: false, InternalMode.Disabled);
		light.GlobalPosition = pos;
		bool isFinalBounce = _bounceCount == MaxBounceCount;
		WaitJob.Create(delegate
		{
			if (light.IsValid())
			{
				light.QueueFree();
			}
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				GenerateSpike(pos, normal);
				Entity.NetworkComponent.SendEvent(113, new NetworkEvent<Vector3, Vector3>(pos, normal), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
				if (isFinalBounce)
				{
					GetEntity<Node3D>().QueueFree();
				}
			}
		}, SpikeDelay);
	}

	private void GenerateSpike(Vector3 pos, Vector3 normal)
	{
		for (float num = 0f; num < SpikeLength; num += SpikeRadius)
		{
			if (ChangeMaterialOnly)
			{
				ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, SpikeRadius, Material, (VoxelData voxel) => OnlyChangeMaterial == null || voxel.materialId == OnlyChangeMaterial.MaterialId);
			}
			else
			{
				ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, SpikeRadius, Material);
			}
			pos += normal * SpikeRadius;
		}
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !_isActive.Value || !(SpawnAfterSeconds > 0f) || !(_activationSpawnTimer < SpawnAfterSeconds))
		{
			return;
		}
		_activationSpawnTimer += (float)delta;
		if (_activationSpawnTimer >= SpawnAfterSeconds)
		{
			RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
			PhysicsContact physicsContact = default(PhysicsContact);
			physicsContact.Position = entity.GlobalPosition;
			physicsContact.Normal = entity.LinearVelocity.Normalized();
			physicsContact.Body = null;
			physicsContact.Velocity = entity.LinearVelocity;
			physicsContact.IsConfirmed = true;
			if (Entity.ContactListenerComponent.GetIsConfirmed != null)
			{
				physicsContact.IsConfirmed = Entity.ContactListenerComponent.GetIsConfirmed(physicsContact);
			}
			Entity.ContactListenerComponent.TriggerNewContact(physicsContact);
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Activate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnNextSpike, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GenerateSpike, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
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
		if (method == MethodName.Activate && args.Count == 0)
		{
			Activate();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnNextSpike && args.Count == 2)
		{
			SpawnNextSpike(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateSpike && args.Count == 2)
		{
			GenerateSpike(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]));
			ret = default(godot_variant);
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
		if (method == MethodName.Activate)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.SpawnNextSpike)
		{
			return true;
		}
		if (method == MethodName.GenerateSpike)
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
		if (name == PropertyName.MaxBounceCount)
		{
			MaxBounceCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpikeLength)
		{
			SpikeLength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpikeRadius)
		{
			SpikeRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Velocity)
		{
			Velocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpikeDelay)
		{
			SpikeDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinContactDistance)
		{
			MinContactDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AutoActivate)
		{
			AutoActivate = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ChangeMaterialOnly)
		{
			ChangeMaterialOnly = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SpawnAfterSeconds)
		{
			SpawnAfterSeconds = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.OnlyChangeMaterial)
		{
			OnlyChangeMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName._bounceCount)
		{
			_bounceCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lastContactPosition)
		{
			_lastContactPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._activationSpawnTimer)
		{
			_activationSpawnTimer = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.MaxBounceCount)
		{
			value = VariantUtils.CreateFrom(in MaxBounceCount);
			return true;
		}
		if (name == PropertyName.SpikeLength)
		{
			value = VariantUtils.CreateFrom(in SpikeLength);
			return true;
		}
		if (name == PropertyName.SpikeRadius)
		{
			value = VariantUtils.CreateFrom(in SpikeRadius);
			return true;
		}
		if (name == PropertyName.Velocity)
		{
			value = VariantUtils.CreateFrom(in Velocity);
			return true;
		}
		if (name == PropertyName.SpikeDelay)
		{
			value = VariantUtils.CreateFrom(in SpikeDelay);
			return true;
		}
		if (name == PropertyName.MinContactDistance)
		{
			value = VariantUtils.CreateFrom(in MinContactDistance);
			return true;
		}
		if (name == PropertyName.AutoActivate)
		{
			value = VariantUtils.CreateFrom(in AutoActivate);
			return true;
		}
		if (name == PropertyName.ChangeMaterialOnly)
		{
			value = VariantUtils.CreateFrom(in ChangeMaterialOnly);
			return true;
		}
		if (name == PropertyName.SpawnAfterSeconds)
		{
			value = VariantUtils.CreateFrom(in SpawnAfterSeconds);
			return true;
		}
		if (name == PropertyName.OnlyChangeMaterial)
		{
			value = VariantUtils.CreateFrom(in OnlyChangeMaterial);
			return true;
		}
		if (name == PropertyName._bounceCount)
		{
			value = VariantUtils.CreateFrom(in _bounceCount);
			return true;
		}
		if (name == PropertyName._lastContactPosition)
		{
			value = VariantUtils.CreateFrom(in _lastContactPosition);
			return true;
		}
		if (name == PropertyName._activationSpawnTimer)
		{
			value = VariantUtils.CreateFrom(in _activationSpawnTimer);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxBounceCount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpikeLength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpikeRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Velocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpikeDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinContactDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AutoActivate, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ChangeMaterialOnly, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnAfterSeconds, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OnlyChangeMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._bounceCount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastContactPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._activationSpawnTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.MaxBounceCount, Variant.From(in MaxBounceCount));
		info.AddProperty(PropertyName.SpikeLength, Variant.From(in SpikeLength));
		info.AddProperty(PropertyName.SpikeRadius, Variant.From(in SpikeRadius));
		info.AddProperty(PropertyName.Velocity, Variant.From(in Velocity));
		info.AddProperty(PropertyName.SpikeDelay, Variant.From(in SpikeDelay));
		info.AddProperty(PropertyName.MinContactDistance, Variant.From(in MinContactDistance));
		info.AddProperty(PropertyName.AutoActivate, Variant.From(in AutoActivate));
		info.AddProperty(PropertyName.ChangeMaterialOnly, Variant.From(in ChangeMaterialOnly));
		info.AddProperty(PropertyName.SpawnAfterSeconds, Variant.From(in SpawnAfterSeconds));
		info.AddProperty(PropertyName.OnlyChangeMaterial, Variant.From(in OnlyChangeMaterial));
		info.AddProperty(PropertyName._bounceCount, Variant.From(in _bounceCount));
		info.AddProperty(PropertyName._lastContactPosition, Variant.From(in _lastContactPosition));
		info.AddProperty(PropertyName._activationSpawnTimer, Variant.From(in _activationSpawnTimer));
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
		if (info.TryGetProperty(PropertyName.MaxBounceCount, out var value3))
		{
			MaxBounceCount = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpikeLength, out var value4))
		{
			SpikeLength = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpikeRadius, out var value5))
		{
			SpikeRadius = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Velocity, out var value6))
		{
			Velocity = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpikeDelay, out var value7))
		{
			SpikeDelay = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinContactDistance, out var value8))
		{
			MinContactDistance = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AutoActivate, out var value9))
		{
			AutoActivate = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ChangeMaterialOnly, out var value10))
		{
			ChangeMaterialOnly = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SpawnAfterSeconds, out var value11))
		{
			SpawnAfterSeconds = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.OnlyChangeMaterial, out var value12))
		{
			OnlyChangeMaterial = value12.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName._bounceCount, out var value13))
		{
			_bounceCount = value13.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lastContactPosition, out var value14))
		{
			_lastContactPosition = value14.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._activationSpawnTimer, out var value15))
		{
			_activationSpawnTimer = value15.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GenerateSpikeOnBounceComponent;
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
