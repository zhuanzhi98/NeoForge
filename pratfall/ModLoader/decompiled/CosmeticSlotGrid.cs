using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/CosmeticSlotGrid.cs")]
public class CosmeticSlotGrid : MarginContainer
{
	public new class MethodName : MarginContainer.MethodName
	{
		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName IsNewlyUnlocked = "IsNewlyUnlocked";

		public static readonly StringName UpdateSelected = "UpdateSelected";

		public static readonly StringName Randomize = "Randomize";

		public static readonly StringName OnEntryPressed = "OnEntryPressed";
	}

	public new class PropertyName : MarginContainer.PropertyName
	{
		public static readonly StringName FirstControl = "FirstControl";

		public static readonly StringName SlotType = "SlotType";

		public static readonly StringName CosmeticItemEntryScene = "CosmeticItemEntryScene";

		public static readonly StringName GridControl = "GridControl";

		public static readonly StringName Label = "Label";
	}

	public new class SignalName : MarginContainer.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public CosmeticSlotType SlotType;

	[Export(PropertyHint.None, "")]
	public PackedScene CosmeticItemEntryScene;

	[Export(PropertyHint.None, "")]
	public Control GridControl;

	[Export(PropertyHint.None, "")]
	public Label Label;

	private List<CosmeticItemEntry> _addedControls = new List<CosmeticItemEntry>();

	public Action<CosmeticConfig, bool> OnClickedCosmetic;

	public Control FirstControl => _addedControls[0];

	public List<CosmeticItemEntry> AddedControls => _addedControls;

	public void UpdateUI()
	{
		foreach (CosmeticItemEntry addedControl in _addedControls)
		{
			addedControl.QueueFree();
		}
		_addedControls.Clear();
		bool flag = false;
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		foreach (IPersistentId persistentId in allPersistendIds)
		{
			CosmeticConfig cosmeticConfig = persistentId as CosmeticConfig;
			if (cosmeticConfig == null || cosmeticConfig.SlotType != SlotType || !cosmeticConfig.IsVisible())
			{
				continue;
			}
			CosmeticItemEntry entry = (CosmeticItemEntry)CosmeticItemEntryScene.Instantiate(PackedScene.GenEditState.Disabled);
			entry.CosmeticConfig = cosmeticConfig;
			if (cosmeticConfig.IsLocallyUnlocked())
			{
				entry.SetButtonIcon(null);
				entry.Text = (_addedControls.Count + 1).ToString();
				entry.SetThemeTypeVariation(new StringName("button_cosmetic"));
				entry.SpecialMarker.Visible = cosmeticConfig.IsSpecialCosmetic;
				if (IsNewlyUnlocked(cosmeticConfig))
				{
					entry.NewControl.Visible = true;
				}
			}
			else
			{
				entry.SpecialMarker.Visible = false;
				entry.SetButtonIcon(entry.LockedIcon);
				entry.Text = "";
				entry.SetThemeTypeVariation(new StringName("button_cosmetic_lock"));
			}
			entry.Pressed += delegate
			{
				OnEntryPressed(cosmeticConfig, entry);
			};
			bool flag2 = SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(persistentId.PersistentId);
			entry.ToggleMode = flag2;
			entry.SetPressedNoSignal(flag2);
			if (flag2)
			{
				flag = true;
			}
			DeferredManager.Instance.Schedule(delegate
			{
				GridControl.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
			});
			_addedControls.Add(entry);
		}
		if (!flag && _addedControls.Count > 0)
		{
			_addedControls[0].ToggleMode = true;
			_addedControls[0].SetPressedNoSignal(pressed: true);
		}
		if (_addedControls.Count > 1)
		{
			DeferredManager.Instance.Schedule(delegate
			{
				_addedControls[0].FocusNeighborLeft = "../" + _addedControls.Last().Name;
				_addedControls.Last().FocusNeighborRight = "../" + _addedControls.First().Name;
			});
		}
	}

	private bool IsNewlyUnlocked(CosmeticConfig cosmeticConfig)
	{
		if (!cosmeticConfig.Requirement.IsValid())
		{
			return false;
		}
		return SavegameManager.CurrentSavegame.NewlyUnlockedStats.Contains(cosmeticConfig.Requirement.PersistentId);
	}

	public void UpdateSelected()
	{
		bool flag = false;
		foreach (CosmeticItemEntry addedControl in _addedControls)
		{
			bool flag2 = (addedControl.ToggleMode = SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(addedControl.CosmeticConfig.PersistentId));
			addedControl.SetPressedNoSignal(flag2);
			if (flag2)
			{
				flag = true;
			}
		}
		if (!flag && _addedControls.Count > 0)
		{
			_addedControls[0].ToggleMode = true;
			_addedControls[0].SetPressedNoSignal(pressed: true);
		}
	}

	public void Randomize()
	{
		for (int i = 0; i < 50; i++)
		{
			int index = GD.RandRange(0, _addedControls.Count - 1);
			if (_addedControls[index].CosmeticConfig.IsLocallyUnlocked())
			{
				OnEntryPressed(_addedControls[index].CosmeticConfig, _addedControls[index], showDetails: false);
				break;
			}
		}
	}

	private void OnEntryPressed(CosmeticConfig cosmeticConfig, CosmeticItemEntry entry, bool showDetails = true)
	{
		OnClickedCosmetic?.Invoke(cosmeticConfig, showDetails);
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
		{
			Player.LocalPlayer.PlayerCosmeticsComponent.ApplyCosmeticConfig(cosmeticConfig);
		}
		if (IsNewlyUnlocked(cosmeticConfig))
		{
			entry.NewControl.Visible = false;
			if (SavegameManager.CurrentSavegame.NewlyUnlockedStats.Contains(cosmeticConfig.Requirement.PersistentId))
			{
				SavegameManager.CurrentSavegame.NewlyUnlockedStats.Remove(cosmeticConfig.Requirement.PersistentId);
				SavegameManager.Save();
			}
		}
		foreach (CosmeticItemEntry addedControl in _addedControls)
		{
			addedControl.ToggleMode = addedControl == entry;
			addedControl.SetPressedNoSignal(addedControl == entry);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsNewlyUnlocked, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "cosmeticConfig", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateSelected, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Randomize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnEntryPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "cosmeticConfig", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Object, "entry", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "showDetails", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsNewlyUnlocked && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsNewlyUnlocked(VariantUtils.ConvertTo<CosmeticConfig>(in args[0])));
			return true;
		}
		if (method == MethodName.UpdateSelected && args.Count == 0)
		{
			UpdateSelected();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Randomize && args.Count == 0)
		{
			Randomize();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnEntryPressed && args.Count == 3)
		{
			OnEntryPressed(VariantUtils.ConvertTo<CosmeticConfig>(in args[0]), VariantUtils.ConvertTo<CosmeticItemEntry>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		if (method == MethodName.IsNewlyUnlocked)
		{
			return true;
		}
		if (method == MethodName.UpdateSelected)
		{
			return true;
		}
		if (method == MethodName.Randomize)
		{
			return true;
		}
		if (method == MethodName.OnEntryPressed)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SlotType)
		{
			SlotType = VariantUtils.ConvertTo<CosmeticSlotType>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticItemEntryScene)
		{
			CosmeticItemEntryScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.GridControl)
		{
			GridControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Label)
		{
			Label = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.FirstControl)
		{
			value = VariantUtils.CreateFrom<Control>(FirstControl);
			return true;
		}
		if (name == PropertyName.SlotType)
		{
			value = VariantUtils.CreateFrom(in SlotType);
			return true;
		}
		if (name == PropertyName.CosmeticItemEntryScene)
		{
			value = VariantUtils.CreateFrom(in CosmeticItemEntryScene);
			return true;
		}
		if (name == PropertyName.GridControl)
		{
			value = VariantUtils.CreateFrom(in GridControl);
			return true;
		}
		if (name == PropertyName.Label)
		{
			value = VariantUtils.CreateFrom(in Label);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.SlotType, PropertyHint.Enum, "None,Hat,Nose,Teeth,Ears,Eyebrows,Eyelids,Eyes,Shirt", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticItemEntryScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GridControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Label, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FirstControl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SlotType, Variant.From(in SlotType));
		info.AddProperty(PropertyName.CosmeticItemEntryScene, Variant.From(in CosmeticItemEntryScene));
		info.AddProperty(PropertyName.GridControl, Variant.From(in GridControl));
		info.AddProperty(PropertyName.Label, Variant.From(in Label));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SlotType, out var value))
		{
			SlotType = value.As<CosmeticSlotType>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticItemEntryScene, out var value2))
		{
			CosmeticItemEntryScene = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.GridControl, out var value3))
		{
			GridControl = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Label, out var value4))
		{
			Label = value4.As<Label>();
		}
	}
}
