using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/SpawnMeshOnBounceComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class SpawnMeshOnBounceComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName Activate = "Activate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName MeshScene = "MeshScene";

		public static readonly StringName BounceSound = "BounceSound";

		public static readonly StringName MaxBounceCount = "MaxBounceCount";

		public static readonly StringName SpawnDelay = "SpawnDelay";

		public static readonly StringName _bounceCount = "_bounceCount";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public PackedScene MeshScene;

	[Export(PropertyHint.None, "")]
	public AudioClip BounceSound;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public int MaxBounceCount = 5;

	[Export(PropertyHint.None, "")]
	public float SpawnDelay = 2f;

	private int _bounceCount;

	private NetworkVarBool _isActive = new NetworkVarBool();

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
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				Activate();
			}
		});
	}

	public void Activate()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActive.Value = true;
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (!_isActive)
		{
			return;
		}
		_bounceCount++;
		if (_bounceCount > MaxBounceCount)
		{
			return;
		}
		bool isFinalBounce = _bounceCount == MaxBounceCount;
		BounceSound.Play(contact.Position);
		WaitJob.Create(delegate
		{
			if (this.IsValid() && Network.ComponentManager != null && Entity.NetworkComponent.HasAuthority())
			{
				(Network.ComponentManager.SpawnNetworkPrefab(MeshScene).RootNode as Node3D).GlobalPosition = contact.Position;
				if (isFinalBounce)
				{
					GetEntity<Node3D>().QueueFree();
				}
			}
		}, SpawnDelay);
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
			new MethodInfo(MethodName.Activate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (name == PropertyName.MeshScene)
		{
			MeshScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.BounceSound)
		{
			BounceSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.MaxBounceCount)
		{
			MaxBounceCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpawnDelay)
		{
			SpawnDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._bounceCount)
		{
			_bounceCount = VariantUtils.ConvertTo<int>(in value);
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
		if (name == PropertyName.MeshScene)
		{
			value = VariantUtils.CreateFrom(in MeshScene);
			return true;
		}
		if (name == PropertyName.BounceSound)
		{
			value = VariantUtils.CreateFrom(in BounceSound);
			return true;
		}
		if (name == PropertyName.MaxBounceCount)
		{
			value = VariantUtils.CreateFrom(in MaxBounceCount);
			return true;
		}
		if (name == PropertyName.SpawnDelay)
		{
			value = VariantUtils.CreateFrom(in SpawnDelay);
			return true;
		}
		if (name == PropertyName._bounceCount)
		{
			value = VariantUtils.CreateFrom(in _bounceCount);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BounceSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxBounceCount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._bounceCount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.MeshScene, Variant.From(in MeshScene));
		info.AddProperty(PropertyName.BounceSound, Variant.From(in BounceSound));
		info.AddProperty(PropertyName.MaxBounceCount, Variant.From(in MaxBounceCount));
		info.AddProperty(PropertyName.SpawnDelay, Variant.From(in SpawnDelay));
		info.AddProperty(PropertyName._bounceCount, Variant.From(in _bounceCount));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.MeshScene, out var value2))
		{
			MeshScene = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.BounceSound, out var value3))
		{
			BounceSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.MaxBounceCount, out var value4))
		{
			MaxBounceCount = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpawnDelay, out var value5))
		{
			SpawnDelay = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName._bounceCount, out var value6))
		{
			_bounceCount = value6.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.SpawnMeshOnBounceComponent;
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
