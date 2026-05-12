using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableGunComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableGunComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName Shoot = "Shoot";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Ammo = "Ammo";

		public static readonly StringName ProjectileScene = "ProjectileScene";

		public static readonly StringName Power = "Power";

		public static readonly StringName AmmoLabel = "AmmoLabel";

		public static readonly StringName AmmoNodes = "AmmoNodes";

		public static readonly StringName Origin = "Origin";

		public static readonly StringName ShootAudio = "ShootAudio";

		public static readonly StringName EmptyAudio = "EmptyAudio";

		public static readonly StringName ShootParticles = "ShootParticles";

		public static readonly StringName InfiniteAmmoCooldown = "InfiniteAmmoCooldown";

		public static readonly StringName _lastShootTime = "_lastShootTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 3;

	[Export(PropertyHint.None, "")]
	public PackedScene ProjectileScene;

	[Export(PropertyHint.None, "")]
	public float Power = 10f;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public Node3D[] AmmoNodes;

	[Export(PropertyHint.None, "")]
	public Node3D Origin;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ShootParticles;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private readonly NetworkVarInt _currentAmmo = new NetworkVarInt();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoLabel.Text = $"{newValue}";
			if (AmmoNodes != null)
			{
				for (int i = 0; i < AmmoNodes.Length; i++)
				{
					AmmoNodes[i].Visible = i < newValue;
				}
			}
		};
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!gameSettings || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					ShootAudio.Play(entity.GlobalPosition);
					ShootParticles.Emitting = true;
					if (Entity.NetworkComponent.HasAuthority())
					{
						if (!gameSettings)
						{
							_currentAmmo.Value--;
						}
						_lastShootTime = Time.GetTicksMsec();
						Shoot();
					}
				}
				else
				{
					EmptyAudio.Play(entity.GlobalPosition);
				}
			}
		});
	}

	private void Shoot()
	{
		if (!Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		RigidBody3DEntity rigidBody3DEntity = Network.ComponentManager.SpawnNetworkPrefab(ProjectileScene).RootNode as RigidBody3DEntity;
		RigidBody3DEntity entity2 = Interactable.CurrentInteractableHolder.GetEntity<RigidBody3DEntity>();
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		rigidBody3DEntity.GlobalPosition = holdTransform.GlobalPosition;
		rigidBody3DEntity.AddCollisionExceptionWith(entity);
		rigidBody3DEntity.AddCollisionExceptionWith(entity2);
		rigidBody3DEntity.LookAtSafe(rigidBody3DEntity.GlobalPosition - holdTransform.GlobalBasis.Z, Vector3.Up);
		rigidBody3DEntity.LinearVelocity = holdTransform.GlobalBasis.Z * Power + entity2.LinearVelocity;
		if (Origin.IsValid())
		{
			if (!PhysicsHelper.RaycastGround(entity.GetWorld3D().DirectSpaceState, holdTransform.GlobalPosition, holdTransform.GlobalPosition + holdTransform.GlobalBasis.Z * 100f, out var pos, out var _, out var _, collideEverything: true))
			{
				pos = holdTransform.GlobalPosition + holdTransform.GlobalBasis.Z * 50f;
			}
			rigidBody3DEntity.GlobalPosition = Origin.GlobalPosition;
			rigidBody3DEntity.AddCollisionExceptionWith(entity);
			rigidBody3DEntity.AddCollisionExceptionWith(entity2);
			rigidBody3DEntity.LookAtSafe(rigidBody3DEntity.GlobalPosition - pos, Vector3.Up);
			Vector3 vector = (pos - rigidBody3DEntity.GlobalPosition).Normalized();
			rigidBody3DEntity.LinearVelocity = vector * Power + entity2.LinearVelocity;
		}
		if (rigidBody3DEntity.ExplosionComponent.IsValid())
		{
			rigidBody3DEntity.ExplosionComponent.StartDetonation();
		}
		if (rigidBody3DEntity.GenerateSpikeOnBounceComponent.IsValid())
		{
			rigidBody3DEntity.GenerateSpikeOnBounceComponent.Activate();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Shoot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.Shoot && args.Count == 0)
		{
			Shoot();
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
		if (method == MethodName.Shoot)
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
		if (name == PropertyName.Ammo)
		{
			Ammo = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ProjectileScene)
		{
			ProjectileScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Power)
		{
			Power = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AmmoLabel)
		{
			AmmoLabel = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.AmmoNodes)
		{
			AmmoNodes = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Origin)
		{
			Origin = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ShootAudio)
		{
			ShootAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.EmptyAudio)
		{
			EmptyAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ShootParticles)
		{
			ShootParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.InfiniteAmmoCooldown)
		{
			InfiniteAmmoCooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastShootTime)
		{
			_lastShootTime = VariantUtils.ConvertTo<double>(in value);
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
		if (name == PropertyName.Ammo)
		{
			value = VariantUtils.CreateFrom(in Ammo);
			return true;
		}
		if (name == PropertyName.ProjectileScene)
		{
			value = VariantUtils.CreateFrom(in ProjectileScene);
			return true;
		}
		if (name == PropertyName.Power)
		{
			value = VariantUtils.CreateFrom(in Power);
			return true;
		}
		if (name == PropertyName.AmmoLabel)
		{
			value = VariantUtils.CreateFrom(in AmmoLabel);
			return true;
		}
		if (name == PropertyName.AmmoNodes)
		{
			GodotObject[] ammoNodes = AmmoNodes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(ammoNodes);
			return true;
		}
		if (name == PropertyName.Origin)
		{
			value = VariantUtils.CreateFrom(in Origin);
			return true;
		}
		if (name == PropertyName.ShootAudio)
		{
			value = VariantUtils.CreateFrom(in ShootAudio);
			return true;
		}
		if (name == PropertyName.EmptyAudio)
		{
			value = VariantUtils.CreateFrom(in EmptyAudio);
			return true;
		}
		if (name == PropertyName.ShootParticles)
		{
			value = VariantUtils.CreateFrom(in ShootParticles);
			return true;
		}
		if (name == PropertyName.InfiniteAmmoCooldown)
		{
			value = VariantUtils.CreateFrom(in InfiniteAmmoCooldown);
			return true;
		}
		if (name == PropertyName._lastShootTime)
		{
			value = VariantUtils.CreateFrom(in _lastShootTime);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.Ammo, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ProjectileScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Power, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AmmoLabel, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.AmmoNodes, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Origin, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EmptyAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InfiniteAmmoCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastShootTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Ammo, Variant.From(in Ammo));
		info.AddProperty(PropertyName.ProjectileScene, Variant.From(in ProjectileScene));
		info.AddProperty(PropertyName.Power, Variant.From(in Power));
		info.AddProperty(PropertyName.AmmoLabel, Variant.From(in AmmoLabel));
		StringName ammoNodes = PropertyName.AmmoNodes;
		GodotObject[] ammoNodes2 = AmmoNodes;
		info.AddProperty(ammoNodes, Variant.CreateFrom(ammoNodes2));
		info.AddProperty(PropertyName.Origin, Variant.From(in Origin));
		info.AddProperty(PropertyName.ShootAudio, Variant.From(in ShootAudio));
		info.AddProperty(PropertyName.EmptyAudio, Variant.From(in EmptyAudio));
		info.AddProperty(PropertyName.ShootParticles, Variant.From(in ShootParticles));
		info.AddProperty(PropertyName.InfiniteAmmoCooldown, Variant.From(in InfiniteAmmoCooldown));
		info.AddProperty(PropertyName._lastShootTime, Variant.From(in _lastShootTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Ammo, out var value2))
		{
			Ammo = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ProjectileScene, out var value3))
		{
			ProjectileScene = value3.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Power, out var value4))
		{
			Power = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AmmoLabel, out var value5))
		{
			AmmoLabel = value5.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.AmmoNodes, out var value6))
		{
			AmmoNodes = value6.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Origin, out var value7))
		{
			Origin = value7.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ShootAudio, out var value8))
		{
			ShootAudio = value8.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.EmptyAudio, out var value9))
		{
			EmptyAudio = value9.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ShootParticles, out var value10))
		{
			ShootParticles = value10.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.InfiniteAmmoCooldown, out var value11))
		{
			InfiniteAmmoCooldown = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastShootTime, out var value12))
		{
			_lastShootTime = value12.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableGunComponent;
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
