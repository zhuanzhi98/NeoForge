using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BatKickComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BatKickComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName KickForce = "KickForce";

		public static readonly StringName KickCooldown = "KickCooldown";

		public static readonly StringName HitSound = "HitSound";

		public static readonly StringName _lastKickTime = "_lastKickTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float KickForce = 10f;

	[Export(PropertyHint.None, "")]
	public float KickCooldown = 3f;

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	private ulong _lastKickTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (!Entity.DeathComponent.IsDead() && !((float)(Time.GetTicksMsec() - _lastKickTime) < KickCooldown * 1000f))
		{
			Player player = contact.Body as Player;
			if (player.IsValid())
			{
				Node3D entity = GetEntity<Node3D>();
				Vector3 vector = player.GlobalPosition - entity.GlobalPosition;
				vector.Y = 0f;
				vector = vector.Normalized();
				Vector3 vector2 = vector;
				vector2.Y = 0.5f;
				vector2 = vector2.Normalized();
				player.ApplyImpulseSafe(vector2 * player.Mass * KickForce);
				player.PlayerUnconsciousComponent.SetUnconsciousFor(2f);
				HitSound.Play(entity.GlobalPosition);
				_lastKickTime = Time.GetTicksMsec();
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
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.KickForce)
		{
			KickForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.KickCooldown)
		{
			KickCooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HitSound)
		{
			HitSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._lastKickTime)
		{
			_lastKickTime = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.KickForce)
		{
			value = VariantUtils.CreateFrom(in KickForce);
			return true;
		}
		if (name == PropertyName.KickCooldown)
		{
			value = VariantUtils.CreateFrom(in KickCooldown);
			return true;
		}
		if (name == PropertyName.HitSound)
		{
			value = VariantUtils.CreateFrom(in HitSound);
			return true;
		}
		if (name == PropertyName._lastKickTime)
		{
			value = VariantUtils.CreateFrom(in _lastKickTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.KickForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.KickCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastKickTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.KickForce, Variant.From(in KickForce));
		info.AddProperty(PropertyName.KickCooldown, Variant.From(in KickCooldown));
		info.AddProperty(PropertyName.HitSound, Variant.From(in HitSound));
		info.AddProperty(PropertyName._lastKickTime, Variant.From(in _lastKickTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.KickForce, out var value))
		{
			KickForce = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.KickCooldown, out var value2))
		{
			KickCooldown = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HitSound, out var value3))
		{
			HitSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._lastKickTime, out var value4))
		{
			_lastKickTime = value4.As<ulong>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BatKickComponent;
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
