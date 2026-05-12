using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnInstancedMesh.cs")]
public class Generator_SpawnInstancedMesh : Generator_SpawnObjectBase
{
	public new class MethodName : Generator_SpawnObjectBase.MethodName
	{
	}

	public new class PropertyName : Generator_SpawnObjectBase.PropertyName
	{
		public new static readonly StringName ReadsNormal = "ReadsNormal";

		public static readonly StringName Settings = "Settings";

		public static readonly StringName RandomRotation = "RandomRotation";

		public static readonly StringName RandomRotationMultiplier = "RandomRotationMultiplier";

		public static readonly StringName RandomPositionOffsetRadius = "RandomPositionOffsetRadius";

		public static readonly StringName AlignWithNormal = "AlignWithNormal";

		public static readonly StringName IgnoreZeroNormal = "IgnoreZeroNormal";

		public static readonly StringName PushToSurfaceWithNormal = "PushToSurfaceWithNormal";

		public static readonly StringName MaxDensityChangeForNeighbour = "MaxDensityChangeForNeighbour";
	}

	public new class SignalName : Generator_SpawnObjectBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InstancedMeshSpawnSetting[] Settings;

	[Export(PropertyHint.None, "")]
	public bool RandomRotation = true;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public float RandomPositionOffsetRadius = -1f;

	[Export(PropertyHint.None, "")]
	public bool AlignWithNormal;

	[Export(PropertyHint.None, "")]
	public bool IgnoreZeroNormal;

	[Export(PropertyHint.None, "")]
	public bool PushToSurfaceWithNormal;

	[Export(PropertyHint.None, "")]
	public float MaxDensityChangeForNeighbour = -1f;

	protected override bool ReadsNormal => true;

	protected override bool ShouldQueueOnMainThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		if (IgnoreZeroNormal && normal.IsZeroApprox())
		{
			return false;
		}
		if (MaxDensityChangeForNeighbour > 0f)
		{
			Vector3 vector = Vector3.Up.Cross(normal);
			Vector3 vector2 = vector.Cross(normal);
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos + vector).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos - vector).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos + vector2).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos - vector2).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
		}
		InstancedMeshSpawnSetting instancedMeshSpawnSetting = Settings[(int)SettingsManager.Current.Video.FoliageDensity];
		if (instancedMeshSpawnSetting.Meshes.Length == 0)
		{
			return false;
		}
		if (instancedMeshSpawnSetting.AmountPerUnit.X == 0 && instancedMeshSpawnSetting.AmountPerUnit.Y == 0)
		{
			return false;
		}
		return true;
	}

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		InstancedMeshSpawnSetting instancedMeshSpawnSetting = Settings[(int)SettingsManager.Current.Video.FoliageDensity];
		Pcg32 pcg = new Pcg32(ProceduralCaveComponent.GetPositionSeed(pos, _seed));
		int num = pcg.Next(instancedMeshSpawnSetting.AmountPerUnit.X, instancedMeshSpawnSetting.AmountPerUnit.Y);
		if (IgnoreZeroNormal && normal.IsZeroApprox())
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (normal.IsZeroApprox())
			{
				normal = Vector3.Up;
			}
			Transform3D identity = Transform3D.Identity;
			identity.Origin = field.WorldOffset + pos;
			Basis basis = PhysicsHelper.BasisWithUpVector(normal);
			if (basis.IsFinite())
			{
				identity.Basis = basis;
			}
			if (RandomRotation)
			{
				if (AlignWithNormal)
				{
					identity.Basis = new Basis(normal, pcg.Next(0, 360)) * identity.Basis;
				}
				else
				{
					Vector3 zero = Vector3.Zero;
					zero.X = (float)pcg.Next(0, 360) * RandomRotationMultiplier.X;
					zero.Y = (float)pcg.Next(0, 360) * RandomRotationMultiplier.Y;
					zero.Z = (float)pcg.Next(0, 360) * RandomRotationMultiplier.Z;
					identity.Basis = Basis.FromEuler(zero, EulerOrder.Yxz);
				}
			}
			if (RandomPositionOffsetRadius > 0f)
			{
				Vector3 zero2 = Vector3.Zero;
				zero2.X = pcg.Next(0f - RandomPositionOffsetRadius, RandomPositionOffsetRadius);
				zero2.Z = pcg.Next(0f - RandomPositionOffsetRadius, RandomPositionOffsetRadius);
				identity.Origin += zero2.Cross(normal);
			}
			if (PushToSurfaceWithNormal)
			{
				identity.Origin += (0f - depth) * normal * 2f;
			}
			Mesh mesh = instancedMeshSpawnSetting.Meshes[pcg.Next(0, instancedMeshSpawnSetting.Meshes.Length)];
			float num2 = pcg.Next(instancedMeshSpawnSetting.ScaleRange.X, instancedMeshSpawnSetting.ScaleRange.Y);
			identity = identity.ScaledLocal(num2 * Vector3.One);
			ProceduralCaveComponent.Instance.VoxelField.RegisterInstancedMeshOnChunk(field.WorldOffset + pos, mesh, identity);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Settings)
		{
			Settings = VariantUtils.ConvertToSystemArrayOfGodotObject<InstancedMeshSpawnSetting>(in value);
			return true;
		}
		if (name == PropertyName.RandomRotation)
		{
			RandomRotation = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RandomRotationMultiplier)
		{
			RandomRotationMultiplier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.RandomPositionOffsetRadius)
		{
			RandomPositionOffsetRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AlignWithNormal)
		{
			AlignWithNormal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IgnoreZeroNormal)
		{
			IgnoreZeroNormal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PushToSurfaceWithNormal)
		{
			PushToSurfaceWithNormal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MaxDensityChangeForNeighbour)
		{
			MaxDensityChangeForNeighbour = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ReadsNormal)
		{
			value = VariantUtils.CreateFrom<bool>(ReadsNormal);
			return true;
		}
		if (name == PropertyName.Settings)
		{
			GodotObject[] settings = Settings;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(settings);
			return true;
		}
		if (name == PropertyName.RandomRotation)
		{
			value = VariantUtils.CreateFrom(in RandomRotation);
			return true;
		}
		if (name == PropertyName.RandomRotationMultiplier)
		{
			value = VariantUtils.CreateFrom(in RandomRotationMultiplier);
			return true;
		}
		if (name == PropertyName.RandomPositionOffsetRadius)
		{
			value = VariantUtils.CreateFrom(in RandomPositionOffsetRadius);
			return true;
		}
		if (name == PropertyName.AlignWithNormal)
		{
			value = VariantUtils.CreateFrom(in AlignWithNormal);
			return true;
		}
		if (name == PropertyName.IgnoreZeroNormal)
		{
			value = VariantUtils.CreateFrom(in IgnoreZeroNormal);
			return true;
		}
		if (name == PropertyName.PushToSurfaceWithNormal)
		{
			value = VariantUtils.CreateFrom(in PushToSurfaceWithNormal);
			return true;
		}
		if (name == PropertyName.MaxDensityChangeForNeighbour)
		{
			value = VariantUtils.CreateFrom(in MaxDensityChangeForNeighbour);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Settings, PropertyHint.TypeString, "24/17:InstancedMeshSpawnSetting", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RandomRotation, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomRotationMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RandomPositionOffsetRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AlignWithNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IgnoreZeroNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PushToSurfaceWithNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDensityChangeForNeighbour, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ReadsNormal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName settings = PropertyName.Settings;
		GodotObject[] settings2 = Settings;
		info.AddProperty(settings, Variant.CreateFrom(settings2));
		info.AddProperty(PropertyName.RandomRotation, Variant.From(in RandomRotation));
		info.AddProperty(PropertyName.RandomRotationMultiplier, Variant.From(in RandomRotationMultiplier));
		info.AddProperty(PropertyName.RandomPositionOffsetRadius, Variant.From(in RandomPositionOffsetRadius));
		info.AddProperty(PropertyName.AlignWithNormal, Variant.From(in AlignWithNormal));
		info.AddProperty(PropertyName.IgnoreZeroNormal, Variant.From(in IgnoreZeroNormal));
		info.AddProperty(PropertyName.PushToSurfaceWithNormal, Variant.From(in PushToSurfaceWithNormal));
		info.AddProperty(PropertyName.MaxDensityChangeForNeighbour, Variant.From(in MaxDensityChangeForNeighbour));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Settings, out var value))
		{
			Settings = value.AsGodotObjectArray<InstancedMeshSpawnSetting>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotation, out var value2))
		{
			RandomRotation = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotationMultiplier, out var value3))
		{
			RandomRotationMultiplier = value3.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RandomPositionOffsetRadius, out var value4))
		{
			RandomPositionOffsetRadius = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AlignWithNormal, out var value5))
		{
			AlignWithNormal = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IgnoreZeroNormal, out var value6))
		{
			IgnoreZeroNormal = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PushToSurfaceWithNormal, out var value7))
		{
			PushToSurfaceWithNormal = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MaxDensityChangeForNeighbour, out var value8))
		{
			MaxDensityChangeForNeighbour = value8.As<float>();
		}
	}
}
