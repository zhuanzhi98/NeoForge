using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerHealthDrainComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerHealthDrainComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName HealthDrainPerSecondLow = "HealthDrainPerSecondLow";

		public static readonly StringName HealthDrainPerSecondHigh = "HealthDrainPerSecondHigh";

		public static readonly StringName _drainAmount = "_drainAmount";

		public static readonly StringName _drainFrequency = "_drainFrequency";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float HealthDrainPerSecondLow = 0.2f;

	[Export(PropertyHint.None, "")]
	public float HealthDrainPerSecondHigh = 0.5f;

	private float _drainAmount;

	private CustomGameSettingsOffLowHigh _drainFrequency;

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
		if (this.IsValid())
		{
			_drainFrequency = CustomGameManager.GetGameSettings(CustomGameSettings.HealthDrain, CustomGameSettingsOffLowHigh.Off);
		}
	}

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && !Entity.DeathComponent.IsDead() && _drainFrequency != CustomGameSettingsOffLowHigh.Off)
		{
			float num = HealthDrainPerSecondLow;
			if (_drainFrequency == CustomGameSettingsOffLowHigh.High)
			{
				num = HealthDrainPerSecondHigh;
			}
			_drainAmount += (float)delta * num;
			if (_drainAmount >= 1f)
			{
				_drainAmount -= 1f;
				Entity.HitPointsComponent.TakeDamage(1, Entity.NetworkComponent);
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.HealthDrainPerSecondLow)
		{
			HealthDrainPerSecondLow = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HealthDrainPerSecondHigh)
		{
			HealthDrainPerSecondHigh = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._drainAmount)
		{
			_drainAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._drainFrequency)
		{
			_drainFrequency = VariantUtils.ConvertTo<CustomGameSettingsOffLowHigh>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HealthDrainPerSecondLow)
		{
			value = VariantUtils.CreateFrom(in HealthDrainPerSecondLow);
			return true;
		}
		if (name == PropertyName.HealthDrainPerSecondHigh)
		{
			value = VariantUtils.CreateFrom(in HealthDrainPerSecondHigh);
			return true;
		}
		if (name == PropertyName._drainAmount)
		{
			value = VariantUtils.CreateFrom(in _drainAmount);
			return true;
		}
		if (name == PropertyName._drainFrequency)
		{
			value = VariantUtils.CreateFrom(in _drainFrequency);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.HealthDrainPerSecondLow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HealthDrainPerSecondHigh, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._drainAmount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._drainFrequency, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HealthDrainPerSecondLow, Variant.From(in HealthDrainPerSecondLow));
		info.AddProperty(PropertyName.HealthDrainPerSecondHigh, Variant.From(in HealthDrainPerSecondHigh));
		info.AddProperty(PropertyName._drainAmount, Variant.From(in _drainAmount));
		info.AddProperty(PropertyName._drainFrequency, Variant.From(in _drainFrequency));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HealthDrainPerSecondLow, out var value))
		{
			HealthDrainPerSecondLow = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HealthDrainPerSecondHigh, out var value2))
		{
			HealthDrainPerSecondHigh = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._drainAmount, out var value3))
		{
			_drainAmount = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._drainFrequency, out var value4))
		{
			_drainFrequency = value4.As<CustomGameSettingsOffLowHigh>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerHealthDrainComponent;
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
