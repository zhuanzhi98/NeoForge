using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/mode/GameModeCustomConfig.cs")]
public class GameModeCustomConfig : GameModeBaseConfig
{
	public new class MethodName : GameModeBaseConfig.MethodName
	{
		public new static readonly StringName OnRunStart = "OnRunStart";

		public new static readonly StringName OnRunEnd = "OnRunEnd";

		public new static readonly StringName GetWorldSeed = "GetWorldSeed";

		public new static readonly StringName GetBiomeGenerationConfig = "GetBiomeGenerationConfig";

		public new static readonly StringName GetAllowCrowdControl = "GetAllowCrowdControl";

		public new static readonly StringName GetIsSingleBiomeRun = "GetIsSingleBiomeRun";

		public new static readonly StringName ToString = "ToString";
	}

	public new class PropertyName : GameModeBaseConfig.PropertyName
	{
		public static readonly StringName BiomeGenerationConfig = "BiomeGenerationConfig";

		public static readonly StringName BiomeDemoGenerationConfig = "BiomeDemoGenerationConfig";
	}

	public new class SignalName : GameModeBaseConfig.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeGenerationConfig;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeDemoGenerationConfig;

	public override void OnRunStart()
	{
		if (CustomGameManager.Instance.IsValid() && CustomGameManager.Instance.Settings != null)
		{
			Analytics.Track("CustomGameStartNew", GetAnalyticsPackage());
		}
	}

	public override void OnRunEnd(bool success)
	{
	}

	public override int GetWorldSeed()
	{
		int num = GD.RandRange(-10000, 10000);
		if (CustomGameManager.GetGameSettings(CustomGameSettings.UseFixedSeed, defaultValue: false))
		{
			num = CustomGameManager.GetGameSettings(CustomGameSettings.FixedSeed, num);
		}
		return num;
	}

	public override BiomeGenerationConfig GetBiomeGenerationConfig()
	{
		return BiomeGenerationConfig;
	}

	public override bool GetAllowCrowdControl()
	{
		return true;
	}

	public override bool GetIsSingleBiomeRun()
	{
		return CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes) != CustomGameSettingsSingleBiome.AllBiomes;
	}

	public override string ToString()
	{
		return "Custom";
	}

	private AnalyticsCustomGameStart GetAnalyticsPackage()
	{
		AnalyticsCustomGameStart result = new AnalyticsCustomGameStart
		{
			SeedString = CustomGameManager.Instance.FixedSeedString
		};
		if (PlayerManager.Instance.IsValid())
		{
			result.PlayerNum = PlayerManager.Instance.GetAllPlayer().Count;
		}
		if (GameController.Instance.IsValid())
		{
			result.GameplayId = GameController.Instance.SessionId_Gameplay;
		}
		if (GameController.Instance.IsValid())
		{
			result.RunId = GameController.Instance.SessionId_Run;
		}
		result.S1 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BiomeLength, 2);
		result.S2 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.Reverse, 0);
		result.S3 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.LowGravity, 0);
		result.S4 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.CheckpointAtHydrant, 0);
		result.S5 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableDirectRevive, 0);
		result.S6 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableHydrantRevive, 0);
		result.S7 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ExplosionRadius, 100);
		result.S8 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ExplosionDamage, 100);
		result.S9 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SingleBiome, 0);
		result.S10 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.FixedSeed, 0);
		result.S11 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.FallDamage, 2);
		result.S12 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.FallRagdoll, 1);
		result.S13 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HighSpeedPickaxe, 0);
		result.S14 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DiggingStrength, 100);
		result.S15 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PackageSpawnRate, 2);
		result.S16 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SnackBoxSpawnRate, 2);
		result.S17 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ReviveSpawnRate, 2);
		result.S18 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.InfiniteAmmo, 0);
		result.S19 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.WormSpawnFrequency, 2);
		result.S20 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BatKickSpawnFrequency, 2);
		result.S21 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BatBombSpawnFrequency, 2);
		result.S22 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BatEatSpawnFrequency, 2);
		result.S23 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HealthDrain, 0);
		result.S24 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableRagdollWhenHitByItems, 0);
		result.S25 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableJump, 0);
		result.S26 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableGlowsticks, 0);
		result.S27 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisablePickaxe, 0);
		result.S28 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.UseFixedSeed, 0);
		result.S29 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedPreset, 0);
		result.S101 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardMine, 0);
		result.S102 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardDiggingTrap, 0);
		result.S103 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardBonkShroom, 0);
		result.S104 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardLavaBubble, 0);
		result.S105 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PlantCucumber, 0);
		result.S106 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PlantWildMint, 0);
		result.S107 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PlantSplashberry, 0);
		result.S200 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodHam, 0);
		result.S201 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodCannedTuna, 0);
		result.S202 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodMilk, 0);
		result.S203 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodFreezePop, 0);
		result.S204 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodGrapeJuice, 0);
		result.S205 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodDeepDishPizza, 0);
		result.S206 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodSqueakers, 0);
		result.S300 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemDingus, 0);
		result.S301 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemArchBean, 0);
		result.S302 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemTrineBean, 0);
		result.S303 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemSproutPod, 0);
		result.S304 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoamJar, 0);
		result.S305 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemCheeseBomb, 0);
		result.S306 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemCloudBomb, 0);
		result.S307 = 0;
		result.S308 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBomb, 0);
		result.S309 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBeachBomb, 0);
		result.S310 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBoomStick, 0);
		result.S311 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemTimeBomb, 0);
		result.S312 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemPopFrog, 0);
		result.S313 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemLongRangeWarp, 0);
		result.S314 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemExtractor, 0);
		result.S315 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemMegaphone, 0);
		result.S316 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFlareGun, 0);
		result.S317 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemDrillLauncher, 0);
		result.S318 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoamCannon, 0);
		result.S319 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBeamBlaster, 0);
		result.S320 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemZiplineLauncher, 0);
		result.S400 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialStone, 0);
		result.S401 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialCrystals, 1);
		result.S402 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRockHard, 2);
		result.S403 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRockSoft, 3);
		result.S404 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialIce, 4);
		result.S405 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialFoam, 5);
		result.S406 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRubber, 6);
		result.S407 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialBridge, 7);
		result.S408 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialLava, 8);
		result.S409 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialObsidian, 9);
		result.S410 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialTasty, 10);
		result.S411 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialExplosive, 11);
		result.S412 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialSnow, 12);
		result.S413 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialClouds, 13);
		result.S414 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialCarpet, 14);
		result.S415 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialIceHard, 15);
		result.S416 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRockAsh, 16);
		result.Hash = result.GetHash();
		return result;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnRunStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnRunEnd, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "success", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetWorldSeed, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetBiomeGenerationConfig, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetAllowCrowdControl, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetIsSingleBiomeRun, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnRunStart && args.Count == 0)
		{
			OnRunStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRunEnd && args.Count == 1)
		{
			OnRunEnd(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetWorldSeed && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetWorldSeed());
			return true;
		}
		if (method == MethodName.GetBiomeGenerationConfig && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<BiomeGenerationConfig>(GetBiomeGenerationConfig());
			return true;
		}
		if (method == MethodName.GetAllowCrowdControl && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(GetAllowCrowdControl());
			return true;
		}
		if (method == MethodName.GetIsSingleBiomeRun && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(GetIsSingleBiomeRun());
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnRunStart)
		{
			return true;
		}
		if (method == MethodName.OnRunEnd)
		{
			return true;
		}
		if (method == MethodName.GetWorldSeed)
		{
			return true;
		}
		if (method == MethodName.GetBiomeGenerationConfig)
		{
			return true;
		}
		if (method == MethodName.GetAllowCrowdControl)
		{
			return true;
		}
		if (method == MethodName.GetIsSingleBiomeRun)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.BiomeGenerationConfig)
		{
			BiomeGenerationConfig = VariantUtils.ConvertTo<BiomeGenerationConfig>(in value);
			return true;
		}
		if (name == PropertyName.BiomeDemoGenerationConfig)
		{
			BiomeDemoGenerationConfig = VariantUtils.ConvertTo<BiomeGenerationConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BiomeGenerationConfig)
		{
			value = VariantUtils.CreateFrom(in BiomeGenerationConfig);
			return true;
		}
		if (name == PropertyName.BiomeDemoGenerationConfig)
		{
			value = VariantUtils.CreateFrom(in BiomeDemoGenerationConfig);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeGenerationConfig, PropertyHint.ResourceType, "BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeDemoGenerationConfig, PropertyHint.ResourceType, "BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.BiomeGenerationConfig, Variant.From(in BiomeGenerationConfig));
		info.AddProperty(PropertyName.BiomeDemoGenerationConfig, Variant.From(in BiomeDemoGenerationConfig));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BiomeGenerationConfig, out var value))
		{
			BiomeGenerationConfig = value.As<BiomeGenerationConfig>();
		}
		if (info.TryGetProperty(PropertyName.BiomeDemoGenerationConfig, out var value2))
		{
			BiomeDemoGenerationConfig = value2.As<BiomeGenerationConfig>();
		}
	}
}
