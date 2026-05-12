using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerCollisionComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerCollisionComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnExitTree = "OnExitTree";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName ApplyCollisionEvent = "ApplyCollisionEvent";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DamageCollisionMask = "DamageCollisionMask";

		public static readonly StringName ImpactThresholdRigidBodies = "ImpactThresholdRigidBodies";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public uint DamageCollisionMask = 13u;

	[Export(PropertyHint.None, "")]
	public float ImpactThresholdRigidBodies = 3.5f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnExitTree()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 108)
		{
			ApplyCollisionEvent(eventData.GetEvent<NetworkEvent<Vector3>>().Value);
		}
	}

	private void ApplyCollisionEvent(Vector3 impulse)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (Entity.NetworkComponent.HasAuthority() && !CustomGameManager.GetGameSettings(CustomGameSettings.DisableRagdollWhenHitByItems, defaultValue: false))
		{
			entity.ApplyCentralImpulseSafe(impulse);
			entity.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			return;
		}
		PhysicsBody3D body = obj.Body;
		if (!(body is RigidBody3DEntity rigidBody3DEntity) || !rigidBody3DEntity.NetworkComponent.IsValid() || !rigidBody3DEntity.NetworkComponent.HasAuthority() || !rigidBody3DEntity.ProjectileRagdollComponent.IsValid() || rigidBody3DEntity.ProjectileRagdollComponent.IsRested || !rigidBody3DEntity.ProjectileRagdollComponent.IsEnabled)
		{
			return;
		}
		Vector3 velocity = obj.Velocity;
		Vector3 linearVelocity = entity.LinearVelocity;
		float num = (velocity - linearVelocity).Dot(-obj.Normal) * rigidBody3DEntity.Mass * rigidBody3DEntity.ProjectileRagdollComponent.ForceMultiplier;
		if ((DamageCollisionMask & body.CollisionLayer) != 0 && !(body as IEntity).HasGameplayTag(GameplayTags.Collision_Ignore_Player) && num > ImpactThresholdRigidBodies)
		{
			Vector3 normal = obj.Normal;
			normal.Y = 0.5f;
			normal = normal.Normalized();
			Vector3 vector = normal * entity.Mass * 5f;
			if (entity.NetworkComponent.HasAuthority())
			{
				ApplyCollisionEvent(vector);
			}
			else
			{
				entity.NetworkComponent.SendEvent(108, new NetworkEvent<Vector3>(vector), NetworkMessageSendOption.Reliable, "Constants.EventIdApplyImpulse");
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
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyCollisionEvent, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "impulse", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnEnterTree && args.Count == 0)
		{
			OnEnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnExitTree && args.Count == 0)
		{
			OnExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyCollisionEvent && args.Count == 1)
		{
			ApplyCollisionEvent(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.OnEnterTree)
		{
			return true;
		}
		if (method == MethodName.OnExitTree)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.ApplyCollisionEvent)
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
		if (name == PropertyName.DamageCollisionMask)
		{
			DamageCollisionMask = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		if (name == PropertyName.ImpactThresholdRigidBodies)
		{
			ImpactThresholdRigidBodies = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DamageCollisionMask)
		{
			value = VariantUtils.CreateFrom(in DamageCollisionMask);
			return true;
		}
		if (name == PropertyName.ImpactThresholdRigidBodies)
		{
			value = VariantUtils.CreateFrom(in ImpactThresholdRigidBodies);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.DamageCollisionMask, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ImpactThresholdRigidBodies, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DamageCollisionMask, Variant.From(in DamageCollisionMask));
		info.AddProperty(PropertyName.ImpactThresholdRigidBodies, Variant.From(in ImpactThresholdRigidBodies));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DamageCollisionMask, out var value))
		{
			DamageCollisionMask = value.As<uint>();
		}
		if (info.TryGetProperty(PropertyName.ImpactThresholdRigidBodies, out var value2))
		{
			ImpactThresholdRigidBodies = value2.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerCollisionComponent;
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
