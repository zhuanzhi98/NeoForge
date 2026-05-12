using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnFlagPole.cs")]
public class Generator_SpawnFlagPole : ProceduralGenerator
{
	public new class MethodName : ProceduralGenerator.MethodName
	{
	}

	public new class PropertyName : ProceduralGenerator.PropertyName
	{
		public static readonly StringName FlagPoleScene = "FlagPoleScene";

		public static readonly StringName FlagPoleSoloScene = "FlagPoleSoloScene";

		public static readonly StringName DiggableLayerWidth = "DiggableLayerWidth";

		public static readonly StringName TargetX = "TargetX";

		public static readonly StringName TargetZ = "TargetZ";

		public static readonly StringName DiggableBottomLayerMaterial = "DiggableBottomLayerMaterial";

		public static readonly StringName _biomeLength = "_biomeLength";
	}

	public new class SignalName : ProceduralGenerator.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene FlagPoleScene;

	[Export(PropertyHint.None, "")]
	public PackedScene FlagPoleSoloScene;

	[Export(PropertyHint.None, "")]
	public int DiggableLayerWidth = 2;

	[Export(PropertyHint.None, "")]
	public int TargetX;

	[Export(PropertyHint.None, "")]
	public int TargetZ;

	[Export(PropertyHint.None, "")]
	public MaterialConfig DiggableBottomLayerMaterial;

	private CustomGameSettingsBiomeLength _biomeLength;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		base.Setup(field, biomeMapping, seed);
		_biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		if (_biomeLength != CustomGameSettingsBiomeLength.Infinite && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			Node3D node3D = ((PlayerManager.Instance.GetAllPlayer().Count != 1) ? Network.ComponentManager.SpawnNetworkPrefab(FlagPoleScene) : Network.ComponentManager.SpawnNetworkPrefab(FlagPoleSoloScene)).RootNode as Node3D;
			node3D.GlobalPosition = new Vector3(TargetX, -biomeMapping.MaxWorldDepth, TargetZ);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (spawnType != ChunkSpawnType.Unloaded && _biomeLength != CustomGameSettingsBiomeLength.Infinite)
		{
			Vector3I targetPos = new Vector3I(TargetX, -biomeMapping.MaxWorldDepth, TargetZ);
			if (pos == targetPos)
			{
				DeferredManager.Instance.Schedule(delegate
				{
					field.EnsureChunkAtPositionLoaded(targetPos, 6, delegate
					{
						field.AddSphere(targetPos, 5f, null, cut: true);
						field.AddBox(targetPos - new Vector3I(0, 2, 0), new Vector3(5f, 2f, 5f), DiggableBottomLayerMaterial);
					});
				});
			}
		}
		if (pos.Y <= -biomeMapping.MaxWorldDepth + DiggableLayerWidth && _biomeLength != CustomGameSettingsBiomeLength.Infinite)
		{
			materialId = DiggableBottomLayerMaterial.MaterialId;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.FlagPoleScene)
		{
			FlagPoleScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.FlagPoleSoloScene)
		{
			FlagPoleSoloScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DiggableLayerWidth)
		{
			DiggableLayerWidth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.TargetX)
		{
			TargetX = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.TargetZ)
		{
			TargetZ = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DiggableBottomLayerMaterial)
		{
			DiggableBottomLayerMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName._biomeLength)
		{
			_biomeLength = VariantUtils.ConvertTo<CustomGameSettingsBiomeLength>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.FlagPoleScene)
		{
			value = VariantUtils.CreateFrom(in FlagPoleScene);
			return true;
		}
		if (name == PropertyName.FlagPoleSoloScene)
		{
			value = VariantUtils.CreateFrom(in FlagPoleSoloScene);
			return true;
		}
		if (name == PropertyName.DiggableLayerWidth)
		{
			value = VariantUtils.CreateFrom(in DiggableLayerWidth);
			return true;
		}
		if (name == PropertyName.TargetX)
		{
			value = VariantUtils.CreateFrom(in TargetX);
			return true;
		}
		if (name == PropertyName.TargetZ)
		{
			value = VariantUtils.CreateFrom(in TargetZ);
			return true;
		}
		if (name == PropertyName.DiggableBottomLayerMaterial)
		{
			value = VariantUtils.CreateFrom(in DiggableBottomLayerMaterial);
			return true;
		}
		if (name == PropertyName._biomeLength)
		{
			value = VariantUtils.CreateFrom(in _biomeLength);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.FlagPoleScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlagPoleSoloScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DiggableLayerWidth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.TargetX, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.TargetZ, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DiggableBottomLayerMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._biomeLength, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FlagPoleScene, Variant.From(in FlagPoleScene));
		info.AddProperty(PropertyName.FlagPoleSoloScene, Variant.From(in FlagPoleSoloScene));
		info.AddProperty(PropertyName.DiggableLayerWidth, Variant.From(in DiggableLayerWidth));
		info.AddProperty(PropertyName.TargetX, Variant.From(in TargetX));
		info.AddProperty(PropertyName.TargetZ, Variant.From(in TargetZ));
		info.AddProperty(PropertyName.DiggableBottomLayerMaterial, Variant.From(in DiggableBottomLayerMaterial));
		info.AddProperty(PropertyName._biomeLength, Variant.From(in _biomeLength));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FlagPoleScene, out var value))
		{
			FlagPoleScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.FlagPoleSoloScene, out var value2))
		{
			FlagPoleSoloScene = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DiggableLayerWidth, out var value3))
		{
			DiggableLayerWidth = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.TargetX, out var value4))
		{
			TargetX = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.TargetZ, out var value5))
		{
			TargetZ = value5.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DiggableBottomLayerMaterial, out var value6))
		{
			DiggableBottomLayerMaterial = value6.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName._biomeLength, out var value7))
		{
			_biomeLength = value7.As<CustomGameSettingsBiomeLength>();
		}
	}
}
