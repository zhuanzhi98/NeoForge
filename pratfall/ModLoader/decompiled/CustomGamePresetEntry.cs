using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/CustomGamePresetEntry.cs")]
public class CustomGamePresetEntry : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Setting = "Setting";

		public static readonly StringName Value = "Value";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public CustomGameSettings Setting;

	[Export(PropertyHint.None, "")]
	public int Value;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Setting)
		{
			Setting = VariantUtils.ConvertTo<CustomGameSettings>(in value);
			return true;
		}
		if (name == PropertyName.Value)
		{
			Value = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Setting)
		{
			value = VariantUtils.CreateFrom(in Setting);
			return true;
		}
		if (name == PropertyName.Value)
		{
			value = VariantUtils.CreateFrom(in Value);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.Setting, PropertyHint.Enum, "None:0,BiomeLength:1,Reverse:2,LowGravity:3,CheckpointAtHydrant:4,DisableDirectRevive:5,DisableHydrantRevive:6,ExplosionRadius:7,ExplosionDamage:8,SingleBiome:9,FixedSeed:10,FallDamage:11,FallRagdoll:12,HighSpeedPickaxe:13,DiggingStrength:14,PackageSpawnRate:15,SnackBoxSpawnRate:16,ReviveSpawnRate:17,InfiniteAmmo:18,WormSpawnFrequency:19,BatKickSpawnFrequency:20,BatBombSpawnFrequency:21,BatEatSpawnFrequency:22,HealthDrain:23,DisableRagdollWhenHitByItems:24,DisableJump:25,DisableGlowsticks:26,DisablePickaxe:27,UseFixedSeed:28,SelectedPreset:29,HazardMine:101,HazardDiggingTrap:102,HazardBonkShroom:103,HazardLavaBubble:104,PlantCucumber:105,PlantWildMint:106,PlantSplashberry:107,ItemFoodHam:200,ItemFoodCannedTuna:201,ItemFoodMilk:202,ItemFoodFreezePop:203,ItemFoodGrapeJuice:204,ItemFoodDeepDishPizza:205,ItemFoodSqueakers:206,ItemDingus:300,ItemArchBean:301,ItemTrineBean:302,ItemSproutPod:303,ItemFoamJar:304,ItemCheeseBomb:305,ItemCloudBomb:306,ItemBomb:308,ItemBeachBomb:309,ItemBoomStick:310,ItemTimeBomb:311,ItemPopFrog:312,ItemLongRangeWarp:313,ItemExtractor:314,ItemMegaphone:315,ItemFlareGun:316,ItemDrillLauncher:317,ItemFoamCannon:318,ItemBeamBlaster:319,ItemZiplineLauncher:320,MaterialStone:400,MaterialCrystals:401,MaterialRockHard:402,MaterialRockSoft:403,MaterialIce:404,MaterialFoam:405,MaterialRubber:406,MaterialBridge:407,MaterialLava:408,MaterialObsidian:409,MaterialTasty:410,MaterialExplosive:411,MaterialSnow:412,MaterialClouds:413,MaterialCarpet:414,MaterialIceHard:415,MaterialRockAsh:416", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Value, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Setting, Variant.From(in Setting));
		info.AddProperty(PropertyName.Value, Variant.From(in Value));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Setting, out var value))
		{
			Setting = value.As<CustomGameSettings>();
		}
		if (info.TryGetProperty(PropertyName.Value, out var value2))
		{
			Value = value2.As<int>();
		}
	}
}
