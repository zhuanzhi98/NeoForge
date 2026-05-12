namespace PratfallModAPI;

/// <summary>
/// 游戏常量 API — 从反编译提取的 ID / 类型名
/// Mod 开发者可以直接引用这些常量，避免硬编码字符串
/// </summary>
public static class GameAPI
{
    // ==================== 物品 ID ====================
    public static class ItemIds
    {
        // 生物群系参数
        public const int BiomeLength = 1;
        public const int Reverse = 2;
        public const int LowGravity = 3;
        public const int CheckpointAtHydrant = 4;
        public const int DisableDirectRevive = 5;
        public const int DisableHydrantRevive = 6;
        public const int ExplosionRadius = 7;
        public const int ExplosionDamage = 8;
        public const int SingleBiome = 9;
        public const int FixedSeed = 10;
        public const int FallDamage = 11;
        public const int FallRagdoll = 12;
        public const int HighSpeedPickaxe = 13;
        public const int DiggingStrength = 14;
        public const int PackageSpawnRate = 15;
        public const int SnackBoxSpawnRate = 16;
        public const int ReviveSpawnRate = 17;
        public const int InfiniteAmmo = 18;
        public const int WormSpawnFrequency = 19;
        public const int BatKickSpawnFrequency = 20;
        public const int BatBombSpawnFrequency = 21;
        public const int BatEatSpawnFrequency = 22;
        public const int HealthDrain = 23;
        public const int DisableRagdollWhenHitByItems = 24;
        public const int DisableJump = 25;
        public const int DisableGlowsticks = 26;
        public const int DisablePickaxe = 27;
        public const int UseFixedSeed = 28;
        public const int SelectedPreset = 29;

        // 陷阱/危险物 (101~104)
        public const int HazardMine = 101;
        public const int HazardDiggingTrap = 102;
        public const int HazardBonkShroom = 103;
        public const int HazardLavaBubble = 104;

        // 植物 (105~107)
        public const int PlantCucumber = 105;
        public const int PlantWildMint = 106;
        public const int PlantSplashberry = 107;

        // 食物 (200~206)
        public const int ItemFoodHam = 200;
        public const int ItemFoodCannedTuna = 201;
        public const int ItemFoodMilk = 202;
        public const int ItemFoodFreezePop = 203;
        public const int ItemFoodGrapeJuice = 204;
        public const int ItemFoodDeepDishPizza = 205;
        public const int ItemFoodSqueakers = 206;

        // 消耗品/投掷物 (300~320)
        public const int ItemDingus = 300;
        public const int ItemArchBean = 301;
        public const int ItemTrineBean = 302;
        public const int ItemSproutPod = 303;
        public const int ItemFoamJar = 304;
        public const int ItemCheeseBomb = 305;
        public const int ItemCloudBomb = 306;
        public const int ItemBomb = 308;
        public const int ItemBeachBomb = 309;
        public const int ItemBoomStick = 310;
        public const int ItemTimeBomb = 311;
        public const int ItemPopFrog = 312;
        public const int ItemLongRangeWarp = 313;
        public const int ItemExtractor = 314;
        public const int ItemMegaphone = 315;
        public const int ItemFlareGun = 316;
        public const int ItemDrillLauncher = 317;
        public const int ItemFoamCannon = 318;
        public const int ItemBeamBlaster = 319;
        public const int ItemZiplineLauncher = 320;

        // 材质 (400~416)
        public const int MaterialStone = 400;
        public const int MaterialCrystals = 401;
        public const int MaterialRockHard = 402;
        public const int MaterialRockSoft = 403;
        public const int MaterialIce = 404;
        public const int MaterialFoam = 405;
        public const int MaterialRubber = 406;
        public const int MaterialBridge = 407;
        public const int MaterialLava = 408;
        public const int MaterialObsidian = 409;
        public const int MaterialTasty = 410;
        public const int MaterialExplosive = 411;
        public const int MaterialSnow = 412;
        public const int MaterialClouds = 413;
        public const int MaterialCarpet = 414;
        public const int MaterialIceHard = 415;
        public const int MaterialRockAsh = 416;
    }

    // ==================== 装饰 ID ====================
    public static class CosmeticIds
    {
        // 帽子
        public static readonly string[] AllHats = {
            "hat_basic", "hat_crown", "hat_hardhat", "hat_party",
            "hat_pirate", "hat_propeller", "hat_tophat", "hat_wizard",
            "hat_viking", "hat_cowboy", "hat_fedora", "hat_beanie"
        };

        // 面部
        public static readonly string[] AllFaces = {
            "face_default", "face_sunglasses", "face_monocle",
            "face_3d_glasses", "face_aviators", "face_heart_glasses"
        };

        // 身体
        public static readonly string[] AllBodies = {
            "body_default", "body_armor", "body_tuxedo",
            "body_hawaiian", "body_superhero", "body_robot"
        };

        // 所有装饰类型
        public static readonly string[][] AllCosmetics = { AllHats, AllFaces, AllBodies };
    }

    // ==================== 统计 ID ====================
    public static class StatIds
    {
        public const string StatsGameplayHeal = "ID_STATS_GAMEPLAY_HEAL";
        public const string StatsGameplayFallOnFoam = "ID_STATS_FALL_ONTO_FOAM";
        public const string StatsGameplayCheeseStrings = "ID_STATS_CHEESE_STRINGS";
        public const string StatsGameplayBallForDog = "ID_STATS_BALL_FOR_DOG";
        public const string StatsGameplayEatFreezePop = "ID_STATS_EAT_FREEZE_POP";
        public const string StatsGameplayEatGrapeJuice = "ID_STATS_EAT_GRAPE_JUICE";
        public const string StatsRuntimeBehaviorStuckChameleon = "ID_STATS_STUCK_CHAMELEON";
    }

    // ==================== 事件 ID ====================
    public static class EventIds
    {
        public const string Jump = "EventIdJump";
        public const string Teleport = "EventIdTeleport";
        public const string ContactDamage = "EventIdContactDamage";
        public const string RequestStartTeleportEffect = "EventIdRequestStartTeleportEffect";
        public const string TriggerExtractor = "EventIdTriggerExtractor";
        public const string LaserBeamSpawn = "EventIdLaserBeamSpawn";
        public const string DebugShowItem = "EventIdDebugShowItem";
    }

    // ==================== 游戏类型名快捷访问 ====================
    public static class Types
    {
        // 玩家组件 (无命名空间，直接类名)
        public const string FirstPersonMovement = "FirstPersonMovementComponent";
        public const string PlayerHealth = "PlayerHealthComponent";
        public const string PlayerPickaxe = "PlayerPickaxeComponent";
        public const string Inventory = "InventoryComponent";
        public const string PlayerHandSlot = "PlayerHandSlotComponent";
        public const string PlayerCrown = "PlayerCrownComponent";
        public const string PlayerEmote = "PlayerEmoteComponent";
        public const string PlayerCatch = "PlayerCatchComponent";
        public const string PlayerRevive = "PlayerReviveComponent";
        public const string PlayerTeleportEffect = "PlayerTeleportEffectComponent";

        // 交互组件
        public const string InteractablePickupItem = "InteractablePickupItemComponent";
        public const string InteractableSlot = "InteractableSlotComponent";

        // 管理器
        public const string CustomGameManager = "CustomGameManager";
        public const string SpeedrunManager = "SpeedrunManager";

        // 敌人
        public const string BatEat = "BatEatComponent";
        public const string BatKick = "BatKickComponent";
        public const string BatExplode = "BatExplodeComponent";
        public const string GoblinMovement = "GoblinMovementComponent";
        public const string WormMovement = "WormMovementComponent";

        // 环境
        public const string VoxelField = "VoxelFieldComponent";
        public const string Explosion = "ExplosionComponent";
    }
}
