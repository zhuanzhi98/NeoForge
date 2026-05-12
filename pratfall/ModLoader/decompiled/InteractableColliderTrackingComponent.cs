using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/InteractableColliderTrackingComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableColliderTrackingComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName SetupDropCallback = "SetupDropCallback";

		public static readonly StringName OnDroppedInteractable = "OnDroppedInteractable";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName OriginalShape = "OriginalShape";

		public static readonly StringName ShapeCopy = "ShapeCopy";

		public static readonly StringName OriginalInteractable = "OriginalInteractable";

		public static readonly StringName CurrentInteractable = "CurrentInteractable";

		public static readonly StringName SimulatedParentNode = "SimulatedParentNode";

		public static readonly StringName SimulatedLocalTransform = "SimulatedLocalTransform";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public CollisionShape3D OriginalShape;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D ShapeCopy;

	[Export(PropertyHint.None, "")]
	public InteractableComponent OriginalInteractable;

	[Export(PropertyHint.None, "")]
	public InteractableComponent CurrentInteractable;

	[Export(PropertyHint.None, "")]
	public Node3D SimulatedParentNode;

	[Export(PropertyHint.None, "")]
	public Transform3D SimulatedLocalTransform;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void SetupDropCallback()
	{
		InteractableComponent originalInteractable = OriginalInteractable;
		originalInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(originalInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
		InteractableComponent currentInteractable = CurrentInteractable;
		currentInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(currentInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
	}

	private void OnDroppedInteractable(InteractableComponent interactable, InteractableHolderComponent interactableHolder, bool wasThrown)
	{
		InteractableComponent currentInteractable = CurrentInteractable;
		currentInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(currentInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
		InteractableComponent originalInteractable = OriginalInteractable;
		originalInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(originalInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
		ShapeCopy.QueueFree();
		QueueFree();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (SimulatedParentNode.IsValid())
		{
			Transform3D globalTransform = SimulatedParentNode.GlobalTransform * SimulatedLocalTransform;
			if (globalTransform.IsFinite())
			{
				ShapeCopy.GlobalTransform = globalTransform;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.SetupDropCallback, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDroppedInteractable, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "interactableHolder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "wasThrown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SetupDropCallback && args.Count == 0)
		{
			SetupDropCallback();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDroppedInteractable && args.Count == 3)
		{
			OnDroppedInteractable(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.SetupDropCallback)
		{
			return true;
		}
		if (method == MethodName.OnDroppedInteractable)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.OriginalShape)
		{
			OriginalShape = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.ShapeCopy)
		{
			ShapeCopy = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.OriginalInteractable)
		{
			OriginalInteractable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.CurrentInteractable)
		{
			CurrentInteractable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.SimulatedParentNode)
		{
			SimulatedParentNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.SimulatedLocalTransform)
		{
			SimulatedLocalTransform = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.OriginalShape)
		{
			value = VariantUtils.CreateFrom(in OriginalShape);
			return true;
		}
		if (name == PropertyName.ShapeCopy)
		{
			value = VariantUtils.CreateFrom(in ShapeCopy);
			return true;
		}
		if (name == PropertyName.OriginalInteractable)
		{
			value = VariantUtils.CreateFrom(in OriginalInteractable);
			return true;
		}
		if (name == PropertyName.CurrentInteractable)
		{
			value = VariantUtils.CreateFrom(in CurrentInteractable);
			return true;
		}
		if (name == PropertyName.SimulatedParentNode)
		{
			value = VariantUtils.CreateFrom(in SimulatedParentNode);
			return true;
		}
		if (name == PropertyName.SimulatedLocalTransform)
		{
			value = VariantUtils.CreateFrom(in SimulatedLocalTransform);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.OriginalShape, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShapeCopy, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OriginalInteractable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentInteractable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SimulatedParentNode, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Transform3D, PropertyName.SimulatedLocalTransform, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OriginalShape, Variant.From(in OriginalShape));
		info.AddProperty(PropertyName.ShapeCopy, Variant.From(in ShapeCopy));
		info.AddProperty(PropertyName.OriginalInteractable, Variant.From(in OriginalInteractable));
		info.AddProperty(PropertyName.CurrentInteractable, Variant.From(in CurrentInteractable));
		info.AddProperty(PropertyName.SimulatedParentNode, Variant.From(in SimulatedParentNode));
		info.AddProperty(PropertyName.SimulatedLocalTransform, Variant.From(in SimulatedLocalTransform));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OriginalShape, out var value))
		{
			OriginalShape = value.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.ShapeCopy, out var value2))
		{
			ShapeCopy = value2.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.OriginalInteractable, out var value3))
		{
			OriginalInteractable = value3.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.CurrentInteractable, out var value4))
		{
			CurrentInteractable = value4.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.SimulatedParentNode, out var value5))
		{
			SimulatedParentNode = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.SimulatedLocalTransform, out var value6))
		{
			SimulatedLocalTransform = value6.As<Transform3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableColliderTrackingComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
