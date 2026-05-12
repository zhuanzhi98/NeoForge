using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior.cs")]
public abstract class StatsRuntimeBehavior : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName Start = "Start";

		public static readonly StringName Update = "Update";

		public static readonly StringName Stop = "Stop";

		public static readonly StringName Reset = "Reset";

		public static readonly StringName SetUnlocked = "SetUnlocked";

		public static readonly StringName CheckUnlock = "CheckUnlock";

		public static readonly StringName HasAuthority = "HasAuthority";

		public static readonly StringName CanProgress = "CanProgress";

		public static readonly StringName OnReset = "OnReset";

		public static readonly StringName OnUnlocked = "OnUnlocked";

		public static readonly StringName CanUnlock = "CanUnlock";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName OnStop = "OnStop";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName IsUnlocked = "IsUnlocked";

		public static readonly StringName StatsConfig = "StatsConfig";

		public static readonly StringName StatsRuntimeComponent = "StatsRuntimeComponent";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	public StatsConfig StatsConfig;

	public StatsRuntimeComponent StatsRuntimeComponent;

	public Action<StatsRuntimeBehavior> OnUnlockedCallback;

	private NetworkVarBool _isUnlocked = new NetworkVarBool();

	public bool IsUnlocked => _isUnlocked.Value;

	public void Start(StatsRuntimeComponent cmp, StatsConfig config)
	{
		StatsRuntimeComponent = cmp;
		StatsConfig = config;
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_isUnlocked);
		_isUnlocked.OnValueChanged += delegate(bool newUnlocked)
		{
			if (newUnlocked)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Unlocked, new GameEvent<StatsConfig, StatsRuntimeComponent>(StatsConfig, StatsRuntimeComponent));
				OnUnlockedCallback?.Invoke(this);
				OnUnlocked();
			}
		};
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		OnStart();
	}

	public void Update(double delta)
	{
		OnUpdate(delta);
	}

	public void Stop()
	{
		OnStop();
		StatsRuntimeComponent = null;
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	public void Reset(bool clearUnlockedToo = true)
	{
		if (clearUnlockedToo && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_isUnlocked.Value = false;
		}
		OnReset();
	}

	public void SetUnlocked(bool unlocked)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_isUnlocked.Value = unlocked;
		}
	}

	public void CheckUnlock()
	{
		if ((!StatsConfig.CanUnlockInHub && WorldEntity.Instance.IsHub) || CustomGameManager.IsActive())
		{
			return;
		}
		if (GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && ((!StatsConfig.CanUnlockInStoryMode && currentMode.ModeType == GameModeType.Default) || (!StatsConfig.CanUnlockInChallengeMode && currentMode.ModeType == GameModeType.Speedrun)))
			{
				return;
			}
		}
		if (CanUnlock())
		{
			SetUnlocked(unlocked: true);
		}
	}

	protected bool HasAuthority()
	{
		return StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority();
	}

	protected bool CanProgress()
	{
		if (CustomGameManager.IsActive() && !StatsConfig.AllowProgressInCustomMode)
		{
			return false;
		}
		return true;
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void OnUnlocked()
	{
	}

	protected virtual bool CanUnlock()
	{
		return false;
	}

	protected virtual void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnUpdate(double delta)
	{
	}

	protected virtual void OnStop()
	{
	}

	public virtual bool GetProgress(out float current, out float max)
	{
		current = 0f;
		max = 0f;
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(14)
		{
			new MethodInfo(MethodName.Start, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "cmp", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false),
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.Update, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Stop, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Reset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "clearUnlockedToo", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetUnlocked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "unlocked", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckUnlock, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HasAuthority, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanProgress, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUnlocked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanUnlock, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnStop, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Start && args.Count == 2)
		{
			Start(VariantUtils.ConvertTo<StatsRuntimeComponent>(in args[0]), VariantUtils.ConvertTo<StatsConfig>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Update && args.Count == 1)
		{
			Update(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Stop && args.Count == 0)
		{
			Stop();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Reset && args.Count == 1)
		{
			Reset(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetUnlocked && args.Count == 1)
		{
			SetUnlocked(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckUnlock && args.Count == 0)
		{
			CheckUnlock();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HasAuthority && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasAuthority());
			return true;
		}
		if (method == MethodName.CanProgress && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanProgress());
			return true;
		}
		if (method == MethodName.OnReset && args.Count == 0)
		{
			OnReset();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUnlocked && args.Count == 0)
		{
			OnUnlocked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CanUnlock && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanUnlock());
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStop && args.Count == 0)
		{
			OnStop();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Start)
		{
			return true;
		}
		if (method == MethodName.Update)
		{
			return true;
		}
		if (method == MethodName.Stop)
		{
			return true;
		}
		if (method == MethodName.Reset)
		{
			return true;
		}
		if (method == MethodName.SetUnlocked)
		{
			return true;
		}
		if (method == MethodName.CheckUnlock)
		{
			return true;
		}
		if (method == MethodName.HasAuthority)
		{
			return true;
		}
		if (method == MethodName.CanProgress)
		{
			return true;
		}
		if (method == MethodName.OnReset)
		{
			return true;
		}
		if (method == MethodName.OnUnlocked)
		{
			return true;
		}
		if (method == MethodName.CanUnlock)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.OnStop)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.StatsConfig)
		{
			StatsConfig = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsRuntimeComponent)
		{
			StatsRuntimeComponent = VariantUtils.ConvertTo<StatsRuntimeComponent>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsUnlocked)
		{
			value = VariantUtils.CreateFrom<bool>(IsUnlocked);
			return true;
		}
		if (name == PropertyName.StatsConfig)
		{
			value = VariantUtils.CreateFrom(in StatsConfig);
			return true;
		}
		if (name == PropertyName.StatsRuntimeComponent)
		{
			value = VariantUtils.CreateFrom(in StatsRuntimeComponent);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsConfig, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsRuntimeComponent, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsUnlocked, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.StatsConfig, Variant.From(in StatsConfig));
		info.AddProperty(PropertyName.StatsRuntimeComponent, Variant.From(in StatsRuntimeComponent));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.StatsConfig, out var value))
		{
			StatsConfig = value.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsRuntimeComponent, out var value2))
		{
			StatsRuntimeComponent = value2.As<StatsRuntimeComponent>();
		}
	}
}
