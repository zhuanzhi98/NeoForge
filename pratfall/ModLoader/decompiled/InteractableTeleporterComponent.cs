using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableTeleporterComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableTeleporterComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName GetTargetPlayer = "GetTargetPlayer";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName TargetPosition = "TargetPosition";

		public static readonly StringName EffectDelay = "EffectDelay";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName WormHolePosition = "WormHolePosition";

		public static readonly StringName WormHoleAnimationPreloadTime = "WormHoleAnimationPreloadTime";

		public static readonly StringName _throwPosition = "_throwPosition";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D TargetPosition;

	[Export(PropertyHint.None, "")]
	public float EffectDelay = 5f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public Node3D WormHolePosition;

	[Export(PropertyHint.None, "")]
	public float WormHoleAnimationPreloadTime = 0.5f;

	private Vector3 _throwPosition;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate
		{
			Entity.ExplosionComponent.StartDetonation();
			_throwPosition = GetEntity<Node3D>().GlobalPosition;
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable2.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			Entity.ExplosionComponent.StopDetonation();
		});
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, (Action<ExplosionComponent>)delegate
		{
			Interactable.IsInteractable = false;
			Node3D root = GetEntity<Node3D>();
			Particles.Reparent(root.GetParent());
			Particles.Emitting = true;
			Player targetPlayer = null;
			if (Entity.NetworkComponent.HasAuthority())
			{
				targetPlayer = GetTargetPlayer(_throwPosition);
				if (!targetPlayer.IsValid())
				{
					targetPlayer = Player.LocalPlayer;
				}
				if (targetPlayer.IsValid())
				{
					targetPlayer.PlayerTeleportEffectComponent.PlayEffect(EffectDelay);
				}
			}
			WaitJob.Create(delegate
			{
				if (root.IsValid())
				{
					ExplosionManager.Instance.PlayWormholeAnimation(WormHolePosition.GlobalPosition);
				}
			}, EffectDelay - WormHoleAnimationPreloadTime);
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					Particles.Emitting = false;
					if (Entity.NetworkComponent.HasAuthority() && targetPlayer.IsValid())
					{
						targetPlayer.RequestTeleport(TargetPosition.GlobalPosition);
					}
				}
			}, EffectDelay);
		});
	}

	public void OnDestroy()
	{
		if (Particles.IsValid())
		{
			Particles.QueueFree();
		}
	}

	private Player GetTargetPlayer(Vector3 fromPos)
	{
		Player result = null;
		float num = 0f;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item != Player.LocalPlayer && item.IsValid())
			{
				float num2 = item.GlobalPosition.DistanceTo(fromPos);
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetTargetPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "fromPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetTargetPlayer && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Player>(GetTargetPlayer(VariantUtils.ConvertTo<Vector3>(in args[0])));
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.GetTargetPlayer)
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
		if (name == PropertyName.TargetPosition)
		{
			TargetPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.EffectDelay)
		{
			EffectDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.WormHolePosition)
		{
			WormHolePosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.WormHoleAnimationPreloadTime)
		{
			WormHoleAnimationPreloadTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._throwPosition)
		{
			_throwPosition = VariantUtils.ConvertTo<Vector3>(in value);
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
		if (name == PropertyName.TargetPosition)
		{
			value = VariantUtils.CreateFrom(in TargetPosition);
			return true;
		}
		if (name == PropertyName.EffectDelay)
		{
			value = VariantUtils.CreateFrom(in EffectDelay);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName.WormHolePosition)
		{
			value = VariantUtils.CreateFrom(in WormHolePosition);
			return true;
		}
		if (name == PropertyName.WormHoleAnimationPreloadTime)
		{
			value = VariantUtils.CreateFrom(in WormHoleAnimationPreloadTime);
			return true;
		}
		if (name == PropertyName._throwPosition)
		{
			value = VariantUtils.CreateFrom(in _throwPosition);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EffectDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WormHolePosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WormHoleAnimationPreloadTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._throwPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.TargetPosition, Variant.From(in TargetPosition));
		info.AddProperty(PropertyName.EffectDelay, Variant.From(in EffectDelay));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName.WormHolePosition, Variant.From(in WormHolePosition));
		info.AddProperty(PropertyName.WormHoleAnimationPreloadTime, Variant.From(in WormHoleAnimationPreloadTime));
		info.AddProperty(PropertyName._throwPosition, Variant.From(in _throwPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.TargetPosition, out var value2))
		{
			TargetPosition = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.EffectDelay, out var value3))
		{
			EffectDelay = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value4))
		{
			Particles = value4.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.WormHolePosition, out var value5))
		{
			WormHolePosition = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.WormHoleAnimationPreloadTime, out var value6))
		{
			WormHoleAnimationPreloadTime = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._throwPosition, out var value7))
		{
			_throwPosition = value7.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableTeleporterComponent;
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
