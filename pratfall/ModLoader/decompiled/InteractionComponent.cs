using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[RequireComponent<PlayerAnimationComponent>]
[ScriptPath("res://scripts/gameplay/interaction/InteractionComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractionComponent : Node3D, IComponent
{
	public enum InteractionType : byte
	{
		Interaction = 0,
		PrimaryAction = 1,
		Rotation = 3,
		RequestInteraction = 4,
		AnswerInteractionRequest = 5
	}

	public new class MethodName : Node3D.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName OnLastInputSourceChanged = "OnLastInputSourceChanged";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName UpdateInteractionAreaCollider = "UpdateInteractionAreaCollider";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName HandleDropInteractableInput = "HandleDropInteractableInput";

		public static readonly StringName HandleRotationInput = "HandleRotationInput";

		public static readonly StringName TriggerPrimaryAction = "TriggerPrimaryAction";

		public static readonly StringName HandlePrimaryAndSecondaryInputOnHeldInteractable = "HandlePrimaryAndSecondaryInputOnHeldInteractable";

		public static readonly StringName HandleInteractionInput = "HandleInteractionInput";

		public static readonly StringName UpdateLookAtInteractable = "UpdateLookAtInteractable";

		public static readonly StringName StartInteraction = "StartInteraction";

		public static readonly StringName StartInteractionInternal = "StartInteractionInternal";

		public static readonly StringName IsVisibleAsInteraction = "IsVisibleAsInteraction";

		public static readonly StringName IsInteractableUnobstructed = "IsInteractableUnobstructed";

		public static readonly StringName GetCollisionShape = "GetCollisionShape";

		public static readonly StringName SendInteractionNetworkMessage = "SendInteractionNetworkMessage";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName CurrentlyHeldInteractable = "CurrentlyHeldInteractable";

		public static readonly StringName InteractionArea = "InteractionArea";

		public static readonly StringName InteractableHolder = "InteractableHolder";

		public static readonly StringName HoldingCollider = "HoldingCollider";

		public static readonly StringName InteractionAreaCollider = "InteractionAreaCollider";

		public static readonly StringName CheckForObstructions = "CheckForObstructions";

		public static readonly StringName ThrowPowerPerSecondHeld = "ThrowPowerPerSecondHeld";

		public static readonly StringName ThrowHeldMaxSeconds = "ThrowHeldMaxSeconds";

		public static readonly StringName ThrowHeldMinSeconds = "ThrowHeldMinSeconds";

		public static readonly StringName GamepadInteractionRadius = "GamepadInteractionRadius";

		public static readonly StringName MouseInteractionRadius = "MouseInteractionRadius";

		public static readonly StringName _lastInteractable = "_lastInteractable";

		public static readonly StringName _currentInteractionDuration = "_currentInteractionDuration";

		public static readonly StringName _waitForInteractionActionUp = "_waitForInteractionActionUp";

		public static readonly StringName _isDroppingInput = "_isDroppingInput";

		public static readonly StringName _droppingInputHoldDuration = "_droppingInputHoldDuration";

		public static readonly StringName _primaryActionHoldDuration = "_primaryActionHoldDuration";

		public static readonly StringName InteractButtonPrompt = "InteractButtonPrompt";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	private static readonly StringName IgnoreInteractCollisionName = new StringName("ignore_interact_collision");

	[Export(PropertyHint.None, "")]
	public Area3D InteractionArea;

	[Export(PropertyHint.None, "")]
	public InteractableHolderComponent InteractableHolder;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D HoldingCollider;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D InteractionAreaCollider;

	[Export(PropertyHint.None, "")]
	public bool CheckForObstructions = true;

	[Export(PropertyHint.None, "")]
	public float ThrowPowerPerSecondHeld = 20f;

	[Export(PropertyHint.None, "")]
	public float ThrowHeldMaxSeconds = 1f;

	[Export(PropertyHint.None, "")]
	public float ThrowHeldMinSeconds = 0.2f;

	[Export(PropertyHint.None, "")]
	public float GamepadInteractionRadius = 0.28f;

	[Export(PropertyHint.None, "")]
	public float MouseInteractionRadius = 0.112f;

	public Func<InteractableComponent, bool> CanDropInteractable;

	private InteractableComponent _lastInteractable;

	private double _currentInteractionDuration;

	private bool _waitForInteractionActionUp;

	private bool _isDroppingInput;

	private float _droppingInputHoldDuration;

	private float _primaryActionHoldDuration;

	private List<Area3D> _cachedInteractableOverlap = new List<Area3D>();

	private readonly ButtonPromptOptions InteractButtonPrompt = new ButtonPromptOptions();

	private NetworkEvent<NetworkPath, int, byte> _interactionEvent;

	private static readonly StringName InteractActionName = new StringName("interact");

	private IEntity __internalEntity;

	public bool IsEnabled { get; set; } = true;

	public InteractableComponent CurrentlyHeldInteractable => InteractableHolder.CurrentlyHeldInteractable;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		InteractableHolderComponent interactableHolder = InteractableHolder;
		interactableHolder.OnHeldInteractableChanged = (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)Delegate.Combine(interactableHolder.OnHeldInteractableChanged, (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)delegate(InteractableHolderComponent holder, InteractableComponent oldInteractable, InteractableComponent newInteractable)
		{
			if (newInteractable.IsValid() || oldInteractable.IsValid())
			{
				Entity.PlayerAnimationComponent.PlayPickupOneShot();
			}
			Entity.PlayerAnimationComponent.SetHoldingItem(newInteractable.IsValid() ? newInteractable.GetEntity<Node3D>() : null);
			if (HoldingCollider.IsValid())
			{
				HoldingCollider.Disabled = !newInteractable.IsValid();
			}
			_primaryActionHoldDuration = 0f;
			_droppingInputHoldDuration = 0f;
			_isDroppingInput = false;
		});
		if (Entity.NetworkComponent.HasAuthority())
		{
			PlayerHudController.Instance.ClearInteraction();
		}
		UpdateInteractionAreaCollider();
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
	}

	private void OnLastInputSourceChanged(InputSource obj)
	{
		UpdateInteractionAreaCollider();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId != 100)
		{
			return;
		}
		NetworkEvent<NetworkPath, int, byte> networkEvent = eventData.GetEvent<NetworkEvent<NetworkPath, int, byte>>();
		InteractableComponent node = networkEvent.Value1.GetNode<InteractableComponent>();
		if (!node.IsValid())
		{
			return;
		}
		switch ((InteractionType)(byte)networkEvent.Value2)
		{
		case InteractionType.Interaction:
			if (!node.CanBePickedUp)
			{
				Entity.PlayerAnimationComponent.PlayInteractOneShot();
			}
			node.TriggerInteraction(this);
			break;
		case InteractionType.PrimaryAction:
			node.TriggerPrimaryAction(this);
			break;
		case InteractionType.RequestInteraction:
			if (!node.HasTriggeredInteraction && LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				node.HasTriggeredInteraction = true;
				SendInteractionNetworkMessage(node, InteractionType.AnswerInteractionRequest, networkEvent.Value3);
			}
			break;
		case InteractionType.AnswerInteractionRequest:
			if (networkEvent.Value3 == Player.LocalPlayer.GetPlayerId())
			{
				StartInteractionInternal(node, comesFromNetwork: true);
			}
			break;
		case (InteractionType)2:
		case InteractionType.Rotation:
			break;
		}
	}

	private void UpdateInteractionAreaCollider()
	{
		(InteractionAreaCollider.Shape as CylinderShape3D).Radius = (InputManager.IsInputSourceGamepad(InputManager.LastInputSource) ? GamepadInteractionRadius : MouseInteractionRadius);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (InputManager.IsCursorVisible || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		HandlePrimaryAndSecondaryInputOnHeldInteractable(delta);
		if (IsEnabled)
		{
			HandleRotationInput(delta);
			UpdateLookAtInteractable();
			HandleInteractionInput(delta);
			HandleDropInteractableInput((float)delta);
		}
		else
		{
			if (_lastInteractable.IsValid())
			{
				_lastInteractable.IsHighlighted = false;
				_lastInteractable = null;
			}
			PlayerHudController.Instance.ThrowPowerProgressBar.Visible = false;
			PlayerHudController.Instance.InteractProgressBar.Visible = false;
			PlayerHudController.Instance.ClearInteraction();
			_droppingInputHoldDuration = 0f;
			_isDroppingInput = false;
		}
		PlayerHudController.Instance.PrimaryActionProgressBar.Visible = _primaryActionHoldDuration > 0f;
	}

	private void HandleDropInteractableInput(float delta)
	{
		if (InteractableHolder.IsHoldingItem && (CanDropInteractable == null || CanDropInteractable(InteractableHolder.CurrentlyHeldInteractable)))
		{
			if (Input.IsActionJustPressed(InputActions.DropItem))
			{
				_isDroppingInput = true;
				_droppingInputHoldDuration = 0f;
			}
			if (_isDroppingInput && Input.IsActionPressed(InputActions.DropItem))
			{
				_droppingInputHoldDuration += delta;
			}
			if (_isDroppingInput && Input.IsActionJustReleased(InputActions.DropItem))
			{
				_isDroppingInput = false;
				float num = ThrowPowerPerSecondHeld * Mathf.Min(ThrowHeldMaxSeconds, _droppingInputHoldDuration);
				num *= InteractableHolder.CurrentlyHeldInteractable.ThrowPowerMultiplier;
				InteractableHolder.DropCurrentlyHeldInteractable((_droppingInputHoldDuration < ThrowHeldMinSeconds) ? 0f : num);
				_droppingInputHoldDuration = 0f;
			}
		}
		else
		{
			_droppingInputHoldDuration = 0f;
		}
		PlayerHudController.Instance.ThrowPowerProgressBar.Visible = _droppingInputHoldDuration >= ThrowHeldMinSeconds;
		PlayerHudController.Instance.ThrowPowerProgressBar.Value = (_droppingInputHoldDuration - ThrowHeldMinSeconds) / ThrowHeldMaxSeconds;
	}

	private void HandleRotationInput(double delta)
	{
		InteractableComponent targetInteractable = _lastInteractable;
		if (targetInteractable == null || !Input.IsActionJustPressed(InputActions.Rotate))
		{
			return;
		}
		if (!targetInteractable.IsRotatable && targetInteractable.CurrentInteractableHolder.IsValid())
		{
			InteractableComponent childOfType = Helper.GetChildOfType<InteractableComponent>(targetInteractable.CurrentInteractableHolder.GetParent());
			if (childOfType.IsValid())
			{
				targetInteractable = childOfType;
			}
		}
		if (!targetInteractable.IsRotatable)
		{
			return;
		}
		targetInteractable.Entity.NetworkComponent.RequestAuthority(delegate
		{
			if (targetInteractable.Entity.NetworkComponent.HasAuthority())
			{
				if (targetInteractable.IsNetworked)
				{
					SendInteractionNetworkMessage(targetInteractable, InteractionType.Rotation, 0);
				}
				targetInteractable.TriggerRotation(this);
			}
		});
	}

	private void TriggerPrimaryAction()
	{
		if (CurrentlyHeldInteractable.CanTriggerPrimaryAction == null || CurrentlyHeldInteractable.CanTriggerPrimaryAction(this, CurrentlyHeldInteractable))
		{
			if (CurrentlyHeldInteractable.IsNetworked)
			{
				SendInteractionNetworkMessage(CurrentlyHeldInteractable, InteractionType.PrimaryAction, 0);
			}
			CurrentlyHeldInteractable.TriggerPrimaryAction(this);
		}
	}

	private void HandlePrimaryAndSecondaryInputOnHeldInteractable(double delta)
	{
		if (!IsEnabled && InteractableHolder.IsHoldingItem && !InteractableHolder.CurrentlyHeldInteractable.UsableWhenDead)
		{
			return;
		}
		if (InteractableHolder.IsHoldingItem)
		{
			if (InteractableHolder.CurrentlyHeldInteractable.PrimaryActionHoldDuration > 0f)
			{
				if (Input.IsActionPressed(InputActions.PrimaryAction) || CurrentlyHeldInteractable.AutoPrimaryAction)
				{
					if (CurrentlyHeldInteractable.CanTriggerPrimaryAction != null && !CurrentlyHeldInteractable.CanTriggerPrimaryAction(this, CurrentlyHeldInteractable))
					{
						_primaryActionHoldDuration = 0f;
					}
					else
					{
						if (!(_primaryActionHoldDuration < CurrentlyHeldInteractable.PrimaryActionHoldDuration))
						{
							return;
						}
						if (CurrentlyHeldInteractable.PrimaryActionDurationTriggerOnStart && _primaryActionHoldDuration == 0f)
						{
							TriggerPrimaryAction();
						}
						_primaryActionHoldDuration += (float)delta;
						PlayerHudController.Instance.PrimaryActionProgressBar.Value = _primaryActionHoldDuration / CurrentlyHeldInteractable.PrimaryActionHoldDuration;
						if (_primaryActionHoldDuration >= CurrentlyHeldInteractable.PrimaryActionHoldDuration)
						{
							TriggerPrimaryAction();
							if (CurrentlyHeldInteractable.PrimaryActionDurationLooping)
							{
								_primaryActionHoldDuration -= CurrentlyHeldInteractable.PrimaryActionHoldDuration;
							}
						}
					}
				}
				else
				{
					_primaryActionHoldDuration = 0f;
				}
			}
			else if (Input.IsActionJustPressed(InputActions.PrimaryAction))
			{
				TriggerPrimaryAction();
			}
		}
		else
		{
			_primaryActionHoldDuration = 0f;
		}
	}

	private void HandleInteractionInput(double delta)
	{
		if (_lastInteractable != null)
		{
			if (Input.IsActionPressed(InputActions.Interact))
			{
				if (!_waitForInteractionActionUp && _lastInteractable.CanInteractWith(this))
				{
					double currentInteractionDuration = _currentInteractionDuration;
					_currentInteractionDuration += delta;
					bool flag = _lastInteractable.HoldDuration <= 0f;
					if (currentInteractionDuration < (double)_lastInteractable.HoldDuration && _currentInteractionDuration >= (double)_lastInteractable.HoldDuration)
					{
						flag = true;
					}
					PlayerHudController.Instance.InteractProgressBar.Visible = _lastInteractable.HoldDuration > 0f;
					PlayerHudController.Instance.InteractProgressBar.Value = _currentInteractionDuration / (double)_lastInteractable.HoldDuration;
					if (flag)
					{
						StartInteraction(_lastInteractable);
						_waitForInteractionActionUp = true;
					}
				}
				else
				{
					PlayerHudController.Instance.InteractProgressBar.Visible = false;
				}
			}
			else
			{
				PlayerHudController.Instance.InteractProgressBar.Visible = false;
				_currentInteractionDuration = 0.0;
				_waitForInteractionActionUp = false;
			}
		}
		else
		{
			PlayerHudController.Instance.InteractProgressBar.Visible = false;
		}
	}

	private void UpdateLookAtInteractable()
	{
		InteractableComponent interactableInRay = GetInteractableInRay((InteractableComponent interactable) => interactable != CurrentlyHeldInteractable);
		if (interactableInRay == _lastInteractable)
		{
			return;
		}
		if (_lastInteractable.IsValid())
		{
			_lastInteractable.IsHighlighted = false;
		}
		PlayerHudController.Instance.ClearInteraction();
		if (interactableInRay != null)
		{
			PlayerHudController.Instance.UpdateInteraction(interactableInRay.GetInteractableName());
			if (interactableInRay.LookAtButtonPrompt.IsValid())
			{
				PlayerHudController.Instance.UpdateInteractionButtonPrompt(interactableInRay.LookAtButtonPrompt);
			}
			else if (interactableInRay.CanBePickedUp || interactableInRay.ShowPickupInteractionAnyways)
			{
				InteractButtonPrompt.Description = Localization.PickupText;
				InteractButtonPrompt.ActionName = InteractActionName;
				PlayerHudController.Instance.UpdateInteractionButtonPrompt(InteractButtonPrompt);
			}
		}
		if (interactableInRay.IsValid())
		{
			interactableInRay.IsHighlighted = true;
		}
		_lastInteractable = interactableInRay;
		_currentInteractionDuration = 0.0;
	}

	private void StartInteraction(InteractableComponent interactable)
	{
		if (interactable.RequestAuthorityOnInteraction)
		{
			interactable.Entity.NetworkComponent.RequestAuthority(delegate
			{
				if (interactable.Entity.NetworkComponent.HasAuthority())
				{
					StartInteractionInternal(interactable, comesFromNetwork: false);
				}
			});
		}
		else
		{
			StartInteractionInternal(interactable, comesFromNetwork: false);
		}
	}

	private void StartInteractionInternal(InteractableComponent interactable, bool comesFromNetwork)
	{
		if (!comesFromNetwork && interactable.IsNetworked && interactable.EnsureInteractionOnlyOnce)
		{
			if (interactable.HasTriggeredInteraction)
			{
				return;
			}
			if (!LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				SendInteractionNetworkMessage(interactable, InteractionType.RequestInteraction, Player.LocalPlayer.GetPlayerId());
				return;
			}
		}
		if (interactable.IsNetworked)
		{
			SendInteractionNetworkMessage(interactable, InteractionType.Interaction, 0);
		}
		interactable.TriggerLocalInteraction(this);
		interactable.TriggerInteraction(this);
		if (interactable.CanBePickedUp)
		{
			InteractableHolder.PickupInteractable(interactable);
		}
		else
		{
			Entity.PlayerAnimationComponent.PlayInteractOneShot();
		}
	}

	private InteractableComponent GetInteractableInRay(Func<InteractableComponent, bool> filter = null)
	{
		Array<Area3D> overlappingAreas = InteractionArea.GetOverlappingAreas();
		_cachedInteractableOverlap.Clear();
		_cachedInteractableOverlap.EnsureCapacity(overlappingAreas.Count);
		Vector3 globalPosition = GetEntity<Node3D>().GlobalPosition;
		for (int i = 0; i < overlappingAreas.Count; i++)
		{
			if (!overlappingAreas[i].IsValid())
			{
				overlappingAreas.RemoveAt(i--);
			}
		}
		while (overlappingAreas.Count > 0)
		{
			float num = float.MaxValue;
			int num2 = -1;
			for (int j = 0; j < overlappingAreas.Count; j++)
			{
				float num3 = (overlappingAreas[j].GlobalPosition - globalPosition).LengthSquared();
				if (num3 < num)
				{
					num = num3;
					num2 = j;
				}
			}
			if (num2 >= 0 && num2 < overlappingAreas.Count)
			{
				_cachedInteractableOverlap.Add(overlappingAreas[num2]);
				overlappingAreas.RemoveAt(num2);
			}
			else
			{
				overlappingAreas.RemoveAt(0);
			}
		}
		foreach (Area3D item in _cachedInteractableOverlap)
		{
			if (item.IsValid() && item.GetParentNode3D() is InteractableComponent interactableComponent && IsVisibleAsInteraction(interactableComponent) && (filter == null || filter(interactableComponent)) && IsInteractableUnobstructed(interactableComponent, item))
			{
				return interactableComponent;
			}
		}
		return null;
	}

	private bool IsVisibleAsInteraction(InteractableComponent interactable)
	{
		if (!interactable.IsVisibleAsInteraction(this))
		{
			return false;
		}
		if (InteractableHolder.CurrentlyHeldInteractable.IsValid() && Helper.IsParentOf(interactable, InteractableHolder.CurrentlyHeldInteractable.GetEntity<Node3D>()))
		{
			return false;
		}
		return true;
	}

	private bool IsInteractableUnobstructed(InteractableComponent interactable, Area3D hitArea)
	{
		if (!CheckForObstructions)
		{
			return true;
		}
		if (!interactable.CheckForObstructions)
		{
			return true;
		}
		PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
		Vector3 globalPosition = GetEntity<Player>().Camera.GlobalPosition;
		Vector3 globalPosition2 = hitArea.GlobalPosition;
		BoxShape3D shape = new BoxShape3D
		{
			Size = new Vector3(0.05f, 0.05f, (globalPosition2 - globalPosition).Length())
		};
		Transform3D node = new Transform3D
		{
			Origin = (globalPosition + globalPosition2) * 0.5f
		};
		node = ((!Vector3.Up.Cross((globalPosition2 - node.Origin).Normalized()).IsZeroApprox()) ? node.LookingAtSafe(globalPosition2, Vector3.Up) : node.LookingAtSafe(globalPosition2, Vector3.Forward));
		PhysicsShapeQueryParameters3D parameters = new PhysicsShapeQueryParameters3D
		{
			Shape = shape,
			Transform = node,
			CollisionMask = 4u,
			CollideWithBodies = true,
			CollideWithAreas = true
		};
		foreach (Dictionary item in directSpaceState.IntersectShape(parameters, 64))
		{
			if (item[Constants.ColliderKey].Obj is Node node2)
			{
				CollisionShape3D collisionShape = GetCollisionShape(node2, (long)item[Constants.ShapeKey].Obj);
				if (collisionShape != null && !collisionShape.IsInGroup(IgnoreInteractCollisionName))
				{
					return false;
				}
			}
		}
		return true;
	}

	private CollisionShape3D GetCollisionShape(Node node, long index)
	{
		int num = 0;
		foreach (Node child in node.GetChildren())
		{
			if (child is CollisionShape3D result)
			{
				if (num == index)
				{
					return result;
				}
				num++;
			}
		}
		return null;
	}

	private void SendInteractionNetworkMessage(InteractableComponent interactable, InteractionType type, byte originId = 0)
	{
		_interactionEvent.Value1 = new NetworkPath(interactable, interactable.Entity.NetworkComponent);
		_interactionEvent.Value2 = (int)type;
		_interactionEvent.Value3 = originId;
		Network.EventManager.SendEvent(Entity.NetworkComponent, 100, _interactionEvent, NetworkMessageSendOption.Reliable, "Constants.EventIdInteraction");
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnLastInputSourceChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateInteractionAreaCollider, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleDropInteractableInput, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleRotationInput, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerPrimaryAction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HandlePrimaryAndSecondaryInputOnHeldInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleInteractionInput, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateLookAtInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartInteraction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.StartInteractionInternal, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "comesFromNetwork", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsVisibleAsInteraction, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.IsInteractableUnobstructed, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "hitArea", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Area3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetCollisionShape, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CollisionShape3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false),
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SendInteractionNetworkMessage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Int, "type", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "originId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnLastInputSourceChanged && args.Count == 1)
		{
			OnLastInputSourceChanged(VariantUtils.ConvertTo<InputSource>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInteractionAreaCollider && args.Count == 0)
		{
			UpdateInteractionAreaCollider();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleDropInteractableInput && args.Count == 1)
		{
			HandleDropInteractableInput(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleRotationInput && args.Count == 1)
		{
			HandleRotationInput(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerPrimaryAction && args.Count == 0)
		{
			TriggerPrimaryAction();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandlePrimaryAndSecondaryInputOnHeldInteractable && args.Count == 1)
		{
			HandlePrimaryAndSecondaryInputOnHeldInteractable(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleInteractionInput && args.Count == 1)
		{
			HandleInteractionInput(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateLookAtInteractable && args.Count == 0)
		{
			UpdateLookAtInteractable();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartInteraction && args.Count == 1)
		{
			StartInteraction(VariantUtils.ConvertTo<InteractableComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartInteractionInternal && args.Count == 2)
		{
			StartInteractionInternal(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsVisibleAsInteraction && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsVisibleAsInteraction(VariantUtils.ConvertTo<InteractableComponent>(in args[0])));
			return true;
		}
		if (method == MethodName.IsInteractableUnobstructed && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<bool>(IsInteractableUnobstructed(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<Area3D>(in args[1])));
			return true;
		}
		if (method == MethodName.GetCollisionShape && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<CollisionShape3D>(GetCollisionShape(VariantUtils.ConvertTo<Node>(in args[0]), VariantUtils.ConvertTo<long>(in args[1])));
			return true;
		}
		if (method == MethodName.SendInteractionNetworkMessage && args.Count == 3)
		{
			SendInteractionNetworkMessage(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractionType>(in args[1]), VariantUtils.ConvertTo<byte>(in args[2]));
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
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.OnLastInputSourceChanged)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.UpdateInteractionAreaCollider)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.HandleDropInteractableInput)
		{
			return true;
		}
		if (method == MethodName.HandleRotationInput)
		{
			return true;
		}
		if (method == MethodName.TriggerPrimaryAction)
		{
			return true;
		}
		if (method == MethodName.HandlePrimaryAndSecondaryInputOnHeldInteractable)
		{
			return true;
		}
		if (method == MethodName.HandleInteractionInput)
		{
			return true;
		}
		if (method == MethodName.UpdateLookAtInteractable)
		{
			return true;
		}
		if (method == MethodName.StartInteraction)
		{
			return true;
		}
		if (method == MethodName.StartInteractionInternal)
		{
			return true;
		}
		if (method == MethodName.IsVisibleAsInteraction)
		{
			return true;
		}
		if (method == MethodName.IsInteractableUnobstructed)
		{
			return true;
		}
		if (method == MethodName.GetCollisionShape)
		{
			return true;
		}
		if (method == MethodName.SendInteractionNetworkMessage)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.IsEnabled)
		{
			IsEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.InteractionArea)
		{
			InteractionArea = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.InteractableHolder)
		{
			InteractableHolder = VariantUtils.ConvertTo<InteractableHolderComponent>(in value);
			return true;
		}
		if (name == PropertyName.HoldingCollider)
		{
			HoldingCollider = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.InteractionAreaCollider)
		{
			InteractionAreaCollider = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.CheckForObstructions)
		{
			CheckForObstructions = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ThrowPowerPerSecondHeld)
		{
			ThrowPowerPerSecondHeld = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ThrowHeldMaxSeconds)
		{
			ThrowHeldMaxSeconds = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ThrowHeldMinSeconds)
		{
			ThrowHeldMinSeconds = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.GamepadInteractionRadius)
		{
			GamepadInteractionRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MouseInteractionRadius)
		{
			MouseInteractionRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastInteractable)
		{
			_lastInteractable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName._currentInteractionDuration)
		{
			_currentInteractionDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._waitForInteractionActionUp)
		{
			_waitForInteractionActionUp = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isDroppingInput)
		{
			_isDroppingInput = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._droppingInputHoldDuration)
		{
			_droppingInputHoldDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._primaryActionHoldDuration)
		{
			_primaryActionHoldDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsEnabled)
		{
			value = VariantUtils.CreateFrom<bool>(IsEnabled);
			return true;
		}
		if (name == PropertyName.CurrentlyHeldInteractable)
		{
			value = VariantUtils.CreateFrom<InteractableComponent>(CurrentlyHeldInteractable);
			return true;
		}
		if (name == PropertyName.InteractionArea)
		{
			value = VariantUtils.CreateFrom(in InteractionArea);
			return true;
		}
		if (name == PropertyName.InteractableHolder)
		{
			value = VariantUtils.CreateFrom(in InteractableHolder);
			return true;
		}
		if (name == PropertyName.HoldingCollider)
		{
			value = VariantUtils.CreateFrom(in HoldingCollider);
			return true;
		}
		if (name == PropertyName.InteractionAreaCollider)
		{
			value = VariantUtils.CreateFrom(in InteractionAreaCollider);
			return true;
		}
		if (name == PropertyName.CheckForObstructions)
		{
			value = VariantUtils.CreateFrom(in CheckForObstructions);
			return true;
		}
		if (name == PropertyName.ThrowPowerPerSecondHeld)
		{
			value = VariantUtils.CreateFrom(in ThrowPowerPerSecondHeld);
			return true;
		}
		if (name == PropertyName.ThrowHeldMaxSeconds)
		{
			value = VariantUtils.CreateFrom(in ThrowHeldMaxSeconds);
			return true;
		}
		if (name == PropertyName.ThrowHeldMinSeconds)
		{
			value = VariantUtils.CreateFrom(in ThrowHeldMinSeconds);
			return true;
		}
		if (name == PropertyName.GamepadInteractionRadius)
		{
			value = VariantUtils.CreateFrom(in GamepadInteractionRadius);
			return true;
		}
		if (name == PropertyName.MouseInteractionRadius)
		{
			value = VariantUtils.CreateFrom(in MouseInteractionRadius);
			return true;
		}
		if (name == PropertyName._lastInteractable)
		{
			value = VariantUtils.CreateFrom(in _lastInteractable);
			return true;
		}
		if (name == PropertyName._currentInteractionDuration)
		{
			value = VariantUtils.CreateFrom(in _currentInteractionDuration);
			return true;
		}
		if (name == PropertyName._waitForInteractionActionUp)
		{
			value = VariantUtils.CreateFrom(in _waitForInteractionActionUp);
			return true;
		}
		if (name == PropertyName._isDroppingInput)
		{
			value = VariantUtils.CreateFrom(in _isDroppingInput);
			return true;
		}
		if (name == PropertyName._droppingInputHoldDuration)
		{
			value = VariantUtils.CreateFrom(in _droppingInputHoldDuration);
			return true;
		}
		if (name == PropertyName._primaryActionHoldDuration)
		{
			value = VariantUtils.CreateFrom(in _primaryActionHoldDuration);
			return true;
		}
		if (name == PropertyName.InteractButtonPrompt)
		{
			value = VariantUtils.CreateFrom(in InteractButtonPrompt);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractionArea, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableHolder, PropertyHint.NodeType, "InteractableHolderComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HoldingCollider, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractionAreaCollider, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CheckForObstructions, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowPowerPerSecondHeld, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowHeldMaxSeconds, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowHeldMinSeconds, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GamepadInteractionRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MouseInteractionRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentlyHeldInteractable, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastInteractable, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentInteractionDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._waitForInteractionActionUp, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isDroppingInput, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._droppingInputHoldDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._primaryActionHoldDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractButtonPrompt, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsEnabled, Variant.From<bool>(IsEnabled));
		info.AddProperty(PropertyName.InteractionArea, Variant.From(in InteractionArea));
		info.AddProperty(PropertyName.InteractableHolder, Variant.From(in InteractableHolder));
		info.AddProperty(PropertyName.HoldingCollider, Variant.From(in HoldingCollider));
		info.AddProperty(PropertyName.InteractionAreaCollider, Variant.From(in InteractionAreaCollider));
		info.AddProperty(PropertyName.CheckForObstructions, Variant.From(in CheckForObstructions));
		info.AddProperty(PropertyName.ThrowPowerPerSecondHeld, Variant.From(in ThrowPowerPerSecondHeld));
		info.AddProperty(PropertyName.ThrowHeldMaxSeconds, Variant.From(in ThrowHeldMaxSeconds));
		info.AddProperty(PropertyName.ThrowHeldMinSeconds, Variant.From(in ThrowHeldMinSeconds));
		info.AddProperty(PropertyName.GamepadInteractionRadius, Variant.From(in GamepadInteractionRadius));
		info.AddProperty(PropertyName.MouseInteractionRadius, Variant.From(in MouseInteractionRadius));
		info.AddProperty(PropertyName._lastInteractable, Variant.From(in _lastInteractable));
		info.AddProperty(PropertyName._currentInteractionDuration, Variant.From(in _currentInteractionDuration));
		info.AddProperty(PropertyName._waitForInteractionActionUp, Variant.From(in _waitForInteractionActionUp));
		info.AddProperty(PropertyName._isDroppingInput, Variant.From(in _isDroppingInput));
		info.AddProperty(PropertyName._droppingInputHoldDuration, Variant.From(in _droppingInputHoldDuration));
		info.AddProperty(PropertyName._primaryActionHoldDuration, Variant.From(in _primaryActionHoldDuration));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsEnabled, out var value))
		{
			IsEnabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.InteractionArea, out var value2))
		{
			InteractionArea = value2.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.InteractableHolder, out var value3))
		{
			InteractableHolder = value3.As<InteractableHolderComponent>();
		}
		if (info.TryGetProperty(PropertyName.HoldingCollider, out var value4))
		{
			HoldingCollider = value4.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.InteractionAreaCollider, out var value5))
		{
			InteractionAreaCollider = value5.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.CheckForObstructions, out var value6))
		{
			CheckForObstructions = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ThrowPowerPerSecondHeld, out var value7))
		{
			ThrowPowerPerSecondHeld = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ThrowHeldMaxSeconds, out var value8))
		{
			ThrowHeldMaxSeconds = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ThrowHeldMinSeconds, out var value9))
		{
			ThrowHeldMinSeconds = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GamepadInteractionRadius, out var value10))
		{
			GamepadInteractionRadius = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MouseInteractionRadius, out var value11))
		{
			MouseInteractionRadius = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastInteractable, out var value12))
		{
			_lastInteractable = value12.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName._currentInteractionDuration, out var value13))
		{
			_currentInteractionDuration = value13.As<double>();
		}
		if (info.TryGetProperty(PropertyName._waitForInteractionActionUp, out var value14))
		{
			_waitForInteractionActionUp = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isDroppingInput, out var value15))
		{
			_isDroppingInput = value15.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._droppingInputHoldDuration, out var value16))
		{
			_droppingInputHoldDuration = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName._primaryActionHoldDuration, out var value17))
		{
			_primaryActionHoldDuration = value17.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractionComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
