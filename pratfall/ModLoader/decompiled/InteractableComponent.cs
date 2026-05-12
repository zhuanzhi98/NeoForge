using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/InteractableComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName GetInteractableName = "GetInteractableName";

		public static readonly StringName GetIsCurrentlyBeeingHeld = "GetIsCurrentlyBeeingHeld";

		public static readonly StringName SetCollisionEnabled = "SetCollisionEnabled";

		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName SetCurrentInteractableHolder = "SetCurrentInteractableHolder";

		public static readonly StringName IsVisibleAsInteraction = "IsVisibleAsInteraction";

		public static readonly StringName CanInteractWith = "CanInteractWith";

		public static readonly StringName TriggerLocalInteraction = "TriggerLocalInteraction";

		public static readonly StringName TriggerInteraction = "TriggerInteraction";

		public static readonly StringName TriggerOnPickedUp = "TriggerOnPickedUp";

		public static readonly StringName TriggerOnDropped = "TriggerOnDropped";

		public static readonly StringName TriggerRotation = "TriggerRotation";

		public static readonly StringName UpdateHighlight = "UpdateHighlight";

		public static readonly StringName SnapToGround = "SnapToGround";

		public static readonly StringName TriggerPrimaryAction = "TriggerPrimaryAction";

		public static readonly StringName TriggerOnEnabled = "TriggerOnEnabled";

		public static readonly StringName TriggerOnDisabled = "TriggerOnDisabled";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName CurrentInteractableHolder = "CurrentInteractableHolder";

		public static readonly StringName IsHighlighted = "IsHighlighted";

		public static readonly StringName IsNetworked = "IsNetworked";

		public static readonly StringName SocketTransform = "SocketTransform";

		public static readonly StringName SlotType = "SlotType";

		public static readonly StringName IsGun = "IsGun";

		public static readonly StringName InteractableName = "InteractableName";

		public static readonly StringName LocalizedInteractableName = "LocalizedInteractableName";

		public static readonly StringName HoldDuration = "HoldDuration";

		public static readonly StringName AutoPrimaryAction = "AutoPrimaryAction";

		public static readonly StringName PrimaryActionHoldDuration = "PrimaryActionHoldDuration";

		public static readonly StringName PrimaryActionDurationLooping = "PrimaryActionDurationLooping";

		public static readonly StringName PrimaryActionDurationTriggerOnStart = "PrimaryActionDurationTriggerOnStart";

		public static readonly StringName IsInteractable = "IsInteractable";

		public static readonly StringName IsRotatable = "IsRotatable";

		public static readonly StringName CanBePickedUp = "CanBePickedUp";

		public static readonly StringName ShowPickupInteractionAnyways = "ShowPickupInteractionAnyways";

		public static readonly StringName BrieflyShrinkColliderOnThrow = "BrieflyShrinkColliderOnThrow";

		public static readonly StringName RequestAuthorityOnInteraction = "RequestAuthorityOnInteraction";

		public static readonly StringName EnsureInteractionOnlyOnce = "EnsureInteractionOnlyOnce";

		public static readonly StringName CheckForObstructions = "CheckForObstructions";

		public static readonly StringName ShowOutline = "ShowOutline";

		public static readonly StringName OutlineOverrideMeshes = "OutlineOverrideMeshes";

		public static readonly StringName OutlineThickness = "OutlineThickness";

		public static readonly StringName SnapToGroundOnDrop = "SnapToGroundOnDrop";

		public static readonly StringName SnapGroundCollisionMask = "SnapGroundCollisionMask";

		public static readonly StringName SnapToGroundOffset = "SnapToGroundOffset";

		public static readonly StringName IsPersistentObject = "IsPersistentObject";

		public static readonly StringName IsHeavyObject = "IsHeavyObject";

		public static readonly StringName ThrowPowerMultiplier = "ThrowPowerMultiplier";

		public static readonly StringName UsableWhenDead = "UsableWhenDead";

		public static readonly StringName IgnoreCollisionOnThrowDuration = "IgnoreCollisionOnThrowDuration";

		public static readonly StringName HoldingPromptThrow = "HoldingPromptThrow";

		public static readonly StringName HoldingPromptUse = "HoldingPromptUse";

		public static readonly StringName HoldingButtonPrompts = "HoldingButtonPrompts";

		public static readonly StringName LookAtButtonPrompt = "LookAtButtonPrompt";

		public static readonly StringName InteractSound = "InteractSound";

		public static readonly StringName InteractSoundUnitSize = "InteractSoundUnitSize";

		public static readonly StringName PrimaryActionSound = "PrimaryActionSound";

		public static readonly StringName PrimaryActionSoundUnitSize = "PrimaryActionSoundUnitSize";

		public static readonly StringName PickupSound = "PickupSound";

		public static readonly StringName PickupSoundUnitSize = "PickupSoundUnitSize";

		public static readonly StringName DropSound = "DropSound";

		public static readonly StringName DropSoundUnitSize = "DropSoundUnitSize";

		public static readonly StringName HasTriggeredInteraction = "HasTriggeredInteraction";

		public static readonly StringName OutlineColor = "OutlineColor";

		public static readonly StringName _isHighlighted = "_isHighlighted";

		public static readonly StringName _previousInteractableHolder = "_previousInteractableHolder";

		public static readonly StringName _initialCollisionLayer = "_initialCollisionLayer";

		public static readonly StringName _initialCollisionMask = "_initialCollisionMask";

		public static readonly StringName _initialGravity = "_initialGravity";

		public static readonly StringName outlineMaterial = "outlineMaterial";

		public static readonly StringName IgnoreHighlightNodeGroup = "IgnoreHighlightNodeGroup";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	private static bool LoggingEnabled;

	[Export(PropertyHint.None, "")]
	public bool IsNetworked = true;

	[Export(PropertyHint.None, "")]
	public Node3D SocketTransform;

	[Export(PropertyHint.None, "")]
	public InteractableSlotType SlotType;

	[Export(PropertyHint.None, "")]
	public bool IsGun;

	[Export(PropertyHint.None, "")]
	public string InteractableName;

	[Export(PropertyHint.None, "")]
	public LocalizedString LocalizedInteractableName;

	[Export(PropertyHint.None, "")]
	public float HoldDuration;

	[Export(PropertyHint.None, "")]
	public bool AutoPrimaryAction;

	[Export(PropertyHint.None, "")]
	public float PrimaryActionHoldDuration;

	[Export(PropertyHint.None, "")]
	public bool PrimaryActionDurationLooping;

	[Export(PropertyHint.None, "")]
	public bool PrimaryActionDurationTriggerOnStart;

	[Export(PropertyHint.None, "")]
	public bool IsInteractable = true;

	[Export(PropertyHint.None, "")]
	public bool IsRotatable;

	[Export(PropertyHint.None, "")]
	public bool CanBePickedUp;

	[Export(PropertyHint.None, "")]
	public bool ShowPickupInteractionAnyways;

	[Export(PropertyHint.None, "")]
	public bool BrieflyShrinkColliderOnThrow;

	[Export(PropertyHint.None, "")]
	public bool RequestAuthorityOnInteraction;

	[Export(PropertyHint.None, "")]
	public bool EnsureInteractionOnlyOnce;

	[Export(PropertyHint.None, "")]
	public bool CheckForObstructions;

	[Export(PropertyHint.None, "")]
	public bool ShowOutline = true;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] OutlineOverrideMeshes;

	[Export(PropertyHint.None, "")]
	public float OutlineThickness = 0.02f;

	[Export(PropertyHint.None, "")]
	public bool SnapToGroundOnDrop;

	[Export(PropertyHint.None, "")]
	public uint SnapGroundCollisionMask = 5u;

	[Export(PropertyHint.None, "")]
	public float SnapToGroundOffset = 0.2f;

	[Export(PropertyHint.None, "")]
	public bool IsPersistentObject;

	[Export(PropertyHint.None, "")]
	public bool IsHeavyObject;

	[Export(PropertyHint.None, "")]
	public float ThrowPowerMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public bool UsableWhenDead;

	[Export(PropertyHint.None, "")]
	public float IgnoreCollisionOnThrowDuration = 0.5f;

	[ExportGroup("Button Prompts", "")]
	[Export(PropertyHint.None, "")]
	public bool HoldingPromptThrow;

	[Export(PropertyHint.None, "")]
	public bool HoldingPromptUse;

	[Export(PropertyHint.None, "")]
	public ButtonPromptOptions[] HoldingButtonPrompts;

	[Export(PropertyHint.None, "")]
	public ButtonPromptOptions LookAtButtonPrompt;

	[ExportGroup("Audio", "")]
	[Export(PropertyHint.None, "")]
	public AudioClip InteractSound;

	[Export(PropertyHint.None, "")]
	public float InteractSoundUnitSize = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip PrimaryActionSound;

	[Export(PropertyHint.None, "")]
	public float PrimaryActionSoundUnitSize = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip PickupSound;

	[Export(PropertyHint.None, "")]
	public float PickupSoundUnitSize = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip DropSound;

	[Export(PropertyHint.None, "")]
	public float DropSoundUnitSize = 1f;

	public bool HasTriggeredInteraction;

	public Action<InteractionComponent, InteractableComponent> OnLocalInteraction;

	public Action<InteractionComponent, InteractableComponent> OnInteraction;

	public Func<InteractionComponent, InteractableComponent, bool> CanInteractCondition;

	public Func<InteractionComponent, InteractableComponent, bool> IsVisibleAsInteractionCondition;

	public Action<InteractableComponent, InteractableHolderComponent> OnPickedUp;

	public Action<InteractableComponent, InteractableHolderComponent, bool> OnDropped;

	public Func<InteractionComponent, InteractableComponent, bool> CanTriggerPrimaryAction;

	public Action<InteractionComponent, InteractableComponent> OnPrimaryAction;

	public Action<InteractableComponent, InteractableHolderComponent> OnDisabled;

	public Action<InteractableComponent, InteractableHolderComponent> OnEnabled;

	public Action<InteractableComponent, InteractableHolderComponent> OnCurrentInteractablHolderChanged;

	public Action<InteractionComponent, InteractableComponent> OnRotation;

	public Color OutlineColor = Colors.Yellow;

	private bool _isHighlighted;

	private List<MeshInstance3D> _outlineMeshes = new List<MeshInstance3D>();

	private NetworkVarNode<InteractableHolderComponent> _currentInteractableHolder = new NetworkVarNode<InteractableHolderComponent>();

	private InteractableHolderComponent _previousInteractableHolder;

	private NetworkVarFloat _throwPower = new NetworkVarFloat();

	private uint _initialCollisionLayer;

	private uint _initialCollisionMask;

	private float _initialGravity;

	private StandardMaterial3D outlineMaterial;

	public readonly StringName IgnoreHighlightNodeGroup = new StringName("ignore_highlight");

	private IEntity __internalEntity;

	public InteractableHolderComponent CurrentInteractableHolder => (InteractableHolderComponent)_currentInteractableHolder.Value;

	public bool IsHighlighted
	{
		get
		{
			return _isHighlighted;
		}
		set
		{
			if (_isHighlighted != value)
			{
				_isHighlighted = value;
				UpdateHighlight();
			}
		}
	}

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public string GetInteractableName()
	{
		if (LocalizedInteractableName.IsValid())
		{
			return LocalizedInteractableName.GetLocalizedValue();
		}
		return InteractableName;
	}

	public bool GetIsCurrentlyBeeingHeld(bool needsToBeVisible = true)
	{
		if (CurrentInteractableHolder.IsValid())
		{
			if (!needsToBeVisible)
			{
				return true;
			}
			return CurrentInteractableHolder.CurrentlyHeldInteractable == this;
		}
		return false;
	}

	public void SetCollisionEnabled(bool enabled)
	{
		if (Entity is PhysicsBody3D physicsBody3D)
		{
			physicsBody3D.CollisionLayer = (enabled ? _initialCollisionLayer : 0u);
			physicsBody3D.CollisionMask = (enabled ? _initialCollisionMask : 0u);
		}
		if (Entity is RigidBody3D rigidBody3D)
		{
			rigidBody3D.GravityScale = (enabled ? _initialGravity : 0f);
			rigidBody3D.Freeze = !enabled;
			if (!enabled)
			{
				rigidBody3D.LinearVelocity = Vector3.Zero;
				rigidBody3D.AngularVelocity = Vector3.Zero;
			}
		}
	}

	public void OnReady()
	{
		if (Entity is PhysicsBody3D physicsBody3D)
		{
			_initialCollisionLayer = physicsBody3D.CollisionLayer;
			_initialCollisionMask = physicsBody3D.CollisionMask;
		}
		if (Entity is RigidBody3D rigidBody3D)
		{
			_initialGravity = rigidBody3D.GravityScale;
		}
		Entity.NetworkComponent.RegisterVar(_throwPower);
		Entity.NetworkComponent.RegisterVar(_currentInteractableHolder);
		_currentInteractableHolder.OnValueChanged += delegate(InteractableHolderComponent component)
		{
			if (_previousInteractableHolder.IsValid())
			{
				_previousInteractableHolder.InternalDropInteractable(this);
				TriggerOnDropped(_previousInteractableHolder, (float)_throwPower > 0f);
			}
			_previousInteractableHolder = component;
			if (component.IsValid())
			{
				component.InternalPickupInteractable(this);
				TriggerOnPickedUp(component);
			}
			OnCurrentInteractablHolderChanged?.Invoke(this, component);
		};
		if (ShowOutline)
		{
			outlineMaterial = GD.Load<StandardMaterial3D>("res://materials/interactable_outline_overlay.tres");
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnAuthorityRequested = (NetworkComponent.AuthorityRequestCallback)Delegate.Combine(networkComponent.OnAuthorityRequested, (NetworkComponent.AuthorityRequestCallback)delegate
		{
			if (!CurrentInteractableHolder.IsValid())
			{
				return true;
			}
			if (GetIsCurrentlyBeeingHeld(needsToBeVisible: false))
			{
				if (CurrentInteractableHolder.Entity.NetworkComponent.HasAuthority())
				{
					CurrentInteractableHolder.InternalDropInteractable(this);
				}
				return true;
			}
			return false;
		});
	}

	public void SetCurrentInteractableHolder(InteractableHolderComponent holder, float throwPower = 0f)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_throwPower.Value = throwPower;
			if (holder.IsValid())
			{
				_currentInteractableHolder.ReferenceNetworkComponent = holder.Entity.NetworkComponent;
			}
			else
			{
				_currentInteractableHolder.ReferenceNetworkComponent = null;
			}
			_currentInteractableHolder.Value = holder;
		}
	}

	public bool IsVisibleAsInteraction(InteractionComponent interactionComponent)
	{
		if (IsInteractable && (IsVisibleAsInteractionCondition == null || IsVisibleAsInteractionCondition(interactionComponent, this)))
		{
			return true;
		}
		return false;
	}

	public bool CanInteractWith(InteractionComponent interactionComponent)
	{
		if (IsInteractable && (CanInteractCondition == null || CanInteractCondition(interactionComponent, this)))
		{
			return true;
		}
		return false;
	}

	public void TriggerLocalInteraction(InteractionComponent interactionComponent)
	{
		_ = LoggingEnabled;
		OnLocalInteraction?.Invoke(interactionComponent, this);
	}

	public void TriggerInteraction(InteractionComponent interactionComponent)
	{
		HasTriggeredInteraction = true;
		_ = LoggingEnabled;
		InteractSound.Play(GetEntity<Node3D>().GlobalPosition);
		OnInteraction?.Invoke(interactionComponent, this);
	}

	public void TriggerOnPickedUp(InteractableHolderComponent interactableHolderComponent)
	{
		_ = LoggingEnabled;
		if (interactableHolderComponent.Entity.NetworkComponent.HasAuthority())
		{
			if (PickupSound.IsValid())
			{
				PickupSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
			else
			{
				CollisionSoundManager.Instance.GenericPickupSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
		}
		OnPickedUp?.Invoke(this, interactableHolderComponent);
	}

	public void TriggerOnDropped(InteractableHolderComponent interactableHolderComponent, bool wasThrown)
	{
		_ = LoggingEnabled;
		if (interactableHolderComponent.Entity.NetworkComponent.HasAuthority())
		{
			if (DropSound.IsValid())
			{
				DropSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
			else
			{
				CollisionSoundManager.Instance.GenericDropSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
		}
		if (SnapToGroundOnDrop && !wasThrown)
		{
			SnapToGround();
		}
		OnDropped?.Invoke(this, interactableHolderComponent, wasThrown);
	}

	public void TriggerRotation(InteractionComponent interactionComponent)
	{
		_ = LoggingEnabled;
		OnRotation?.Invoke(interactionComponent, this);
	}

	private void UpdateHighlight()
	{
		if (!ShowOutline)
		{
			return;
		}
		if (IsHighlighted)
		{
			if (OutlineOverrideMeshes != null && OutlineOverrideMeshes.Length != 0)
			{
				MeshInstance3D[] outlineOverrideMeshes = OutlineOverrideMeshes;
				foreach (MeshInstance3D meshInstance3D in outlineOverrideMeshes)
				{
					outlineMaterial.StencilOutlineThickness = OutlineThickness / meshInstance3D.GetGlobalBasis().Scale.Length();
					meshInstance3D.SetMaterialOverlay(outlineMaterial);
				}
				return;
			}
			Helper.IterateChildrenRecursively(GetParent(), delegate(Node node)
			{
				if (node is PhysicsBody3D)
				{
					return false;
				}
				return (!(node.GetParent() is MeshInstance3D) || node is MeshInstance3D) ? true : false;
			}, delegate(MeshInstance3D node)
			{
				if (!node.IsInGroup(IgnoreHighlightNodeGroup))
				{
					outlineMaterial.StencilOutlineThickness = OutlineThickness / node.GetGlobalBasis().Scale.Length();
					node.SetMaterialOverlay(outlineMaterial);
				}
			});
			return;
		}
		if (OutlineOverrideMeshes != null && OutlineOverrideMeshes.Length != 0)
		{
			MeshInstance3D[] outlineOverrideMeshes = OutlineOverrideMeshes;
			for (int i = 0; i < outlineOverrideMeshes.Length; i++)
			{
				outlineOverrideMeshes[i].SetMaterialOverlay(null);
			}
			return;
		}
		Helper.IterateChildrenRecursively(GetParent(), delegate(Node node)
		{
			if (node is PhysicsBody3D)
			{
				return false;
			}
			return (!(node.GetParent() is MeshInstance3D) || node is MeshInstance3D) ? true : false;
		}, delegate(MeshInstance3D node)
		{
			if (!node.IsInGroup(IgnoreHighlightNodeGroup))
			{
				node.SetMaterialOverlay(null);
			}
		});
	}

	private void SnapToGround()
	{
		PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D parameters = new PhysicsRayQueryParameters3D
		{
			From = GetEntity<Node3D>().GlobalPosition,
			To = GetEntity<Node3D>().GlobalPosition + Vector3.Down * 10f,
			CollisionMask = SnapGroundCollisionMask
		};
		Dictionary dictionary = directSpaceState.IntersectRay(parameters);
		if (dictionary.Count > 0)
		{
			Vector3 vector = (Vector3)dictionary["position"];
			GetEntity<Node3D>().GlobalPosition = vector + Vector3.Up * SnapToGroundOffset;
		}
	}

	public void TriggerPrimaryAction(InteractionComponent interactionComponent)
	{
		PrimaryActionSound.Play(GetEntity<Node3D>().GlobalPosition);
		OnPrimaryAction?.Invoke(interactionComponent, this);
	}

	public void TriggerOnEnabled(InteractableHolderComponent interactableHolder)
	{
		OnEnabled?.Invoke(this, interactableHolder);
	}

	public void TriggerOnDisabled(InteractableHolderComponent interactableHolder)
	{
		OnDisabled?.Invoke(this, interactableHolder);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(MethodName.GetInteractableName, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetIsCurrentlyBeeingHeld, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "needsToBeVisible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetCollisionEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetCurrentInteractableHolder, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "throwPower", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsVisibleAsInteraction, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.CanInteractWith, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerLocalInteraction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerInteraction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerOnPickedUp, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactableHolderComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerOnDropped, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactableHolderComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "wasThrown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateHighlight, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SnapToGround, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerPrimaryAction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerOnEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactableHolder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerOnDisabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactableHolder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.GetInteractableName && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetInteractableName());
			return true;
		}
		if (method == MethodName.GetIsCurrentlyBeeingHeld && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(GetIsCurrentlyBeeingHeld(VariantUtils.ConvertTo<bool>(in args[0])));
			return true;
		}
		if (method == MethodName.SetCollisionEnabled && args.Count == 1)
		{
			SetCollisionEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCurrentInteractableHolder && args.Count == 2)
		{
			SetCurrentInteractableHolder(VariantUtils.ConvertTo<InteractableHolderComponent>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsVisibleAsInteraction && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsVisibleAsInteraction(VariantUtils.ConvertTo<InteractionComponent>(in args[0])));
			return true;
		}
		if (method == MethodName.CanInteractWith && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(CanInteractWith(VariantUtils.ConvertTo<InteractionComponent>(in args[0])));
			return true;
		}
		if (method == MethodName.TriggerLocalInteraction && args.Count == 1)
		{
			TriggerLocalInteraction(VariantUtils.ConvertTo<InteractionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerInteraction && args.Count == 1)
		{
			TriggerInteraction(VariantUtils.ConvertTo<InteractionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnPickedUp && args.Count == 1)
		{
			TriggerOnPickedUp(VariantUtils.ConvertTo<InteractableHolderComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnDropped && args.Count == 2)
		{
			TriggerOnDropped(VariantUtils.ConvertTo<InteractableHolderComponent>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerRotation && args.Count == 1)
		{
			TriggerRotation(VariantUtils.ConvertTo<InteractionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateHighlight && args.Count == 0)
		{
			UpdateHighlight();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SnapToGround && args.Count == 0)
		{
			SnapToGround();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerPrimaryAction && args.Count == 1)
		{
			TriggerPrimaryAction(VariantUtils.ConvertTo<InteractionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnEnabled && args.Count == 1)
		{
			TriggerOnEnabled(VariantUtils.ConvertTo<InteractableHolderComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnDisabled && args.Count == 1)
		{
			TriggerOnDisabled(VariantUtils.ConvertTo<InteractableHolderComponent>(in args[0]));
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
		if (method == MethodName.GetInteractableName)
		{
			return true;
		}
		if (method == MethodName.GetIsCurrentlyBeeingHeld)
		{
			return true;
		}
		if (method == MethodName.SetCollisionEnabled)
		{
			return true;
		}
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.SetCurrentInteractableHolder)
		{
			return true;
		}
		if (method == MethodName.IsVisibleAsInteraction)
		{
			return true;
		}
		if (method == MethodName.CanInteractWith)
		{
			return true;
		}
		if (method == MethodName.TriggerLocalInteraction)
		{
			return true;
		}
		if (method == MethodName.TriggerInteraction)
		{
			return true;
		}
		if (method == MethodName.TriggerOnPickedUp)
		{
			return true;
		}
		if (method == MethodName.TriggerOnDropped)
		{
			return true;
		}
		if (method == MethodName.TriggerRotation)
		{
			return true;
		}
		if (method == MethodName.UpdateHighlight)
		{
			return true;
		}
		if (method == MethodName.SnapToGround)
		{
			return true;
		}
		if (method == MethodName.TriggerPrimaryAction)
		{
			return true;
		}
		if (method == MethodName.TriggerOnEnabled)
		{
			return true;
		}
		if (method == MethodName.TriggerOnDisabled)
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
		if (name == PropertyName.IsHighlighted)
		{
			IsHighlighted = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsNetworked)
		{
			IsNetworked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SocketTransform)
		{
			SocketTransform = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.SlotType)
		{
			SlotType = VariantUtils.ConvertTo<InteractableSlotType>(in value);
			return true;
		}
		if (name == PropertyName.IsGun)
		{
			IsGun = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.InteractableName)
		{
			InteractableName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.LocalizedInteractableName)
		{
			LocalizedInteractableName = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.HoldDuration)
		{
			HoldDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AutoPrimaryAction)
		{
			AutoPrimaryAction = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PrimaryActionHoldDuration)
		{
			PrimaryActionHoldDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PrimaryActionDurationLooping)
		{
			PrimaryActionDurationLooping = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PrimaryActionDurationTriggerOnStart)
		{
			PrimaryActionDurationTriggerOnStart = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsInteractable)
		{
			IsInteractable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsRotatable)
		{
			IsRotatable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanBePickedUp)
		{
			CanBePickedUp = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowPickupInteractionAnyways)
		{
			ShowPickupInteractionAnyways = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BrieflyShrinkColliderOnThrow)
		{
			BrieflyShrinkColliderOnThrow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RequestAuthorityOnInteraction)
		{
			RequestAuthorityOnInteraction = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.EnsureInteractionOnlyOnce)
		{
			EnsureInteractionOnlyOnce = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CheckForObstructions)
		{
			CheckForObstructions = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowOutline)
		{
			ShowOutline = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OutlineOverrideMeshes)
		{
			OutlineOverrideMeshes = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.OutlineThickness)
		{
			OutlineThickness = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SnapToGroundOnDrop)
		{
			SnapToGroundOnDrop = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SnapGroundCollisionMask)
		{
			SnapGroundCollisionMask = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		if (name == PropertyName.SnapToGroundOffset)
		{
			SnapToGroundOffset = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.IsPersistentObject)
		{
			IsPersistentObject = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsHeavyObject)
		{
			IsHeavyObject = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ThrowPowerMultiplier)
		{
			ThrowPowerMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.UsableWhenDead)
		{
			UsableWhenDead = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IgnoreCollisionOnThrowDuration)
		{
			IgnoreCollisionOnThrowDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HoldingPromptThrow)
		{
			HoldingPromptThrow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HoldingPromptUse)
		{
			HoldingPromptUse = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HoldingButtonPrompts)
		{
			HoldingButtonPrompts = VariantUtils.ConvertToSystemArrayOfGodotObject<ButtonPromptOptions>(in value);
			return true;
		}
		if (name == PropertyName.LookAtButtonPrompt)
		{
			LookAtButtonPrompt = VariantUtils.ConvertTo<ButtonPromptOptions>(in value);
			return true;
		}
		if (name == PropertyName.InteractSound)
		{
			InteractSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.InteractSoundUnitSize)
		{
			InteractSoundUnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PrimaryActionSound)
		{
			PrimaryActionSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.PrimaryActionSoundUnitSize)
		{
			PrimaryActionSoundUnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PickupSound)
		{
			PickupSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.PickupSoundUnitSize)
		{
			PickupSoundUnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DropSound)
		{
			DropSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DropSoundUnitSize)
		{
			DropSoundUnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HasTriggeredInteraction)
		{
			HasTriggeredInteraction = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OutlineColor)
		{
			OutlineColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName._isHighlighted)
		{
			_isHighlighted = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._previousInteractableHolder)
		{
			_previousInteractableHolder = VariantUtils.ConvertTo<InteractableHolderComponent>(in value);
			return true;
		}
		if (name == PropertyName._initialCollisionLayer)
		{
			_initialCollisionLayer = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		if (name == PropertyName._initialCollisionMask)
		{
			_initialCollisionMask = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		if (name == PropertyName._initialGravity)
		{
			_initialGravity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.outlineMaterial)
		{
			outlineMaterial = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentInteractableHolder)
		{
			value = VariantUtils.CreateFrom<InteractableHolderComponent>(CurrentInteractableHolder);
			return true;
		}
		if (name == PropertyName.IsHighlighted)
		{
			value = VariantUtils.CreateFrom<bool>(IsHighlighted);
			return true;
		}
		if (name == PropertyName.IsNetworked)
		{
			value = VariantUtils.CreateFrom(in IsNetworked);
			return true;
		}
		if (name == PropertyName.SocketTransform)
		{
			value = VariantUtils.CreateFrom(in SocketTransform);
			return true;
		}
		if (name == PropertyName.SlotType)
		{
			value = VariantUtils.CreateFrom(in SlotType);
			return true;
		}
		if (name == PropertyName.IsGun)
		{
			value = VariantUtils.CreateFrom(in IsGun);
			return true;
		}
		if (name == PropertyName.InteractableName)
		{
			value = VariantUtils.CreateFrom(in InteractableName);
			return true;
		}
		if (name == PropertyName.LocalizedInteractableName)
		{
			value = VariantUtils.CreateFrom(in LocalizedInteractableName);
			return true;
		}
		if (name == PropertyName.HoldDuration)
		{
			value = VariantUtils.CreateFrom(in HoldDuration);
			return true;
		}
		if (name == PropertyName.AutoPrimaryAction)
		{
			value = VariantUtils.CreateFrom(in AutoPrimaryAction);
			return true;
		}
		if (name == PropertyName.PrimaryActionHoldDuration)
		{
			value = VariantUtils.CreateFrom(in PrimaryActionHoldDuration);
			return true;
		}
		if (name == PropertyName.PrimaryActionDurationLooping)
		{
			value = VariantUtils.CreateFrom(in PrimaryActionDurationLooping);
			return true;
		}
		if (name == PropertyName.PrimaryActionDurationTriggerOnStart)
		{
			value = VariantUtils.CreateFrom(in PrimaryActionDurationTriggerOnStart);
			return true;
		}
		if (name == PropertyName.IsInteractable)
		{
			value = VariantUtils.CreateFrom(in IsInteractable);
			return true;
		}
		if (name == PropertyName.IsRotatable)
		{
			value = VariantUtils.CreateFrom(in IsRotatable);
			return true;
		}
		if (name == PropertyName.CanBePickedUp)
		{
			value = VariantUtils.CreateFrom(in CanBePickedUp);
			return true;
		}
		if (name == PropertyName.ShowPickupInteractionAnyways)
		{
			value = VariantUtils.CreateFrom(in ShowPickupInteractionAnyways);
			return true;
		}
		if (name == PropertyName.BrieflyShrinkColliderOnThrow)
		{
			value = VariantUtils.CreateFrom(in BrieflyShrinkColliderOnThrow);
			return true;
		}
		if (name == PropertyName.RequestAuthorityOnInteraction)
		{
			value = VariantUtils.CreateFrom(in RequestAuthorityOnInteraction);
			return true;
		}
		if (name == PropertyName.EnsureInteractionOnlyOnce)
		{
			value = VariantUtils.CreateFrom(in EnsureInteractionOnlyOnce);
			return true;
		}
		if (name == PropertyName.CheckForObstructions)
		{
			value = VariantUtils.CreateFrom(in CheckForObstructions);
			return true;
		}
		if (name == PropertyName.ShowOutline)
		{
			value = VariantUtils.CreateFrom(in ShowOutline);
			return true;
		}
		if (name == PropertyName.OutlineOverrideMeshes)
		{
			GodotObject[] outlineOverrideMeshes = OutlineOverrideMeshes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(outlineOverrideMeshes);
			return true;
		}
		if (name == PropertyName.OutlineThickness)
		{
			value = VariantUtils.CreateFrom(in OutlineThickness);
			return true;
		}
		if (name == PropertyName.SnapToGroundOnDrop)
		{
			value = VariantUtils.CreateFrom(in SnapToGroundOnDrop);
			return true;
		}
		if (name == PropertyName.SnapGroundCollisionMask)
		{
			value = VariantUtils.CreateFrom(in SnapGroundCollisionMask);
			return true;
		}
		if (name == PropertyName.SnapToGroundOffset)
		{
			value = VariantUtils.CreateFrom(in SnapToGroundOffset);
			return true;
		}
		if (name == PropertyName.IsPersistentObject)
		{
			value = VariantUtils.CreateFrom(in IsPersistentObject);
			return true;
		}
		if (name == PropertyName.IsHeavyObject)
		{
			value = VariantUtils.CreateFrom(in IsHeavyObject);
			return true;
		}
		if (name == PropertyName.ThrowPowerMultiplier)
		{
			value = VariantUtils.CreateFrom(in ThrowPowerMultiplier);
			return true;
		}
		if (name == PropertyName.UsableWhenDead)
		{
			value = VariantUtils.CreateFrom(in UsableWhenDead);
			return true;
		}
		if (name == PropertyName.IgnoreCollisionOnThrowDuration)
		{
			value = VariantUtils.CreateFrom(in IgnoreCollisionOnThrowDuration);
			return true;
		}
		if (name == PropertyName.HoldingPromptThrow)
		{
			value = VariantUtils.CreateFrom(in HoldingPromptThrow);
			return true;
		}
		if (name == PropertyName.HoldingPromptUse)
		{
			value = VariantUtils.CreateFrom(in HoldingPromptUse);
			return true;
		}
		if (name == PropertyName.HoldingButtonPrompts)
		{
			GodotObject[] outlineOverrideMeshes = HoldingButtonPrompts;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(outlineOverrideMeshes);
			return true;
		}
		if (name == PropertyName.LookAtButtonPrompt)
		{
			value = VariantUtils.CreateFrom(in LookAtButtonPrompt);
			return true;
		}
		if (name == PropertyName.InteractSound)
		{
			value = VariantUtils.CreateFrom(in InteractSound);
			return true;
		}
		if (name == PropertyName.InteractSoundUnitSize)
		{
			value = VariantUtils.CreateFrom(in InteractSoundUnitSize);
			return true;
		}
		if (name == PropertyName.PrimaryActionSound)
		{
			value = VariantUtils.CreateFrom(in PrimaryActionSound);
			return true;
		}
		if (name == PropertyName.PrimaryActionSoundUnitSize)
		{
			value = VariantUtils.CreateFrom(in PrimaryActionSoundUnitSize);
			return true;
		}
		if (name == PropertyName.PickupSound)
		{
			value = VariantUtils.CreateFrom(in PickupSound);
			return true;
		}
		if (name == PropertyName.PickupSoundUnitSize)
		{
			value = VariantUtils.CreateFrom(in PickupSoundUnitSize);
			return true;
		}
		if (name == PropertyName.DropSound)
		{
			value = VariantUtils.CreateFrom(in DropSound);
			return true;
		}
		if (name == PropertyName.DropSoundUnitSize)
		{
			value = VariantUtils.CreateFrom(in DropSoundUnitSize);
			return true;
		}
		if (name == PropertyName.HasTriggeredInteraction)
		{
			value = VariantUtils.CreateFrom(in HasTriggeredInteraction);
			return true;
		}
		if (name == PropertyName.OutlineColor)
		{
			value = VariantUtils.CreateFrom(in OutlineColor);
			return true;
		}
		if (name == PropertyName._isHighlighted)
		{
			value = VariantUtils.CreateFrom(in _isHighlighted);
			return true;
		}
		if (name == PropertyName._previousInteractableHolder)
		{
			value = VariantUtils.CreateFrom(in _previousInteractableHolder);
			return true;
		}
		if (name == PropertyName._initialCollisionLayer)
		{
			value = VariantUtils.CreateFrom(in _initialCollisionLayer);
			return true;
		}
		if (name == PropertyName._initialCollisionMask)
		{
			value = VariantUtils.CreateFrom(in _initialCollisionMask);
			return true;
		}
		if (name == PropertyName._initialGravity)
		{
			value = VariantUtils.CreateFrom(in _initialGravity);
			return true;
		}
		if (name == PropertyName.outlineMaterial)
		{
			value = VariantUtils.CreateFrom(in outlineMaterial);
			return true;
		}
		if (name == PropertyName.IgnoreHighlightNodeGroup)
		{
			value = VariantUtils.CreateFrom(in IgnoreHighlightNodeGroup);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsNetworked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SocketTransform, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.SlotType, PropertyHint.Enum, "Default,RightHand,LeftHand", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsGun, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.InteractableName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LocalizedInteractableName, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HoldDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AutoPrimaryAction, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PrimaryActionHoldDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PrimaryActionDurationLooping, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PrimaryActionDurationTriggerOnStart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsInteractable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsRotatable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanBePickedUp, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowPickupInteractionAnyways, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.BrieflyShrinkColliderOnThrow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RequestAuthorityOnInteraction, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnsureInteractionOnlyOnce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CheckForObstructions, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowOutline, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.OutlineOverrideMeshes, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.OutlineThickness, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SnapToGroundOnDrop, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.SnapGroundCollisionMask, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SnapToGroundOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsPersistentObject, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsHeavyObject, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowPowerMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UsableWhenDead, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.IgnoreCollisionOnThrowDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Button Prompts", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HoldingPromptThrow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HoldingPromptUse, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.HoldingButtonPrompts, PropertyHint.TypeString, "24/17:ButtonPromptOptions", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LookAtButtonPrompt, PropertyHint.ResourceType, "ButtonPromptOptions", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Audio", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InteractSoundUnitSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PrimaryActionSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PrimaryActionSoundUnitSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PickupSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PickupSoundUnitSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DropSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DropSoundUnitSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasTriggeredInteraction, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentInteractableHolder, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, PropertyName.OutlineColor, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isHighlighted, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._previousInteractableHolder, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._initialCollisionLayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._initialCollisionMask, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._initialGravity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.outlineMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName.IgnoreHighlightNodeGroup, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsHighlighted, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsHighlighted, Variant.From<bool>(IsHighlighted));
		info.AddProperty(PropertyName.IsNetworked, Variant.From(in IsNetworked));
		info.AddProperty(PropertyName.SocketTransform, Variant.From(in SocketTransform));
		info.AddProperty(PropertyName.SlotType, Variant.From(in SlotType));
		info.AddProperty(PropertyName.IsGun, Variant.From(in IsGun));
		info.AddProperty(PropertyName.InteractableName, Variant.From(in InteractableName));
		info.AddProperty(PropertyName.LocalizedInteractableName, Variant.From(in LocalizedInteractableName));
		info.AddProperty(PropertyName.HoldDuration, Variant.From(in HoldDuration));
		info.AddProperty(PropertyName.AutoPrimaryAction, Variant.From(in AutoPrimaryAction));
		info.AddProperty(PropertyName.PrimaryActionHoldDuration, Variant.From(in PrimaryActionHoldDuration));
		info.AddProperty(PropertyName.PrimaryActionDurationLooping, Variant.From(in PrimaryActionDurationLooping));
		info.AddProperty(PropertyName.PrimaryActionDurationTriggerOnStart, Variant.From(in PrimaryActionDurationTriggerOnStart));
		info.AddProperty(PropertyName.IsInteractable, Variant.From(in IsInteractable));
		info.AddProperty(PropertyName.IsRotatable, Variant.From(in IsRotatable));
		info.AddProperty(PropertyName.CanBePickedUp, Variant.From(in CanBePickedUp));
		info.AddProperty(PropertyName.ShowPickupInteractionAnyways, Variant.From(in ShowPickupInteractionAnyways));
		info.AddProperty(PropertyName.BrieflyShrinkColliderOnThrow, Variant.From(in BrieflyShrinkColliderOnThrow));
		info.AddProperty(PropertyName.RequestAuthorityOnInteraction, Variant.From(in RequestAuthorityOnInteraction));
		info.AddProperty(PropertyName.EnsureInteractionOnlyOnce, Variant.From(in EnsureInteractionOnlyOnce));
		info.AddProperty(PropertyName.CheckForObstructions, Variant.From(in CheckForObstructions));
		info.AddProperty(PropertyName.ShowOutline, Variant.From(in ShowOutline));
		StringName outlineOverrideMeshes = PropertyName.OutlineOverrideMeshes;
		GodotObject[] outlineOverrideMeshes2 = OutlineOverrideMeshes;
		info.AddProperty(outlineOverrideMeshes, Variant.CreateFrom(outlineOverrideMeshes2));
		info.AddProperty(PropertyName.OutlineThickness, Variant.From(in OutlineThickness));
		info.AddProperty(PropertyName.SnapToGroundOnDrop, Variant.From(in SnapToGroundOnDrop));
		info.AddProperty(PropertyName.SnapGroundCollisionMask, Variant.From(in SnapGroundCollisionMask));
		info.AddProperty(PropertyName.SnapToGroundOffset, Variant.From(in SnapToGroundOffset));
		info.AddProperty(PropertyName.IsPersistentObject, Variant.From(in IsPersistentObject));
		info.AddProperty(PropertyName.IsHeavyObject, Variant.From(in IsHeavyObject));
		info.AddProperty(PropertyName.ThrowPowerMultiplier, Variant.From(in ThrowPowerMultiplier));
		info.AddProperty(PropertyName.UsableWhenDead, Variant.From(in UsableWhenDead));
		info.AddProperty(PropertyName.IgnoreCollisionOnThrowDuration, Variant.From(in IgnoreCollisionOnThrowDuration));
		info.AddProperty(PropertyName.HoldingPromptThrow, Variant.From(in HoldingPromptThrow));
		info.AddProperty(PropertyName.HoldingPromptUse, Variant.From(in HoldingPromptUse));
		StringName holdingButtonPrompts = PropertyName.HoldingButtonPrompts;
		outlineOverrideMeshes2 = HoldingButtonPrompts;
		info.AddProperty(holdingButtonPrompts, Variant.CreateFrom(outlineOverrideMeshes2));
		info.AddProperty(PropertyName.LookAtButtonPrompt, Variant.From(in LookAtButtonPrompt));
		info.AddProperty(PropertyName.InteractSound, Variant.From(in InteractSound));
		info.AddProperty(PropertyName.InteractSoundUnitSize, Variant.From(in InteractSoundUnitSize));
		info.AddProperty(PropertyName.PrimaryActionSound, Variant.From(in PrimaryActionSound));
		info.AddProperty(PropertyName.PrimaryActionSoundUnitSize, Variant.From(in PrimaryActionSoundUnitSize));
		info.AddProperty(PropertyName.PickupSound, Variant.From(in PickupSound));
		info.AddProperty(PropertyName.PickupSoundUnitSize, Variant.From(in PickupSoundUnitSize));
		info.AddProperty(PropertyName.DropSound, Variant.From(in DropSound));
		info.AddProperty(PropertyName.DropSoundUnitSize, Variant.From(in DropSoundUnitSize));
		info.AddProperty(PropertyName.HasTriggeredInteraction, Variant.From(in HasTriggeredInteraction));
		info.AddProperty(PropertyName.OutlineColor, Variant.From(in OutlineColor));
		info.AddProperty(PropertyName._isHighlighted, Variant.From(in _isHighlighted));
		info.AddProperty(PropertyName._previousInteractableHolder, Variant.From(in _previousInteractableHolder));
		info.AddProperty(PropertyName._initialCollisionLayer, Variant.From(in _initialCollisionLayer));
		info.AddProperty(PropertyName._initialCollisionMask, Variant.From(in _initialCollisionMask));
		info.AddProperty(PropertyName._initialGravity, Variant.From(in _initialGravity));
		info.AddProperty(PropertyName.outlineMaterial, Variant.From(in outlineMaterial));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsHighlighted, out var value))
		{
			IsHighlighted = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsNetworked, out var value2))
		{
			IsNetworked = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SocketTransform, out var value3))
		{
			SocketTransform = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.SlotType, out var value4))
		{
			SlotType = value4.As<InteractableSlotType>();
		}
		if (info.TryGetProperty(PropertyName.IsGun, out var value5))
		{
			IsGun = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.InteractableName, out var value6))
		{
			InteractableName = value6.As<string>();
		}
		if (info.TryGetProperty(PropertyName.LocalizedInteractableName, out var value7))
		{
			LocalizedInteractableName = value7.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.HoldDuration, out var value8))
		{
			HoldDuration = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AutoPrimaryAction, out var value9))
		{
			AutoPrimaryAction = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PrimaryActionHoldDuration, out var value10))
		{
			PrimaryActionHoldDuration = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PrimaryActionDurationLooping, out var value11))
		{
			PrimaryActionDurationLooping = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PrimaryActionDurationTriggerOnStart, out var value12))
		{
			PrimaryActionDurationTriggerOnStart = value12.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsInteractable, out var value13))
		{
			IsInteractable = value13.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsRotatable, out var value14))
		{
			IsRotatable = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanBePickedUp, out var value15))
		{
			CanBePickedUp = value15.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowPickupInteractionAnyways, out var value16))
		{
			ShowPickupInteractionAnyways = value16.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BrieflyShrinkColliderOnThrow, out var value17))
		{
			BrieflyShrinkColliderOnThrow = value17.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RequestAuthorityOnInteraction, out var value18))
		{
			RequestAuthorityOnInteraction = value18.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.EnsureInteractionOnlyOnce, out var value19))
		{
			EnsureInteractionOnlyOnce = value19.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CheckForObstructions, out var value20))
		{
			CheckForObstructions = value20.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowOutline, out var value21))
		{
			ShowOutline = value21.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OutlineOverrideMeshes, out var value22))
		{
			OutlineOverrideMeshes = value22.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.OutlineThickness, out var value23))
		{
			OutlineThickness = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SnapToGroundOnDrop, out var value24))
		{
			SnapToGroundOnDrop = value24.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SnapGroundCollisionMask, out var value25))
		{
			SnapGroundCollisionMask = value25.As<uint>();
		}
		if (info.TryGetProperty(PropertyName.SnapToGroundOffset, out var value26))
		{
			SnapToGroundOffset = value26.As<float>();
		}
		if (info.TryGetProperty(PropertyName.IsPersistentObject, out var value27))
		{
			IsPersistentObject = value27.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsHeavyObject, out var value28))
		{
			IsHeavyObject = value28.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ThrowPowerMultiplier, out var value29))
		{
			ThrowPowerMultiplier = value29.As<float>();
		}
		if (info.TryGetProperty(PropertyName.UsableWhenDead, out var value30))
		{
			UsableWhenDead = value30.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IgnoreCollisionOnThrowDuration, out var value31))
		{
			IgnoreCollisionOnThrowDuration = value31.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HoldingPromptThrow, out var value32))
		{
			HoldingPromptThrow = value32.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HoldingPromptUse, out var value33))
		{
			HoldingPromptUse = value33.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HoldingButtonPrompts, out var value34))
		{
			HoldingButtonPrompts = value34.AsGodotObjectArray<ButtonPromptOptions>();
		}
		if (info.TryGetProperty(PropertyName.LookAtButtonPrompt, out var value35))
		{
			LookAtButtonPrompt = value35.As<ButtonPromptOptions>();
		}
		if (info.TryGetProperty(PropertyName.InteractSound, out var value36))
		{
			InteractSound = value36.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.InteractSoundUnitSize, out var value37))
		{
			InteractSoundUnitSize = value37.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PrimaryActionSound, out var value38))
		{
			PrimaryActionSound = value38.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.PrimaryActionSoundUnitSize, out var value39))
		{
			PrimaryActionSoundUnitSize = value39.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PickupSound, out var value40))
		{
			PickupSound = value40.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.PickupSoundUnitSize, out var value41))
		{
			PickupSoundUnitSize = value41.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DropSound, out var value42))
		{
			DropSound = value42.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DropSoundUnitSize, out var value43))
		{
			DropSoundUnitSize = value43.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HasTriggeredInteraction, out var value44))
		{
			HasTriggeredInteraction = value44.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OutlineColor, out var value45))
		{
			OutlineColor = value45.As<Color>();
		}
		if (info.TryGetProperty(PropertyName._isHighlighted, out var value46))
		{
			_isHighlighted = value46.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._previousInteractableHolder, out var value47))
		{
			_previousInteractableHolder = value47.As<InteractableHolderComponent>();
		}
		if (info.TryGetProperty(PropertyName._initialCollisionLayer, out var value48))
		{
			_initialCollisionLayer = value48.As<uint>();
		}
		if (info.TryGetProperty(PropertyName._initialCollisionMask, out var value49))
		{
			_initialCollisionMask = value49.As<uint>();
		}
		if (info.TryGetProperty(PropertyName._initialGravity, out var value50))
		{
			_initialGravity = value50.As<float>();
		}
		if (info.TryGetProperty(PropertyName.outlineMaterial, out var value51))
		{
			outlineMaterial = value51.As<StandardMaterial3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableComponent;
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
