using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ThrowFlareComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ThrowFlareComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName UpdateFlareColor = "UpdateFlareColor";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName DoThrowFlare = "DoThrowFlare";

		public static readonly StringName ThrowFlare = "ThrowFlare";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CurrentFlares = "CurrentFlares";

		public static readonly StringName CurrentFlareRecoveryTime = "CurrentFlareRecoveryTime";

		public static readonly StringName CurrentFlareMaterial = "CurrentFlareMaterial";

		public static readonly StringName FlareScene = "FlareScene";

		public static readonly StringName MaxFlares = "MaxFlares";

		public static readonly StringName FlareRecoverySeconds = "FlareRecoverySeconds";

		public static readonly StringName ThrowStrength = "ThrowStrength";

		public static readonly StringName TorqueStrength = "TorqueStrength";

		public static readonly StringName NoFlareSound = "NoFlareSound";

		public static readonly StringName ThrowSound = "ThrowSound";

		public static readonly StringName FlareMaterial = "FlareMaterial";

		public static readonly StringName _currentFlares = "_currentFlares";

		public static readonly StringName _flareRecoveryTimer = "_flareRecoveryTimer";

		public static readonly StringName _instantiatedFlareMaterial = "_instantiatedFlareMaterial";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene FlareScene;

	[Export(PropertyHint.None, "")]
	public int MaxFlares = 3;

	[Export(PropertyHint.None, "")]
	public float FlareRecoverySeconds = 3f;

	[Export(PropertyHint.None, "")]
	public float ThrowStrength = 10f;

	[Export(PropertyHint.None, "")]
	public float TorqueStrength = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip NoFlareSound;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowSound;

	[Export(PropertyHint.None, "")]
	public Material FlareMaterial;

	private int _currentFlares;

	private float _flareRecoveryTimer;

	private BaseMaterial3D _instantiatedFlareMaterial;

	private IEntity __internalEntity;

	public int CurrentFlares => _currentFlares;

	public float CurrentFlareRecoveryTime => _flareRecoveryTimer;

	public Material CurrentFlareMaterial => _instantiatedFlareMaterial;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_currentFlares = MaxFlares;
		_instantiatedFlareMaterial = (BaseMaterial3D)FlareMaterial.Duplicate();
		Player entity = GetEntity<Player>();
		entity.OnPlayerColorChanged = (Action<Color>)Delegate.Combine(entity.OnPlayerColorChanged, (Action<Color>)delegate(Color color)
		{
			UpdateFlareColor(color);
		});
		UpdateFlareColor(entity.GetColor());
	}

	private void UpdateFlareColor(Color color)
	{
		_instantiatedFlareMaterial.AlbedoColor = color;
		_instantiatedFlareMaterial.Emission = color;
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_currentFlares < MaxFlares)
		{
			_flareRecoveryTimer += (float)delta;
			if (_flareRecoveryTimer >= FlareRecoverySeconds)
			{
				_currentFlares++;
				_flareRecoveryTimer -= FlareRecoverySeconds;
			}
		}
		if (!InputManager.IsCursorVisible && Input.IsActionJustPressed(InputActions.ThrowFlare))
		{
			DoThrowFlare();
		}
	}

	public void DoThrowFlare()
	{
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.DisableGlowsticks, defaultValue: false))
		{
			Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.EmptySlot);
			ThrowFlare();
		}
	}

	private void ThrowFlare()
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!entity.IsValid() || Entity.DeathComponent.IsDead())
		{
			return;
		}
		if (_currentFlares <= 0 && NoFlareSound.IsValid())
		{
			NoFlareSound.Play(entity.GlobalPosition);
			return;
		}
		if (ThrowSound.IsValid())
		{
			ThrowSound.Play(entity.GlobalPosition);
		}
		RigidBody3DEntity obj = Network.ComponentManager.SpawnNetworkPrefab(FlareScene).RootNode as RigidBody3DEntity;
		obj.GlobalPosition = Entity.InteractionComponent.InteractableHolder.HoldTransform.GlobalPosition;
		obj.LinearVelocity = entity.LinearVelocity;
		obj.AddCollisionExceptionWith(entity);
		obj.InteractableFlareComponent.OwnerId.Value = GetEntity<Player>().GetPlayerId();
		float throwStrength = ThrowStrength;
		obj.ApplyCentralImpulseSafe(Entity.InteractionComponent.InteractableHolder.HoldTransform.GlobalBasis.Z * throwStrength);
		obj.ApplyTorqueImpulseSafe(Entity.InteractionComponent.InteractableHolder.HoldTransform.GlobalBasis.X * TorqueStrength);
		_currentFlares--;
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Threw_Flare, new GameEvent<IEntity>(Entity));
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateFlareColor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DoThrowFlare, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ThrowFlare, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.UpdateFlareColor && args.Count == 1)
		{
			UpdateFlareColor(VariantUtils.ConvertTo<Color>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoThrowFlare && args.Count == 0)
		{
			DoThrowFlare();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ThrowFlare && args.Count == 0)
		{
			ThrowFlare();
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
		if (method == MethodName.UpdateFlareColor)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.DoThrowFlare)
		{
			return true;
		}
		if (method == MethodName.ThrowFlare)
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
		if (name == PropertyName.FlareScene)
		{
			FlareScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.MaxFlares)
		{
			MaxFlares = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.FlareRecoverySeconds)
		{
			FlareRecoverySeconds = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ThrowStrength)
		{
			ThrowStrength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.TorqueStrength)
		{
			TorqueStrength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NoFlareSound)
		{
			NoFlareSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ThrowSound)
		{
			ThrowSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.FlareMaterial)
		{
			FlareMaterial = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName._currentFlares)
		{
			_currentFlares = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._flareRecoveryTimer)
		{
			_flareRecoveryTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._instantiatedFlareMaterial)
		{
			_instantiatedFlareMaterial = VariantUtils.ConvertTo<BaseMaterial3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentFlares)
		{
			value = VariantUtils.CreateFrom<int>(CurrentFlares);
			return true;
		}
		if (name == PropertyName.CurrentFlareRecoveryTime)
		{
			value = VariantUtils.CreateFrom<float>(CurrentFlareRecoveryTime);
			return true;
		}
		if (name == PropertyName.CurrentFlareMaterial)
		{
			value = VariantUtils.CreateFrom<Material>(CurrentFlareMaterial);
			return true;
		}
		if (name == PropertyName.FlareScene)
		{
			value = VariantUtils.CreateFrom(in FlareScene);
			return true;
		}
		if (name == PropertyName.MaxFlares)
		{
			value = VariantUtils.CreateFrom(in MaxFlares);
			return true;
		}
		if (name == PropertyName.FlareRecoverySeconds)
		{
			value = VariantUtils.CreateFrom(in FlareRecoverySeconds);
			return true;
		}
		if (name == PropertyName.ThrowStrength)
		{
			value = VariantUtils.CreateFrom(in ThrowStrength);
			return true;
		}
		if (name == PropertyName.TorqueStrength)
		{
			value = VariantUtils.CreateFrom(in TorqueStrength);
			return true;
		}
		if (name == PropertyName.NoFlareSound)
		{
			value = VariantUtils.CreateFrom(in NoFlareSound);
			return true;
		}
		if (name == PropertyName.ThrowSound)
		{
			value = VariantUtils.CreateFrom(in ThrowSound);
			return true;
		}
		if (name == PropertyName.FlareMaterial)
		{
			value = VariantUtils.CreateFrom(in FlareMaterial);
			return true;
		}
		if (name == PropertyName._currentFlares)
		{
			value = VariantUtils.CreateFrom(in _currentFlares);
			return true;
		}
		if (name == PropertyName._flareRecoveryTimer)
		{
			value = VariantUtils.CreateFrom(in _flareRecoveryTimer);
			return true;
		}
		if (name == PropertyName._instantiatedFlareMaterial)
		{
			value = VariantUtils.CreateFrom(in _instantiatedFlareMaterial);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.FlareScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxFlares, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FlareRecoverySeconds, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowStrength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TorqueStrength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoFlareSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlareMaterial, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CurrentFlares, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentFlareRecoveryTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentFlares, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._flareRecoveryTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._instantiatedFlareMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentFlareMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FlareScene, Variant.From(in FlareScene));
		info.AddProperty(PropertyName.MaxFlares, Variant.From(in MaxFlares));
		info.AddProperty(PropertyName.FlareRecoverySeconds, Variant.From(in FlareRecoverySeconds));
		info.AddProperty(PropertyName.ThrowStrength, Variant.From(in ThrowStrength));
		info.AddProperty(PropertyName.TorqueStrength, Variant.From(in TorqueStrength));
		info.AddProperty(PropertyName.NoFlareSound, Variant.From(in NoFlareSound));
		info.AddProperty(PropertyName.ThrowSound, Variant.From(in ThrowSound));
		info.AddProperty(PropertyName.FlareMaterial, Variant.From(in FlareMaterial));
		info.AddProperty(PropertyName._currentFlares, Variant.From(in _currentFlares));
		info.AddProperty(PropertyName._flareRecoveryTimer, Variant.From(in _flareRecoveryTimer));
		info.AddProperty(PropertyName._instantiatedFlareMaterial, Variant.From(in _instantiatedFlareMaterial));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FlareScene, out var value))
		{
			FlareScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.MaxFlares, out var value2))
		{
			MaxFlares = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.FlareRecoverySeconds, out var value3))
		{
			FlareRecoverySeconds = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ThrowStrength, out var value4))
		{
			ThrowStrength = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.TorqueStrength, out var value5))
		{
			TorqueStrength = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NoFlareSound, out var value6))
		{
			NoFlareSound = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ThrowSound, out var value7))
		{
			ThrowSound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.FlareMaterial, out var value8))
		{
			FlareMaterial = value8.As<Material>();
		}
		if (info.TryGetProperty(PropertyName._currentFlares, out var value9))
		{
			_currentFlares = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName._flareRecoveryTimer, out var value10))
		{
			_flareRecoveryTimer = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName._instantiatedFlareMaterial, out var value11))
		{
			_instantiatedFlareMaterial = value11.As<BaseMaterial3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ThrowFlareComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
