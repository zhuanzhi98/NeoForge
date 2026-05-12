using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/NoFallDamageAreaComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class NoFallDamageAreaComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnExitTree = "OnExitTree";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName TriggerOnBodyEntered = "TriggerOnBodyEntered";

		public static readonly StringName TriggerOnBodyExited = "TriggerOnBodyExited";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName CancelFallDamageContinuously = "CancelFallDamageContinuously";

		public static readonly StringName LandingSound = "LandingSound";

		public static readonly StringName Bounce = "Bounce";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public bool CancelFallDamageContinuously = true;

	[Export(PropertyHint.None, "")]
	public AudioClip LandingSound;

	[Export(PropertyHint.None, "")]
	public bool Bounce = true;

	private List<Player> _playersInBody = new List<Player>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		Trigger.BodyEntered += TriggerOnBodyEntered;
		Trigger.BodyExited += TriggerOnBodyExited;
	}

	public void OnExitTree()
	{
		if (Trigger.IsValid())
		{
			Trigger.BodyEntered -= TriggerOnBodyEntered;
			Trigger.BodyExited -= TriggerOnBodyExited;
		}
	}

	public void OnDestroy()
	{
		if (!this.IsValid())
		{
			return;
		}
		foreach (Player item in _playersInBody)
		{
			if (item.IsValid())
			{
				PlayerFallDamageComponent playerFallDamageComponent = item.PlayerFallDamageComponent;
				playerFallDamageComponent.OnBeforeDamage = (Func<IEntity, Vector3, float, float>)Delegate.Remove(playerFallDamageComponent.OnBeforeDamage, new Func<IEntity, Vector3, float, float>(OnBeforeDamage));
			}
		}
		_playersInBody.Clear();
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (!CancelFallDamageContinuously)
		{
			return;
		}
		foreach (Player item in _playersInBody)
		{
			item.PlayerFallDamageComponent.ClearFallDamage();
		}
	}

	private void TriggerOnBodyEntered(Node3D body)
	{
		if (body is Player player)
		{
			PlayerFallDamageComponent playerFallDamageComponent = player.PlayerFallDamageComponent;
			playerFallDamageComponent.OnBeforeDamage = (Func<IEntity, Vector3, float, float>)Delegate.Combine(playerFallDamageComponent.OnBeforeDamage, new Func<IEntity, Vector3, float, float>(OnBeforeDamage));
			_playersInBody.Add(player);
		}
	}

	private void TriggerOnBodyExited(Node3D body)
	{
		if (body is Player player)
		{
			PlayerFallDamageComponent playerFallDamageComponent = player.PlayerFallDamageComponent;
			playerFallDamageComponent.OnBeforeDamage = (Func<IEntity, Vector3, float, float>)Delegate.Remove(playerFallDamageComponent.OnBeforeDamage, new Func<IEntity, Vector3, float, float>(OnBeforeDamage));
			_playersInBody.Remove(player);
		}
	}

	private float OnBeforeDamage(IEntity entity, Vector3 velocity, float damage)
	{
		if (!this.IsValid())
		{
			return damage;
		}
		if (!Bounce)
		{
			return 0f;
		}
		if (damage == 0f)
		{
			return 0f;
		}
		if (!entity.IsEntityValid())
		{
			return 0f;
		}
		RigidBody3DEntity rigidBody3DEntity = entity as RigidBody3DEntity;
		if (rigidBody3DEntity.IsValid())
		{
			Vector3 impulse = -velocity.Reflect(Vector3.Up) * 0.5f * rigidBody3DEntity.Mass;
			rigidBody3DEntity.ApplyCentralImpulseSafe(impulse);
			LandingSound.Play(rigidBody3DEntity.GlobalPosition);
		}
		return 0f;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerOnBodyEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerOnBodyExited, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnBodyEntered && args.Count == 1)
		{
			TriggerOnBodyEntered(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnBodyExited && args.Count == 1)
		{
			TriggerOnBodyExited(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.TriggerOnBodyEntered)
		{
			return true;
		}
		if (method == MethodName.TriggerOnBodyExited)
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
		if (name == PropertyName.Trigger)
		{
			Trigger = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.CancelFallDamageContinuously)
		{
			CancelFallDamageContinuously = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LandingSound)
		{
			LandingSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.Bounce)
		{
			Bounce = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Trigger)
		{
			value = VariantUtils.CreateFrom(in Trigger);
			return true;
		}
		if (name == PropertyName.CancelFallDamageContinuously)
		{
			value = VariantUtils.CreateFrom(in CancelFallDamageContinuously);
			return true;
		}
		if (name == PropertyName.LandingSound)
		{
			value = VariantUtils.CreateFrom(in LandingSound);
			return true;
		}
		if (name == PropertyName.Bounce)
		{
			value = VariantUtils.CreateFrom(in Bounce);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Trigger, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CancelFallDamageContinuously, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LandingSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Bounce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Trigger, Variant.From(in Trigger));
		info.AddProperty(PropertyName.CancelFallDamageContinuously, Variant.From(in CancelFallDamageContinuously));
		info.AddProperty(PropertyName.LandingSound, Variant.From(in LandingSound));
		info.AddProperty(PropertyName.Bounce, Variant.From(in Bounce));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Trigger, out var value))
		{
			Trigger = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.CancelFallDamageContinuously, out var value2))
		{
			CancelFallDamageContinuously = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LandingSound, out var value3))
		{
			LandingSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.Bounce, out var value4))
		{
			Bounce = value4.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NoFallDamageAreaComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.PhysicUpdate;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
