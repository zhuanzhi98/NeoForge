using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/InteractableHolderComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableHolderComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OverrideCurrentlyHeldInteractable = "OverrideCurrentlyHeldInteractable";

		public static readonly StringName DropCurrentlyHeldInteractable = "DropCurrentlyHeldInteractable";

		public static readonly StringName PickupInteractable = "PickupInteractable";

		public static readonly StringName InternalDropInteractable = "InternalDropInteractable";

		public static readonly StringName InternalPickupInteractable = "InternalPickupInteractable";

		public static readonly StringName GetHoldTransformForSlotType = "GetHoldTransformForSlotType";

		public static readonly StringName CreateColliderCopyAndTracker = "CreateColliderCopyAndTracker";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName CurrentlyHeldInteractable = "CurrentlyHeldInteractable";

		public static readonly StringName IsHoldingItem = "IsHoldingItem";

		public static readonly StringName HoldTransform = "HoldTransform";

		public static readonly StringName InteractableSlot_RightHand = "InteractableSlot_RightHand";

		public static readonly StringName InteractableSlot_LeftHand = "InteractableSlot_LeftHand";

		public static readonly StringName SnapToTransform = "SnapToTransform";

		public static readonly StringName HasCollisionForHoldingObjects = "HasCollisionForHoldingObjects";

		public static readonly StringName ThrowItemSound = "ThrowItemSound";

		public static readonly StringName _previousHeldInteractable = "_previousHeldInteractable";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D HoldTransform;

	[Export(PropertyHint.None, "")]
	public NodePath InteractableSlot_RightHand;

	[Export(PropertyHint.None, "")]
	public NodePath InteractableSlot_LeftHand;

	[Export(PropertyHint.None, "")]
	public bool SnapToTransform = true;

	[Export(PropertyHint.None, "")]
	public bool HasCollisionForHoldingObjects = true;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowItemSound;

	public Action<InteractableHolderComponent, InteractableComponent, InteractableComponent> OnHeldInteractableChanged;

	public Action<InteractableHolderComponent, InteractableComponent> OnDroppedInteractable;

	public Action<InteractableHolderComponent, InteractableComponent> OnBeforePickupInteractable;

	private static readonly StringName IgnoreInteractCollisionName = new StringName("ignore_interact_collision");

	private NetworkVarNode<InteractableComponent> _currentlyHeldInteractable = new NetworkVarNode<InteractableComponent>();

	private InteractableComponent _previousHeldInteractable;

	private IEntity __internalEntity;

	public InteractableComponent CurrentlyHeldInteractable => (InteractableComponent)_currentlyHeldInteractable.Value;

	public bool IsHoldingItem => CurrentlyHeldInteractable.IsValid();

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentlyHeldInteractable);
		_currentlyHeldInteractable.OnValueChanged += delegate(InteractableComponent interactable)
		{
			InteractableComponent previousHeldInteractable = _previousHeldInteractable;
			_previousHeldInteractable = interactable;
			OnHeldInteractableChanged?.Invoke(this, previousHeldInteractable, interactable);
		};
	}

	public void OverrideCurrentlyHeldInteractable(InteractableComponent interactableComponent)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (CurrentlyHeldInteractable.IsValid())
			{
				CurrentlyHeldInteractable.TriggerOnDisabled(this);
			}
			_currentlyHeldInteractable.ReferenceNetworkComponent = (interactableComponent.IsValid() ? interactableComponent.Entity.NetworkComponent : null);
			_currentlyHeldInteractable.Value = interactableComponent;
			if (interactableComponent.IsValid())
			{
				CurrentlyHeldInteractable.TriggerOnEnabled(this);
			}
		}
	}

	public void DropCurrentlyHeldInteractable(float throwPower = 0f)
	{
		InteractableComponent interactable = CurrentlyHeldInteractable;
		if (!interactable.IsValid() || !interactable.Entity.NetworkComponent.HasAuthority() || !interactable.IsValid())
		{
			return;
		}
		interactable.SetCurrentInteractableHolder(null, throwPower);
		IEntity entity = interactable.Entity;
		RigidBody3D rBody = entity as RigidBody3D;
		if (rBody == null)
		{
			return;
		}
		RigidBody3D entity2 = GetEntity<RigidBody3D>();
		rBody.LinearVelocity = entity2.LinearVelocity;
		if (!(throwPower > 0f))
		{
			return;
		}
		Node3D holdTransform = HoldTransform;
		ThrowItemSound.Play(holdTransform.GlobalPosition);
		Vector3 impulse = holdTransform.GlobalTransform.Basis.Z * throwPower * rBody.Mass;
		rBody.ApplyCentralImpulseSafe(impulse);
		if (holdTransform.GlobalPosition.IsFinite())
		{
			rBody.GlobalPosition = holdTransform.GlobalPosition;
		}
		rBody.ResetPhysicsInterpolation();
		rBody.LookAtSafe(holdTransform.GlobalPosition - holdTransform.GlobalTransform.Basis.Z, Vector3.Up);
		if (rBody is RigidBody3DEntity rigidBody3DEntity)
		{
			rigidBody3DEntity.IgnoreNextIntegrateForces = true;
		}
		rBody.AddCollisionExceptionWith(GetEntity<Node3D>());
		WaitJob.Create(delegate
		{
			if (rBody.IsValid() && this.IsValid())
			{
				rBody.RemoveCollisionExceptionWith(GetEntity<Node3D>());
			}
		}, interactable.IgnoreCollisionOnThrowDuration);
		if (interactable.BrieflyShrinkColliderOnThrow)
		{
			List<(CollisionShape3D, Vector3)> shapesShrunk = new List<(CollisionShape3D, Vector3)>();
			Helper.IterateChildrenRecursively(interactable.GetEntity<Node3D>(), (Node node) => false, delegate(CollisionShape3D node)
			{
				shapesShrunk.Add((node, node.Scale));
				node.Scale = Vector3.One * 0.1f;
			});
			WaitJob.Create(delegate
			{
				if (interactable.IsValid())
				{
					foreach (var (collisionShape3D, scale) in shapesShrunk)
					{
						if (collisionShape3D.IsValid())
						{
							collisionShape3D.Scale = scale;
						}
					}
				}
			}, 0.5);
		}
		Entity.PlayerAnimationComponent.PlayThrowItem();
	}

	public void PickupInteractable(InteractableComponent interactable)
	{
		if (interactable.Entity.NetworkComponent.HasAuthority())
		{
			interactable.SetCurrentInteractableHolder(this);
		}
	}

	public void InternalDropInteractable(InteractableComponent interactable)
	{
		if (!interactable.IsValid())
		{
			return;
		}
		if (interactable.Entity.NetworkTransformComponent.IsValid())
		{
			interactable.Entity.NetworkTransformComponent.Enabled = true;
		}
		interactable.SetCollisionEnabled(enabled: true);
		LevelManager.GetActiveWorldRoot(out var worldRoot);
		Node node = worldRoot;
		if (interactable.IsPersistentObject)
		{
			node = LevelManager.Instance.PersistentWorldRoot;
		}
		if (!node.IsValid())
		{
			node = Game.RootNode;
		}
		Node3D entity = interactable.GetEntity<Node3D>();
		entity.Reparent(node);
		if (HoldTransform.GlobalPosition.IsFinite())
		{
			entity.GlobalPosition = HoldTransform.GlobalPosition;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (_currentlyHeldInteractable.Value == interactable)
			{
				_currentlyHeldInteractable.ReferenceNetworkComponent = null;
				_currentlyHeldInteractable.Value = null;
			}
			else
			{
				OnDroppedInteractable?.Invoke(this, interactable);
			}
		}
	}

	public void InternalPickupInteractable(InteractableComponent interactable)
	{
		if (interactable.IsValid())
		{
			OnBeforePickupInteractable?.Invoke(this, interactable);
		}
		interactable.SetCollisionEnabled(enabled: false);
		if (!interactable.IsValid())
		{
			return;
		}
		if (interactable.Entity.NetworkTransformComponent.IsValid())
		{
			interactable.Entity.NetworkTransformComponent.Enabled = false;
		}
		Node3D entity = interactable.GetEntity<Node3D>();
		Node3D holdTransformForSlotType = GetHoldTransformForSlotType(interactable.SlotType);
		entity.Reparent(holdTransformForSlotType);
		if (SnapToTransform)
		{
			if (interactable.SocketTransform.IsValid())
			{
				Transform3D transform3D = entity.GlobalTransform.AffineInverse() * interactable.SocketTransform.GlobalTransform;
				Transform3D globalTransform = holdTransformForSlotType.GlobalTransform * transform3D.AffineInverse();
				if (globalTransform.IsFinite())
				{
					entity.GlobalTransform = globalTransform;
				}
			}
			else
			{
				entity.Position = Vector3.Zero;
				entity.Rotation = Vector3.Zero;
			}
		}
		List<InteractableColliderTrackingComponent> colliderTrackers = new List<InteractableColliderTrackingComponent>();
		List<InteractableColliderTrackingComponent> allTrackers = new List<InteractableColliderTrackingComponent>();
		Node3D root = Helper.GetParentOfType<Node3D>(this);
		Helper.IterateChildrenRecursively(entity, (Node node) => !(node is CollisionObject3D), delegate(CollisionShape3D shape)
		{
			InteractableColliderTrackingComponent item = CreateColliderCopyAndTracker(interactable, shape, root);
			colliderTrackers.Add(item);
			allTrackers.Add(item);
		});
		Helper.IterateParentsRecursively(entity.GetParent(), (Node node) => true, delegate(Node node)
		{
			InteractableComponent childOfType = Helper.GetChildOfType<InteractableComponent>(node);
			if (childOfType.IsValid() && childOfType.CurrentInteractableHolder.IsValid())
			{
				PhysicsBody3D parentOfType = Helper.GetParentOfType<PhysicsBody3D>(childOfType.CurrentInteractableHolder);
				foreach (InteractableColliderTrackingComponent item2 in colliderTrackers)
				{
					InteractableColliderTrackingComponent item = CreateColliderCopyAndTracker(childOfType, item2.ShapeCopy, parentOfType);
					allTrackers.Add(item);
				}
			}
		});
		foreach (InteractableColliderTrackingComponent item3 in allTrackers)
		{
			item3.ShapeCopy.Disabled = !HasCollisionForHoldingObjects;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentlyHeldInteractable.ReferenceNetworkComponent = interactable.Entity.NetworkComponent;
			_currentlyHeldInteractable.Value = interactable;
		}
	}

	public Node3D GetHoldTransformForSlotType(InteractableSlotType slotType)
	{
		if (slotType == InteractableSlotType.LeftHand && InteractableSlot_LeftHand != null)
		{
			Node3D node = GetNode<Node3D>(InteractableSlot_LeftHand);
			if (node.IsValid())
			{
				return node;
			}
		}
		if (slotType == InteractableSlotType.RightHand && InteractableSlot_RightHand != null)
		{
			Node3D node2 = GetNode<Node3D>(InteractableSlot_RightHand);
			if (node2.IsValid())
			{
				return node2;
			}
		}
		return HoldTransform;
	}

	private InteractableColliderTrackingComponent CreateColliderCopyAndTracker(InteractableComponent interactable, CollisionShape3D shape, Node3D root)
	{
		CollisionShape3D collisionShape3D = (CollisionShape3D)shape.Duplicate();
		root.AddChild(collisionShape3D, forceReadableName: false, InternalMode.Disabled);
		if (shape.GlobalTransform.IsFinite())
		{
			collisionShape3D.GlobalTransform = shape.GlobalTransform;
		}
		collisionShape3D.AddToGroup(IgnoreInteractCollisionName);
		InteractableColliderTrackingComponent childOfType = Helper.GetChildOfType(shape.GetParent(), (InteractableColliderTrackingComponent tracker) => tracker.ShapeCopy == shape);
		InteractableColliderTrackingComponent interactableColliderTrackingComponent = new InteractableColliderTrackingComponent
		{
			OriginalShape = shape,
			OriginalInteractable = interactable,
			ShapeCopy = collisionShape3D,
			CurrentInteractable = interactable
		};
		if (childOfType.IsValid())
		{
			interactableColliderTrackingComponent.OriginalShape = childOfType.OriginalShape;
			interactableColliderTrackingComponent.OriginalInteractable = childOfType.OriginalInteractable;
		}
		interactableColliderTrackingComponent.SimulatedParentNode = interactableColliderTrackingComponent.OriginalShape.GetParent() as Node3D;
		interactableColliderTrackingComponent.SimulatedLocalTransform = interactableColliderTrackingComponent.SimulatedParentNode.GlobalTransform.AffineInverse() * shape.GlobalTransform;
		interactableColliderTrackingComponent.SetupDropCallback();
		root.AddChild(interactableColliderTrackingComponent, forceReadableName: false, InternalMode.Disabled);
		return interactableColliderTrackingComponent;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OverrideCurrentlyHeldInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactableComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.DropCurrentlyHeldInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "throwPower", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PickupInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.InternalDropInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.InternalPickupInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetHoldTransformForSlotType, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slotType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateColliderCopyAndTracker, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "shape", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CollisionShape3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.OverrideCurrentlyHeldInteractable && args.Count == 1)
		{
			OverrideCurrentlyHeldInteractable(VariantUtils.ConvertTo<InteractableComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DropCurrentlyHeldInteractable && args.Count == 1)
		{
			DropCurrentlyHeldInteractable(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PickupInteractable && args.Count == 1)
		{
			PickupInteractable(VariantUtils.ConvertTo<InteractableComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalDropInteractable && args.Count == 1)
		{
			InternalDropInteractable(VariantUtils.ConvertTo<InteractableComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalPickupInteractable && args.Count == 1)
		{
			InternalPickupInteractable(VariantUtils.ConvertTo<InteractableComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetHoldTransformForSlotType && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Node3D>(GetHoldTransformForSlotType(VariantUtils.ConvertTo<InteractableSlotType>(in args[0])));
			return true;
		}
		if (method == MethodName.CreateColliderCopyAndTracker && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<InteractableColliderTrackingComponent>(CreateColliderCopyAndTracker(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<CollisionShape3D>(in args[1]), VariantUtils.ConvertTo<Node3D>(in args[2])));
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
		if (method == MethodName.OverrideCurrentlyHeldInteractable)
		{
			return true;
		}
		if (method == MethodName.DropCurrentlyHeldInteractable)
		{
			return true;
		}
		if (method == MethodName.PickupInteractable)
		{
			return true;
		}
		if (method == MethodName.InternalDropInteractable)
		{
			return true;
		}
		if (method == MethodName.InternalPickupInteractable)
		{
			return true;
		}
		if (method == MethodName.GetHoldTransformForSlotType)
		{
			return true;
		}
		if (method == MethodName.CreateColliderCopyAndTracker)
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
		if (name == PropertyName.HoldTransform)
		{
			HoldTransform = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.InteractableSlot_RightHand)
		{
			InteractableSlot_RightHand = VariantUtils.ConvertTo<NodePath>(in value);
			return true;
		}
		if (name == PropertyName.InteractableSlot_LeftHand)
		{
			InteractableSlot_LeftHand = VariantUtils.ConvertTo<NodePath>(in value);
			return true;
		}
		if (name == PropertyName.SnapToTransform)
		{
			SnapToTransform = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HasCollisionForHoldingObjects)
		{
			HasCollisionForHoldingObjects = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ThrowItemSound)
		{
			ThrowItemSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._previousHeldInteractable)
		{
			_previousHeldInteractable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentlyHeldInteractable)
		{
			value = VariantUtils.CreateFrom<InteractableComponent>(CurrentlyHeldInteractable);
			return true;
		}
		if (name == PropertyName.IsHoldingItem)
		{
			value = VariantUtils.CreateFrom<bool>(IsHoldingItem);
			return true;
		}
		if (name == PropertyName.HoldTransform)
		{
			value = VariantUtils.CreateFrom(in HoldTransform);
			return true;
		}
		if (name == PropertyName.InteractableSlot_RightHand)
		{
			value = VariantUtils.CreateFrom(in InteractableSlot_RightHand);
			return true;
		}
		if (name == PropertyName.InteractableSlot_LeftHand)
		{
			value = VariantUtils.CreateFrom(in InteractableSlot_LeftHand);
			return true;
		}
		if (name == PropertyName.SnapToTransform)
		{
			value = VariantUtils.CreateFrom(in SnapToTransform);
			return true;
		}
		if (name == PropertyName.HasCollisionForHoldingObjects)
		{
			value = VariantUtils.CreateFrom(in HasCollisionForHoldingObjects);
			return true;
		}
		if (name == PropertyName.ThrowItemSound)
		{
			value = VariantUtils.CreateFrom(in ThrowItemSound);
			return true;
		}
		if (name == PropertyName._previousHeldInteractable)
		{
			value = VariantUtils.CreateFrom(in _previousHeldInteractable);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HoldTransform, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.NodePath, PropertyName.InteractableSlot_RightHand, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.NodePath, PropertyName.InteractableSlot_LeftHand, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SnapToTransform, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasCollisionForHoldingObjects, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowItemSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentlyHeldInteractable, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsHoldingItem, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._previousHeldInteractable, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HoldTransform, Variant.From(in HoldTransform));
		info.AddProperty(PropertyName.InteractableSlot_RightHand, Variant.From(in InteractableSlot_RightHand));
		info.AddProperty(PropertyName.InteractableSlot_LeftHand, Variant.From(in InteractableSlot_LeftHand));
		info.AddProperty(PropertyName.SnapToTransform, Variant.From(in SnapToTransform));
		info.AddProperty(PropertyName.HasCollisionForHoldingObjects, Variant.From(in HasCollisionForHoldingObjects));
		info.AddProperty(PropertyName.ThrowItemSound, Variant.From(in ThrowItemSound));
		info.AddProperty(PropertyName._previousHeldInteractable, Variant.From(in _previousHeldInteractable));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HoldTransform, out var value))
		{
			HoldTransform = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.InteractableSlot_RightHand, out var value2))
		{
			InteractableSlot_RightHand = value2.As<NodePath>();
		}
		if (info.TryGetProperty(PropertyName.InteractableSlot_LeftHand, out var value3))
		{
			InteractableSlot_LeftHand = value3.As<NodePath>();
		}
		if (info.TryGetProperty(PropertyName.SnapToTransform, out var value4))
		{
			SnapToTransform = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HasCollisionForHoldingObjects, out var value5))
		{
			HasCollisionForHoldingObjects = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ThrowItemSound, out var value6))
		{
			ThrowItemSound = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._previousHeldInteractable, out var value7))
		{
			_previousHeldInteractable = value7.As<InteractableComponent>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableHolderComponent;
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
