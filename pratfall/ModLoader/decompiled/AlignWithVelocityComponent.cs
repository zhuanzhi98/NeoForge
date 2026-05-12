using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/AlignWithVelocityComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class AlignWithVelocityComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnDropped = "OnDropped";

		public static readonly StringName OnPickup = "OnPickup";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName StopAligningOnContact = "StopAligningOnContact";

		public static readonly StringName RotateAfterAlign = "RotateAfterAlign";

		public static readonly StringName RotationSpeed = "RotationSpeed";

		public static readonly StringName _align = "_align";

		public static readonly StringName _rotationValue = "_rotationValue";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public bool StopAligningOnContact = true;

	[Export(PropertyHint.None, "")]
	public bool RotateAfterAlign;

	[Export(PropertyHint.None, "")]
	public float RotationSpeed = 360f;

	private bool _align;

	private float _rotationValue;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
		InteractableComponent interactableComponent2 = InteractableComponent;
		interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickup));
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
		InteractableComponent interactableComponent2 = InteractableComponent;
		interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Remove(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickup));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (StopAligningOnContact)
		{
			_align = false;
		}
	}

	private void OnDropped(InteractableComponent interactable, InteractableHolderComponent holder, bool wasThrown)
	{
		if (wasThrown)
		{
			_align = true;
		}
	}

	private void OnPickup(InteractableComponent interactable, InteractableHolderComponent holder)
	{
		_align = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_align)
		{
			return;
		}
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (entity.LinearVelocity.Length() > 0.01f)
		{
			entity.LookAtSafe(entity.GlobalPosition - entity.LinearVelocity.Normalized(), Vector3.Up);
		}
		if (RotateAfterAlign)
		{
			_rotationValue += (float)((double)RotationSpeed * delta);
			if (!entity.LinearVelocity.IsZeroApprox())
			{
				entity.GlobalRotate(entity.LinearVelocity.Normalized(), Mathf.DegToRad(_rotationValue));
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDropped, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "wasThrown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnPickup, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnDropped && args.Count == 3)
		{
			OnDropped(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPickup && args.Count == 2)
		{
			OnPickup(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnDropped)
		{
			return true;
		}
		if (method == MethodName.OnPickup)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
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
		if (name == PropertyName.InteractableComponent)
		{
			InteractableComponent = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.StopAligningOnContact)
		{
			StopAligningOnContact = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RotateAfterAlign)
		{
			RotateAfterAlign = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RotationSpeed)
		{
			RotationSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._align)
		{
			_align = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._rotationValue)
		{
			_rotationValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.InteractableComponent)
		{
			value = VariantUtils.CreateFrom(in InteractableComponent);
			return true;
		}
		if (name == PropertyName.StopAligningOnContact)
		{
			value = VariantUtils.CreateFrom(in StopAligningOnContact);
			return true;
		}
		if (name == PropertyName.RotateAfterAlign)
		{
			value = VariantUtils.CreateFrom(in RotateAfterAlign);
			return true;
		}
		if (name == PropertyName.RotationSpeed)
		{
			value = VariantUtils.CreateFrom(in RotationSpeed);
			return true;
		}
		if (name == PropertyName._align)
		{
			value = VariantUtils.CreateFrom(in _align);
			return true;
		}
		if (name == PropertyName._rotationValue)
		{
			value = VariantUtils.CreateFrom(in _rotationValue);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.StopAligningOnContact, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RotateAfterAlign, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RotationSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._align, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._rotationValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.StopAligningOnContact, Variant.From(in StopAligningOnContact));
		info.AddProperty(PropertyName.RotateAfterAlign, Variant.From(in RotateAfterAlign));
		info.AddProperty(PropertyName.RotationSpeed, Variant.From(in RotationSpeed));
		info.AddProperty(PropertyName._align, Variant.From(in _align));
		info.AddProperty(PropertyName._rotationValue, Variant.From(in _rotationValue));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.StopAligningOnContact, out var value2))
		{
			StopAligningOnContact = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RotateAfterAlign, out var value3))
		{
			RotateAfterAlign = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RotationSpeed, out var value4))
		{
			RotationSpeed = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName._align, out var value5))
		{
			_align = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._rotationValue, out var value6))
		{
			_rotationValue = value6.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.AlignWithVelocityComponent;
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
