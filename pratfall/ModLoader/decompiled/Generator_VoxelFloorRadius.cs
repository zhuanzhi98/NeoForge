using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_VoxelFloorRadius.cs")]
public class Generator_VoxelFloorRadius : Generator_SpawnObjectBase
{
	public new class MethodName : Generator_SpawnObjectBase.MethodName
	{
	}

	public new class PropertyName : Generator_SpawnObjectBase.PropertyName
	{
		public new static readonly StringName RunOnMainThread = "RunOnMainThread";

		public static readonly StringName Material = "Material";

		public static readonly StringName TargetPos = "TargetPos";

		public static readonly StringName FromBottom = "FromBottom";

		public static readonly StringName Radius = "Radius";
	}

	public new class SignalName : Generator_SpawnObjectBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public Vector3I TargetPos;

	[Export(PropertyHint.None, "")]
	public bool FromBottom = true;

	[Export(PropertyHint.None, "")]
	public float Radius = 5f;

	protected override bool RunOnMainThread => false;

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		Vector3I to = new Vector3I(TargetPos.X, FromBottom ? (-biomeMapping.MaxWorldDepth - TargetPos.Y) : TargetPos.Y, TargetPos.Z);
		if (pos.DistanceTo(to) <= Radius)
		{
			materialId = Material.MaterialId;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.TargetPos)
		{
			TargetPos = VariantUtils.ConvertTo<Vector3I>(in value);
			return true;
		}
		if (name == PropertyName.FromBottom)
		{
			FromBottom = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RunOnMainThread)
		{
			value = VariantUtils.CreateFrom<bool>(RunOnMainThread);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.TargetPos)
		{
			value = VariantUtils.CreateFrom(in TargetPos);
			return true;
		}
		if (name == PropertyName.FromBottom)
		{
			value = VariantUtils.CreateFrom(in FromBottom);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3I, PropertyName.TargetPos, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.FromBottom, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RunOnMainThread, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.TargetPos, Variant.From(in TargetPos));
		info.AddProperty(PropertyName.FromBottom, Variant.From(in FromBottom));
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Material, out var value))
		{
			Material = value.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.TargetPos, out var value2))
		{
			TargetPos = value2.As<Vector3I>();
		}
		if (info.TryGetProperty(PropertyName.FromBottom, out var value3))
		{
			FromBottom = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Radius, out var value4))
		{
			Radius = value4.As<float>();
		}
	}
}
