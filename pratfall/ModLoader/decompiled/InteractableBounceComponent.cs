using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InteractableBounceComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableBounceComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName RigidBody3D = "RigidBody3D";

		public static readonly StringName BounceSound = "BounceSound";

		public static readonly StringName TargetBounce = "TargetBounce";

		public static readonly StringName ChangeBounceActivation = "ChangeBounceActivation";

		public static readonly StringName ResetBounceActivation = "ResetBounceActivation";

		public static readonly StringName EnableBounceSoundActivation = "EnableBounceSoundActivation";

		public static readonly StringName _startBounce = "_startBounce";

		public static readonly StringName _playSoundOnContact = "_playSoundOnContact";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody3D;

	[Export(PropertyHint.None, "")]
	public AudioClip BounceSound;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float TargetBounce;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ChangeBounceActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ResetBounceActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy EnableBounceSoundActivation;

	private float _startBounce;

	private bool _playSoundOnContact;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (RigidBody3D.PhysicsMaterialOverride != null)
		{
			_startBounce = RigidBody3D.GetPhysicsMaterialOverride().GetBounce();
			RigidBody3D.PhysicsMaterialOverride = (PhysicsMaterial)RigidBody3D.PhysicsMaterialOverride.Duplicate();
		}
		else
		{
			RigidBody3D.PhysicsMaterialOverride = new PhysicsMaterial();
			_startBounce = 0f;
		}
		ChangeBounceActivation = ChangeBounceActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GetPhysicsMaterialOverride().SetBounce(TargetBounce);
		});
		ResetBounceActivation = ResetBounceActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GetPhysicsMaterialOverride().SetBounce(_startBounce);
		});
		EnableBounceSoundActivation = EnableBounceSoundActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			_playSoundOnContact = true;
		});
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	public void OnDestroy()
	{
		ChangeBounceActivation.CleanupIfNotNull();
		ResetBounceActivation.CleanupIfNotNull();
		EnableBounceSoundActivation.CleanupIfNotNull();
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (_playSoundOnContact)
		{
			BounceSound.Play(obj.Position);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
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
		if (method == MethodName.OnDestroy)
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
		if (name == PropertyName.InteractableComponent)
		{
			InteractableComponent = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.RigidBody3D)
		{
			RigidBody3D = VariantUtils.ConvertTo<RigidBody3D>(in value);
			return true;
		}
		if (name == PropertyName.BounceSound)
		{
			BounceSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.TargetBounce)
		{
			TargetBounce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ChangeBounceActivation)
		{
			ChangeBounceActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.ResetBounceActivation)
		{
			ResetBounceActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.EnableBounceSoundActivation)
		{
			EnableBounceSoundActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName._startBounce)
		{
			_startBounce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._playSoundOnContact)
		{
			_playSoundOnContact = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.InteractableComponent)
		{
			value = VariantUtils.CreateFrom(in InteractableComponent);
			return true;
		}
		if (name == PropertyName.RigidBody3D)
		{
			value = VariantUtils.CreateFrom(in RigidBody3D);
			return true;
		}
		if (name == PropertyName.BounceSound)
		{
			value = VariantUtils.CreateFrom(in BounceSound);
			return true;
		}
		if (name == PropertyName.TargetBounce)
		{
			value = VariantUtils.CreateFrom(in TargetBounce);
			return true;
		}
		if (name == PropertyName.ChangeBounceActivation)
		{
			value = VariantUtils.CreateFrom(in ChangeBounceActivation);
			return true;
		}
		if (name == PropertyName.ResetBounceActivation)
		{
			value = VariantUtils.CreateFrom(in ResetBounceActivation);
			return true;
		}
		if (name == PropertyName.EnableBounceSoundActivation)
		{
			value = VariantUtils.CreateFrom(in EnableBounceSoundActivation);
			return true;
		}
		if (name == PropertyName._startBounce)
		{
			value = VariantUtils.CreateFrom(in _startBounce);
			return true;
		}
		if (name == PropertyName._playSoundOnContact)
		{
			value = VariantUtils.CreateFrom(in _playSoundOnContact);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RigidBody3D, PropertyHint.NodeType, "RigidBody3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BounceSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TargetBounce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangeBounceActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResetBounceActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EnableBounceSoundActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._startBounce, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._playSoundOnContact, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.RigidBody3D, Variant.From(in RigidBody3D));
		info.AddProperty(PropertyName.BounceSound, Variant.From(in BounceSound));
		info.AddProperty(PropertyName.TargetBounce, Variant.From(in TargetBounce));
		info.AddProperty(PropertyName.ChangeBounceActivation, Variant.From(in ChangeBounceActivation));
		info.AddProperty(PropertyName.ResetBounceActivation, Variant.From(in ResetBounceActivation));
		info.AddProperty(PropertyName.EnableBounceSoundActivation, Variant.From(in EnableBounceSoundActivation));
		info.AddProperty(PropertyName._startBounce, Variant.From(in _startBounce));
		info.AddProperty(PropertyName._playSoundOnContact, Variant.From(in _playSoundOnContact));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.RigidBody3D, out var value2))
		{
			RigidBody3D = value2.As<RigidBody3D>();
		}
		if (info.TryGetProperty(PropertyName.BounceSound, out var value3))
		{
			BounceSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.TargetBounce, out var value4))
		{
			TargetBounce = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ChangeBounceActivation, out var value5))
		{
			ChangeBounceActivation = value5.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.ResetBounceActivation, out var value6))
		{
			ResetBounceActivation = value6.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.EnableBounceSoundActivation, out var value7))
		{
			EnableBounceSoundActivation = value7.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName._startBounce, out var value8))
		{
			_startBounce = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName._playSoundOnContact, out var value9))
		{
			_playSoundOnContact = value9.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableBounceComponent;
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
