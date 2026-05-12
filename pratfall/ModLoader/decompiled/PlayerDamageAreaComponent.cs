using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerDamageAreaComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerDamageAreaComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName HandleCollision = "HandleCollision";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName HitSound = "HitSound";

		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName Damage = "Damage";

		public static readonly StringName KillSelfOnHit = "KillSelfOnHit";

		public static readonly StringName KnockbackPower = "KnockbackPower";

		public static readonly StringName ReflectOffGround = "ReflectOffGround";

		public static readonly StringName DisableOnDamage = "DisableOnDamage";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public ushort Damage = 20;

	[Export(PropertyHint.None, "")]
	public bool KillSelfOnHit;

	[Export(PropertyHint.None, "")]
	public float KnockbackPower = 10f;

	[Export(PropertyHint.None, "")]
	public bool ReflectOffGround;

	[Export(PropertyHint.None, "")]
	public bool DisableOnDamage = true;

	private NetworkVarBool _appliedDamage = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (Entity.ContactListenerComponent.IsValid())
		{
			ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
			contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
		if (Entity.NetworkComponent.IsValid())
		{
			Entity.NetworkComponent.RegisterVar(_appliedDamage);
		}
		if (Trigger.IsValid())
		{
			Trigger.BodyEntered += delegate(Node3D body)
			{
				HandleCollision(body);
			};
		}
	}

	public void OnDestroy()
	{
		if (Entity.ContactListenerComponent.IsValid())
		{
			ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
			contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		HandleCollision(obj.Body);
	}

	private void HandleCollision(Node3D body)
	{
		if (_appliedDamage.Value && DisableOnDamage)
		{
			return;
		}
		if (Entity.NetworkComponent.IsValid() && Entity.NetworkComponent.HasAuthority())
		{
			_appliedDamage.Value = true;
		}
		Player player = body as Player;
		if (!player.IsValid())
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		HitSound.Play(entity.GlobalPosition);
		if (player.NetworkComponent.HasAuthority())
		{
			if (Damage > 0)
			{
				player.HitPointsComponent.TakeDamage(Damage);
			}
			Vector3 vector = player.GlobalPosition - entity.GlobalPosition;
			vector.Y = 0f;
			vector = vector.Normalized();
			Vector3 vector2 = vector;
			vector2.Y = 0.5f;
			vector2 = vector2.Normalized();
			if (ReflectOffGround && player.FirstPersonMovementComponent.IsGrounded)
			{
				vector2 = (player.GlobalPosition - entity.GlobalPosition).Slide(player.FirstPersonMovementComponent.GroundNormal).Normalized();
			}
			player.ApplyCentralImpulseSafe(vector2 * player.Mass * KnockbackPower);
			if (KillSelfOnHit)
			{
				Entity.DeathComponent.Kill();
			}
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
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HandleCollision, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleCollision && args.Count == 1)
		{
			HandleCollision(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.HandleCollision)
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
		if (name == PropertyName.HitSound)
		{
			HitSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.Trigger)
		{
			Trigger = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.Damage)
		{
			Damage = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.KillSelfOnHit)
		{
			KillSelfOnHit = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.KnockbackPower)
		{
			KnockbackPower = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ReflectOffGround)
		{
			ReflectOffGround = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DisableOnDamage)
		{
			DisableOnDamage = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HitSound)
		{
			value = VariantUtils.CreateFrom(in HitSound);
			return true;
		}
		if (name == PropertyName.Trigger)
		{
			value = VariantUtils.CreateFrom(in Trigger);
			return true;
		}
		if (name == PropertyName.Damage)
		{
			value = VariantUtils.CreateFrom(in Damage);
			return true;
		}
		if (name == PropertyName.KillSelfOnHit)
		{
			value = VariantUtils.CreateFrom(in KillSelfOnHit);
			return true;
		}
		if (name == PropertyName.KnockbackPower)
		{
			value = VariantUtils.CreateFrom(in KnockbackPower);
			return true;
		}
		if (name == PropertyName.ReflectOffGround)
		{
			value = VariantUtils.CreateFrom(in ReflectOffGround);
			return true;
		}
		if (name == PropertyName.DisableOnDamage)
		{
			value = VariantUtils.CreateFrom(in DisableOnDamage);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HitSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Trigger, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Damage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.KillSelfOnHit, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.KnockbackPower, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ReflectOffGround, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DisableOnDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HitSound, Variant.From(in HitSound));
		info.AddProperty(PropertyName.Trigger, Variant.From(in Trigger));
		info.AddProperty(PropertyName.Damage, Variant.From(in Damage));
		info.AddProperty(PropertyName.KillSelfOnHit, Variant.From(in KillSelfOnHit));
		info.AddProperty(PropertyName.KnockbackPower, Variant.From(in KnockbackPower));
		info.AddProperty(PropertyName.ReflectOffGround, Variant.From(in ReflectOffGround));
		info.AddProperty(PropertyName.DisableOnDamage, Variant.From(in DisableOnDamage));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HitSound, out var value))
		{
			HitSound = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.Trigger, out var value2))
		{
			Trigger = value2.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.Damage, out var value3))
		{
			Damage = value3.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.KillSelfOnHit, out var value4))
		{
			KillSelfOnHit = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.KnockbackPower, out var value5))
		{
			KnockbackPower = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ReflectOffGround, out var value6))
		{
			ReflectOffGround = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DisableOnDamage, out var value7))
		{
			DisableOnDamage = value7.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerDamageAreaComponent;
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
