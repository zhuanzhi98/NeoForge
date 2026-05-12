using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/hud/InventoryUIController.cs")]
public class InventoryUIController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName SetTargetPlayer = "SetTargetPlayer";

		public static readonly StringName OnInventoryChanged = "OnInventoryChanged";

		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName SetSlotHighlight = "SetSlotHighlight";

		public static readonly StringName SetSlotIcon = "SetSlotIcon";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName HandSlotSpacer = "HandSlotSpacer";

		public static readonly StringName Slots = "Slots";

		public static readonly StringName HandSlot = "HandSlot";

		public static readonly StringName _lastHighlight = "_lastHighlight";

		public static readonly StringName _targetPlayer = "_targetPlayer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static InventoryUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control HandSlotSpacer;

	[Export(PropertyHint.None, "")]
	public InventorySlot[] Slots;

	[Export(PropertyHint.None, "")]
	public int HandSlot = 3;

	private int _lastHighlight = -1;

	private Player _targetPlayer;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		HandSlotSpacer.Visible = false;
		Slots[HandSlot].Visible = false;
	}

	public void SetTargetPlayer(Player player)
	{
		if (_targetPlayer != player)
		{
			if (_targetPlayer.IsValid())
			{
				InventoryComponent inventoryComponent = _targetPlayer.InventoryComponent;
				inventoryComponent.OnInventoryChanged = (Action)Delegate.Remove(inventoryComponent.OnInventoryChanged, new Action(OnInventoryChanged));
			}
			_targetPlayer = player;
			if (_targetPlayer.IsValid())
			{
				InventoryComponent inventoryComponent2 = _targetPlayer.InventoryComponent;
				inventoryComponent2.OnInventoryChanged = (Action)Delegate.Combine(inventoryComponent2.OnInventoryChanged, new Action(OnInventoryChanged));
			}
			UpdateUI();
		}
	}

	private void OnInventoryChanged()
	{
		UpdateUI();
	}

	private void UpdateUI()
	{
		if (!_targetPlayer.IsValid())
		{
			return;
		}
		InventoryComponent inventoryComponent = _targetPlayer.InventoryComponent;
		for (int i = -1; i < inventoryComponent.SlotCount; i++)
		{
			Node3D interactable = inventoryComponent.GetInteractable(i);
			if (i == inventoryComponent.CurrentSelectedSlot)
			{
				SetSlotHighlight(i, interactable.IsValid());
			}
			if (interactable.IsValid())
			{
				IEntity entity = interactable as IEntity;
				IconComponent iconComponent = entity.IconComponent;
				if (iconComponent.IsValid())
				{
					SetSlotIcon(i, iconComponent.Icon, entity.InteractableComponent.GetInteractableName());
				}
				else
				{
					SetSlotIcon(i, inventoryComponent.PlaceholderIcon, "");
				}
			}
			else
			{
				SetSlotIcon(i, null, "");
			}
		}
	}

	private void SetSlotHighlight(int slot, bool isValidInteractable)
	{
		if (slot != _lastHighlight)
		{
			_lastHighlight = slot;
			UISoundManager.Instance.Play(UISoundType.Hover);
		}
		for (int i = 0; i < Slots.Length; i++)
		{
			if (Slots[i].IsValid())
			{
				Slots[i].SetHighlight(i == slot);
			}
		}
		bool visible = slot == HandSlot && isValidInteractable;
		Slots[HandSlot].Visible = visible;
		HandSlotSpacer.Visible = visible;
	}

	private void SetSlotIcon(int slot, Texture2D icon, string text)
	{
		if (slot != -1 && Slots[slot].IsValid())
		{
			Slots[slot].Icon.Texture = icon;
			Slots[slot].Label.Text = text;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetTargetPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnInventoryChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetSlotHighlight, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "isValidInteractable", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetSlotIcon, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Texture2D"), exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetTargetPlayer && args.Count == 1)
		{
			SetTargetPlayer(VariantUtils.ConvertTo<Player>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnInventoryChanged && args.Count == 0)
		{
			OnInventoryChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSlotHighlight && args.Count == 2)
		{
			SetSlotHighlight(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSlotIcon && args.Count == 3)
		{
			SetSlotIcon(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<Texture2D>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.SetTargetPlayer)
		{
			return true;
		}
		if (method == MethodName.OnInventoryChanged)
		{
			return true;
		}
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		if (method == MethodName.SetSlotHighlight)
		{
			return true;
		}
		if (method == MethodName.SetSlotIcon)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.HandSlotSpacer)
		{
			HandSlotSpacer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Slots)
		{
			Slots = VariantUtils.ConvertToSystemArrayOfGodotObject<InventorySlot>(in value);
			return true;
		}
		if (name == PropertyName.HandSlot)
		{
			HandSlot = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lastHighlight)
		{
			_lastHighlight = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._targetPlayer)
		{
			_targetPlayer = VariantUtils.ConvertTo<Player>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HandSlotSpacer)
		{
			value = VariantUtils.CreateFrom(in HandSlotSpacer);
			return true;
		}
		if (name == PropertyName.Slots)
		{
			GodotObject[] slots = Slots;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(slots);
			return true;
		}
		if (name == PropertyName.HandSlot)
		{
			value = VariantUtils.CreateFrom(in HandSlot);
			return true;
		}
		if (name == PropertyName._lastHighlight)
		{
			value = VariantUtils.CreateFrom(in _lastHighlight);
			return true;
		}
		if (name == PropertyName._targetPlayer)
		{
			value = VariantUtils.CreateFrom(in _targetPlayer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HandSlotSpacer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Slots, PropertyHint.TypeString, "24/34:InventorySlot", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.HandSlot, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastHighlight, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._targetPlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HandSlotSpacer, Variant.From(in HandSlotSpacer));
		StringName slots = PropertyName.Slots;
		GodotObject[] slots2 = Slots;
		info.AddProperty(slots, Variant.CreateFrom(slots2));
		info.AddProperty(PropertyName.HandSlot, Variant.From(in HandSlot));
		info.AddProperty(PropertyName._lastHighlight, Variant.From(in _lastHighlight));
		info.AddProperty(PropertyName._targetPlayer, Variant.From(in _targetPlayer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HandSlotSpacer, out var value))
		{
			HandSlotSpacer = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Slots, out var value2))
		{
			Slots = value2.AsGodotObjectArray<InventorySlot>();
		}
		if (info.TryGetProperty(PropertyName.HandSlot, out var value3))
		{
			HandSlot = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lastHighlight, out var value4))
		{
			_lastHighlight = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName._targetPlayer, out var value5))
		{
			_targetPlayer = value5.As<Player>();
		}
	}
}
