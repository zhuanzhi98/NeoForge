using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class StatsRuntimeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName IsUnlocked = "IsUnlocked";

		public static readonly StringName CheatUnlock = "CheatUnlock";

		public static readonly StringName CheatLock = "CheatLock";

		public static readonly StringName StartBehaviors = "StartBehaviors";

		public static readonly StringName LoadUnlockedStateFromSavegame = "LoadUnlockedStateFromSavegame";

		public static readonly StringName UpdateBehaviors = "UpdateBehaviors";

		public static readonly StringName StopBehaviors = "StopBehaviors";

		public static readonly StringName ResetBehaviors = "ResetBehaviors";

		public static readonly StringName GetStatsRuntimeBehavior = "GetStatsRuntimeBehavior";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName StatsConfigs = "StatsConfigs";

		public static readonly StringName ResetOnMissionStart = "ResetOnMissionStart";

		public static readonly StringName LoadSaveToSavegame = "LoadSaveToSavegame";

		public static readonly StringName ToastShowDuration = "ToastShowDuration";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public StatsConfig[] StatsConfigs;

	[Export(PropertyHint.None, "")]
	public bool ResetOnMissionStart = true;

	[Export(PropertyHint.None, "")]
	public bool LoadSaveToSavegame = true;

	[Export(PropertyHint.None, "")]
	public double ToastShowDuration = 5.0;

	private List<StatsRuntimeBehavior> _behaviors = new List<StatsRuntimeBehavior>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public List<StatsRuntimeBehavior> GetStatBehaviors()
	{
		return _behaviors;
	}

	public override void _Ready()
	{
		base._Ready();
		StartBehaviors();
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
		StopBehaviors();
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && ResetOnMissionStart)
		{
			ResetBehaviors();
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		UpdateBehaviors(delta);
	}

	public bool IsUnlocked(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			if (behavior.StatsConfig == config)
			{
				return behavior.IsUnlocked;
			}
		}
		return false;
	}

	public void CheatUnlock(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			if (behavior.StatsConfig == config)
			{
				behavior.SetUnlocked(unlocked: true);
			}
		}
	}

	public void CheatLock(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			if (behavior.StatsConfig == config)
			{
				behavior.SetUnlocked(unlocked: false);
			}
		}
	}

	private void StartBehaviors()
	{
		if (StatsConfigs == null)
		{
			return;
		}
		StatsConfig[] statsConfigs = StatsConfigs;
		foreach (StatsConfig statsConfig in statsConfigs)
		{
			if (!statsConfig.IsValid() || !statsConfig.BehaviorType.IsValid())
			{
				continue;
			}
			StatsRuntimeBehavior statsRuntimeBehavior = (StatsRuntimeBehavior)statsConfig.BehaviorType.Duplicate();
			_behaviors.Add(statsRuntimeBehavior);
			statsRuntimeBehavior.Start(this, statsConfig);
			statsRuntimeBehavior.OnUnlockedCallback = (Action<StatsRuntimeBehavior>)Delegate.Combine(statsRuntimeBehavior.OnUnlockedCallback, (Action<StatsRuntimeBehavior>)delegate
			{
				if (this.IsValid() && LoadSaveToSavegame)
				{
					NetworkComponent networkComponent = Entity.NetworkComponent;
					if (networkComponent.IsValid() && networkComponent.HasAuthority() && statsConfig.IsValid())
					{
						string persistentId = statsConfig.PersistentId;
						if (!SavegameManager.CurrentSavegame.UnlockedStatConfigs.Contains(persistentId))
						{
							SavegameManager.CurrentSavegame.UnlockedStatConfigs.Add(persistentId);
							SavegameManager.CurrentSavegame.NewlyUnlockedStats.Add(persistentId);
							SavegameManager.Save();
							if (statsConfig.ShowToastOnUnlock && ToastUIController.Instance.IsValid())
							{
								ToastUIController.Instance.Show(string.Format(Localization.ToastUnlockedStatsText, TranslationServer.Translate(new StringName(statsConfig.Name))), ToastShowDuration);
							}
							Analytics.Track("Unlock", new AnalyticsUnlock(persistentId, PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex()));
							if (statsConfig.Achievement.IsValid())
							{
								Game.Platform.UnlockAchievement(statsConfig.Achievement);
							}
						}
					}
				}
			});
		}
		if (LoadSaveToSavegame)
		{
			LoadUnlockedStateFromSavegame();
		}
	}

	private void LoadUnlockedStateFromSavegame()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		foreach (string unlockedStatConfig in SavegameManager.CurrentSavegame.UnlockedStatConfigs)
		{
			StatsConfig persistentId = PersistentIds.GetPersistentId<StatsConfig>(unlockedStatConfig);
			if (persistentId == null || !persistentId.LoadFromSavegame)
			{
				continue;
			}
			foreach (StatsRuntimeBehavior behavior in _behaviors)
			{
				if (behavior.IsValid() && behavior.StatsConfig == persistentId)
				{
					behavior.SetUnlocked(unlocked: true);
				}
			}
		}
	}

	private void UpdateBehaviors(double delta)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			behavior.Update(delta);
		}
	}

	private void StopBehaviors()
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			behavior.Stop();
		}
	}

	private void ResetBehaviors()
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			behavior.Reset(!LoadSaveToSavegame || !behavior.StatsConfig.LoadFromSavegame);
		}
	}

	public StatsRuntimeBehavior GetStatsRuntimeBehavior(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			if (behavior.StatsConfig == config)
			{
				return behavior;
			}
		}
		return null;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(14)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsUnlocked, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.CheatUnlock, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.CheatLock, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.StartBehaviors, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoadUnlockedStateFromSavegame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateBehaviors, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StopBehaviors, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ResetBehaviors, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetStatsRuntimeBehavior, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsUnlocked && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsUnlocked(VariantUtils.ConvertTo<StatsConfig>(in args[0])));
			return true;
		}
		if (method == MethodName.CheatUnlock && args.Count == 1)
		{
			CheatUnlock(VariantUtils.ConvertTo<StatsConfig>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheatLock && args.Count == 1)
		{
			CheatLock(VariantUtils.ConvertTo<StatsConfig>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartBehaviors && args.Count == 0)
		{
			StartBehaviors();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadUnlockedStateFromSavegame && args.Count == 0)
		{
			LoadUnlockedStateFromSavegame();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateBehaviors && args.Count == 1)
		{
			UpdateBehaviors(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopBehaviors && args.Count == 0)
		{
			StopBehaviors();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetBehaviors && args.Count == 0)
		{
			ResetBehaviors();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetStatsRuntimeBehavior && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<StatsRuntimeBehavior>(GetStatsRuntimeBehavior(VariantUtils.ConvertTo<StatsConfig>(in args[0])));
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
		if (method == MethodName._Ready)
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
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.IsUnlocked)
		{
			return true;
		}
		if (method == MethodName.CheatUnlock)
		{
			return true;
		}
		if (method == MethodName.CheatLock)
		{
			return true;
		}
		if (method == MethodName.StartBehaviors)
		{
			return true;
		}
		if (method == MethodName.LoadUnlockedStateFromSavegame)
		{
			return true;
		}
		if (method == MethodName.UpdateBehaviors)
		{
			return true;
		}
		if (method == MethodName.StopBehaviors)
		{
			return true;
		}
		if (method == MethodName.ResetBehaviors)
		{
			return true;
		}
		if (method == MethodName.GetStatsRuntimeBehavior)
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
		if (name == PropertyName.StatsConfigs)
		{
			StatsConfigs = VariantUtils.ConvertToSystemArrayOfGodotObject<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.ResetOnMissionStart)
		{
			ResetOnMissionStart = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LoadSaveToSavegame)
		{
			LoadSaveToSavegame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ToastShowDuration)
		{
			ToastShowDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.StatsConfigs)
		{
			GodotObject[] statsConfigs = StatsConfigs;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(statsConfigs);
			return true;
		}
		if (name == PropertyName.ResetOnMissionStart)
		{
			value = VariantUtils.CreateFrom(in ResetOnMissionStart);
			return true;
		}
		if (name == PropertyName.LoadSaveToSavegame)
		{
			value = VariantUtils.CreateFrom(in LoadSaveToSavegame);
			return true;
		}
		if (name == PropertyName.ToastShowDuration)
		{
			value = VariantUtils.CreateFrom(in ToastShowDuration);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.StatsConfigs, PropertyHint.TypeString, "24/17:StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ResetOnMissionStart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LoadSaveToSavegame, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ToastShowDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName statsConfigs = PropertyName.StatsConfigs;
		GodotObject[] statsConfigs2 = StatsConfigs;
		info.AddProperty(statsConfigs, Variant.CreateFrom(statsConfigs2));
		info.AddProperty(PropertyName.ResetOnMissionStart, Variant.From(in ResetOnMissionStart));
		info.AddProperty(PropertyName.LoadSaveToSavegame, Variant.From(in LoadSaveToSavegame));
		info.AddProperty(PropertyName.ToastShowDuration, Variant.From(in ToastShowDuration));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.StatsConfigs, out var value))
		{
			StatsConfigs = value.AsGodotObjectArray<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.ResetOnMissionStart, out var value2))
		{
			ResetOnMissionStart = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LoadSaveToSavegame, out var value3))
		{
			LoadSaveToSavegame = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ToastShowDuration, out var value4))
		{
			ToastShowDuration = value4.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.StatsRuntimeComponent;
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
