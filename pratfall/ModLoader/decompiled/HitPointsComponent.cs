using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/HitPointsComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class HitPointsComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName MarkInvincibleAfterRevive = "MarkInvincibleAfterRevive";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName CheckDeath = "CheckDeath";

		public static readonly StringName RequestDamage = "RequestDamage";

		public static readonly StringName IsCurrentlyInvincible = "IsCurrentlyInvincible";

		public static readonly StringName TakeDamage = "TakeDamage";

		public static readonly StringName Heal = "Heal";

		public static readonly StringName HealFull = "HealFull";

		public static readonly StringName GetHitPoints = "GetHitPoints";

		public static readonly StringName IsDead = "IsDead";

		public static readonly StringName GetNormalizedHitPoints = "GetNormalizedHitPoints";

		public static readonly StringName StartDeathCountdown = "StartDeathCountdown";

		public static readonly StringName StopDeathCountdown = "StopDeathCountdown";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CurrentHealth = "CurrentHealth";

		public static readonly StringName MaxHitPoints = "MaxHitPoints";

		public static readonly StringName HasInfiniteHitPoints = "HasInfiniteHitPoints";

		public static readonly StringName StartHitPoints = "StartHitPoints";

		public static readonly StringName TimeUntilDeath = "TimeUntilDeath";

		public static readonly StringName IsNetworked = "IsNetworked";

		public static readonly StringName InvincibilityTimeAfterRevive = "InvincibilityTimeAfterRevive";

		public static readonly StringName _isDead = "_isDead";

		public static readonly StringName _passedDeathTime = "_passedDeathTime";

		public static readonly StringName _lastReviveTime = "_lastReviveTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public ushort MaxHitPoints = 100;

	[Export(PropertyHint.None, "")]
	public bool HasInfiniteHitPoints;

	[Export(PropertyHint.None, "")]
	public ushort StartHitPoints = 100;

	[Export(PropertyHint.None, "")]
	public double TimeUntilDeath = 3.0;

	[Export(PropertyHint.None, "")]
	public bool IsNetworked = true;

	[Export(PropertyHint.None, "")]
	public float InvincibilityTimeAfterRevive = -1f;

	public Action<ushort, NetworkComponent> OnHitPointsChange;

	public Func<ushort, NetworkComponent, ushort> OnBeforeTakeDamage;

	public Func<ushort, ushort> OnBeforeHeal;

	public Action<ushort> OnOverHeal;

	public Action OnHealFull;

	private NetworkVarUShort _currentHitPoints;

	private bool _isDead;

	private double _passedDeathTime;

	private double _lastReviveTime;

	private IEntity __internalEntity;

	public int CurrentHealth => _currentHitPoints.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public virtual void OnReady()
	{
		SetProcess(enable: false);
		_currentHitPoints = new NetworkVarUShort(StartHitPoints);
		_currentHitPoints.OnValueChanged += delegate
		{
		};
		if (IsNetworked)
		{
			Entity.NetworkComponent.RegisterVar(_currentHitPoints, NetworkMessageSendOption.Unreliable);
			NetworkComponent networkComponent = Entity.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEvent));
		}
		if (InvincibilityTimeAfterRevive > 0f)
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnResurrect = (Action)Delegate.Combine(deathComponent.OnResurrect, (Action)delegate
			{
				_lastReviveTime = Time.GetTicksMsec();
			});
		}
	}

	public virtual void OnDestroy()
	{
		if (IsNetworked)
		{
			NetworkComponent networkComponent = Entity.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEvent));
		}
	}

	public void MarkInvincibleAfterRevive(float durationOffset)
	{
		_lastReviveTime = (float)Time.GetTicksMsec() + durationOffset;
	}

	private void OnNetworkEvent(ushort id, NetworkFrameEvent data)
	{
		switch (id)
		{
		case 107:
			if (Entity.NetworkComponent.HasAuthority())
			{
				NetworkEvent<ushort, NetworkId> networkEvent2 = data.GetEvent<NetworkEvent<ushort, NetworkId>>();
				TakeDamage(networkEvent2.Value1, Network.ComponentManager.GetNetworkComponent(networkEvent2.Value2));
			}
			break;
		case 112:
		{
			NetworkEvent<ushort, NetworkId> networkEvent = data.GetEvent<NetworkEvent<ushort, NetworkId>>();
			OnHitPointsChange?.Invoke(networkEvent.Value1, Network.ComponentManager.GetNetworkComponent(networkEvent.Value2));
			break;
		}
		}
	}

	public virtual void OnUpdate(double delta)
	{
		_passedDeathTime += delta;
		CheckDeath();
	}

	private void CheckDeath()
	{
		if (_passedDeathTime >= TimeUntilDeath)
		{
			Entity.DeathComponent.Kill();
			_isDead = true;
			StopDeathCountdown();
		}
	}

	public void RequestDamage(ushort damage, NetworkComponent origin = null)
	{
		if (IsNetworked && !Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(107, new NetworkEvent<ushort, NetworkId>(damage, origin.IsValid() ? origin.NetworkId : NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTakeDamage");
		}
		else
		{
			TakeDamage(damage, origin);
		}
	}

	public bool IsCurrentlyInvincible()
	{
		if (InvincibilityTimeAfterRevive > 0f && (double)Time.GetTicksMsec() < _lastReviveTime + (double)(InvincibilityTimeAfterRevive * 1000f))
		{
			return true;
		}
		return false;
	}

	public void TakeDamage(ushort damage, NetworkComponent origin = null)
	{
		if ((IsNetworked && !Entity.NetworkComponent.HasAuthority()) || IsCurrentlyInvincible())
		{
			return;
		}
		if (OnBeforeTakeDamage != null)
		{
			damage = OnBeforeTakeDamage(damage, origin);
		}
		if (_currentHitPoints.Value != 0 && damage != 0 && !_isDead && !HasInfiniteHitPoints)
		{
			ushort value = _currentHitPoints.Value;
			if (damage >= value)
			{
				value = 0;
				StartDeathCountdown();
			}
			else
			{
				value -= damage;
			}
			_currentHitPoints.Value = value;
			OnHitPointsChange?.Invoke(value, origin);
			if (IsNetworked)
			{
				Entity.NetworkComponent.SendEvent(112, new NetworkEvent<ushort, NetworkId>(value, origin.IsValid() ? origin.NetworkId : NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTookDamage");
			}
		}
	}

	public void Heal(ushort heal)
	{
		if (IsNetworked && !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (OnBeforeHeal != null)
		{
			heal = OnBeforeHeal(heal);
		}
		if (_currentHitPoints.Value == MaxHitPoints || heal == 0 || HasInfiniteHitPoints)
		{
			if (heal > 0)
			{
				OnOverHeal?.Invoke(heal);
			}
			return;
		}
		_isDead = false;
		ushort value = _currentHitPoints.Value;
		if (heal >= MaxHitPoints - value)
		{
			ushort obj = (ushort)(heal - (MaxHitPoints - value));
			value = MaxHitPoints;
			OnOverHeal?.Invoke(obj);
		}
		else
		{
			value += heal;
		}
		StopDeathCountdown();
		_currentHitPoints.Value = value;
		OnHitPointsChange?.Invoke(value, null);
		if (IsNetworked)
		{
			Entity.NetworkComponent.SendEvent(112, new NetworkEvent<ushort, NetworkId>(value, NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTookDamage");
		}
	}

	public void HealFull()
	{
		if (IsNetworked && !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		OnHealFull?.Invoke();
		if (_currentHitPoints.Value != MaxHitPoints && !HasInfiniteHitPoints)
		{
			_isDead = false;
			StopDeathCountdown();
			_currentHitPoints.Value = MaxHitPoints;
			OnHitPointsChange?.Invoke(MaxHitPoints, null);
			if (IsNetworked)
			{
				Entity.NetworkComponent.SendEvent(112, new NetworkEvent<ushort, NetworkId>(MaxHitPoints, NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTookDamage");
			}
		}
	}

	public ushort GetHitPoints()
	{
		return _currentHitPoints.Value;
	}

	public bool IsDead()
	{
		return _isDead;
	}

	public float GetNormalizedHitPoints()
	{
		if (HasInfiniteHitPoints)
		{
			return 1f;
		}
		return Mathf.Clamp((float)(int)_currentHitPoints.Value / (float)(int)MaxHitPoints, 0f, 1f);
	}

	private void StartDeathCountdown()
	{
		_passedDeathTime = 0.0;
		SetProcess(enable: true);
		CheckDeath();
	}

	private void StopDeathCountdown()
	{
		_passedDeathTime = 0.0;
		SetProcess(enable: false);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(16)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.MarkInvincibleAfterRevive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "durationOffset", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckDeath, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RequestDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "damage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "origin", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.IsCurrentlyInvincible, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TakeDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "damage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "origin", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.Heal, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "heal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HealFull, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetHitPoints, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsDead, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetNormalizedHitPoints, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartDeathCountdown, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StopDeathCountdown, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.MarkInvincibleAfterRevive && args.Count == 1)
		{
			MarkInvincibleAfterRevive(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckDeath && args.Count == 0)
		{
			CheckDeath();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RequestDamage && args.Count == 2)
		{
			RequestDamage(VariantUtils.ConvertTo<ushort>(in args[0]), VariantUtils.ConvertTo<NetworkComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsCurrentlyInvincible && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsCurrentlyInvincible());
			return true;
		}
		if (method == MethodName.TakeDamage && args.Count == 2)
		{
			TakeDamage(VariantUtils.ConvertTo<ushort>(in args[0]), VariantUtils.ConvertTo<NetworkComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Heal && args.Count == 1)
		{
			Heal(VariantUtils.ConvertTo<ushort>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HealFull && args.Count == 0)
		{
			HealFull();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetHitPoints && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<ushort>(GetHitPoints());
			return true;
		}
		if (method == MethodName.IsDead && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsDead());
			return true;
		}
		if (method == MethodName.GetNormalizedHitPoints && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetNormalizedHitPoints());
			return true;
		}
		if (method == MethodName.StartDeathCountdown && args.Count == 0)
		{
			StartDeathCountdown();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopDeathCountdown && args.Count == 0)
		{
			StopDeathCountdown();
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
		if (method == MethodName.MarkInvincibleAfterRevive)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.CheckDeath)
		{
			return true;
		}
		if (method == MethodName.RequestDamage)
		{
			return true;
		}
		if (method == MethodName.IsCurrentlyInvincible)
		{
			return true;
		}
		if (method == MethodName.TakeDamage)
		{
			return true;
		}
		if (method == MethodName.Heal)
		{
			return true;
		}
		if (method == MethodName.HealFull)
		{
			return true;
		}
		if (method == MethodName.GetHitPoints)
		{
			return true;
		}
		if (method == MethodName.IsDead)
		{
			return true;
		}
		if (method == MethodName.GetNormalizedHitPoints)
		{
			return true;
		}
		if (method == MethodName.StartDeathCountdown)
		{
			return true;
		}
		if (method == MethodName.StopDeathCountdown)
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
		if (name == PropertyName.MaxHitPoints)
		{
			MaxHitPoints = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.HasInfiniteHitPoints)
		{
			HasInfiniteHitPoints = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.StartHitPoints)
		{
			StartHitPoints = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.TimeUntilDeath)
		{
			TimeUntilDeath = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.IsNetworked)
		{
			IsNetworked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.InvincibilityTimeAfterRevive)
		{
			InvincibilityTimeAfterRevive = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isDead)
		{
			_isDead = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._passedDeathTime)
		{
			_passedDeathTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._lastReviveTime)
		{
			_lastReviveTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentHealth)
		{
			value = VariantUtils.CreateFrom<int>(CurrentHealth);
			return true;
		}
		if (name == PropertyName.MaxHitPoints)
		{
			value = VariantUtils.CreateFrom(in MaxHitPoints);
			return true;
		}
		if (name == PropertyName.HasInfiniteHitPoints)
		{
			value = VariantUtils.CreateFrom(in HasInfiniteHitPoints);
			return true;
		}
		if (name == PropertyName.StartHitPoints)
		{
			value = VariantUtils.CreateFrom(in StartHitPoints);
			return true;
		}
		if (name == PropertyName.TimeUntilDeath)
		{
			value = VariantUtils.CreateFrom(in TimeUntilDeath);
			return true;
		}
		if (name == PropertyName.IsNetworked)
		{
			value = VariantUtils.CreateFrom(in IsNetworked);
			return true;
		}
		if (name == PropertyName.InvincibilityTimeAfterRevive)
		{
			value = VariantUtils.CreateFrom(in InvincibilityTimeAfterRevive);
			return true;
		}
		if (name == PropertyName._isDead)
		{
			value = VariantUtils.CreateFrom(in _isDead);
			return true;
		}
		if (name == PropertyName._passedDeathTime)
		{
			value = VariantUtils.CreateFrom(in _passedDeathTime);
			return true;
		}
		if (name == PropertyName._lastReviveTime)
		{
			value = VariantUtils.CreateFrom(in _lastReviveTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxHitPoints, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasInfiniteHitPoints, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.StartHitPoints, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TimeUntilDeath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsNetworked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InvincibilityTimeAfterRevive, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CurrentHealth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isDead, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._passedDeathTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastReviveTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MaxHitPoints, Variant.From(in MaxHitPoints));
		info.AddProperty(PropertyName.HasInfiniteHitPoints, Variant.From(in HasInfiniteHitPoints));
		info.AddProperty(PropertyName.StartHitPoints, Variant.From(in StartHitPoints));
		info.AddProperty(PropertyName.TimeUntilDeath, Variant.From(in TimeUntilDeath));
		info.AddProperty(PropertyName.IsNetworked, Variant.From(in IsNetworked));
		info.AddProperty(PropertyName.InvincibilityTimeAfterRevive, Variant.From(in InvincibilityTimeAfterRevive));
		info.AddProperty(PropertyName._isDead, Variant.From(in _isDead));
		info.AddProperty(PropertyName._passedDeathTime, Variant.From(in _passedDeathTime));
		info.AddProperty(PropertyName._lastReviveTime, Variant.From(in _lastReviveTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MaxHitPoints, out var value))
		{
			MaxHitPoints = value.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.HasInfiniteHitPoints, out var value2))
		{
			HasInfiniteHitPoints = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.StartHitPoints, out var value3))
		{
			StartHitPoints = value3.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.TimeUntilDeath, out var value4))
		{
			TimeUntilDeath = value4.As<double>();
		}
		if (info.TryGetProperty(PropertyName.IsNetworked, out var value5))
		{
			IsNetworked = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.InvincibilityTimeAfterRevive, out var value6))
		{
			InvincibilityTimeAfterRevive = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isDead, out var value7))
		{
			_isDead = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._passedDeathTime, out var value8))
		{
			_passedDeathTime = value8.As<double>();
		}
		if (info.TryGetProperty(PropertyName._lastReviveTime, out var value9))
		{
			_lastReviveTime = value9.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HitPointsComponent;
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
