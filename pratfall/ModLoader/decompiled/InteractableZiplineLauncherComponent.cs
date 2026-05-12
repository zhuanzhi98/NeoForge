using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableZiplineLauncherComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableZiplineLauncherComponent : Node, IComponent, ILifecycleHandler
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

		public static readonly StringName AmmoLabel = "AmmoLabel";

		public static readonly StringName ShootAudio = "ShootAudio";

		public static readonly StringName EmptyAudio = "EmptyAudio";

		public static readonly StringName NoTargetAudio = "NoTargetAudio";

		public static readonly StringName ZiplineScene = "ZiplineScene";

		public static readonly StringName LineOrigin = "LineOrigin";

		public static readonly StringName AmmoVisuals = "AmmoVisuals";

		public static readonly StringName AmmoCollider = "AmmoCollider";

		public static readonly StringName InfiniteAmmoCooldown = "InfiniteAmmoCooldown";

		public static readonly StringName _lastShootTime = "_lastShootTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 1;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip NoTargetAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene ZiplineScene;

	[Export(PropertyHint.None, "")]
	public Node3D LineOrigin;

	[Export(PropertyHint.None, "")]
	public Node3D AmmoVisuals;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D AmmoCollider;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private NetworkVarInt _currentAmmo = new NetworkVarInt();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoLabel.Text = $"{newValue}";
			AmmoVisuals.Visible = newValue > 0;
			AmmoCollider.Disabled = newValue <= 0;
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
					if (RaycastTarget(out var _))
					{
						ShootAudio.Play(entity.GlobalPosition);
						if (Entity.NetworkComponent.HasAuthority() && Shoot())
						{
							_lastShootTime = Time.GetTicksMsec();
							if (!gameSettings)
							{
								_currentAmmo.Value--;
							}
						}
					}
					else if (Entity.NetworkComponent.HasAuthority())
					{
						NoTargetAudio.Play(entity.GlobalPosition);
					}
				}
				else
				{
					EmptyAudio.Play(entity.GlobalPosition);
				}
			}
		});
	}

	private bool RaycastTarget(out Vector3 pos)
	{
		pos = Vector3.Zero;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!entity.IsValid() || !Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return false;
		}
		Interactable.CurrentInteractableHolder.GetEntity<RigidBody3DEntity>();
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		Vector3 globalPosition = holdTransform.GlobalPosition;
		Vector3 z = holdTransform.GlobalBasis.Z;
		Vector3 to = globalPosition + z * 100f;
		if (PhysicsHelper.RaycastGround(entity.GetWorld3D().DirectSpaceState, globalPosition, to, out var pos2, out var _, out var _))
		{
			pos = pos2;
			return true;
		}
		return false;
	}

	private bool Shoot()
	{
		if (RaycastTarget(out var pos))
		{
			IEntity obj = Network.ComponentManager.SpawnNetworkPrefab(ZiplineScene).RootNode as IEntity;
			obj.ZiplineComponent.StartPosition.Value = LineOrigin.GlobalPosition;
			obj.ZiplineComponent.EndPosition.Value = pos;
			return true;
		}
		return false;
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
			new MethodInfo(MethodName.Shoot, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
			ret = VariantUtils.CreateFrom<bool>(Shoot());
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
		if (name == PropertyName.AmmoLabel)
		{
			AmmoLabel = VariantUtils.ConvertTo<Label3D>(in value);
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
		if (name == PropertyName.NoTargetAudio)
		{
			NoTargetAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ZiplineScene)
		{
			ZiplineScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.LineOrigin)
		{
			LineOrigin = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.AmmoVisuals)
		{
			AmmoVisuals = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.AmmoCollider)
		{
			AmmoCollider = VariantUtils.ConvertTo<CollisionShape3D>(in value);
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
		if (name == PropertyName.AmmoLabel)
		{
			value = VariantUtils.CreateFrom(in AmmoLabel);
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
		if (name == PropertyName.NoTargetAudio)
		{
			value = VariantUtils.CreateFrom(in NoTargetAudio);
			return true;
		}
		if (name == PropertyName.ZiplineScene)
		{
			value = VariantUtils.CreateFrom(in ZiplineScene);
			return true;
		}
		if (name == PropertyName.LineOrigin)
		{
			value = VariantUtils.CreateFrom(in LineOrigin);
			return true;
		}
		if (name == PropertyName.AmmoVisuals)
		{
			value = VariantUtils.CreateFrom(in AmmoVisuals);
			return true;
		}
		if (name == PropertyName.AmmoCollider)
		{
			value = VariantUtils.CreateFrom(in AmmoCollider);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.AmmoLabel, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EmptyAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoTargetAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ZiplineScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LineOrigin, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AmmoVisuals, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AmmoCollider, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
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
		info.AddProperty(PropertyName.AmmoLabel, Variant.From(in AmmoLabel));
		info.AddProperty(PropertyName.ShootAudio, Variant.From(in ShootAudio));
		info.AddProperty(PropertyName.EmptyAudio, Variant.From(in EmptyAudio));
		info.AddProperty(PropertyName.NoTargetAudio, Variant.From(in NoTargetAudio));
		info.AddProperty(PropertyName.ZiplineScene, Variant.From(in ZiplineScene));
		info.AddProperty(PropertyName.LineOrigin, Variant.From(in LineOrigin));
		info.AddProperty(PropertyName.AmmoVisuals, Variant.From(in AmmoVisuals));
		info.AddProperty(PropertyName.AmmoCollider, Variant.From(in AmmoCollider));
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
		if (info.TryGetProperty(PropertyName.AmmoLabel, out var value3))
		{
			AmmoLabel = value3.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.ShootAudio, out var value4))
		{
			ShootAudio = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.EmptyAudio, out var value5))
		{
			EmptyAudio = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.NoTargetAudio, out var value6))
		{
			NoTargetAudio = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ZiplineScene, out var value7))
		{
			ZiplineScene = value7.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.LineOrigin, out var value8))
		{
			LineOrigin = value8.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.AmmoVisuals, out var value9))
		{
			AmmoVisuals = value9.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.AmmoCollider, out var value10))
		{
			AmmoCollider = value10.As<CollisionShape3D>();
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
		return ComponentType.InteractableZiplineLauncherComponent;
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
