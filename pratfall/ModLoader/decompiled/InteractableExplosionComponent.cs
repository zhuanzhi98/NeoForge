using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InteractableExplosionComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableExplosionComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName TriggerExplosion = "TriggerExplosion";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName Radius = "Radius";

		public static readonly StringName MaterialConfig = "MaterialConfig";

		public static readonly StringName ExplodeActivation = "ExplodeActivation";

		public static readonly StringName DetonationDamage = "DetonationDamage";

		public static readonly StringName AutoTriggerDelay = "AutoTriggerDelay";

		public static readonly StringName AutoTriggerForce = "AutoTriggerForce";

		public static readonly StringName _startGravityScale = "_startGravityScale";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public float Radius = 3f;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialConfig;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ExplodeActivation;

	[Export(PropertyHint.None, "")]
	public float DetonationDamage = 500f;

	[Export(PropertyHint.None, "")]
	public float AutoTriggerDelay = -1f;

	[Export(PropertyHint.None, "")]
	public float AutoTriggerForce = 20f;

	private float _startGravityScale;

	private NetworkVarBool _triggered = new NetworkVarBool();

	private JobHandle _detonateJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_triggered);
		ExplodeActivation = ExplodeActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Entity.NetworkComponent.HasAuthority() && _triggered.Value)
			{
				TriggerExplosion();
			}
		});
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactableComponent.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent holderComponent, bool thrown)
		{
			if (Entity.NetworkComponent.HasAuthority() && thrown)
			{
				_triggered.Value = true;
			}
			if (Entity.NetworkComponent.HasAuthority() && AutoTriggerDelay > 0f && !thrown)
			{
				Job.Cancel(ref _detonateJob);
				_detonateJob = WaitJob.Create(delegate
				{
					if (this.IsValid() && !_triggered.Value)
					{
						RigidBody3D entity = GetEntity<RigidBody3D>();
						if (entity.IsValid())
						{
							Vector3 zero = Vector3.Zero;
							zero.X = GD.RandRange(-1, 1);
							zero.Y = GD.RandRange(-1, 1);
							zero.Z = GD.RandRange(-1, 1);
							entity.ApplyCentralImpulseSafe(zero * AutoTriggerForce);
							TriggerExplosion();
						}
					}
				}, AutoTriggerDelay);
			}
		});
		InteractableComponent interactableComponent2 = InteractableComponent;
		interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactableComponent2.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_triggered.Value = false;
				Job.Cancel(ref _detonateJob);
			}
		});
	}

	private void TriggerExplosion()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.CanChangeOwner = false;
			_triggered.Value = true;
			Node3D entity = GetEntity<Node3D>();
			ExplosionManager.Instance.SpawnExplosionInNetwork(entity.GlobalPosition, Radius, DetonationDamage, 1f, MaterialConfig);
		}
	}

	public void OnDestroy()
	{
		ExplodeActivation.CleanupIfNotNull();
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
			new MethodInfo(MethodName.TriggerExplosion, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.TriggerExplosion && args.Count == 0)
		{
			TriggerExplosion();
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
		if (method == MethodName.TriggerExplosion)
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
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaterialConfig)
		{
			MaterialConfig = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.ExplodeActivation)
		{
			ExplodeActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.DetonationDamage)
		{
			DetonationDamage = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AutoTriggerDelay)
		{
			AutoTriggerDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AutoTriggerForce)
		{
			AutoTriggerForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startGravityScale)
		{
			_startGravityScale = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		if (name == PropertyName.MaterialConfig)
		{
			value = VariantUtils.CreateFrom(in MaterialConfig);
			return true;
		}
		if (name == PropertyName.ExplodeActivation)
		{
			value = VariantUtils.CreateFrom(in ExplodeActivation);
			return true;
		}
		if (name == PropertyName.DetonationDamage)
		{
			value = VariantUtils.CreateFrom(in DetonationDamage);
			return true;
		}
		if (name == PropertyName.AutoTriggerDelay)
		{
			value = VariantUtils.CreateFrom(in AutoTriggerDelay);
			return true;
		}
		if (name == PropertyName.AutoTriggerForce)
		{
			value = VariantUtils.CreateFrom(in AutoTriggerForce);
			return true;
		}
		if (name == PropertyName._startGravityScale)
		{
			value = VariantUtils.CreateFrom(in _startGravityScale);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialConfig, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ExplodeActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DetonationDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AutoTriggerDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AutoTriggerForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._startGravityScale, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
		info.AddProperty(PropertyName.MaterialConfig, Variant.From(in MaterialConfig));
		info.AddProperty(PropertyName.ExplodeActivation, Variant.From(in ExplodeActivation));
		info.AddProperty(PropertyName.DetonationDamage, Variant.From(in DetonationDamage));
		info.AddProperty(PropertyName.AutoTriggerDelay, Variant.From(in AutoTriggerDelay));
		info.AddProperty(PropertyName.AutoTriggerForce, Variant.From(in AutoTriggerForce));
		info.AddProperty(PropertyName._startGravityScale, Variant.From(in _startGravityScale));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Radius, out var value2))
		{
			Radius = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaterialConfig, out var value3))
		{
			MaterialConfig = value3.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.ExplodeActivation, out var value4))
		{
			ExplodeActivation = value4.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.DetonationDamage, out var value5))
		{
			DetonationDamage = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AutoTriggerDelay, out var value6))
		{
			AutoTriggerDelay = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AutoTriggerForce, out var value7))
		{
			AutoTriggerForce = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startGravityScale, out var value8))
		{
			_startGravityScale = value8.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableExplosionComponent;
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
