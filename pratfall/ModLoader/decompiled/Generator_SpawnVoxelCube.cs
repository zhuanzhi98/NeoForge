using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnVoxelCube.cs")]
public class Generator_SpawnVoxelCube : Generator_SpawnObjectBase
{
	public new class MethodName : Generator_SpawnObjectBase.MethodName
	{
	}

	public new class PropertyName : Generator_SpawnObjectBase.PropertyName
	{
		public static readonly StringName Size = "Size";

		public static readonly StringName Material = "Material";
	}

	public new class SignalName : Generator_SpawnObjectBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector3 Size = Vector3.One;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		field.AddBox(pos, Size, Material, cut: false, isSetup: true);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Size)
		{
			Size = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Size)
		{
			value = VariantUtils.CreateFrom(in Size);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector3, PropertyName.Size, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Size, Variant.From(in Size));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Size, out var value))
		{
			Size = value.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value2))
		{
			Material = value2.As<MaterialConfig>();
		}
	}
}
