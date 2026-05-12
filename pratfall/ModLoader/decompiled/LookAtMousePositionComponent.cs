using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/LookAtMousePositionComponent.cs")]
public class LookAtMousePositionComponent : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName EyeTarget = "EyeTarget";

		public static readonly StringName ForwardEyeTarget = "ForwardEyeTarget";

		public static readonly StringName Distance = "Distance";

		public static readonly StringName BoneSimulator = "BoneSimulator";

		public static readonly StringName LerpSpeed = "LerpSpeed";

		public static readonly StringName LookForward = "LookForward";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D EyeTarget;

	[Export(PropertyHint.None, "")]
	public Node3D ForwardEyeTarget;

	[Export(PropertyHint.None, "")]
	public float Distance = 2f;

	[Export(PropertyHint.None, "")]
	public PhysicalBoneSimulator3D BoneSimulator;

	[Export(PropertyHint.None, "")]
	public float LerpSpeed = 20f;

	public bool LookForward;

	public void OnStart()
	{
		BoneSimulator.PhysicalBonesStartSimulation();
	}

	public void OnUpdate(double delta)
	{
		if (LookForward)
		{
			EyeTarget.GlobalPosition = EyeTarget.GlobalPosition.Lerp(ForwardEyeTarget.GlobalPosition, LerpSpeed * (float)delta);
			return;
		}
		Camera3D camera3D = GetViewport().GetCamera3D();
		Vector2 screenPoint = GetViewport().GetMousePosition();
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			Control control = GetViewport().GuiGetFocusOwner();
			if (control.IsValid())
			{
				screenPoint = control.GlobalPosition + control.Size * 0.5f;
			}
		}
		if (camera3D.IsValid())
		{
			Vector3 vector = camera3D.ProjectRayOrigin(screenPoint);
			Vector3 vector2 = camera3D.ProjectRayNormal(screenPoint);
			Vector3 to = vector + vector2 * Distance;
			EyeTarget.GlobalPosition = EyeTarget.GlobalPosition.Lerp(to, LerpSpeed * (float)delta);
		}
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
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.EyeTarget)
		{
			EyeTarget = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ForwardEyeTarget)
		{
			ForwardEyeTarget = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Distance)
		{
			Distance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BoneSimulator)
		{
			BoneSimulator = VariantUtils.ConvertTo<PhysicalBoneSimulator3D>(in value);
			return true;
		}
		if (name == PropertyName.LerpSpeed)
		{
			LerpSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LookForward)
		{
			LookForward = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.EyeTarget)
		{
			value = VariantUtils.CreateFrom(in EyeTarget);
			return true;
		}
		if (name == PropertyName.ForwardEyeTarget)
		{
			value = VariantUtils.CreateFrom(in ForwardEyeTarget);
			return true;
		}
		if (name == PropertyName.Distance)
		{
			value = VariantUtils.CreateFrom(in Distance);
			return true;
		}
		if (name == PropertyName.BoneSimulator)
		{
			value = VariantUtils.CreateFrom(in BoneSimulator);
			return true;
		}
		if (name == PropertyName.LerpSpeed)
		{
			value = VariantUtils.CreateFrom(in LerpSpeed);
			return true;
		}
		if (name == PropertyName.LookForward)
		{
			value = VariantUtils.CreateFrom(in LookForward);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.EyeTarget, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ForwardEyeTarget, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Distance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BoneSimulator, PropertyHint.NodeType, "PhysicalBoneSimulator3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LerpSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LookForward, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EyeTarget, Variant.From(in EyeTarget));
		info.AddProperty(PropertyName.ForwardEyeTarget, Variant.From(in ForwardEyeTarget));
		info.AddProperty(PropertyName.Distance, Variant.From(in Distance));
		info.AddProperty(PropertyName.BoneSimulator, Variant.From(in BoneSimulator));
		info.AddProperty(PropertyName.LerpSpeed, Variant.From(in LerpSpeed));
		info.AddProperty(PropertyName.LookForward, Variant.From(in LookForward));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EyeTarget, out var value))
		{
			EyeTarget = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ForwardEyeTarget, out var value2))
		{
			ForwardEyeTarget = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Distance, out var value3))
		{
			Distance = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BoneSimulator, out var value4))
		{
			BoneSimulator = value4.As<PhysicalBoneSimulator3D>();
		}
		if (info.TryGetProperty(PropertyName.LerpSpeed, out var value5))
		{
			LerpSpeed = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LookForward, out var value6))
		{
			LookForward = value6.As<bool>();
		}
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
