using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CustomPhysicalBone3D.cs")]
public class CustomPhysicalBone3D : PhysicalBone3D
{
	public new class MethodName : PhysicalBone3D.MethodName
	{
		public new static readonly StringName _IntegrateForces = "_IntegrateForces";
	}

	public new class PropertyName : PhysicalBone3D.PropertyName
	{
	}

	public new class SignalName : PhysicalBone3D.SignalName
	{
	}

	public List<Vector3> Torque = new List<Vector3>();

	public override void _IntegrateForces(PhysicsDirectBodyState3D state)
	{
		base._IntegrateForces(state);
		foreach (Vector3 item in Torque)
		{
			state.ApplyTorqueImpulse(item);
		}
		Torque.Clear();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._IntegrateForces, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "state", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PhysicsDirectBodyState3D"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._IntegrateForces && args.Count == 1)
		{
			_IntegrateForces(VariantUtils.ConvertTo<PhysicsDirectBodyState3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._IntegrateForces)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
