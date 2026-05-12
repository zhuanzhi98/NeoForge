using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnObject.cs")]
public class Generator_SpawnObject : Generator_SpawnObjectBase
{
	public new class MethodName : Generator_SpawnObjectBase.MethodName
	{
		public new static readonly StringName GetChance = "GetChance";
	}

	public new class PropertyName : Generator_SpawnObjectBase.PropertyName
	{
		public new static readonly StringName ReadsNormal = "ReadsNormal";

		public static readonly StringName ObjectScene = "ObjectScene";

		public static readonly StringName UseImposter = "UseImposter";

		public static readonly StringName ImposterScene = "ImposterScene";

		public static readonly StringName SingleplayerOverrideObjectScene = "SingleplayerOverrideObjectScene";

		public static readonly StringName Networked = "Networked";

		public static readonly StringName RandomRotation = "RandomRotation";

		public static readonly StringName RandomRotationMultiplier = "RandomRotationMultiplier";

		public static readonly StringName RandomRotationAroundNormaAxis = "RandomRotationAroundNormaAxis";

		public static readonly StringName AlignWithNormal = "AlignWithNormal";

		public static readonly StringName Freeze = "Freeze";

		public static readonly StringName PushToSurfaceWithNormal = "PushToSurfaceWithNormal";

		public static readonly StringName PushToSurfaceWithNormalAmount = "PushToSurfaceWithNormalAmount";

		public static readonly StringName FrequencySettings = "FrequencySettings";

		public static readonly StringName FrequencySettingIsBool = "FrequencySettingIsBool";

		public static readonly StringName _frequency = "_frequency";

		public static readonly StringName _chance = "_chance";
	}

	public new class SignalName : Generator_SpawnObjectBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene ObjectScene;

	[Export(PropertyHint.None, "")]
	public bool UseImposter;

	[Export(PropertyHint.None, "")]
	public PackedScene ImposterScene;

	[Export(PropertyHint.None, "")]
	public PackedScene SingleplayerOverrideObjectScene;

	[Export(PropertyHint.None, "")]
	public bool Networked = true;

	[Export(PropertyHint.None, "")]
	public bool RandomRotation = true;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationAroundNormaAxis = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public bool AlignWithNormal;

	[Export(PropertyHint.None, "")]
	public bool Freeze;

	[Export(PropertyHint.None, "")]
	public bool PushToSurfaceWithNormal;

	[Export(PropertyHint.None, "")]
	public float PushToSurfaceWithNormalAmount = 3f;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings FrequencySettings;

	[Export(PropertyHint.None, "")]
	public bool FrequencySettingIsBool;

	private CustomGameSettingsOffLowDefaultHigh _frequency;

	private float _chance;

	protected override bool ReadsNormal
	{
		get
		{
			if (!AlignWithNormal)
			{
				return PushToSurfaceWithNormal;
			}
			return true;
		}
	}

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		base.Setup(field, biomeMapping, seed);
		_chance = Chance;
		if (FrequencySettings != CustomGameSettings.None)
		{
			if (FrequencySettingIsBool)
			{
				_frequency = (CustomGameManager.GetGameSettings(FrequencySettings, defaultValue: true) ? CustomGameSettingsOffLowDefaultHigh.Default : CustomGameSettingsOffLowDefaultHigh.Off);
				return;
			}
			_frequency = CustomGameManager.GetGameSettings(FrequencySettings, CustomGameSettingsOffLowDefaultHigh.Default);
			if (_frequency == CustomGameSettingsOffLowDefaultHigh.Low)
			{
				_chance = Chance * CustomGameManager.LowFrequencyMultiplier;
			}
			if (_frequency == CustomGameSettingsOffLowDefaultHigh.High)
			{
				_chance = Chance * CustomGameManager.HighFrequencyMultiplier;
			}
		}
		else
		{
			_frequency = CustomGameSettingsOffLowDefaultHigh.Default;
		}
	}

	protected override float GetChance()
	{
		return _chance;
	}

	protected virtual void OnSpawn(VoxelField3D field, BiomeDepthMapping biomeMapping, Vector3I pos, Vector3 rotation, float depth, byte materialId)
	{
	}

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
	}

	protected override bool ShouldQueueOnMainThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		if (_frequency == CustomGameSettingsOffLowDefaultHigh.Off)
		{
			return false;
		}
		return base.ShouldQueueOnMainThread(field, spawnType, biomeMapping, pos, depth, materialId, normal);
	}

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		Vector3 zero = Vector3.Zero;
		if (RandomRotation && RandomRotationAroundNormaAxis.IsZeroApprox())
		{
			Pcg32 pcg = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(pos));
			zero.X = (float)pcg.Next(0, 360) * RandomRotationMultiplier.X;
			zero.Y = (float)pcg.Next(0, 360) * RandomRotationMultiplier.Y;
			zero.Z = (float)pcg.Next(0, 360) * RandomRotationMultiplier.Z;
		}
		PackedScene packedScene = ObjectScene;
		if (SingleplayerOverrideObjectScene.IsValid() && PlayerManager.Instance.GetAllPlayer().Count == 1)
		{
			packedScene = SingleplayerOverrideObjectScene;
		}
		PackedScene originalScene = packedScene;
		if (UseImposter)
		{
			packedScene = ImposterScene;
		}
		Vector3 pos2 = pos;
		if (PushToSurfaceWithNormal)
		{
			pos2 += (0f - depth) * normal * PushToSurfaceWithNormalAmount;
		}
		OnSpawn(field, biomeMapping, pos, zero, depth, materialId);
		ProceduralCaveComponent.Instance.SpawnProceduralEntity(pos2, !UseImposter && Networked, packedScene, zero, delegate(Node3D node)
		{
			if (node.IsValid())
			{
				if (UseImposter)
				{
					IEntity obj = node as IEntity;
					obj.ImposterReplaceComponent.Scene = originalScene;
					obj.ImposterReplaceComponent.Freeze = Freeze;
				}
				if (Freeze && !UseImposter)
				{
					(node as RigidBody3D).Freeze = true;
				}
				if (AlignWithNormal)
				{
					WaitFrameJob.Create(delegate
					{
						if (node.IsValid() && !normal.IsZeroApprox())
						{
							node.LookAtSafe(node.GlobalPosition + node.GlobalBasis.Z, normal);
							if (!RandomRotationAroundNormaAxis.IsZeroApprox())
							{
								Pcg32 pcg2 = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(pos));
								node.RotateObjectLocal(RandomRotationAroundNormaAxis, Mathf.DegToRad(pcg2.Next(0, 360)));
							}
						}
					}, 1uL);
				}
			}
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetChance, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetChance && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetChance());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetChance)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ObjectScene)
		{
			ObjectScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.UseImposter)
		{
			UseImposter = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ImposterScene)
		{
			ImposterScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SingleplayerOverrideObjectScene)
		{
			SingleplayerOverrideObjectScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			Networked = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.RandomRotationAroundNormaAxis)
		{
			RandomRotationAroundNormaAxis = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.AlignWithNormal)
		{
			AlignWithNormal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Freeze)
		{
			Freeze = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PushToSurfaceWithNormal)
		{
			PushToSurfaceWithNormal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PushToSurfaceWithNormalAmount)
		{
			PushToSurfaceWithNormalAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FrequencySettings)
		{
			FrequencySettings = VariantUtils.ConvertTo<CustomGameSettings>(in value);
			return true;
		}
		if (name == PropertyName.FrequencySettingIsBool)
		{
			FrequencySettingIsBool = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._frequency)
		{
			_frequency = VariantUtils.ConvertTo<CustomGameSettingsOffLowDefaultHigh>(in value);
			return true;
		}
		if (name == PropertyName._chance)
		{
			_chance = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.ObjectScene)
		{
			value = VariantUtils.CreateFrom(in ObjectScene);
			return true;
		}
		if (name == PropertyName.UseImposter)
		{
			value = VariantUtils.CreateFrom(in UseImposter);
			return true;
		}
		if (name == PropertyName.ImposterScene)
		{
			value = VariantUtils.CreateFrom(in ImposterScene);
			return true;
		}
		if (name == PropertyName.SingleplayerOverrideObjectScene)
		{
			value = VariantUtils.CreateFrom(in SingleplayerOverrideObjectScene);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			value = VariantUtils.CreateFrom(in Networked);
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
		if (name == PropertyName.RandomRotationAroundNormaAxis)
		{
			value = VariantUtils.CreateFrom(in RandomRotationAroundNormaAxis);
			return true;
		}
		if (name == PropertyName.AlignWithNormal)
		{
			value = VariantUtils.CreateFrom(in AlignWithNormal);
			return true;
		}
		if (name == PropertyName.Freeze)
		{
			value = VariantUtils.CreateFrom(in Freeze);
			return true;
		}
		if (name == PropertyName.PushToSurfaceWithNormal)
		{
			value = VariantUtils.CreateFrom(in PushToSurfaceWithNormal);
			return true;
		}
		if (name == PropertyName.PushToSurfaceWithNormalAmount)
		{
			value = VariantUtils.CreateFrom(in PushToSurfaceWithNormalAmount);
			return true;
		}
		if (name == PropertyName.FrequencySettings)
		{
			value = VariantUtils.CreateFrom(in FrequencySettings);
			return true;
		}
		if (name == PropertyName.FrequencySettingIsBool)
		{
			value = VariantUtils.CreateFrom(in FrequencySettingIsBool);
			return true;
		}
		if (name == PropertyName._frequency)
		{
			value = VariantUtils.CreateFrom(in _frequency);
			return true;
		}
		if (name == PropertyName._chance)
		{
			value = VariantUtils.CreateFrom(in _chance);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ObjectScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UseImposter, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ImposterScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SingleplayerOverrideObjectScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Networked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RandomRotation, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomRotationMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomRotationAroundNormaAxis, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AlignWithNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Freeze, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PushToSurfaceWithNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PushToSurfaceWithNormalAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.FrequencySettings, PropertyHint.Enum, "None:0,BiomeLength:1,Reverse:2,LowGravity:3,CheckpointAtHydrant:4,DisableDirectRevive:5,DisableHydrantRevive:6,ExplosionRadius:7,ExplosionDamage:8,SingleBiome:9,FixedSeed:10,FallDamage:11,FallRagdoll:12,HighSpeedPickaxe:13,DiggingStrength:14,PackageSpawnRate:15,SnackBoxSpawnRate:16,ReviveSpawnRate:17,InfiniteAmmo:18,WormSpawnFrequency:19,BatKickSpawnFrequency:20,BatBombSpawnFrequency:21,BatEatSpawnFrequency:22,HealthDrain:23,DisableRagdollWhenHitByItems:24,DisableJump:25,DisableGlowsticks:26,DisablePickaxe:27,UseFixedSeed:28,SelectedPreset:29,HazardMine:101,HazardDiggingTrap:102,HazardBonkShroom:103,HazardLavaBubble:104,PlantCucumber:105,PlantWildMint:106,PlantSplashberry:107,ItemFoodHam:200,ItemFoodCannedTuna:201,ItemFoodMilk:202,ItemFoodFreezePop:203,ItemFoodGrapeJuice:204,ItemFoodDeepDishPizza:205,ItemFoodSqueakers:206,ItemDingus:300,ItemArchBean:301,ItemTrineBean:302,ItemSproutPod:303,ItemFoamJar:304,ItemCheeseBomb:305,ItemCloudBomb:306,ItemBomb:308,ItemBeachBomb:309,ItemBoomStick:310,ItemTimeBomb:311,ItemPopFrog:312,ItemLongRangeWarp:313,ItemExtractor:314,ItemMegaphone:315,ItemFlareGun:316,ItemDrillLauncher:317,ItemFoamCannon:318,ItemBeamBlaster:319,ItemZiplineLauncher:320,MaterialStone:400,MaterialCrystals:401,MaterialRockHard:402,MaterialRockSoft:403,MaterialIce:404,MaterialFoam:405,MaterialRubber:406,MaterialBridge:407,MaterialLava:408,MaterialObsidian:409,MaterialTasty:410,MaterialExplosive:411,MaterialSnow:412,MaterialClouds:413,MaterialCarpet:414,MaterialIceHard:415,MaterialRockAsh:416", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.FrequencySettingIsBool, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._frequency, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._chance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ReadsNormal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ObjectScene, Variant.From(in ObjectScene));
		info.AddProperty(PropertyName.UseImposter, Variant.From(in UseImposter));
		info.AddProperty(PropertyName.ImposterScene, Variant.From(in ImposterScene));
		info.AddProperty(PropertyName.SingleplayerOverrideObjectScene, Variant.From(in SingleplayerOverrideObjectScene));
		info.AddProperty(PropertyName.Networked, Variant.From(in Networked));
		info.AddProperty(PropertyName.RandomRotation, Variant.From(in RandomRotation));
		info.AddProperty(PropertyName.RandomRotationMultiplier, Variant.From(in RandomRotationMultiplier));
		info.AddProperty(PropertyName.RandomRotationAroundNormaAxis, Variant.From(in RandomRotationAroundNormaAxis));
		info.AddProperty(PropertyName.AlignWithNormal, Variant.From(in AlignWithNormal));
		info.AddProperty(PropertyName.Freeze, Variant.From(in Freeze));
		info.AddProperty(PropertyName.PushToSurfaceWithNormal, Variant.From(in PushToSurfaceWithNormal));
		info.AddProperty(PropertyName.PushToSurfaceWithNormalAmount, Variant.From(in PushToSurfaceWithNormalAmount));
		info.AddProperty(PropertyName.FrequencySettings, Variant.From(in FrequencySettings));
		info.AddProperty(PropertyName.FrequencySettingIsBool, Variant.From(in FrequencySettingIsBool));
		info.AddProperty(PropertyName._frequency, Variant.From(in _frequency));
		info.AddProperty(PropertyName._chance, Variant.From(in _chance));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ObjectScene, out var value))
		{
			ObjectScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.UseImposter, out var value2))
		{
			UseImposter = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ImposterScene, out var value3))
		{
			ImposterScene = value3.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SingleplayerOverrideObjectScene, out var value4))
		{
			SingleplayerOverrideObjectScene = value4.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Networked, out var value5))
		{
			Networked = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotation, out var value6))
		{
			RandomRotation = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotationMultiplier, out var value7))
		{
			RandomRotationMultiplier = value7.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotationAroundNormaAxis, out var value8))
		{
			RandomRotationAroundNormaAxis = value8.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.AlignWithNormal, out var value9))
		{
			AlignWithNormal = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Freeze, out var value10))
		{
			Freeze = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PushToSurfaceWithNormal, out var value11))
		{
			PushToSurfaceWithNormal = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PushToSurfaceWithNormalAmount, out var value12))
		{
			PushToSurfaceWithNormalAmount = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FrequencySettings, out var value13))
		{
			FrequencySettings = value13.As<CustomGameSettings>();
		}
		if (info.TryGetProperty(PropertyName.FrequencySettingIsBool, out var value14))
		{
			FrequencySettingIsBool = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._frequency, out var value15))
		{
			_frequency = value15.As<CustomGameSettingsOffLowDefaultHigh>();
		}
		if (info.TryGetProperty(PropertyName._chance, out var value16))
		{
			_chance = value16.As<float>();
		}
	}
}
