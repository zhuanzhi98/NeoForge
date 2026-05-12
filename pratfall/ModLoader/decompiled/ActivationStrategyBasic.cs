using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/activations/ActivationStrategyBasic.cs")]
public class ActivationStrategyBasic : ActivationStrategy
{
	public new class MethodName : ActivationStrategy.MethodName
	{
		public static readonly StringName OnExplosionCalback = "OnExplosionCalback";

		public static readonly StringName OnDeathCallback = "OnDeathCallback";

		public new static readonly StringName OnCleanup = "OnCleanup";

		public static readonly StringName OnPickedUp = "OnPickedUp";

		public static readonly StringName OnDropped = "OnDropped";
	}

	public new class PropertyName : ActivationStrategy.PropertyName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDrop = "OnDrop";

		public static readonly StringName OnThrow = "OnThrow";

		public static readonly StringName OnPickup = "OnPickup";

		public static readonly StringName OnContact = "OnContact";

		public static readonly StringName OnContactAfterThrow = "OnContactAfterThrow";

		public static readonly StringName OnDeath = "OnDeath";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnExplosion = "OnExplosion";

		public static readonly StringName _wasThrown = "_wasThrown";

		public static readonly StringName _interactable = "_interactable";
	}

	public new class SignalName : ActivationStrategy.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool OnReady;

	[Export(PropertyHint.None, "")]
	public bool OnDrop;

	[Export(PropertyHint.None, "")]
	public bool OnThrow;

	[Export(PropertyHint.None, "")]
	public bool OnPickup;

	[Export(PropertyHint.None, "")]
	public bool OnContact;

	[Export(PropertyHint.None, "")]
	public bool OnContactAfterThrow;

	[Export(PropertyHint.None, "")]
	public bool OnDeath;

	[Export(PropertyHint.None, "")]
	public bool OnDestroy;

	[Export(PropertyHint.None, "")]
	public bool OnExplosion;

	private bool _wasThrown;

	private InteractableComponent _interactable;

	protected override void OnSetup(IComponent component)
	{
		if ((OnContact || OnContactAfterThrow) && Entity.ContactListenerComponent.IsValid())
		{
			ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
			contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
		if (OnDeath && Entity.DeathComponent.IsValid())
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeathCallback));
		}
		if (OnExplosion && Entity.ExplosionComponent.IsValid())
		{
			ExplosionComponent explosionComponent = Entity.ExplosionComponent;
			explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosionCalback));
		}
		if (component is InteractableComponent interactable)
		{
			_interactable = interactable;
			InteractableComponent interactable2 = _interactable;
			interactable2.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable2.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactable3 = _interactable;
			interactable3.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable3.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
		if (OnReady)
		{
			CallActivate();
		}
	}

	private void OnExplosionCalback(ExplosionComponent obj)
	{
		if (OnExplosion)
		{
			CallActivate();
		}
	}

	private void OnDeathCallback()
	{
		if (OnDeath)
		{
			CallActivate();
		}
	}

	protected override void OnCleanup()
	{
		if (OnDestroy)
		{
			CallActivate();
		}
		if ((OnContact || OnContactAfterThrow) && Entity.ContactListenerComponent.IsValid())
		{
			ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
			contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
		if (OnDeath && Entity.DeathComponent.IsValid())
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Remove(deathComponent.OnDeath, new Action(OnDeathCallback));
		}
		if (OnExplosion && Entity.ExplosionComponent.IsValid())
		{
			ExplosionComponent explosionComponent = Entity.ExplosionComponent;
			explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosionCalback));
		}
		if (_interactable.IsValid())
		{
			InteractableComponent interactable = _interactable;
			interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(interactable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactable2 = _interactable;
			interactable2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Remove(interactable2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
	}

	private void OnPickedUp(InteractableComponent interactable, InteractableHolderComponent holder)
	{
		if (OnPickup)
		{
			CallActivate();
		}
	}

	private void OnDropped(InteractableComponent interactable, InteractableHolderComponent holder, bool wasThrown)
	{
		_wasThrown = wasThrown;
		if (wasThrown)
		{
			if (OnThrow)
			{
				CallActivate();
			}
		}
		else if (OnDrop)
		{
			CallActivate();
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (OnContact)
		{
			CallActivate();
		}
		if (OnContactAfterThrow && _wasThrown)
		{
			CallActivate();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnExplosionCalback, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnDeathCallback, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCleanup, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPickedUp, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnDropped, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "wasThrown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnExplosionCalback && args.Count == 1)
		{
			OnExplosionCalback(VariantUtils.ConvertTo<ExplosionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDeathCallback && args.Count == 0)
		{
			OnDeathCallback();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCleanup && args.Count == 0)
		{
			OnCleanup();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPickedUp && args.Count == 2)
		{
			OnPickedUp(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDropped && args.Count == 3)
		{
			OnDropped(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnExplosionCalback)
		{
			return true;
		}
		if (method == MethodName.OnDeathCallback)
		{
			return true;
		}
		if (method == MethodName.OnCleanup)
		{
			return true;
		}
		if (method == MethodName.OnPickedUp)
		{
			return true;
		}
		if (method == MethodName.OnDropped)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.OnReady)
		{
			OnReady = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnDrop)
		{
			OnDrop = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnThrow)
		{
			OnThrow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnPickup)
		{
			OnPickup = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnContact)
		{
			OnContact = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnContactAfterThrow)
		{
			OnContactAfterThrow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnDeath)
		{
			OnDeath = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnDestroy)
		{
			OnDestroy = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnExplosion)
		{
			OnExplosion = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._wasThrown)
		{
			_wasThrown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._interactable)
		{
			_interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.OnReady)
		{
			value = VariantUtils.CreateFrom(in OnReady);
			return true;
		}
		if (name == PropertyName.OnDrop)
		{
			value = VariantUtils.CreateFrom(in OnDrop);
			return true;
		}
		if (name == PropertyName.OnThrow)
		{
			value = VariantUtils.CreateFrom(in OnThrow);
			return true;
		}
		if (name == PropertyName.OnPickup)
		{
			value = VariantUtils.CreateFrom(in OnPickup);
			return true;
		}
		if (name == PropertyName.OnContact)
		{
			value = VariantUtils.CreateFrom(in OnContact);
			return true;
		}
		if (name == PropertyName.OnContactAfterThrow)
		{
			value = VariantUtils.CreateFrom(in OnContactAfterThrow);
			return true;
		}
		if (name == PropertyName.OnDeath)
		{
			value = VariantUtils.CreateFrom(in OnDeath);
			return true;
		}
		if (name == PropertyName.OnDestroy)
		{
			value = VariantUtils.CreateFrom(in OnDestroy);
			return true;
		}
		if (name == PropertyName.OnExplosion)
		{
			value = VariantUtils.CreateFrom(in OnExplosion);
			return true;
		}
		if (name == PropertyName._wasThrown)
		{
			value = VariantUtils.CreateFrom(in _wasThrown);
			return true;
		}
		if (name == PropertyName._interactable)
		{
			value = VariantUtils.CreateFrom(in _interactable);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnReady, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnDrop, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnThrow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnPickup, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnContact, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnContactAfterThrow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnDeath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnDestroy, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnExplosion, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasThrown, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._interactable, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OnReady, Variant.From(in OnReady));
		info.AddProperty(PropertyName.OnDrop, Variant.From(in OnDrop));
		info.AddProperty(PropertyName.OnThrow, Variant.From(in OnThrow));
		info.AddProperty(PropertyName.OnPickup, Variant.From(in OnPickup));
		info.AddProperty(PropertyName.OnContact, Variant.From(in OnContact));
		info.AddProperty(PropertyName.OnContactAfterThrow, Variant.From(in OnContactAfterThrow));
		info.AddProperty(PropertyName.OnDeath, Variant.From(in OnDeath));
		info.AddProperty(PropertyName.OnDestroy, Variant.From(in OnDestroy));
		info.AddProperty(PropertyName.OnExplosion, Variant.From(in OnExplosion));
		info.AddProperty(PropertyName._wasThrown, Variant.From(in _wasThrown));
		info.AddProperty(PropertyName._interactable, Variant.From(in _interactable));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OnReady, out var value))
		{
			OnReady = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnDrop, out var value2))
		{
			OnDrop = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnThrow, out var value3))
		{
			OnThrow = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnPickup, out var value4))
		{
			OnPickup = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnContact, out var value5))
		{
			OnContact = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnContactAfterThrow, out var value6))
		{
			OnContactAfterThrow = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnDeath, out var value7))
		{
			OnDeath = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnDestroy, out var value8))
		{
			OnDestroy = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnExplosion, out var value9))
		{
			OnExplosion = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._wasThrown, out var value10))
		{
			_wasThrown = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._interactable, out var value11))
		{
			_interactable = value11.As<InteractableComponent>();
		}
	}
}
