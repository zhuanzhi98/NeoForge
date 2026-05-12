using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnCore.cs")]
public class Generator_SpawnCore : ProceduralGenerator
{
	public new class MethodName : ProceduralGenerator.MethodName
	{
	}

	public new class PropertyName : ProceduralGenerator.PropertyName
	{
		public static readonly StringName CoreScenes = "CoreScenes";

		public static readonly StringName Depth = "Depth";

		public static readonly StringName Radius = "Radius";

		public static readonly StringName CenterTargetX = "CenterTargetX";

		public static readonly StringName TargetZ = "TargetZ";

		public static readonly StringName Material = "Material";

		public static readonly StringName MaterialHard = "MaterialHard";

		public static readonly StringName RoomRadius = "RoomRadius";
	}

	public new class SignalName : ProceduralGenerator.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public ScenePositionMapping[] CoreScenes;

	[Export(PropertyHint.None, "")]
	public float Depth;

	[Export(PropertyHint.None, "")]
	public int Radius = 20;

	[Export(PropertyHint.None, "")]
	public int CenterTargetX;

	[Export(PropertyHint.None, "")]
	public int TargetZ;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialHard;

	[Export(PropertyHint.None, "")]
	public float RoomRadius = 50f;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		base.Setup(field, biomeMapping, seed);
		ScenePositionMapping[] coreScenes = CoreScenes;
		foreach (ScenePositionMapping coreScene in coreScenes)
		{
			Vector3 worldPos = new Vector3(CenterTargetX, (float)(-biomeMapping.MinWorldDepth) - Depth, TargetZ) + coreScene.SceneOffset;
			if (coreScene.Networked)
			{
				if (LevelManager.Instance.NetworkComponent.HasAuthority())
				{
					Node3D node3D = Network.ComponentManager.SpawnNetworkPrefab(coreScene.Scene).RootNode as Node3D;
					node3D.GlobalPosition = worldPos;
				}
				continue;
			}
			WaitFrameJob.Create(delegate
			{
				Node3D node3D2 = (Node3D)coreScene.Scene.Instantiate(PackedScene.GenEditState.Disabled);
				if (LevelManager.GetActiveWorldRoot(out var worldRoot))
				{
					worldRoot.AddChild(node3D2, forceReadableName: false, Node.InternalMode.Disabled);
					node3D2.GlobalPosition = worldPos;
				}
			}, 1uL);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		Vector3I to = new Vector3I(CenterTargetX, -biomeMapping.MinWorldDepth - (int)Depth, TargetZ);
		float num = pos.DistanceTo(to);
		if (num >= RoomRadius - 2f)
		{
			materialId = MaterialHard.MaterialId;
			if (num >= RoomRadius)
			{
				depth = RoomRadius - num;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.CoreScenes)
		{
			CoreScenes = VariantUtils.ConvertToSystemArrayOfGodotObject<ScenePositionMapping>(in value);
			return true;
		}
		if (name == PropertyName.Depth)
		{
			Depth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CenterTargetX)
		{
			CenterTargetX = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.TargetZ)
		{
			TargetZ = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.MaterialHard)
		{
			MaterialHard = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.RoomRadius)
		{
			RoomRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CoreScenes)
		{
			GodotObject[] coreScenes = CoreScenes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(coreScenes);
			return true;
		}
		if (name == PropertyName.Depth)
		{
			value = VariantUtils.CreateFrom(in Depth);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		if (name == PropertyName.CenterTargetX)
		{
			value = VariantUtils.CreateFrom(in CenterTargetX);
			return true;
		}
		if (name == PropertyName.TargetZ)
		{
			value = VariantUtils.CreateFrom(in TargetZ);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.MaterialHard)
		{
			value = VariantUtils.CreateFrom(in MaterialHard);
			return true;
		}
		if (name == PropertyName.RoomRadius)
		{
			value = VariantUtils.CreateFrom(in RoomRadius);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.CoreScenes, PropertyHint.TypeString, "24/17:ScenePositionMapping", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Depth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CenterTargetX, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.TargetZ, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialHard, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RoomRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName coreScenes = PropertyName.CoreScenes;
		GodotObject[] coreScenes2 = CoreScenes;
		info.AddProperty(coreScenes, Variant.CreateFrom(coreScenes2));
		info.AddProperty(PropertyName.Depth, Variant.From(in Depth));
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
		info.AddProperty(PropertyName.CenterTargetX, Variant.From(in CenterTargetX));
		info.AddProperty(PropertyName.TargetZ, Variant.From(in TargetZ));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.MaterialHard, Variant.From(in MaterialHard));
		info.AddProperty(PropertyName.RoomRadius, Variant.From(in RoomRadius));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CoreScenes, out var value))
		{
			CoreScenes = value.AsGodotObjectArray<ScenePositionMapping>();
		}
		if (info.TryGetProperty(PropertyName.Depth, out var value2))
		{
			Depth = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Radius, out var value3))
		{
			Radius = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CenterTargetX, out var value4))
		{
			CenterTargetX = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.TargetZ, out var value5))
		{
			TargetZ = value5.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value6))
		{
			Material = value6.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.MaterialHard, out var value7))
		{
			MaterialHard = value7.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.RoomRadius, out var value8))
		{
			RoomRadius = value8.As<float>();
		}
	}
}
