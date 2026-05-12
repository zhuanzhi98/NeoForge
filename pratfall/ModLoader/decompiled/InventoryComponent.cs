using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InventoryComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InventoryComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName UpdateButtonPrompts = "UpdateButtonPrompts";

		public static readonly StringName ClearInventory = "ClearInventory";

		public static readonly StringName GetItemCountInInventory = "GetItemCountInInventory";

		public static readonly StringName RequestDropInventory = "RequestDropInventory";

		public static readonly StringName DropInventory = "DropInventory";

		public static readonly StringName RemoveInteractableFromInventory = "RemoveInteractableFromInventory";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName ScrollSelectedSlot = "ScrollSelectedSlot";

		public static readonly StringName SetCurrentSelectedSlot = "SetCurrentSelectedSlot";

		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName SelectSlot = "SelectSlot";

		public static readonly StringName UpdateCurrentSelectedSlot = "UpdateCurrentSelectedSlot";

		public static readonly StringName DropSlot = "DropSlot";

		public static readonly StringName UpdateSlotsVisibleAndEnabled = "UpdateSlotsVisibleAndEnabled";

		public static readonly StringName SetSlotInteractableEnabled = "SetSlotInteractableEnabled";

		public static readonly StringName SwitchToEmptySlotIfPossible = "SwitchToEmptySlotIfPossible";

		public static readonly StringName GetInteractable = "GetInteractable";

		public static readonly StringName SetInteractable = "SetInteractable";

		public static readonly StringName GetSlotIndex = "GetSlotIndex";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CurrentSelectedSlot = "CurrentSelectedSlot";

		public static readonly StringName SlotCount = "SlotCount";

		public static readonly StringName PlaceholderIcon = "PlaceholderIcon";

		public static readonly StringName HandleInput = "HandleInput";

		public static readonly StringName DropInventoryOnDeath = "DropInventoryOnDeath";

		public static readonly StringName SwitchItemSound = "SwitchItemSound";

		public static readonly StringName _slotCount = "_slotCount";

		public static readonly StringName _handSlotIndex = "_handSlotIndex";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Texture2D PlaceholderIcon;

	[Export(PropertyHint.None, "")]
	public bool HandleInput = true;

	[Export(PropertyHint.None, "")]
	public bool DropInventoryOnDeath = true;

	[Export(PropertyHint.None, "")]
	public AudioClip SwitchItemSound;

	public Func<int, bool> ShouldClearSlot;

	public Func<int, bool> ShouldSetSlotInteractable;

	public Func<int, bool> CanSelectSlotAt;

	public Action OnInventoryChanged;

	private NetworkVarInt _currentSelectedSlot = new NetworkVarInt(-1);

	private NetworkVarNode<Node3D> _interactableSlot0 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot1 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot2 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot3 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot4 = new NetworkVarNode<Node3D>();

	private int _slotCount = 4;

	private int _handSlotIndex = 3;

	private bool[] _hadValidItem;

	private static readonly StringName DropItemActionName = new StringName("drop_item");

	private static readonly StringName PrimaryActionName = new StringName("primary_action");

	private IEntity __internalEntity;

	public int CurrentSelectedSlot => _currentSelectedSlot.Value;

	public int SlotCount => _slotCount;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_hadValidItem = new bool[_slotCount];
		Entity.NetworkComponent.RegisterVar(_interactableSlot0);
		Entity.NetworkComponent.RegisterVar(_interactableSlot1);
		Entity.NetworkComponent.RegisterVar(_interactableSlot2);
		Entity.NetworkComponent.RegisterVar(_interactableSlot3);
		Entity.NetworkComponent.RegisterVar(_interactableSlot4);
		Entity.NetworkComponent.RegisterVar(_currentSelectedSlot);
		_currentSelectedSlot.OnValueChanged += delegate
		{
			Node3D entity = GetEntity<Node3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				SwitchItemSound.Play(entity.GlobalPosition);
			}
			UpdateCurrentSelectedSlot();
			OnInventoryChanged?.Invoke();
		};
		InteractableHolderComponent interactableHolderComponent = Entity.InteractableHolderComponent;
		interactableHolderComponent.OnHeldInteractableChanged = (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)Delegate.Combine(interactableHolderComponent.OnHeldInteractableChanged, (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)delegate(InteractableHolderComponent interactableHolder, InteractableComponent oldInteractable, InteractableComponent newInteractable)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (newInteractable.IsValid())
				{
					SetInteractable(_currentSelectedSlot, newInteractable.GetEntity<Node3D>());
				}
				else
				{
					SetInteractable(_currentSelectedSlot, null);
				}
				UpdateUI();
				UpdateButtonPrompts();
			}
			OnInventoryChanged?.Invoke();
		});
		InteractableHolderComponent interactableHolderComponent2 = Entity.InteractableHolderComponent;
		interactableHolderComponent2.OnDroppedInteractable = (Action<InteractableHolderComponent, InteractableComponent>)Delegate.Combine(interactableHolderComponent2.OnDroppedInteractable, (Action<InteractableHolderComponent, InteractableComponent>)delegate(InteractableHolderComponent interactableHolder, InteractableComponent interactable)
		{
			if (Entity.NetworkComponent.HasAuthority() && interactable.IsValid() && interactable.CurrentInteractableHolder != interactableHolder)
			{
				int slotIndex = GetSlotIndex(interactable.GetEntity<Node3D>());
				if (slotIndex != -1)
				{
					SetInteractable(slotIndex, null);
					UpdateUI();
					UpdateButtonPrompts();
				}
			}
			OnInventoryChanged?.Invoke();
		});
		InteractableHolderComponent interactableHolderComponent3 = Entity.InteractableHolderComponent;
		interactableHolderComponent3.OnBeforePickupInteractable = (Action<InteractableHolderComponent, InteractableComponent>)Delegate.Combine(interactableHolderComponent3.OnBeforePickupInteractable, (Action<InteractableHolderComponent, InteractableComponent>)delegate(InteractableHolderComponent holder, InteractableComponent interactable)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (_currentSelectedSlot.Value == _handSlotIndex && GetInteractable(_handSlotIndex).IsValid())
				{
					Entity.InteractableHolderComponent.DropCurrentlyHeldInteractable();
				}
				else if (interactable.IsValid() && interactable.IsHeavyObject)
				{
					_currentSelectedSlot.Value = _handSlotIndex;
				}
				else if (GetInteractable(_currentSelectedSlot.Value).IsValid() || _currentSelectedSlot.Value == -1 || _currentSelectedSlot.Value == _handSlotIndex)
				{
					SwitchToEmptySlotIfPossible();
				}
			}
		});
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (DropInventoryOnDeath)
			{
				DropInventory();
			}
		});
		UpdateCurrentSelectedSlot();
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		if (Entity.NetworkComponent.HasAuthority())
		{
			InventoryUIController.Instance.SetTargetPlayer(Entity as Player);
		}
	}

	private void UpdateButtonPrompts()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		ButtonPrompBarController.Instance.ClearButtonPrompts("INVENTORY");
		Node3D interactable = GetInteractable(_currentSelectedSlot.Value);
		if (!interactable.IsValid())
		{
			return;
		}
		InteractableComponent interactableComponent = (interactable as IEntity).InteractableComponent;
		if (!interactableComponent.IsValid())
		{
			return;
		}
		if (interactableComponent.HoldingButtonPrompts != null)
		{
			ButtonPromptOptions[] holdingButtonPrompts = interactableComponent.HoldingButtonPrompts;
			foreach (ButtonPromptOptions options in holdingButtonPrompts)
			{
				ButtonPrompBarController.Instance.AddButtonPrompt(options, "INVENTORY");
			}
		}
		if (interactableComponent.HoldingPromptThrow)
		{
			ButtonPrompBarController.Instance.AddButtonPrompt(new ButtonPromptOptions
			{
				Description = Localization.ThrowHoldText,
				ActionName = DropItemActionName
			}, "INVENTORY");
		}
		if (interactableComponent.HoldingPromptUse)
		{
			ButtonPrompBarController.Instance.AddButtonPrompt(new ButtonPromptOptions
			{
				Description = Localization.UseHoldText,
				ActionName = PrimaryActionName
			}, "INVENTORY");
		}
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && !((GameEvent<bool>)(object)eventData).Value)
		{
			ClearInventory();
		}
	}

	private void ClearInventory()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				if (ShouldClearSlot == null || ShouldClearSlot(i))
				{
					int value = _currentSelectedSlot.Value;
					_currentSelectedSlot.Value = i;
					if (Entity.InteractableHolderComponent.CurrentlyHeldInteractable.IsValid())
					{
						Entity.InteractableHolderComponent.CurrentlyHeldInteractable.GetEntity<Node3D>().QueueFree();
					}
					_currentSelectedSlot.Value = value;
					SetInteractable(i, null);
				}
			}
		}
		UpdateUI();
	}

	public int GetItemCountInInventory()
	{
		int num = 0;
		for (int i = 0; i < _slotCount; i++)
		{
			if (GetInteractable(i).IsValid())
			{
				num++;
			}
		}
		return num;
	}

	public void RequestDropInventory()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			DropInventory();
		}
		else
		{
			Entity.NetworkComponent.SendEvent(136, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdDropInventory");
		}
	}

	public void DropInventory()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				if (ShouldClearSlot == null || ShouldClearSlot(i))
				{
					DropSlot(i);
					SetInteractable(i, null);
				}
			}
		}
		UpdateUI();
	}

	public void RemoveInteractableFromInventory(InteractableComponent interactable)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				if (GetInteractable(i) == interactable.Entity)
				{
					DropSlot(i);
					SetInteractable(i, null);
				}
			}
		}
		UpdateUI();
	}

	public void OnStart()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				Node3D interactable = GetInteractable(i);
				if (interactable.IsValid() && i != _currentSelectedSlot.Value)
				{
					int value = _currentSelectedSlot.Value;
					_currentSelectedSlot.Value = i;
					IEntity entity = interactable as IEntity;
					Entity.InteractableHolderComponent.PickupInteractable(entity.InteractableComponent);
					_currentSelectedSlot.Value = value;
				}
			}
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		UpdateSlotsVisibleAndEnabled();
		UpdateUI();
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 136 && Entity.NetworkComponent.HasAuthority())
		{
			DropInventory();
		}
	}

	public void IterateItems(Action<int, Node3D> callback)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			Node3D interactable = GetInteractable(i);
			if (interactable.IsValid())
			{
				callback(i, interactable);
			}
		}
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnUpdate(double delta)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			if (GetInteractable(i).IsValid() != _hadValidItem[i])
			{
				_hadValidItem[i] = GetInteractable(i).IsValid();
				UpdateUI();
				UpdateButtonPrompts();
				OnInventoryChanged?.Invoke();
			}
		}
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
		if (Entity.NetworkComponent.HasAuthority() && HandleInput && !InputManager.IsCursorVisible && !Entity.DeathComponent.IsDead())
		{
			if (Input.IsActionJustPressed(InputActions.ItemSelect1))
			{
				SetCurrentSelectedSlot(0);
			}
			if (Input.IsActionJustPressed(InputActions.ItemSelect2))
			{
				SetCurrentSelectedSlot(1);
			}
			if (Input.IsActionJustPressed(InputActions.ItemSelect3))
			{
				SetCurrentSelectedSlot(2);
			}
			if (Input.IsActionJustPressed(InputActions.ItemStash))
			{
				SetCurrentSelectedSlot(-1, toggleOff: false);
			}
			if (@event.IsActionPressed(InputActions.ItemSelectPrevious))
			{
				ScrollSelectedSlot(_currentSelectedSlot.Value, -1);
			}
			if (@event.IsActionPressed(InputActions.ItemSelectNext))
			{
				ScrollSelectedSlot(_currentSelectedSlot.Value, 1);
			}
		}
	}

	private void ScrollSelectedSlot(int current, int dir)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			current = (current + dir + _slotCount) % _slotCount;
			if ((CanSelectSlotAt == null || CanSelectSlotAt(current)) && current != _handSlotIndex)
			{
				SetCurrentSelectedSlot(current);
				break;
			}
		}
	}

	public void SetCurrentSelectedSlot(int slot, bool toggleOff = true)
	{
		if (_currentSelectedSlot.Value == slot)
		{
			_currentSelectedSlot.Value = -1;
		}
		else
		{
			_currentSelectedSlot.Value = slot;
		}
	}

	public void UpdateUI()
	{
		Entity.PlayerAnimationComponent.SetHoldingItem(GetInteractable(_currentSelectedSlot));
	}

	public void SelectSlot(int slot)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentSelectedSlot.Value = slot;
			UpdateCurrentSelectedSlot();
		}
	}

	private void UpdateCurrentSelectedSlot()
	{
		if (_currentSelectedSlot.Value != _handSlotIndex && GetInteractable(_handSlotIndex).IsValid())
		{
			DropSlot(_handSlotIndex);
		}
		UpdateSlotsVisibleAndEnabled();
		UpdateUI();
	}

	private void DropSlot(int slot)
	{
		int value = _currentSelectedSlot.Value;
		_currentSelectedSlot.Value = slot;
		Entity.InteractableHolderComponent.DropCurrentlyHeldInteractable();
		_currentSelectedSlot.Value = value;
	}

	private void UpdateSlotsVisibleAndEnabled()
	{
		try
		{
			for (int i = 0; i < _slotCount; i++)
			{
				SetSlotInteractableEnabled(i, i == _currentSelectedSlot.Value);
			}
			Node3D interactable = GetInteractable(_currentSelectedSlot.Value);
			Entity.InteractableHolderComponent.OverrideCurrentlyHeldInteractable(interactable.IsValid() ? (interactable as IEntity).InteractableComponent : null);
			Entity.PlayerAnimationComponent.SetHoldingItem(interactable);
		}
		catch
		{
		}
	}

	private void SetSlotInteractableEnabled(int slot, bool enabled)
	{
		if (GetInteractable(slot).IsValid())
		{
			Node3D interactable = GetInteractable(slot);
			IEntity entity = interactable as IEntity;
			if (enabled)
			{
				interactable.Visible = true;
				entity.InteractableComponent.IsInteractable = ShouldSetSlotInteractable == null || ShouldSetSlotInteractable(slot);
			}
			else
			{
				interactable.Visible = false;
				entity.InteractableComponent.IsInteractable = false;
			}
		}
		OnInventoryChanged?.Invoke();
	}

	private void SwitchToEmptySlotIfPossible()
	{
		for (int i = 0; i < _slotCount; i++)
		{
			if (!GetInteractable(i).IsValid())
			{
				SelectSlot(i);
				break;
			}
		}
	}

	public Node3D GetInteractable(int slot)
	{
		return slot switch
		{
			0 => _interactableSlot0.Value as Node3D, 
			1 => _interactableSlot1.Value as Node3D, 
			2 => _interactableSlot2.Value as Node3D, 
			3 => _interactableSlot3.Value as Node3D, 
			4 => _interactableSlot4.Value as Node3D, 
			_ => null, 
		};
	}

	private void SetInteractable(int slot, Node3D interactable)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			IEntity entity = interactable as IEntity;
			if (slot == 0)
			{
				_interactableSlot0.Value = interactable;
				_interactableSlot0.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 1)
			{
				_interactableSlot1.Value = interactable;
				_interactableSlot1.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 2)
			{
				_interactableSlot2.Value = interactable;
				_interactableSlot2.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 3)
			{
				_interactableSlot3.Value = interactable;
				_interactableSlot3.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 4)
			{
				_interactableSlot4.Value = interactable;
				_interactableSlot4.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
		}
		OnInventoryChanged?.Invoke();
	}

	private int GetSlotIndex(Node3D interactable)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			if (GetInteractable(i) == interactable)
			{
				return i;
			}
		}
		return -1;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(24)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateButtonPrompts, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearInventory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetItemCountInInventory, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RequestDropInventory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DropInventory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RemoveInteractableFromInventory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "event", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.ScrollSelectedSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "current", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetCurrentSelectedSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "toggleOff", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SelectSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateCurrentSelectedSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DropSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateSlotsVisibleAndEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetSlotInteractableEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SwitchToEmptySlotIfPossible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetInteractable, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetSlotIndex, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.UpdateButtonPrompts && args.Count == 0)
		{
			UpdateButtonPrompts();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearInventory && args.Count == 0)
		{
			ClearInventory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetItemCountInInventory && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetItemCountInInventory());
			return true;
		}
		if (method == MethodName.RequestDropInventory && args.Count == 0)
		{
			RequestDropInventory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DropInventory && args.Count == 0)
		{
			DropInventory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RemoveInteractableFromInventory && args.Count == 1)
		{
			RemoveInteractableFromInventory(VariantUtils.ConvertTo<InteractableComponent>(in args[0]));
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ScrollSelectedSlot && args.Count == 2)
		{
			ScrollSelectedSlot(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCurrentSelectedSlot && args.Count == 2)
		{
			SetCurrentSelectedSlot(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SelectSlot && args.Count == 1)
		{
			SelectSlot(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCurrentSelectedSlot && args.Count == 0)
		{
			UpdateCurrentSelectedSlot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DropSlot && args.Count == 1)
		{
			DropSlot(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateSlotsVisibleAndEnabled && args.Count == 0)
		{
			UpdateSlotsVisibleAndEnabled();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSlotInteractableEnabled && args.Count == 2)
		{
			SetSlotInteractableEnabled(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SwitchToEmptySlotIfPossible && args.Count == 0)
		{
			SwitchToEmptySlotIfPossible();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetInteractable && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Node3D>(GetInteractable(VariantUtils.ConvertTo<int>(in args[0])));
			return true;
		}
		if (method == MethodName.SetInteractable && args.Count == 2)
		{
			SetInteractable(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<Node3D>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetSlotIndex && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(GetSlotIndex(VariantUtils.ConvertTo<Node3D>(in args[0])));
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
		if (method == MethodName.UpdateButtonPrompts)
		{
			return true;
		}
		if (method == MethodName.ClearInventory)
		{
			return true;
		}
		if (method == MethodName.GetItemCountInInventory)
		{
			return true;
		}
		if (method == MethodName.RequestDropInventory)
		{
			return true;
		}
		if (method == MethodName.DropInventory)
		{
			return true;
		}
		if (method == MethodName.RemoveInteractableFromInventory)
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.ScrollSelectedSlot)
		{
			return true;
		}
		if (method == MethodName.SetCurrentSelectedSlot)
		{
			return true;
		}
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		if (method == MethodName.SelectSlot)
		{
			return true;
		}
		if (method == MethodName.UpdateCurrentSelectedSlot)
		{
			return true;
		}
		if (method == MethodName.DropSlot)
		{
			return true;
		}
		if (method == MethodName.UpdateSlotsVisibleAndEnabled)
		{
			return true;
		}
		if (method == MethodName.SetSlotInteractableEnabled)
		{
			return true;
		}
		if (method == MethodName.SwitchToEmptySlotIfPossible)
		{
			return true;
		}
		if (method == MethodName.GetInteractable)
		{
			return true;
		}
		if (method == MethodName.SetInteractable)
		{
			return true;
		}
		if (method == MethodName.GetSlotIndex)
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
		if (name == PropertyName.PlaceholderIcon)
		{
			PlaceholderIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.HandleInput)
		{
			HandleInput = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DropInventoryOnDeath)
		{
			DropInventoryOnDeath = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SwitchItemSound)
		{
			SwitchItemSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._slotCount)
		{
			_slotCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._handSlotIndex)
		{
			_handSlotIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		int from;
		if (name == PropertyName.CurrentSelectedSlot)
		{
			from = CurrentSelectedSlot;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.SlotCount)
		{
			from = SlotCount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.PlaceholderIcon)
		{
			value = VariantUtils.CreateFrom(in PlaceholderIcon);
			return true;
		}
		if (name == PropertyName.HandleInput)
		{
			value = VariantUtils.CreateFrom(in HandleInput);
			return true;
		}
		if (name == PropertyName.DropInventoryOnDeath)
		{
			value = VariantUtils.CreateFrom(in DropInventoryOnDeath);
			return true;
		}
		if (name == PropertyName.SwitchItemSound)
		{
			value = VariantUtils.CreateFrom(in SwitchItemSound);
			return true;
		}
		if (name == PropertyName._slotCount)
		{
			value = VariantUtils.CreateFrom(in _slotCount);
			return true;
		}
		if (name == PropertyName._handSlotIndex)
		{
			value = VariantUtils.CreateFrom(in _handSlotIndex);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.PlaceholderIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HandleInput, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DropInventoryOnDeath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SwitchItemSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CurrentSelectedSlot, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.SlotCount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._slotCount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._handSlotIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PlaceholderIcon, Variant.From(in PlaceholderIcon));
		info.AddProperty(PropertyName.HandleInput, Variant.From(in HandleInput));
		info.AddProperty(PropertyName.DropInventoryOnDeath, Variant.From(in DropInventoryOnDeath));
		info.AddProperty(PropertyName.SwitchItemSound, Variant.From(in SwitchItemSound));
		info.AddProperty(PropertyName._slotCount, Variant.From(in _slotCount));
		info.AddProperty(PropertyName._handSlotIndex, Variant.From(in _handSlotIndex));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.PlaceholderIcon, out var value))
		{
			PlaceholderIcon = value.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.HandleInput, out var value2))
		{
			HandleInput = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DropInventoryOnDeath, out var value3))
		{
			DropInventoryOnDeath = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SwitchItemSound, out var value4))
		{
			SwitchItemSound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._slotCount, out var value5))
		{
			_slotCount = value5.As<int>();
		}
		if (info.TryGetProperty(PropertyName._handSlotIndex, out var value6))
		{
			_handSlotIndex = value6.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InventoryComponent;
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
