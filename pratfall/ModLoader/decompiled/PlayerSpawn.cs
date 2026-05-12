using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/player/PlayerSpawn.cs")]
public class PlayerSpawn : Node3D
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName IsAvailable = "IsAvailable";

		public static readonly StringName GetSpawnPosition = "GetSpawnPosition";

		public static readonly StringName GetSpawnRotation = "GetSpawnRotation";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName SpawnAreaSize = "SpawnAreaSize";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector3 SpawnAreaSize = new Vector3(2f, 2f, 2f);

	public bool IsAvailable()
	{
		if (!IsVisible())
		{
			return false;
		}
		PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
		PhysicsShapeQueryParameters3D parameters = new PhysicsShapeQueryParameters3D
		{
			Shape = new BoxShape3D
			{
				Size = SpawnAreaSize
			},
			Transform = base.GlobalTransform,
			CollideWithBodies = true,
			CollisionMask = 1u
		};
		foreach (Dictionary item in directSpaceState.IntersectShape(parameters))
		{
			Node3D node3D = item["collider"].As<Node3D>();
			if (node3D.IsValid() && node3D is Player)
			{
				return false;
			}
		}
		return true;
	}

	public Vector3 GetSpawnPosition()
	{
		return new Vector3(base.GlobalPosition.X, base.GlobalPosition.Y + 1f, base.GlobalPosition.Z);
	}

	public Vector3 GetSpawnRotation()
	{
		return base.GlobalRotation;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.IsAvailable, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetSpawnPosition, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetSpawnRotation, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.IsAvailable && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsAvailable());
			return true;
		}
		if (method == MethodName.GetSpawnPosition && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetSpawnPosition());
			return true;
		}
		if (method == MethodName.GetSpawnRotation && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetSpawnRotation());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.IsAvailable)
		{
			return true;
		}
		if (method == MethodName.GetSpawnPosition)
		{
			return true;
		}
		if (method == MethodName.GetSpawnRotation)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SpawnAreaSize)
		{
			SpawnAreaSize = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SpawnAreaSize)
		{
			value = VariantUtils.CreateFrom(in SpawnAreaSize);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector3, PropertyName.SpawnAreaSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SpawnAreaSize, Variant.From(in SpawnAreaSize));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SpawnAreaSize, out var value))
		{
			SpawnAreaSize = value.As<Vector3>();
		}
	}
}
