using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ApplyPhysicsDeltaComponent.cs")]
public class ApplyPhysicsDeltaComponent : Node3D, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Reference = "Reference";

		public static readonly StringName RigidBody = "RigidBody";

		public static readonly StringName ForceMultiplier = "ForceMultiplier";

		public static readonly StringName _prevAnchorPos = "_prevAnchorPos";

		public static readonly StringName _prevAnchorBasis = "_prevAnchorBasis";

		public static readonly StringName _prevAnchorVel = "_prevAnchorVel";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D Reference;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody;

	[Export(PropertyHint.None, "")]
	public float ForceMultiplier = 1f;

	private Vector3 _prevAnchorPos;

	private Basis _prevAnchorBasis;

	private Vector3 _prevAnchorVel;

	public void OnStart()
	{
		_prevAnchorPos = Reference.GlobalPosition;
		_prevAnchorBasis = Reference.GlobalTransform.Basis;
	}

	public void OnPhysicsUpdate(double delta)
	{
		float num = (float)delta;
		Vector3 globalPosition = Reference.GlobalPosition;
		Basis prevAnchorBasis = Reference.GlobalTransform.Basis.Orthonormalized();
		Vector3 vector = (globalPosition - _prevAnchorPos) / num;
		Vector3 vector2 = (vector - _prevAnchorVel) / num;
		RigidBody.ApplyCentralForceSafe(-vector2 * RigidBody.Mass * 0.5f * ForceMultiplier);
		Quaternion rotationQuaternion = _prevAnchorBasis.GetRotationQuaternion();
		Quaternion quaternion = prevAnchorBasis.GetRotationQuaternion() * rotationQuaternion.Inverse();
		float angle = quaternion.GetAngle();
		Vector3 axis = quaternion.GetAxis();
		if (angle > 0.0001f)
		{
			Vector3 vector3 = axis * angle / num;
			RigidBody.ApplyCentralForceSafe(-vector3 * 0.2f * ForceMultiplier);
		}
		_prevAnchorPos = globalPosition;
		_prevAnchorVel = vector;
		_prevAnchorBasis = prevAnchorBasis;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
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
		if (name == PropertyName.Reference)
		{
			Reference = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.RigidBody)
		{
			RigidBody = VariantUtils.ConvertTo<RigidBody3D>(in value);
			return true;
		}
		if (name == PropertyName.ForceMultiplier)
		{
			ForceMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._prevAnchorPos)
		{
			_prevAnchorPos = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._prevAnchorBasis)
		{
			_prevAnchorBasis = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		if (name == PropertyName._prevAnchorVel)
		{
			_prevAnchorVel = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Reference)
		{
			value = VariantUtils.CreateFrom(in Reference);
			return true;
		}
		if (name == PropertyName.RigidBody)
		{
			value = VariantUtils.CreateFrom(in RigidBody);
			return true;
		}
		if (name == PropertyName.ForceMultiplier)
		{
			value = VariantUtils.CreateFrom(in ForceMultiplier);
			return true;
		}
		if (name == PropertyName._prevAnchorPos)
		{
			value = VariantUtils.CreateFrom(in _prevAnchorPos);
			return true;
		}
		if (name == PropertyName._prevAnchorBasis)
		{
			value = VariantUtils.CreateFrom(in _prevAnchorBasis);
			return true;
		}
		if (name == PropertyName._prevAnchorVel)
		{
			value = VariantUtils.CreateFrom(in _prevAnchorVel);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Reference, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RigidBody, PropertyHint.NodeType, "RigidBody3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ForceMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._prevAnchorPos, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, PropertyName._prevAnchorBasis, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._prevAnchorVel, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Reference, Variant.From(in Reference));
		info.AddProperty(PropertyName.RigidBody, Variant.From(in RigidBody));
		info.AddProperty(PropertyName.ForceMultiplier, Variant.From(in ForceMultiplier));
		info.AddProperty(PropertyName._prevAnchorPos, Variant.From(in _prevAnchorPos));
		info.AddProperty(PropertyName._prevAnchorBasis, Variant.From(in _prevAnchorBasis));
		info.AddProperty(PropertyName._prevAnchorVel, Variant.From(in _prevAnchorVel));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Reference, out var value))
		{
			Reference = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.RigidBody, out var value2))
		{
			RigidBody = value2.As<RigidBody3D>();
		}
		if (info.TryGetProperty(PropertyName.ForceMultiplier, out var value3))
		{
			ForceMultiplier = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._prevAnchorPos, out var value4))
		{
			_prevAnchorPos = value4.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._prevAnchorBasis, out var value5))
		{
			_prevAnchorBasis = value5.As<Basis>();
		}
		if (info.TryGetProperty(PropertyName._prevAnchorVel, out var value6))
		{
			_prevAnchorVel = value6.As<Vector3>();
		}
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
