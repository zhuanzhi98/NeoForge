using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/RandomWeightedScene.cs")]
public class RandomWeightedScene : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetWeight = "GetWeight";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Scene = "Scene";

		public static readonly StringName Weight = "Weight";

		public static readonly StringName WeightAdvantage = "WeightAdvantage";

		public static readonly StringName WeightDisadvantage = "WeightDisadvantage";

		public static readonly StringName CanDropSingleplayer = "CanDropSingleplayer";

		public static readonly StringName SettingsType = "SettingsType";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public int Weight = 100;

	[Export(PropertyHint.None, "")]
	public int WeightAdvantage = 100;

	[Export(PropertyHint.None, "")]
	public int WeightDisadvantage = 100;

	[Export(PropertyHint.None, "")]
	public bool CanDropSingleplayer = true;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings SettingsType;

	public int GetWeight(DropType type = DropType.Normal)
	{
		if (PlayerManager.Instance.IsValid() && PlayerManager.Instance.GetAllPlayer().Count == 1 && !CanDropSingleplayer)
		{
			return 0;
		}
		if (!CustomGameManager.GetGameSettings(SettingsType, defaultValue: true))
		{
			return 0;
		}
		return type switch
		{
			DropType.Normal => Weight, 
			DropType.Advantage => WeightAdvantage, 
			DropType.Disadvantage => WeightDisadvantage, 
			_ => 0, 
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetWeight, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "type", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetWeight && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(GetWeight(VariantUtils.ConvertTo<DropType>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetWeight)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Scene)
		{
			Scene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Weight)
		{
			Weight = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.WeightAdvantage)
		{
			WeightAdvantage = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.WeightDisadvantage)
		{
			WeightDisadvantage = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CanDropSingleplayer)
		{
			CanDropSingleplayer = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SettingsType)
		{
			SettingsType = VariantUtils.ConvertTo<CustomGameSettings>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Scene)
		{
			value = VariantUtils.CreateFrom(in Scene);
			return true;
		}
		if (name == PropertyName.Weight)
		{
			value = VariantUtils.CreateFrom(in Weight);
			return true;
		}
		if (name == PropertyName.WeightAdvantage)
		{
			value = VariantUtils.CreateFrom(in WeightAdvantage);
			return true;
		}
		if (name == PropertyName.WeightDisadvantage)
		{
			value = VariantUtils.CreateFrom(in WeightDisadvantage);
			return true;
		}
		if (name == PropertyName.CanDropSingleplayer)
		{
			value = VariantUtils.CreateFrom(in CanDropSingleplayer);
			return true;
		}
		if (name == PropertyName.SettingsType)
		{
			value = VariantUtils.CreateFrom(in SettingsType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Scene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Weight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.WeightAdvantage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.WeightDisadvantage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanDropSingleplayer, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.SettingsType, PropertyHint.Enum, "None:0,BiomeLength:1,Reverse:2,LowGravity:3,CheckpointAtHydrant:4,DisableDirectRevive:5,DisableHydrantRevive:6,ExplosionRadius:7,ExplosionDamage:8,SingleBiome:9,FixedSeed:10,FallDamage:11,FallRagdoll:12,HighSpeedPickaxe:13,DiggingStrength:14,PackageSpawnRate:15,SnackBoxSpawnRate:16,ReviveSpawnRate:17,InfiniteAmmo:18,WormSpawnFrequency:19,BatKickSpawnFrequency:20,BatBombSpawnFrequency:21,BatEatSpawnFrequency:22,HealthDrain:23,DisableRagdollWhenHitByItems:24,DisableJump:25,DisableGlowsticks:26,DisablePickaxe:27,UseFixedSeed:28,SelectedPreset:29,HazardMine:101,HazardDiggingTrap:102,HazardBonkShroom:103,HazardLavaBubble:104,PlantCucumber:105,PlantWildMint:106,PlantSplashberry:107,ItemFoodHam:200,ItemFoodCannedTuna:201,ItemFoodMilk:202,ItemFoodFreezePop:203,ItemFoodGrapeJuice:204,ItemFoodDeepDishPizza:205,ItemFoodSqueakers:206,ItemDingus:300,ItemArchBean:301,ItemTrineBean:302,ItemSproutPod:303,ItemFoamJar:304,ItemCheeseBomb:305,ItemCloudBomb:306,ItemBomb:308,ItemBeachBomb:309,ItemBoomStick:310,ItemTimeBomb:311,ItemPopFrog:312,ItemLongRangeWarp:313,ItemExtractor:314,ItemMegaphone:315,ItemFlareGun:316,ItemDrillLauncher:317,ItemFoamCannon:318,ItemBeamBlaster:319,ItemZiplineLauncher:320,MaterialStone:400,MaterialCrystals:401,MaterialRockHard:402,MaterialRockSoft:403,MaterialIce:404,MaterialFoam:405,MaterialRubber:406,MaterialBridge:407,MaterialLava:408,MaterialObsidian:409,MaterialTasty:410,MaterialExplosive:411,MaterialSnow:412,MaterialClouds:413,MaterialCarpet:414,MaterialIceHard:415,MaterialRockAsh:416", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Scene, Variant.From(in Scene));
		info.AddProperty(PropertyName.Weight, Variant.From(in Weight));
		info.AddProperty(PropertyName.WeightAdvantage, Variant.From(in WeightAdvantage));
		info.AddProperty(PropertyName.WeightDisadvantage, Variant.From(in WeightDisadvantage));
		info.AddProperty(PropertyName.CanDropSingleplayer, Variant.From(in CanDropSingleplayer));
		info.AddProperty(PropertyName.SettingsType, Variant.From(in SettingsType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Scene, out var value))
		{
			Scene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Weight, out var value2))
		{
			Weight = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.WeightAdvantage, out var value3))
		{
			WeightAdvantage = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.WeightDisadvantage, out var value4))
		{
			WeightDisadvantage = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CanDropSingleplayer, out var value5))
		{
			CanDropSingleplayer = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SettingsType, out var value6))
		{
			SettingsType = value6.As<CustomGameSettings>();
		}
	}
}
