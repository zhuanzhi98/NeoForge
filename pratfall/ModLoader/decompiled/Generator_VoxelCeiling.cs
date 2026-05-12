using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_VoxelCeiling.cs")]
public class Generator_VoxelCeiling : Generator_SpawnObjectBase
{
	public new class MethodName : Generator_SpawnObjectBase.MethodName
	{
	}

	public new class PropertyName : Generator_SpawnObjectBase.PropertyName
	{
		public new static readonly StringName RunOnMainThread = "RunOnMainThread";

		public static readonly StringName Material = "Material";

		public static readonly StringName CeilingStartDepth = "CeilingStartDepth";

		public static readonly StringName StartHoleRadius = "StartHoleRadius";
	}

	public new class SignalName : Generator_SpawnObjectBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int CeilingStartDepth;

	[Export(PropertyHint.None, "")]
	public float StartHoleRadius = 1f;

	protected override bool RunOnMainThread => false;

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if ((float)(-pos.Y - biomeMapping.MinWorldDepth) <= (float)CeilingStartDepth)
		{
			materialId = Material.MaterialId;
			float num = Mathf.Sqrt(pos.X * pos.X + pos.Z * pos.Z) - StartHoleRadius;
			depth = 0f - num;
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
		if (name == PropertyName.CeilingStartDepth)
		{
			CeilingStartDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.StartHoleRadius)
		{
			StartHoleRadius = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.CeilingStartDepth)
		{
			value = VariantUtils.CreateFrom(in CeilingStartDepth);
			return true;
		}
		if (name == PropertyName.StartHoleRadius)
		{
			value = VariantUtils.CreateFrom(in StartHoleRadius);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.CeilingStartDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.StartHoleRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RunOnMainThread, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.CeilingStartDepth, Variant.From(in CeilingStartDepth));
		info.AddProperty(PropertyName.StartHoleRadius, Variant.From(in StartHoleRadius));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Material, out var value))
		{
			Material = value.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.CeilingStartDepth, out var value2))
		{
			CeilingStartDepth = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.StartHoleRadius, out var value3))
		{
			StartHoleRadius = value3.As<float>();
		}
	}
}
