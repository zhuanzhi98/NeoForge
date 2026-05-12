using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerSlideEffectComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerSlideEffectComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName GetCurrentSlidingEffectDependingOnGround = "GetCurrentSlidingEffectDependingOnGround";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName IsSliding = "IsSliding";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName SlidingDotRange = "SlidingDotRange";

		public static readonly StringName MinSlidingSpeed = "MinSlidingSpeed";

		public static readonly StringName _defaultSlidingSound = "_defaultSlidingSound";

		public static readonly StringName _slideDuration = "_slideDuration";

		public static readonly StringName _currentGroundMaterial = "_currentGroundMaterial";

		public static readonly StringName _lastSlidingEffect = "_lastSlidingEffect";

		public static readonly StringName _currentSlidingEffect = "_currentSlidingEffect";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector2 SlidingDotRange = new Vector2(-1f, 0.75f);

	[Export(PropertyHint.None, "")]
	public float MinSlidingSpeed = 0.3f;

	private AudioStream _defaultSlidingSound;

	private float _slideDuration;

	private MaterialConfig _currentGroundMaterial;

	private SlidingEffect _lastSlidingEffect;

	private SlidingEffect _currentSlidingEffect;

	private Dictionary<MaterialConfig, SlidingEffect> _slidingEffects = new Dictionary<MaterialConfig, SlidingEffect>();

	private readonly NetworkVarBool _isSliding = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isSliding);
		_isSliding.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				_currentSlidingEffect = GetCurrentSlidingEffectDependingOnGround();
			}
			else
			{
				_currentSlidingEffect = null;
			}
		};
	}

	private SlidingEffect GetCurrentSlidingEffectDependingOnGround()
	{
		MaterialConfig currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (currentGroundMaterial.IsValid())
		{
			if (_slidingEffects.TryGetValue(currentGroundMaterial, out var value))
			{
				return value;
			}
			SlidingEffect slidingEffect = (SlidingEffect)currentGroundMaterial.SlidingEffectScene.Instantiate(PackedScene.GenEditState.Disabled);
			_slidingEffects.Add(currentGroundMaterial, slidingEffect);
			Node3D entity = GetEntity<Node3D>();
			entity.AddChild(slidingEffect, forceReadableName: false, InternalMode.Disabled);
			if (entity.GlobalPosition.IsFinite())
			{
				slidingEffect.GlobalPosition = entity.GlobalPosition;
			}
			return slidingEffect;
		}
		return null;
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (IsSliding())
		{
			_slideDuration += (float)delta;
		}
		else
		{
			_slideDuration = 0f;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isSliding.Value = _slideDuration > 0.1f;
		}
		if (_currentSlidingEffect != _lastSlidingEffect)
		{
			if (_lastSlidingEffect.IsValid())
			{
				_lastSlidingEffect.SetEnabled(enabled: false);
			}
			_lastSlidingEffect = _currentSlidingEffect;
			if (_currentSlidingEffect.IsValid())
			{
				_currentSlidingEffect.SetEnabled(_isSliding.Value);
			}
		}
		if (_currentGroundMaterial != Entity.FirstPersonMovementComponent.CurrentGroundMaterial)
		{
			_currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
			if (!_currentGroundMaterial.IsValid())
			{
				_currentSlidingEffect = null;
			}
			else
			{
				_currentSlidingEffect = GetCurrentSlidingEffectDependingOnGround();
			}
		}
	}

	private bool IsSliding()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return _isSliding.Value;
		}
		if (InputManager.IsCursorVisible)
		{
			return false;
		}
		if (!Entity.FirstPersonMovementComponent.IsGrounded)
		{
			return false;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (entity.LinearVelocity.LengthSquared() < MinSlidingSpeed * MinSlidingSpeed)
		{
			return false;
		}
		if (Entity.FirstPersonMovementComponent.GroundNormal.Dot(Vector3.Up) > 0.95f)
		{
			return false;
		}
		Vector2 vector = Input.GetVector(InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveBackward, InputActions.MoveForward);
		Vector3 movementDirectionInput = Entity.FirstPersonMovementComponent.GetMovementDirectionInput(vector);
		float num = entity.LinearVelocity.Normalized().Dot(movementDirectionInput.Normalized());
		if (num > SlidingDotRange.X && num < SlidingDotRange.Y)
		{
			return true;
		}
		return false;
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
			new MethodInfo(MethodName.GetCurrentSlidingEffectDependingOnGround, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsSliding, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.GetCurrentSlidingEffectDependingOnGround && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<SlidingEffect>(GetCurrentSlidingEffectDependingOnGround());
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsSliding && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsSliding());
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
		if (method == MethodName.GetCurrentSlidingEffectDependingOnGround)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.IsSliding)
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
		if (name == PropertyName.SlidingDotRange)
		{
			SlidingDotRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.MinSlidingSpeed)
		{
			MinSlidingSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._defaultSlidingSound)
		{
			_defaultSlidingSound = VariantUtils.ConvertTo<AudioStream>(in value);
			return true;
		}
		if (name == PropertyName._slideDuration)
		{
			_slideDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentGroundMaterial)
		{
			_currentGroundMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName._lastSlidingEffect)
		{
			_lastSlidingEffect = VariantUtils.ConvertTo<SlidingEffect>(in value);
			return true;
		}
		if (name == PropertyName._currentSlidingEffect)
		{
			_currentSlidingEffect = VariantUtils.ConvertTo<SlidingEffect>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SlidingDotRange)
		{
			value = VariantUtils.CreateFrom(in SlidingDotRange);
			return true;
		}
		if (name == PropertyName.MinSlidingSpeed)
		{
			value = VariantUtils.CreateFrom(in MinSlidingSpeed);
			return true;
		}
		if (name == PropertyName._defaultSlidingSound)
		{
			value = VariantUtils.CreateFrom(in _defaultSlidingSound);
			return true;
		}
		if (name == PropertyName._slideDuration)
		{
			value = VariantUtils.CreateFrom(in _slideDuration);
			return true;
		}
		if (name == PropertyName._currentGroundMaterial)
		{
			value = VariantUtils.CreateFrom(in _currentGroundMaterial);
			return true;
		}
		if (name == PropertyName._lastSlidingEffect)
		{
			value = VariantUtils.CreateFrom(in _lastSlidingEffect);
			return true;
		}
		if (name == PropertyName._currentSlidingEffect)
		{
			value = VariantUtils.CreateFrom(in _currentSlidingEffect);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2, PropertyName.SlidingDotRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinSlidingSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._defaultSlidingSound, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._slideDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentGroundMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastSlidingEffect, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentSlidingEffect, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SlidingDotRange, Variant.From(in SlidingDotRange));
		info.AddProperty(PropertyName.MinSlidingSpeed, Variant.From(in MinSlidingSpeed));
		info.AddProperty(PropertyName._defaultSlidingSound, Variant.From(in _defaultSlidingSound));
		info.AddProperty(PropertyName._slideDuration, Variant.From(in _slideDuration));
		info.AddProperty(PropertyName._currentGroundMaterial, Variant.From(in _currentGroundMaterial));
		info.AddProperty(PropertyName._lastSlidingEffect, Variant.From(in _lastSlidingEffect));
		info.AddProperty(PropertyName._currentSlidingEffect, Variant.From(in _currentSlidingEffect));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SlidingDotRange, out var value))
		{
			SlidingDotRange = value.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.MinSlidingSpeed, out var value2))
		{
			MinSlidingSpeed = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._defaultSlidingSound, out var value3))
		{
			_defaultSlidingSound = value3.As<AudioStream>();
		}
		if (info.TryGetProperty(PropertyName._slideDuration, out var value4))
		{
			_slideDuration = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentGroundMaterial, out var value5))
		{
			_currentGroundMaterial = value5.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName._lastSlidingEffect, out var value6))
		{
			_lastSlidingEffect = value6.As<SlidingEffect>();
		}
		if (info.TryGetProperty(PropertyName._currentSlidingEffect, out var value7))
		{
			_currentSlidingEffect = value7.As<SlidingEffect>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerSlideEffectComponent;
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
