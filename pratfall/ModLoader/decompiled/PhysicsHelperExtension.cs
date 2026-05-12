#define DEBUG
using Godot;

public static class PhysicsHelperExtension
{
	public static void ApplyCentralImpulseSafe(this RigidBody3D rigidBody3D, Vector3 impulse)
	{
		if (impulse.IsFinite())
		{
			rigidBody3D.ApplyCentralImpulse(impulse);
			return;
		}
		Log.Error($"Apply Central impulse failed:\n {impulse} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 133);
	}

	public static void ApplyForceSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyForce(force);
			return;
		}
		Log.Error($"Apply force failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 145);
	}

	public static void ApplyCentralForceSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyCentralForce(force);
			return;
		}
		Log.Error($"Apply central force failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 157);
	}

	public static void ApplyImpulseSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyImpulse(force);
			return;
		}
		Log.Error($"Apply impulse failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 169);
	}

	public static void ApplyTorqueImpulseSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyTorqueImpulse(force);
			return;
		}
		Log.Error($"Apply torque impulse failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 181);
	}

	public static void ApplyCentralImpulseSafe(this PhysicalBone3D bone, Vector3 impulse)
	{
		if (impulse.IsFinite())
		{
			bone.ApplyCentralImpulse(impulse);
			return;
		}
		Log.Error($"Apply Central impulse failed:\n {impulse} to bone: {bone.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 193);
	}

	public static void LookAtSafe(this Node3D node, Vector3 target, Vector3 up)
	{
		if (up.IsZeroApprox())
		{
			up = Vector3.Up;
		}
		Vector3 with = (node.GlobalPosition - target).Normalized();
		if (Mathf.Abs(with.Dot(up)) > 0.99f)
		{
			Vector3 value = up.Cross(with);
			if (value.IsZeroApprox())
			{
				value = up.Cross(with.Cross(Vector3.Forward));
			}
			if (!value.IsZeroApprox() && node.GlobalPosition.DistanceSquaredTo(target) > 0.0001f)
			{
				node.LookAt(target, value);
			}
		}
		else if (node.GlobalPosition.DistanceSquaredTo(target) > 0.0001f)
		{
			node.LookAt(target, up);
		}
	}

	public static Transform3D LookingAtSafe(this Transform3D node, Vector3 target, Vector3 up)
	{
		if (up.IsZeroApprox())
		{
			up = Vector3.Up;
		}
		Vector3 with = (node.Origin - target).Normalized();
		if (Mathf.Abs(with.Dot(up)) > 0.99f)
		{
			Vector3 up2 = up.Cross(with);
			if (up2.IsZeroApprox())
			{
				up2 = up.Cross(with.Cross(Vector3.Forward));
			}
			return node.LookingAt(target, up2);
		}
		if (node.Origin.DistanceSquaredTo(target) > 0.0001f)
		{
			return node.LookingAt(target, up);
		}
		return node;
	}

	public static Basis LookingAtSafe(this Basis node, Vector3 from, Vector3 target, Vector3 up)
	{
		if (up.IsZeroApprox())
		{
			up = Vector3.Up;
		}
		Vector3 with = (from - target).Normalized();
		if (Mathf.Abs(with.Dot(up)) > 0.99f)
		{
			Vector3 up2 = up.Cross(with);
			if (up2.IsZeroApprox())
			{
				up2 = up.Cross(with.Cross(Vector3.Forward));
			}
			return Basis.LookingAt(target, up2);
		}
		if (from.DistanceSquaredTo(target) > 0.0001f)
		{
			return Basis.LookingAt(target, up);
		}
		return node;
	}
}
