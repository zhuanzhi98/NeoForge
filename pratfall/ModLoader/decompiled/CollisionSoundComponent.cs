using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CollisionSoundComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class CollisionSoundComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName GetMaterialTag = "GetMaterialTag";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName VelocityThreshold = "VelocityThreshold";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public float VelocityThreshold = 0.9f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		entity.ContactMonitor = true;
		entity.MaxContactsReported = 3;
		ContactListenerComponent contactListenerComponent = entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(HandleCollision));
	}

	private void HandleCollision(PhysicsContact contact)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		IEntity entity2 = contact.Body as IEntity;
		if (Enabled && PhysicsHelper.IsProperPhysicsCollision(contact, VelocityThreshold) && (entity2 == null || !entity2.CollisionSoundComponent.IsValid() || contact.Body.GetInstanceId() <= entity.GetInstanceId()))
		{
			GameplayTag materialTag = GetMaterialTag(Entity.GameplayTagComponent);
			GameplayTag tag = GameplayTags.Material_None;
			if (entity2 != null && entity2.GameplayTagComponent.IsValid())
			{
				tag = GetMaterialTag(entity2.GameplayTagComponent);
			}
			CollisionSoundEntry soundEntryFor = CollisionSoundManager.Instance.GetSoundEntryFor(materialTag, tag);
			AudioStream sound = CollisionSoundManager.Instance.GenericCollisionSound;
			if (soundEntryFor != null)
			{
				sound = soundEntryFor.Sound;
			}
			AudioManager.Instance.PlaySound(sound, contact.Position, new AudioManagerPlayOptions
			{
				BusName = Constants.BusNameEffects
			});
		}
	}

	private GameplayTag GetMaterialTag(GameplayTagComponent tagComponent)
	{
		GameplayTag[] materialTags = CollisionSoundManager.Instance.MaterialTags;
		foreach (GameplayTag gameplayTag in materialTags)
		{
			if (tagComponent.HasTag(gameplayTag))
			{
				return gameplayTag;
			}
		}
		return GameplayTags.Material_None;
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetMaterialTag, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tagComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetMaterialTag && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<GameplayTag>(GetMaterialTag(VariantUtils.ConvertTo<GameplayTagComponent>(in args[0])));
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
		if (method == MethodName.GetMaterialTag)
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
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.VelocityThreshold)
		{
			VelocityThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.VelocityThreshold)
		{
			value = VariantUtils.CreateFrom(in VelocityThreshold);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VelocityThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.VelocityThreshold, Variant.From(in VelocityThreshold));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Enabled, out var value))
		{
			Enabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.VelocityThreshold, out var value2))
		{
			VelocityThreshold = value2.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CollisionSoundComponent;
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
