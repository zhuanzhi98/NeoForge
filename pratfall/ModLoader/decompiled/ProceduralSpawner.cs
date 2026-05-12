using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[Tool]
[ScriptPath("res://scripts/gameplay/procedural/ProceduralSpawner.cs")]
public class ProceduralSpawner : Node3D
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName SpawnObjects = "SpawnObjects";

		public static readonly StringName RemoveObjects = "RemoveObjects";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName SpawnButton = "SpawnButton";

		public static readonly StringName RemoveButton = "RemoveButton";

		public static readonly StringName PrefabToSpawn = "PrefabToSpawn";

		public static readonly StringName Seed = "Seed";

		public static readonly StringName Amount = "Amount";

		public static readonly StringName Radius = "Radius";

		public static readonly StringName HeightRange = "HeightRange";

		public static readonly StringName RaycastToGround = "RaycastToGround";

		public static readonly StringName AlignWithGround = "AlignWithGround";

		public static readonly StringName GroundOffset = "GroundOffset";

		public static readonly StringName RandomizeSize = "RandomizeSize";

		public static readonly StringName SizeRange = "SizeRange";

		public static readonly StringName RandomizeRotation = "RandomizeRotation";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene PrefabToSpawn;

	[ExportGroup("Settings", "")]
	[ExportSubgroup("Distribution", "")]
	[Export(PropertyHint.None, "")]
	public int Seed;

	[Export(PropertyHint.None, "")]
	public float Amount = 10f;

	[Export(PropertyHint.None, "")]
	public float Radius = 100f;

	[Export(PropertyHint.None, "")]
	public float HeightRange = 20f;

	[ExportSubgroup("Position", "")]
	[Export(PropertyHint.None, "")]
	public bool RaycastToGround;

	[Export(PropertyHint.None, "")]
	public bool AlignWithGround;

	[Export(PropertyHint.None, "")]
	public float GroundOffset;

	[ExportSubgroup("Style", "")]
	[Export(PropertyHint.None, "")]
	public bool RandomizeSize;

	[Export(PropertyHint.None, "")]
	public Vector2 SizeRange = new Vector2(0.5f, 1.5f);

	[Export(PropertyHint.None, "")]
	public bool RandomizeRotation;

	[ExportToolButton("Spawn")]
	public Callable SpawnButton => Callable.From(SpawnObjects);

	[ExportToolButton("Remove")]
	public Callable RemoveButton => Callable.From(RemoveObjects);

	public void SpawnObjects()
	{
		GD.Print("SPAWNING");
		foreach (Node child in GetChildren())
		{
			child.QueueFree();
		}
		Random random = new Random(Seed);
		GD.Seed((ulong)Seed);
		for (int i = 0; (float)i < Amount; i++)
		{
			SpawnObject(random);
		}
	}

	public void RemoveObjects()
	{
		GD.Print("SPAWNING");
		foreach (Node child in GetChildren())
		{
			child.QueueFree();
		}
	}

	private void SpawnObject(Random random)
	{
		Vector3 vector = Vector3.Zero;
		vector.X = (random.NextSingle() * 2f - 1f) * Radius;
		vector.Y = (random.NextSingle() * 2f - 1f) * HeightRange;
		vector.Z = (random.NextSingle() * 2f - 1f) * Radius;
		vector += base.GlobalPosition;
		Vector3 vector2 = Vector3.Up;
		if (RaycastToGround)
		{
			PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
			PhysicsRayQueryParameters3D parameters = new PhysicsRayQueryParameters3D
			{
				From = vector,
				To = vector + Vector3.Down * 1000f,
				CollisionMask = 1u
			};
			Dictionary dictionary = directSpaceState.IntersectRay(parameters);
			if (dictionary.Count > 0)
			{
				Vector3 vector3 = (Vector3)dictionary["position"];
				vector2 = (Vector3)dictionary["normal"];
				vector = vector3 + vector2 * GroundOffset;
			}
		}
		Node3D node3D = (Node3D)PrefabToSpawn.Instantiate(PackedScene.GenEditState.Disabled);
		AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		node3D.Owner = GetTree().GetEditedSceneRoot();
		node3D.GlobalPosition = vector;
		Transform3D globalTransform = node3D.GlobalTransform;
		if (AlignWithGround)
		{
			globalTransform.Basis.Y = vector2;
			globalTransform.Basis = globalTransform.Basis.Orthonormalized();
		}
		node3D.GlobalTransform = globalTransform;
		if (RandomizeRotation)
		{
			node3D.Rotate(node3D.Basis.Y, GD.Randf() * float.DegreesToRadians(360f));
		}
		if (RandomizeSize)
		{
			float num = (float)GD.RandRange(SizeRange.X, SizeRange.Y);
			node3D.SetScale(Vector3.One * num);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.SpawnObjects, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RemoveObjects, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SpawnObjects && args.Count == 0)
		{
			SpawnObjects();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RemoveObjects && args.Count == 0)
		{
			RemoveObjects();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.SpawnObjects)
		{
			return true;
		}
		if (method == MethodName.RemoveObjects)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.PrefabToSpawn)
		{
			PrefabToSpawn = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Seed)
		{
			Seed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Amount)
		{
			Amount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HeightRange)
		{
			HeightRange = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RaycastToGround)
		{
			RaycastToGround = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.AlignWithGround)
		{
			AlignWithGround = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.GroundOffset)
		{
			GroundOffset = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RandomizeSize)
		{
			RandomizeSize = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SizeRange)
		{
			SizeRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.RandomizeRotation)
		{
			RandomizeRotation = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Callable from;
		if (name == PropertyName.SpawnButton)
		{
			from = SpawnButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.RemoveButton)
		{
			from = RemoveButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.PrefabToSpawn)
		{
			value = VariantUtils.CreateFrom(in PrefabToSpawn);
			return true;
		}
		if (name == PropertyName.Seed)
		{
			value = VariantUtils.CreateFrom(in Seed);
			return true;
		}
		if (name == PropertyName.Amount)
		{
			value = VariantUtils.CreateFrom(in Amount);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		if (name == PropertyName.HeightRange)
		{
			value = VariantUtils.CreateFrom(in HeightRange);
			return true;
		}
		if (name == PropertyName.RaycastToGround)
		{
			value = VariantUtils.CreateFrom(in RaycastToGround);
			return true;
		}
		if (name == PropertyName.AlignWithGround)
		{
			value = VariantUtils.CreateFrom(in AlignWithGround);
			return true;
		}
		if (name == PropertyName.GroundOffset)
		{
			value = VariantUtils.CreateFrom(in GroundOffset);
			return true;
		}
		if (name == PropertyName.RandomizeSize)
		{
			value = VariantUtils.CreateFrom(in RandomizeSize);
			return true;
		}
		if (name == PropertyName.SizeRange)
		{
			value = VariantUtils.CreateFrom(in SizeRange);
			return true;
		}
		if (name == PropertyName.RandomizeRotation)
		{
			value = VariantUtils.CreateFrom(in RandomizeRotation);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Callable, PropertyName.SpawnButton, PropertyHint.ToolButton, "Spawn", PropertyUsageFlags.Editor, exported: true),
			new PropertyInfo(Variant.Type.Callable, PropertyName.RemoveButton, PropertyHint.ToolButton, "Remove", PropertyUsageFlags.Editor, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PrefabToSpawn, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Distribution", PropertyHint.None, "", PropertyUsageFlags.Subgroup, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Seed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Amount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HeightRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Position", PropertyHint.None, "", PropertyUsageFlags.Subgroup, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RaycastToGround, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AlignWithGround, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GroundOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Style", PropertyHint.None, "", PropertyUsageFlags.Subgroup, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RandomizeSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.SizeRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RandomizeRotation, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PrefabToSpawn, Variant.From(in PrefabToSpawn));
		info.AddProperty(PropertyName.Seed, Variant.From(in Seed));
		info.AddProperty(PropertyName.Amount, Variant.From(in Amount));
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
		info.AddProperty(PropertyName.HeightRange, Variant.From(in HeightRange));
		info.AddProperty(PropertyName.RaycastToGround, Variant.From(in RaycastToGround));
		info.AddProperty(PropertyName.AlignWithGround, Variant.From(in AlignWithGround));
		info.AddProperty(PropertyName.GroundOffset, Variant.From(in GroundOffset));
		info.AddProperty(PropertyName.RandomizeSize, Variant.From(in RandomizeSize));
		info.AddProperty(PropertyName.SizeRange, Variant.From(in SizeRange));
		info.AddProperty(PropertyName.RandomizeRotation, Variant.From(in RandomizeRotation));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.PrefabToSpawn, out var value))
		{
			PrefabToSpawn = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Seed, out var value2))
		{
			Seed = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Amount, out var value3))
		{
			Amount = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Radius, out var value4))
		{
			Radius = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HeightRange, out var value5))
		{
			HeightRange = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RaycastToGround, out var value6))
		{
			RaycastToGround = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.AlignWithGround, out var value7))
		{
			AlignWithGround = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.GroundOffset, out var value8))
		{
			GroundOffset = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RandomizeSize, out var value9))
		{
			RandomizeSize = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SizeRange, out var value10))
		{
			SizeRange = value10.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.RandomizeRotation, out var value11))
		{
			RandomizeRotation = value11.As<bool>();
		}
	}
}
