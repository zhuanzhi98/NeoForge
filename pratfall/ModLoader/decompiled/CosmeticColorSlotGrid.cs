using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/CosmeticColorSlotGrid.cs")]
public class CosmeticColorSlotGrid : MarginContainer
{
	public new class MethodName : MarginContainer.MethodName
	{
		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName Randomize = "Randomize";

		public static readonly StringName OnEntryPressed = "OnEntryPressed";
	}

	public new class PropertyName : MarginContainer.PropertyName
	{
		public static readonly StringName FirstControl = "FirstControl";

		public static readonly StringName Colors = "Colors";

		public static readonly StringName CosmeticItemEntryScene = "CosmeticItemEntryScene";

		public static readonly StringName GridControl = "GridControl";

		public static readonly StringName Label = "Label";
	}

	public new class SignalName : MarginContainer.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig Colors;

	[Export(PropertyHint.None, "")]
	public PackedScene CosmeticItemEntryScene;

	[Export(PropertyHint.None, "")]
	public GridContainer GridControl;

	[Export(PropertyHint.None, "")]
	public Label Label;

	public Action<CosmeticColorSlotGrid, int> OnSelectedColor;

	public Func<int, bool> IsCurrentlySelectedColor;

	private List<CosmeticColorItemEntry> _addedControls = new List<CosmeticColorItemEntry>();

	public Control FirstControl => _addedControls[0];

	public List<CosmeticColorItemEntry> AddedControls => _addedControls;

	public void UpdateUI()
	{
		foreach (CosmeticColorItemEntry addedControl in _addedControls)
		{
			addedControl.QueueFree();
		}
		_addedControls.Clear();
		for (int i = 0; i < Colors.Colors.Length; i++)
		{
			CosmeticColorItemEntry entry = (CosmeticColorItemEntry)CosmeticItemEntryScene.Instantiate(PackedScene.GenEditState.Disabled);
			entry.Background.SelfModulate = Colors.Colors[i];
			int index = i;
			entry.Pressed += delegate
			{
				OnEntryPressed(index, entry);
			};
			entry.ToggleMode = IsCurrentlySelectedColor(index);
			entry.SetPressedNoSignal(IsCurrentlySelectedColor(index));
			DeferredManager.Instance.Schedule(delegate
			{
				GridControl.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
			});
			_addedControls.Add(entry);
		}
		if (Colors.Colors.Length > 1)
		{
			DeferredManager.Instance.Schedule(delegate
			{
				_addedControls[0].FocusNeighborLeft = "../" + _addedControls.Last().Name;
				_addedControls.Last().FocusNeighborRight = "../" + _addedControls.First().Name;
			});
		}
	}

	public void Randomize()
	{
		int num = GD.RandRange(0, _addedControls.Count - 1);
		OnEntryPressed(num, _addedControls[num]);
	}

	private void OnEntryPressed(int colorIndex, CosmeticColorItemEntry entry)
	{
		OnSelectedColor?.Invoke(this, colorIndex);
		foreach (CosmeticColorItemEntry addedControl in _addedControls)
		{
			addedControl.ToggleMode = addedControl == entry;
			addedControl.SetPressedNoSignal(addedControl == entry);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Randomize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnEntryPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "colorIndex", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "entry", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false)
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
		if (method == MethodName.Randomize && args.Count == 0)
		{
			Randomize();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnEntryPressed && args.Count == 2)
		{
			OnEntryPressed(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<CosmeticColorItemEntry>(in args[1]));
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
		if (name == PropertyName.Colors)
		{
			Colors = VariantUtils.ConvertTo<PlayerColorsConfig>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticItemEntryScene)
		{
			CosmeticItemEntryScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.GridControl)
		{
			GridControl = VariantUtils.ConvertTo<GridContainer>(in value);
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
		if (name == PropertyName.Colors)
		{
			value = VariantUtils.CreateFrom(in Colors);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Colors, PropertyHint.ResourceType, "PlayerColorsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticItemEntryScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GridControl, PropertyHint.NodeType, "GridContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Label, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FirstControl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Colors, Variant.From(in Colors));
		info.AddProperty(PropertyName.CosmeticItemEntryScene, Variant.From(in CosmeticItemEntryScene));
		info.AddProperty(PropertyName.GridControl, Variant.From(in GridControl));
		info.AddProperty(PropertyName.Label, Variant.From(in Label));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Colors, out var value))
		{
			Colors = value.As<PlayerColorsConfig>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticItemEntryScene, out var value2))
		{
			CosmeticItemEntryScene = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.GridControl, out var value3))
		{
			GridControl = value3.As<GridContainer>();
		}
		if (info.TryGetProperty(PropertyName.Label, out var value4))
		{
			Label = value4.As<Label>();
		}
	}
}
