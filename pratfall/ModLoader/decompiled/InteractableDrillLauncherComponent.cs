using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableDrillLauncherComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableDrillLauncherComponent : Node, IComponent, ILifecycleHandler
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

		public static readonly StringName ShootAudio = "ShootAudio";

		public static readonly StringName EmptyAudio = "EmptyAudio";

		public static readonly StringName DrillScene = "DrillScene";

		public static readonly StringName DrillHead = "DrillHead";

		public static readonly StringName DrillHeadCollider = "DrillHeadCollider";

		public static readonly StringName InfiniteAmmoCooldown = "InfiniteAmmoCooldown";

		public static readonly StringName _lastShootTime = "_lastShootTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene DrillScene;

	[Export(PropertyHint.None, "")]
	public Node3D DrillHead;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D DrillHeadCollider;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private NetworkVarBool _isFired = new NetworkVarBool();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isFired);
		_isFired.OnValueChanged += delegate(bool b)
		{
			DrillHead.Visible = !b;
			DrillHeadCollider.Disabled = b;
		};
	}

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (!CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false) || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (!_isFired)
				{
					ShootAudio.Play(entity.GlobalPosition);
					if (Entity.NetworkComponent.HasAuthority())
					{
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
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false))
		{
			_isFired.Value = true;
		}
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		Vector3 globalPosition = holdTransform.GlobalPosition;
		Vector3 z = holdTransform.GlobalBasis.Z;
		Node3D node3D = Network.ComponentManager.SpawnNetworkPrefab(DrillScene).RootNode as Node3D;
		node3D.GlobalPosition = globalPosition;
		node3D.LookAtSafe(globalPosition - z, Vector3.Up);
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
		if (name == PropertyName.DrillScene)
		{
			DrillScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DrillHead)
		{
			DrillHead = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DrillHeadCollider)
		{
			DrillHeadCollider = VariantUtils.ConvertTo<CollisionShape3D>(in value);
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
		if (name == PropertyName.DrillScene)
		{
			value = VariantUtils.CreateFrom(in DrillScene);
			return true;
		}
		if (name == PropertyName.DrillHead)
		{
			value = VariantUtils.CreateFrom(in DrillHead);
			return true;
		}
		if (name == PropertyName.DrillHeadCollider)
		{
			value = VariantUtils.CreateFrom(in DrillHeadCollider);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EmptyAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillHead, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DrillHeadCollider, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InfiniteAmmoCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastShootTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.ShootAudio, Variant.From(in ShootAudio));
		info.AddProperty(PropertyName.EmptyAudio, Variant.From(in EmptyAudio));
		info.AddProperty(PropertyName.DrillScene, Variant.From(in DrillScene));
		info.AddProperty(PropertyName.DrillHead, Variant.From(in DrillHead));
		info.AddProperty(PropertyName.DrillHeadCollider, Variant.From(in DrillHeadCollider));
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
		if (info.TryGetProperty(PropertyName.ShootAudio, out var value2))
		{
			ShootAudio = value2.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.EmptyAudio, out var value3))
		{
			EmptyAudio = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DrillScene, out var value4))
		{
			DrillScene = value4.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DrillHead, out var value5))
		{
			DrillHead = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DrillHeadCollider, out var value6))
		{
			DrillHeadCollider = value6.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.InfiniteAmmoCooldown, out var value7))
		{
			InfiniteAmmoCooldown = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastShootTime, out var value8))
		{
			_lastShootTime = value8.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableDrillLauncherComponent;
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
