using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerHealthComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerHealthComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName PlayHungrySound = "PlayHungrySound";

		public static readonly StringName ResetHealth = "ResetHealth";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName AddFood = "AddFood";

		public static readonly StringName OnBeforeTakeDamage = "OnBeforeTakeDamage";

		public static readonly StringName OnOverHeal = "OnOverHeal";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName FoodNormalized = "FoodNormalized";

		public static readonly StringName HungerNormalized = "HungerNormalized";

		public static readonly StringName FoodValue = "FoodValue";

		public static readonly StringName CurrentTotalHealth = "CurrentTotalHealth";

		public static readonly StringName MaxFoodValue = "MaxFoodValue";

		public static readonly StringName FoodConsumptionPerSecond = "FoodConsumptionPerSecond";

		public static readonly StringName HungrySoundThreshold = "HungrySoundThreshold";

		public static readonly StringName HungrySound = "HungrySound";

		public static readonly StringName _foodConsumptionPerSecondFraction = "_foodConsumptionPerSecondFraction";

		public static readonly StringName _lastFoodValue = "_lastFoodValue";

		public static readonly StringName _enablePlayHungrySound = "_enablePlayHungrySound";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public ushort MaxFoodValue;

	[Export(PropertyHint.None, "")]
	public float FoodConsumptionPerSecond = 0.1f;

	[Export(PropertyHint.None, "")]
	public float HungrySoundThreshold = 40f;

	[Export(PropertyHint.None, "")]
	public AudioClip HungrySound;

	private readonly NetworkVarUShort _foodValue = new NetworkVarUShort(0);

	private float _foodConsumptionPerSecondFraction;

	private ushort _lastFoodValue;

	private bool _enablePlayHungrySound;

	private IEntity __internalEntity;

	public float FoodNormalized => _foodValue.Value / MaxFoodValue;

	public float HungerNormalized => 1f - FoodNormalized;

	public ushort FoodValue => _foodValue.Value;

	public int CurrentTotalHealth => Entity.HitPointsComponent.CurrentHealth + _foodValue.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_foodValue);
		_foodValue.OnValueChanged += delegate(ushort food)
		{
			if (_enablePlayHungrySound && (float)(int)food < HungrySoundThreshold && (float)(int)_lastFoodValue >= HungrySoundThreshold)
			{
				PlayHungrySound();
			}
			_lastFoodValue = food;
		};
		ResetHealth();
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnOnGameEventReceived;
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnBeforeTakeDamage = (Func<ushort, NetworkComponent, ushort>)Delegate.Combine(hitPointsComponent.OnBeforeTakeDamage, new Func<ushort, NetworkComponent, ushort>(OnBeforeTakeDamage));
		HitPointsComponent hitPointsComponent2 = Entity.HitPointsComponent;
		hitPointsComponent2.OnOverHeal = (Action<ushort>)Delegate.Combine(hitPointsComponent2.OnOverHeal, new Action<ushort>(OnOverHeal));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnOnGameEventReceived;
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnBeforeTakeDamage = (Func<ushort, NetworkComponent, ushort>)Delegate.Remove(hitPointsComponent.OnBeforeTakeDamage, new Func<ushort, NetworkComponent, ushort>(OnBeforeTakeDamage));
		HitPointsComponent hitPointsComponent2 = Entity.HitPointsComponent;
		hitPointsComponent2.OnOverHeal = (Action<ushort>)Delegate.Remove(hitPointsComponent2.OnOverHeal, new Action<ushort>(OnOverHeal));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 107)
		{
			PlayHungrySound();
		}
	}

	private void PlayHungrySound()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(131, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdPlayHungrySound");
		}
		Node3D entity = GetEntity<Node3D>();
		HungrySound.Play(entity.GlobalPosition);
	}

	private void OnOnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			ResetHealth();
			Entity.HitPointsComponent.MarkInvincibleAfterRevive(1f);
		}
	}

	private void ResetHealth()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_foodValue.Value = MaxFoodValue;
			_foodConsumptionPerSecondFraction = 0f;
			Entity.HitPointsComponent.Heal(150);
		}
	}

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && WorldEntity.Instance.EnableStarvation)
		{
			_foodConsumptionPerSecondFraction += FoodConsumptionPerSecond * (float)delta;
			if (_foodConsumptionPerSecondFraction >= 1f)
			{
				ushort num = (ushort)_foodConsumptionPerSecondFraction;
				_foodConsumptionPerSecondFraction -= (int)num;
				_enablePlayHungrySound = true;
				_foodValue.Value = (ushort)Mathf.Clamp(_foodValue.Value - num, 0, MaxFoodValue);
				_enablePlayHungrySound = false;
			}
		}
	}

	public void AddFood(ushort amount)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_foodValue.Value = (ushort)Mathf.Clamp(_foodValue.Value + amount, 0, MaxFoodValue);
		}
	}

	private ushort OnBeforeTakeDamage(ushort damage, NetworkComponent origin)
	{
		if (Entity.NetworkComponent.HasAuthority() && _foodValue.Value > 0)
		{
			if (_foodValue.Value >= damage)
			{
				_foodValue.Value -= damage;
				damage = 0;
			}
			else
			{
				damage -= _foodValue.Value;
				_foodValue.Value = 0;
			}
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Player_Damage, new GameEvent<IEntity, int>(Entity, damage));
		return damage;
	}

	private void OnOverHeal(ushort heal)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_foodValue.Value = (ushort)Mathf.Clamp(_foodValue.Value + heal, 0, MaxFoodValue);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayHungrySound, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ResetHealth, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AddFood, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "amount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnBeforeTakeDamage, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "damage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "origin", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnOverHeal, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "heal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.PlayHungrySound && args.Count == 0)
		{
			PlayHungrySound();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetHealth && args.Count == 0)
		{
			ResetHealth();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddFood && args.Count == 1)
		{
			AddFood(VariantUtils.ConvertTo<ushort>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnBeforeTakeDamage && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<ushort>(OnBeforeTakeDamage(VariantUtils.ConvertTo<ushort>(in args[0]), VariantUtils.ConvertTo<NetworkComponent>(in args[1])));
			return true;
		}
		if (method == MethodName.OnOverHeal && args.Count == 1)
		{
			OnOverHeal(VariantUtils.ConvertTo<ushort>(in args[0]));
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.PlayHungrySound)
		{
			return true;
		}
		if (method == MethodName.ResetHealth)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.AddFood)
		{
			return true;
		}
		if (method == MethodName.OnBeforeTakeDamage)
		{
			return true;
		}
		if (method == MethodName.OnOverHeal)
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
		if (name == PropertyName.MaxFoodValue)
		{
			MaxFoodValue = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.FoodConsumptionPerSecond)
		{
			FoodConsumptionPerSecond = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HungrySoundThreshold)
		{
			HungrySoundThreshold = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HungrySound)
		{
			HungrySound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._foodConsumptionPerSecondFraction)
		{
			_foodConsumptionPerSecondFraction = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastFoodValue)
		{
			_lastFoodValue = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName._enablePlayHungrySound)
		{
			_enablePlayHungrySound = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == PropertyName.FoodNormalized)
		{
			from = FoodNormalized;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.HungerNormalized)
		{
			from = HungerNormalized;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.FoodValue)
		{
			value = VariantUtils.CreateFrom<ushort>(FoodValue);
			return true;
		}
		if (name == PropertyName.CurrentTotalHealth)
		{
			value = VariantUtils.CreateFrom<int>(CurrentTotalHealth);
			return true;
		}
		if (name == PropertyName.MaxFoodValue)
		{
			value = VariantUtils.CreateFrom(in MaxFoodValue);
			return true;
		}
		if (name == PropertyName.FoodConsumptionPerSecond)
		{
			value = VariantUtils.CreateFrom(in FoodConsumptionPerSecond);
			return true;
		}
		if (name == PropertyName.HungrySoundThreshold)
		{
			value = VariantUtils.CreateFrom(in HungrySoundThreshold);
			return true;
		}
		if (name == PropertyName.HungrySound)
		{
			value = VariantUtils.CreateFrom(in HungrySound);
			return true;
		}
		if (name == PropertyName._foodConsumptionPerSecondFraction)
		{
			value = VariantUtils.CreateFrom(in _foodConsumptionPerSecondFraction);
			return true;
		}
		if (name == PropertyName._lastFoodValue)
		{
			value = VariantUtils.CreateFrom(in _lastFoodValue);
			return true;
		}
		if (name == PropertyName._enablePlayHungrySound)
		{
			value = VariantUtils.CreateFrom(in _enablePlayHungrySound);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxFoodValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FoodConsumptionPerSecond, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HungrySoundThreshold, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HungrySound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FoodNormalized, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.HungerNormalized, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.FoodValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.CurrentTotalHealth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._foodConsumptionPerSecondFraction, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastFoodValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._enablePlayHungrySound, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MaxFoodValue, Variant.From(in MaxFoodValue));
		info.AddProperty(PropertyName.FoodConsumptionPerSecond, Variant.From(in FoodConsumptionPerSecond));
		info.AddProperty(PropertyName.HungrySoundThreshold, Variant.From(in HungrySoundThreshold));
		info.AddProperty(PropertyName.HungrySound, Variant.From(in HungrySound));
		info.AddProperty(PropertyName._foodConsumptionPerSecondFraction, Variant.From(in _foodConsumptionPerSecondFraction));
		info.AddProperty(PropertyName._lastFoodValue, Variant.From(in _lastFoodValue));
		info.AddProperty(PropertyName._enablePlayHungrySound, Variant.From(in _enablePlayHungrySound));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MaxFoodValue, out var value))
		{
			MaxFoodValue = value.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.FoodConsumptionPerSecond, out var value2))
		{
			FoodConsumptionPerSecond = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HungrySoundThreshold, out var value3))
		{
			HungrySoundThreshold = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HungrySound, out var value4))
		{
			HungrySound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._foodConsumptionPerSecondFraction, out var value5))
		{
			_foodConsumptionPerSecondFraction = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastFoodValue, out var value6))
		{
			_lastFoodValue = value6.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName._enablePlayHungrySound, out var value7))
		{
			_enablePlayHungrySound = value7.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerHealthComponent;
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
