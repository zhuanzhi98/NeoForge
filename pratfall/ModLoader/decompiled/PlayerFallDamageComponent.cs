using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerFallDamageComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerFallDamageComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName ResetFallDamage = "ResetFallDamage";

		public static readonly StringName ClearFallDamage = "ClearFallDamage";

		public static readonly StringName IsFalling = "IsFalling";

		public static readonly StringName ResolveFallDamage = "ResolveFallDamage";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName VelocityThreshold = "VelocityThreshold";

		public static readonly StringName AboveBounceThreshold = "AboveBounceThreshold";

		public static readonly StringName DamagePerVelocity = "DamagePerVelocity";

		public static readonly StringName UnconsciousDamageThreshold = "UnconsciousDamageThreshold";

		public static readonly StringName DamageSound = "DamageSound";

		public static readonly StringName _lastLinearVelocity = "_lastLinearVelocity";

		public static readonly StringName _previousLastLinearVelocity = "_previousLastLinearVelocity";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float VelocityThreshold = 10f;

	[Export(PropertyHint.None, "")]
	public float AboveBounceThreshold = 2f;

	[Export(PropertyHint.None, "")]
	public float DamagePerVelocity = 15f;

	[Export(PropertyHint.None, "")]
	public float UnconsciousDamageThreshold = 40f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageSound;

	public Func<IEntity, Vector3, float, float> OnBeforeDamage;

	private Vector3 _lastLinearVelocity;

	private Vector3 _previousLastLinearVelocity;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		ResetFallDamage();
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !WorldEntity.Instance.IsValid())
		{
			return;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!entity.Freeze)
		{
			Vector3 linearVelocity = entity.LinearVelocity;
			_previousLastLinearVelocity = _lastLinearVelocity;
			_lastLinearVelocity = linearVelocity;
			ResolveFallDamage();
			float value = 0f - linearVelocity.Y;
			if (PlayerHudController.Instance.CanSpectateOtherPlayer())
			{
				value = 0f;
			}
			value = Mathf.Clamp(Mathf.Remap(value, 4f, 10f, -50f, -10f), -50f, -10f);
			if (!float.IsNaN(value))
			{
				WorldEntity.Instance.WindAudio.VolumeDb = value;
			}
		}
	}

	public void ResetFallDamage()
	{
		GetEntity<RigidBody3D>().LinearVelocity = Vector3.Zero;
		_previousLastLinearVelocity = Vector3.Zero;
		_lastLinearVelocity = Vector3.Zero;
	}

	public void ClearFallDamage()
	{
		_previousLastLinearVelocity = Vector3.Zero;
		_lastLinearVelocity = Vector3.Zero;
	}

	public bool IsFalling(float multiplier = 1f)
	{
		return _previousLastLinearVelocity.Y <= (0f - VelocityThreshold) * multiplier;
	}

	private void ResolveFallDamage()
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!entity.IsValid() || !ProceduralCaveComponent.Instance.IsValid())
		{
			return;
		}
		Vector3 linearVelocity = entity.LinearVelocity;
		bool flag = false;
		bool flag2 = false;
		if (_previousLastLinearVelocity.Y <= 0f - VelocityThreshold && linearVelocity.Y > 0f - VelocityThreshold)
		{
			flag = true;
		}
		if (_previousLastLinearVelocity.Y <= 0f - AboveBounceThreshold && linearVelocity.Y > 0f - AboveBounceThreshold)
		{
			flag2 = true;
		}
		if (!flag && !flag2)
		{
			return;
		}
		float num = 0f - _previousLastLinearVelocity.Y;
		float num2 = 0f;
		if (flag)
		{
			num2 = (num - VelocityThreshold) * DamagePerVelocity;
			CustomGameSettingsOffLowDefaultHigh gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.FallDamage, CustomGameSettingsOffLowDefaultHigh.Default);
			if (gameSettings == CustomGameSettingsOffLowDefaultHigh.Off)
			{
				num2 = 0f;
			}
			if (gameSettings == CustomGameSettingsOffLowDefaultHigh.Low)
			{
				num2 *= CustomGameManager.FallDamageLowMultiplier;
			}
			if (gameSettings == CustomGameSettingsOffLowDefaultHigh.High)
			{
				num2 *= CustomGameManager.FallDamageHighMultiplier;
			}
		}
		MaterialConfig materialConfig = null;
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			byte materialId;
			bool num3 = ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(entity.GlobalPosition + Vector3.Up * 0.05f, Vector3.Down * 0.1f, out materialId);
			if (num3)
			{
				materialConfig = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
			}
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Fall_Damage, new GameEvent<IEntity, float, MaterialConfig>(Entity, num2, materialConfig));
			if (num3)
			{
				if (materialConfig.Bounce > 0f && flag2)
				{
					Vector3 impulse = -_previousLastLinearVelocity.Reflect(Vector3.Up) * materialConfig.Bounce * entity.Mass;
					entity.ApplyCentralImpulseSafe(impulse);
				}
				if (materialConfig.Damage > 0)
				{
					Entity.PlayerContactDamageComponent.ApplyDamageFrom(materialConfig);
				}
				if (flag && !materialConfig.FallDamage)
				{
					materialConfig.LandingSound.Play(entity.GlobalPosition);
					_previousLastLinearVelocity = Vector3.Zero;
					_lastLinearVelocity = Vector3.Zero;
					return;
				}
			}
		}
		if (OnBeforeDamage != null)
		{
			num2 = OnBeforeDamage(Entity, _previousLastLinearVelocity, num2);
		}
		if (flag && (ushort)num2 > 0)
		{
			Entity.HitPointsComponent.TakeDamage((ushort)num2);
			if (num2 >= UnconsciousDamageThreshold && CustomGameManager.GetGameSettings(CustomGameSettings.FallRagdoll, defaultValue: true))
			{
				Entity.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
			}
			DamageSound.Play(entity.GlobalPosition);
			_previousLastLinearVelocity = Vector3.Zero;
			_lastLinearVelocity = Vector3.Zero;
			PlayerHudController.Instance.ShowDamageVignette();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetFallDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearFallDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsFalling, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "multiplier", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResolveFallDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetFallDamage && args.Count == 0)
		{
			ResetFallDamage();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearFallDamage && args.Count == 0)
		{
			ClearFallDamage();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsFalling && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsFalling(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.ResolveFallDamage && args.Count == 0)
		{
			ResolveFallDamage();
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.ResetFallDamage)
		{
			return true;
		}
		if (method == MethodName.ClearFallDamage)
		{
			return true;
		}
		if (method == MethodName.IsFalling)
		{
			return true;
		}
		if (method == MethodName.ResolveFallDamage)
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
		if (name == PropertyName.VelocityThreshold)
		{
			VelocityThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AboveBounceThreshold)
		{
			AboveBounceThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DamagePerVelocity)
		{
			DamagePerVelocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.UnconsciousDamageThreshold)
		{
			UnconsciousDamageThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DamageSound)
		{
			DamageSound = VariantUtils.ConvertTo<AudioClip>(in value);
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
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.VelocityThreshold)
		{
			value = VariantUtils.CreateFrom(in VelocityThreshold);
			return true;
		}
		if (name == PropertyName.AboveBounceThreshold)
		{
			value = VariantUtils.CreateFrom(in AboveBounceThreshold);
			return true;
		}
		if (name == PropertyName.DamagePerVelocity)
		{
			value = VariantUtils.CreateFrom(in DamagePerVelocity);
			return true;
		}
		if (name == PropertyName.UnconsciousDamageThreshold)
		{
			value = VariantUtils.CreateFrom(in UnconsciousDamageThreshold);
			return true;
		}
		if (name == PropertyName.DamageSound)
		{
			value = VariantUtils.CreateFrom(in DamageSound);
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
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.VelocityThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AboveBounceThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DamagePerVelocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.UnconsciousDamageThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DamageSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastLinearVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._previousLastLinearVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.VelocityThreshold, Variant.From(in VelocityThreshold));
		info.AddProperty(PropertyName.AboveBounceThreshold, Variant.From(in AboveBounceThreshold));
		info.AddProperty(PropertyName.DamagePerVelocity, Variant.From(in DamagePerVelocity));
		info.AddProperty(PropertyName.UnconsciousDamageThreshold, Variant.From(in UnconsciousDamageThreshold));
		info.AddProperty(PropertyName.DamageSound, Variant.From(in DamageSound));
		info.AddProperty(PropertyName._lastLinearVelocity, Variant.From(in _lastLinearVelocity));
		info.AddProperty(PropertyName._previousLastLinearVelocity, Variant.From(in _previousLastLinearVelocity));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.VelocityThreshold, out var value))
		{
			VelocityThreshold = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AboveBounceThreshold, out var value2))
		{
			AboveBounceThreshold = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DamagePerVelocity, out var value3))
		{
			DamagePerVelocity = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.UnconsciousDamageThreshold, out var value4))
		{
			UnconsciousDamageThreshold = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DamageSound, out var value5))
		{
			DamageSound = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._lastLinearVelocity, out var value6))
		{
			_lastLinearVelocity = value6.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._previousLastLinearVelocity, out var value7))
		{
			_previousLastLinearVelocity = value7.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerFallDamageComponent;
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
