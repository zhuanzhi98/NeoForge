using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnVoxelMesh.cs")]
public class Generator_SpawnVoxelMesh : Generator_SpawnObjectBase
{
	public new class MethodName : Generator_SpawnObjectBase.MethodName
	{
	}

	public new class PropertyName : Generator_SpawnObjectBase.PropertyName
	{
		public static readonly StringName Mesh = "Mesh";

		public static readonly StringName Material = "Material";

		public static readonly StringName RandomRotation = "RandomRotation";
	}

	public new class SignalName : Generator_SpawnObjectBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MeshSDF Mesh;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public bool RandomRotation = true;

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		Pcg32 pcg = new Pcg32(ProceduralCaveComponent.GetPositionSeed(pos, _seed));
		Vector3 zero = Vector3.Zero;
		zero.X = pcg.Next(0, 360);
		zero.Y = pcg.Next(0, 360);
		zero.Z = pcg.Next(0, 360);
		Basis basis = Basis.FromEuler(zero, EulerOrder.Yxz);
		if (!RandomRotation)
		{
			basis = Basis.Identity;
		}
		field.AddMesh(field.WorldOffset + pos, Mesh, new Transform3D(basis, Vector3.Zero), Material, cut: false, null, isSetup: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Mesh)
		{
			Mesh = VariantUtils.ConvertTo<MeshSDF>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.RandomRotation)
		{
			RandomRotation = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Mesh)
		{
			value = VariantUtils.CreateFrom(in Mesh);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.RandomRotation)
		{
			value = VariantUtils.CreateFrom(in RandomRotation);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Mesh, PropertyHint.ResourceType, "MeshSDF", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RandomRotation, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Mesh, Variant.From(in Mesh));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.RandomRotation, Variant.From(in RandomRotation));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Mesh, out var value))
		{
			Mesh = value.As<MeshSDF>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value2))
		{
			Material = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotation, out var value3))
		{
			RandomRotation = value3.As<bool>();
		}
	}
}
