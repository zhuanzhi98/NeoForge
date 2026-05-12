using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/HatFallPropellerComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class HatFallPropellerComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Propeller = "Propeller";

		public static readonly StringName Dampening = "Dampening";

		public static readonly StringName RotationSpeedPerVelocity = "RotationSpeedPerVelocity";

		public static readonly StringName MaxSpeed = "MaxSpeed";

		public static readonly StringName _currentSpeed = "_currentSpeed";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D Propeller;

	[Export(PropertyHint.None, "")]
	public float Dampening = 0.1f;

	[Export(PropertyHint.None, "")]
	public float RotationSpeedPerVelocity = 1f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeed = 20f;

	private float _currentSpeed;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnPhysicsUpdate(double delta)
	{
		float num = GetEntity<RigidBody3D>().LinearVelocity.Length();
		_currentSpeed += (float)delta * num * RotationSpeedPerVelocity;
		_currentSpeed -= (float)delta * Dampening;
		_currentSpeed = Mathf.Clamp(_currentSpeed, 0f, MaxSpeed);
		Propeller.RotateObjectLocal(Vector3.Up, _currentSpeed);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnPhysicsUpdate)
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
		if (name == PropertyName.Propeller)
		{
			Propeller = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Dampening)
		{
			Dampening = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RotationSpeedPerVelocity)
		{
			RotationSpeedPerVelocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxSpeed)
		{
			MaxSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentSpeed)
		{
			_currentSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Propeller)
		{
			value = VariantUtils.CreateFrom(in Propeller);
			return true;
		}
		if (name == PropertyName.Dampening)
		{
			value = VariantUtils.CreateFrom(in Dampening);
			return true;
		}
		if (name == PropertyName.RotationSpeedPerVelocity)
		{
			value = VariantUtils.CreateFrom(in RotationSpeedPerVelocity);
			return true;
		}
		if (name == PropertyName.MaxSpeed)
		{
			value = VariantUtils.CreateFrom(in MaxSpeed);
			return true;
		}
		if (name == PropertyName._currentSpeed)
		{
			value = VariantUtils.CreateFrom(in _currentSpeed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Propeller, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Dampening, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RotationSpeedPerVelocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentSpeed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Propeller, Variant.From(in Propeller));
		info.AddProperty(PropertyName.Dampening, Variant.From(in Dampening));
		info.AddProperty(PropertyName.RotationSpeedPerVelocity, Variant.From(in RotationSpeedPerVelocity));
		info.AddProperty(PropertyName.MaxSpeed, Variant.From(in MaxSpeed));
		info.AddProperty(PropertyName._currentSpeed, Variant.From(in _currentSpeed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Propeller, out var value))
		{
			Propeller = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Dampening, out var value2))
		{
			Dampening = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RotationSpeedPerVelocity, out var value3))
		{
			RotationSpeedPerVelocity = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxSpeed, out var value4))
		{
			MaxSpeed = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentSpeed, out var value5))
		{
			_currentSpeed = value5.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HatFallPropellerComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.PhysicUpdate;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
