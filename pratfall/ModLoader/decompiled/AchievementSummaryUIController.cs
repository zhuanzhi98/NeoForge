using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/AchievementSummaryUIController.cs")]
public class AchievementSummaryUIController : Control, ILifecycleHandler
{
	public new class MethodName : Control.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName UpdateUI = "UpdateUI";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName List = "List";

		public static readonly StringName EntryScene = "EntryScene";
	}

	public new class SignalName : Control.SignalName
	{
	}

	public static AchievementSummaryUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control List;

	[Export(PropertyHint.None, "")]
	public PackedScene EntryScene;

	private List<StatsConfig> _currentUnlockedStats = new List<StatsConfig>();

	private List<Control> _spawnedEntries = new List<Control>();

	public void OnReady()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Stats_Unlocked)
		{
			GameEvent<StatsConfig, StatsRuntimeComponent> gameEvent = (GameEvent<StatsConfig, StatsRuntimeComponent>)(object)eventData;
			if (gameEvent.Value2.Entity == Player.LocalPlayer)
			{
				_currentUnlockedStats.Add(gameEvent.Value1);
			}
		}
	}

	public void UpdateUI()
	{
		foreach (Control spawnedEntry in _spawnedEntries)
		{
			spawnedEntry.QueueFree();
		}
		_spawnedEntries.Clear();
		foreach (StatsConfig currentUnlockedStat in _currentUnlockedStats)
		{
			if (currentUnlockedStat.ShowToastOnUnlock)
			{
				AchievementSummaryEntryControl achievementSummaryEntryControl = (AchievementSummaryEntryControl)EntryScene.Instantiate(PackedScene.GenEditState.Disabled);
				achievementSummaryEntryControl.Icon.Texture = currentUnlockedStat.Icon;
				achievementSummaryEntryControl.Title.Text = currentUnlockedStat.Name;
				List.AddChild(achievementSummaryEntryControl, forceReadableName: false, InternalMode.Disabled);
				_spawnedEntries.Add(achievementSummaryEntryControl);
			}
		}
		_currentUnlockedStats.Clear();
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
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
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
		if (method == MethodName.UpdateUI)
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
		if (name == PropertyName.List)
		{
			List = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.EntryScene)
		{
			EntryScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.List)
		{
			value = VariantUtils.CreateFrom(in List);
			return true;
		}
		if (name == PropertyName.EntryScene)
		{
			value = VariantUtils.CreateFrom(in EntryScene);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.List, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EntryScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.List, Variant.From(in List));
		info.AddProperty(PropertyName.EntryScene, Variant.From(in EntryScene));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.List, out var value))
		{
			List = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.EntryScene, out var value2))
		{
			EntryScene = value2.As<PackedScene>();
		}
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
