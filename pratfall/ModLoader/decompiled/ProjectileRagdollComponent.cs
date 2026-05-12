using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ProjectileRagdollComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ProjectileRagdollComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName ResetRested = "ResetRested";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName IsRested = "IsRested";

		public static readonly StringName EnabledOnReady = "EnabledOnReady";

		public static readonly StringName ForceMultiplier = "ForceMultiplier";

		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName ActivationStrategy = "ActivationStrategy";

		public static readonly StringName ResetStrategy = "ResetStrategy";

		public static readonly StringName LinearVelocityRestingThreshold = "LinearVelocityRestingThreshold";

		public static readonly StringName _lastLinearVelocity = "_lastLinearVelocity";

		public static readonly StringName _previousLastLinearVelocity = "_previousLastLinearVelocity";

		public static readonly StringName _lifetime = "_lifetime";

		public static readonly StringName _ignoreNextRestFrame = "_ignoreNextRestFrame";

		public static readonly StringName _isEnabled = "_isEnabled";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool EnabledOnReady;

	[Export(PropertyHint.None, "")]
	public float ForceMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ActivationStrategy;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ResetStrategy;

	[Export(PropertyHint.None, "")]
	public float LinearVelocityRestingThreshold = 0.1f;

	private Vector3 _lastLinearVelocity;

	private Vector3 _previousLastLinearVelocity;

	private float _lifetime;

	private bool _ignoreNextRestFrame;

	private bool _isEnabled;

	private NetworkVarBool _isRested = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsEnabled => _isEnabled;

	public bool IsRested => _isRested.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isRested);
		_isEnabled = EnabledOnReady;
		ActivationStrategy = ActivationStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			_isEnabled = true;
			ResetRested();
		});
		ResetStrategy = ResetStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			_isEnabled = false;
		});
	}

	public void OnDestroy()
	{
		ActivationStrategy.CleanupIfNotNull();
		ResetStrategy.CleanupIfNotNull();
	}

	public void ResetRested()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isRested.Value = false;
			_ignoreNextRestFrame = true;
		}
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && _isEnabled)
		{
			_previousLastLinearVelocity = _lastLinearVelocity;
			_lastLinearVelocity = GetEntity<RigidBody3DEntity>().LinearVelocity;
			if (_lifetime < 1f)
			{
				_lifetime += (float)delta;
			}
			else if (!_ignoreNextRestFrame && !IsRested && !GetEntity<RigidBody3D>().Freeze && _lastLinearVelocity.LengthSquared() < LinearVelocityRestingThreshold * LinearVelocityRestingThreshold)
			{
				_isRested.Value = true;
			}
			_ignoreNextRestFrame = false;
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ResetRested, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.ResetRested && args.Count == 0)
		{
			ResetRested();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.ResetRested)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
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
		if (name == PropertyName.EnabledOnReady)
		{
			EnabledOnReady = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ForceMultiplier)
		{
			ForceMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.InteractableComponent)
		{
			InteractableComponent = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.ActivationStrategy)
		{
			ActivationStrategy = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.ResetStrategy)
		{
			ResetStrategy = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.LinearVelocityRestingThreshold)
		{
			LinearVelocityRestingThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastLinearVelocity)
		{
			_lastLinearVelocity = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._previousLastLinearVelocity)
		{
			_previousLastLinearVelocity = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._lifetime)
		{
			_lifetime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._ignoreNextRestFrame)
		{
			_ignoreNextRestFrame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isEnabled)
		{
			_isEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.IsEnabled)
		{
			from = IsEnabled;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.IsRested)
		{
			from = IsRested;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.EnabledOnReady)
		{
			value = VariantUtils.CreateFrom(in EnabledOnReady);
			return true;
		}
		if (name == PropertyName.ForceMultiplier)
		{
			value = VariantUtils.CreateFrom(in ForceMultiplier);
			return true;
		}
		if (name == PropertyName.InteractableComponent)
		{
			value = VariantUtils.CreateFrom(in InteractableComponent);
			return true;
		}
		if (name == PropertyName.ActivationStrategy)
		{
			value = VariantUtils.CreateFrom(in ActivationStrategy);
			return true;
		}
		if (name == PropertyName.ResetStrategy)
		{
			value = VariantUtils.CreateFrom(in ResetStrategy);
			return true;
		}
		if (name == PropertyName.LinearVelocityRestingThreshold)
		{
			value = VariantUtils.CreateFrom(in LinearVelocityRestingThreshold);
			return true;
		}
		if (name == PropertyName._lastLinearVelocity)
		{
			value = VariantUtils.CreateFrom(in _lastLinearVelocity);
			return true;
		}
		if (name == PropertyName._previousLastLinearVelocity)
		{
			value = VariantUtils.CreateFrom(in _previousLastLinearVelocity);
			return true;
		}
		if (name == PropertyName._lifetime)
		{
			value = VariantUtils.CreateFrom(in _lifetime);
			return true;
		}
		if (name == PropertyName._ignoreNextRestFrame)
		{
			value = VariantUtils.CreateFrom(in _ignoreNextRestFrame);
			return true;
		}
		if (name == PropertyName._isEnabled)
		{
			value = VariantUtils.CreateFrom(in _isEnabled);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnabledOnReady, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ForceMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ActivationStrategy, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResetStrategy, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LinearVelocityRestingThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsRested, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastLinearVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._previousLastLinearVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lifetime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._ignoreNextRestFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EnabledOnReady, Variant.From(in EnabledOnReady));
		info.AddProperty(PropertyName.ForceMultiplier, Variant.From(in ForceMultiplier));
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.ActivationStrategy, Variant.From(in ActivationStrategy));
		info.AddProperty(PropertyName.ResetStrategy, Variant.From(in ResetStrategy));
		info.AddProperty(PropertyName.LinearVelocityRestingThreshold, Variant.From(in LinearVelocityRestingThreshold));
		info.AddProperty(PropertyName._lastLinearVelocity, Variant.From(in _lastLinearVelocity));
		info.AddProperty(PropertyName._previousLastLinearVelocity, Variant.From(in _previousLastLinearVelocity));
		info.AddProperty(PropertyName._lifetime, Variant.From(in _lifetime));
		info.AddProperty(PropertyName._ignoreNextRestFrame, Variant.From(in _ignoreNextRestFrame));
		info.AddProperty(PropertyName._isEnabled, Variant.From(in _isEnabled));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EnabledOnReady, out var value))
		{
			EnabledOnReady = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ForceMultiplier, out var value2))
		{
			ForceMultiplier = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value3))
		{
			InteractableComponent = value3.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.ActivationStrategy, out var value4))
		{
			ActivationStrategy = value4.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.ResetStrategy, out var value5))
		{
			ResetStrategy = value5.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.LinearVelocityRestingThreshold, out var value6))
		{
			LinearVelocityRestingThreshold = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastLinearVelocity, out var value7))
		{
			_lastLinearVelocity = value7.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._previousLastLinearVelocity, out var value8))
		{
			_previousLastLinearVelocity = value8.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._lifetime, out var value9))
		{
			_lifetime = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._ignoreNextRestFrame, out var value10))
		{
			_ignoreNextRestFrame = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isEnabled, out var value11))
		{
			_isEnabled = value11.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ProjectileRagdollComponent;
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
