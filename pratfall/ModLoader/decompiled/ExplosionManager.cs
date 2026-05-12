using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/ExplosionManager.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/entity.svg")]
public class ExplosionManager : Node3D, IEntity, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName DoShovel = "DoShovel";

		public static readonly StringName ShovelPosition = "ShovelPosition";

		public static readonly StringName SpawnParticles = "SpawnParticles";

		public static readonly StringName SpawnExplosionInNetwork = "SpawnExplosionInNetwork";

		public static readonly StringName DoExplosionDamage = "DoExplosionDamage";

		public static readonly StringName ChangeMaterialInRadius = "ChangeMaterialInRadius";

		public static readonly StringName DoChangeMaterialInRadius = "DoChangeMaterialInRadius";

		public static readonly StringName PlayWormholeAnimation = "PlayWormholeAnimation";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName ExplosionInstanceScene = "ExplosionInstanceScene";

		public static readonly StringName NumParticlesOnDig = "NumParticlesOnDig";

		public static readonly StringName ParticleSystem = "ParticleSystem";

		public static readonly StringName WormHoleScene = "WormHoleScene";

		public static readonly StringName WormHoleScaleCurve = "WormHoleScaleCurve";

		public static readonly StringName WormHoleAnimationDuration = "WormHoleAnimationDuration";

		public static readonly StringName WormHoleSound = "WormHoleSound";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	public static ExplosionManager Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene ExplosionInstanceScene;

	[Export(PropertyHint.None, "")]
	public int NumParticlesOnDig = 20;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public PackedScene WormHoleScene;

	[Export(PropertyHint.None, "")]
	public Curve WormHoleScaleCurve;

	[Export(PropertyHint.None, "")]
	public float WormHoleAnimationDuration = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip WormHoleSound;

	private NetworkComponent __internalNetworkComponent;

	private ContactListenerComponent __internalContactListenerComponent;

	private GameplayTagComponent __internalGameplayTagComponent;

	private AlignWithVelocityComponent __internalAlignWithVelocityComponent;

	private AnimationTreePhysicsTickComponent __internalAnimationTreePhysicsTickComponent;

	private AudioPlayerComponent __internalAudioPlayerComponent;

	private BatEatComponent __internalBatEatComponent;

	private BatExplodeComponent __internalBatExplodeComponent;

	private BatFlyingMovementComponent __internalBatFlyingMovementComponent;

	private BatKickComponent __internalBatKickComponent;

	private BiomeFlagPoleComponent __internalBiomeFlagPoleComponent;

	private BossHealthComponent __internalBossHealthComponent;

	private BuriedMineComponent __internalBuriedMineComponent;

	private CameraShakeComponent __internalCameraShakeComponent;

	private CameraShakeReceiverComponent __internalCameraShakeReceiverComponent;

	private ChangeLightOverTimeComponent __internalChangeLightOverTimeComponent;

	private ChangeMaterialContinuouslyComponent __internalChangeMaterialContinuouslyComponent;

	private CheckpointStatueComponent __internalCheckpointStatueComponent;

	private ChunkPhysicsObjectComponent __internalChunkPhysicsObjectComponent;

	private CloudRotationComponent __internalCloudRotationComponent;

	private CollisionSoundComponent __internalCollisionSoundComponent;

	private CoreDamageCrackComponent __internalCoreDamageCrackComponent;

	private CoreDeathComponent __internalCoreDeathComponent;

	private PlayerCosmeticsComponent __internalPlayerCosmeticsComponent;

	private CrownFloatComponent __internalCrownFloatComponent;

	private DeathComponent __internalDeathComponent;

	private DepthScoreComponent __internalDepthScoreComponent;

	private DespawnWhenTooFarAwayComponent __internalDespawnWhenTooFarAwayComponent;

	private DestroyEntityBelowYComponent __internalDestroyEntityBelowYComponent;

	private DestroyOnDeathComponent __internalDestroyOnDeathComponent;

	private DiggingMineComponent __internalDiggingMineComponent;

	private DogBarkComponent __internalDogBarkComponent;

	private EmissiveLightComponent __internalEmissiveLightComponent;

	private EmoteComponent __internalEmoteComponent;

	private EnableInteractableOnDugOut __internalEnableInteractableOnDugOut;

	private EnemySpawnerComponent __internalEnemySpawnerComponent;

	private ExplosionComponent __internalExplosionComponent;

	private ExplosionInstanceComponent __internalExplosionInstanceComponent;

	private ExplosionReceiverComponent __internalExplosionReceiverComponent;

	private FirstPersonMovementComponent __internalFirstPersonMovementComponent;

	private FlagPoleItemSpawnComponent __internalFlagPoleItemSpawnComponent;

	private FlickerLightSizeComponent __internalFlickerLightSizeComponent;

	private GamemodeSignComponent __internalGamemodeSignComponent;

	private GameOverOnAllPlayersDeadComponent __internalGameOverOnAllPlayersDeadComponent;

	private GoblinMovementComponent __internalGoblinMovementComponent;

	private GoblinSpawnComponent __internalGoblinSpawnComponent;

	private HatFallPropellerComponent __internalHatFallPropellerComponent;

	private HealOnKillComponent __internalHealOnKillComponent;

	private HitPointsComponent __internalHitPointsComponent;

	private HudMarkerComponent __internalHudMarkerComponent;

	private IconComponent __internalIconComponent;

	private ImposterReplaceComponent __internalImposterReplaceComponent;

	private InteractableAudioPlayerComponent __internalInteractableAudioPlayerComponent;

	private InteractableBounceComponent __internalInteractableBounceComponent;

	private InteractableChameleonBranchComponent __internalInteractableChameleonBranchComponent;

	private InteractableEmissionEnergyCurveComponent __internalInteractableEmissionEnergyCurveComponent;

	private InteractableExplosionComponent __internalInteractableExplosionComponent;

	private InteractableGravityComponent __internalInteractableGravityComponent;

	private InteractableNodeVisibilityComponent __internalInteractableNodeVisibilityComponent;

	private InteractableParticleComponent __internalInteractableParticleComponent;

	private InteractableScaleCurveComponent __internalInteractableScaleCurveComponent;

	private InteractableSpinComponent __internalInteractableSpinComponent;

	private InventoryComponent __internalInventoryComponent;

	private KnockbackOnHitComponent __internalKnockbackOnHitComponent;

	private LifetimeComponent __internalLifetimeComponent;

	private LightBlinkComponent __internalLightBlinkComponent;

	private LineComponent __internalLineComponent;

	private LoadLevelVolumeComponent __internalLoadLevelVolumeComponent;

	private MeshRandomizerComponent __internalMeshRandomizerComponent;

	private NetworkContactComponent __internalNetworkContactComponent;

	private NetworkEntitySpawnComponent __internalNetworkEntitySpawnComponent;

	private NetworkGroupComponent __internalNetworkGroupComponent;

	private NetworkVoicePlayerComponent __internalNetworkVoicePlayerComponent;

	private NodeRandomizerComponent __internalNodeRandomizerComponent;

	private NoFallDamageAreaComponent __internalNoFallDamageAreaComponent;

	private ParticleComponent __internalParticleComponent;

	private PickaxeHittableComponent __internalPickaxeHittableComponent;

	private PickupItemOnDeathComponent __internalPickupItemOnDeathComponent;

	private PlayerAmbientParticleComponent __internalPlayerAmbientParticleComponent;

	private PlayerAnimationComponent __internalPlayerAnimationComponent;

	private PlayerCameraComponent __internalPlayerCameraComponent;

	private PlayerCatchComponent __internalPlayerCatchComponent;

	private PlayerCheckpointComponent __internalPlayerCheckpointComponent;

	private PlayerCollisionComponent __internalPlayerCollisionComponent;

	private PlayerContactDamageComponent __internalPlayerContactDamageComponent;

	private PlayerCrownComponent __internalPlayerCrownComponent;

	private PlayerDamageAreaComponent __internalPlayerDamageAreaComponent;

	private PlayerDropAdvantageComponent __internalPlayerDropAdvantageComponent;

	private PlayerEmoteComponent __internalPlayerEmoteComponent;

	private PlayerFallDamageComponent __internalPlayerFallDamageComponent;

	private PlayerHandSlotComponent __internalPlayerHandSlotComponent;

	private PlayerHealthComponent __internalPlayerHealthComponent;

	private PlayerHealthDrainComponent __internalPlayerHealthDrainComponent;

	private PlayerHonkComponent __internalPlayerHonkComponent;

	private PlayerJourneyRecordComponent __internalPlayerJourneyRecordComponent;

	private PlayerMaterialBootComponent __internalPlayerMaterialBootComponent;

	private PlayerMeshComponent __internalPlayerMeshComponent;

	private PlayerMonitorComponent __internalPlayerMonitorComponent;

	private PlayerMovementSoundComponent __internalPlayerMovementSoundComponent;

	private PlayerPickaxeComponent __internalPlayerPickaxeComponent;

	private PlayerPingingComponent __internalPlayerPingingComponent;

	private PlayerReviveComponent __internalPlayerReviveComponent;

	private PlayerSkeletonComponent __internalPlayerSkeletonComponent;

	private PlayerSlideEffectComponent __internalPlayerSlideEffectComponent;

	private PlayerSpectateOnDeathComponent __internalPlayerSpectateOnDeathComponent;

	private PlayerTeleportEffectComponent __internalPlayerTeleportEffectComponent;

	private PlayerToastComponent __internalPlayerToastComponent;

	private PlayerUnconsciousComponent __internalPlayerUnconsciousComponent;

	private ProceduralCaveComponent __internalProceduralCaveComponent;

	private ProjectileRagdollComponent __internalProjectileRagdollComponent;

	private PuppyColorComponent __internalPuppyColorComponent;

	private RagdollComponent __internalRagdollComponent;

	private RandomBarkComponent __internalRandomBarkComponent;

	private RandomScaleSeedPositionComponent __internalRandomScaleSeedPositionComponent;

	private ReviveOnKillComponent __internalReviveOnKillComponent;

	private RotateComponent __internalRotateComponent;

	private ScreenshotComponent __internalScreenshotComponent;

	private ShakeComponent __internalShakeComponent;

	private SpawnEntityOnDeathComponent __internalSpawnEntityOnDeathComponent;

	private SpawnGrenadesOnExplosionComponent __internalSpawnGrenadesOnExplosionComponent;

	private SpittingEnemyComponent __internalSpittingEnemyComponent;

	private StickyComponent __internalStickyComponent;

	private StunAreaComponent __internalStunAreaComponent;

	private TalkAnimationBlendComponent __internalTalkAnimationBlendComponent;

	private ThrowFlareComponent __internalThrowFlareComponent;

	private TrackerHatNumberComponent __internalTrackerHatNumberComponent;

	private VoxelFieldComponent __internalVoxelFieldComponent;

	private WaterBubbleComponent __internalWaterBubbleComponent;

	private WinGameOnDeathComponent __internalWinGameOnDeathComponent;

	private WorldEnvironmentBlendComponent __internalWorldEnvironmentBlendComponent;

	private WorldEnvironmentSettingsComponent __internalWorldEnvironmentSettingsComponent;

	private WormMovementComponent __internalWormMovementComponent;

	private WormSpawnComponent __internalWormSpawnComponent;

	private ZiplineComponent __internalZiplineComponent;

	private ZiplineUserComponent __internalZiplineUserComponent;

	private InteractableColliderTrackingComponent __internalInteractableColliderTrackingComponent;

	private InteractableComponent __internalInteractableComponent;

	private InteractableHolderComponent __internalInteractableHolderComponent;

	private GenerateBlobOnContactComponent __internalGenerateBlobOnContactComponent;

	private GenerateBridgeTrajectoryComponent __internalGenerateBridgeTrajectoryComponent;

	private GenerateSpikeOnBounceComponent __internalGenerateSpikeOnBounceComponent;

	private InteractableActivateFreezeBootComponent __internalInteractableActivateFreezeBootComponent;

	private InteractableBatteryComponent __internalInteractableBatteryComponent;

	private InteractableCameraComponent __internalInteractableCameraComponent;

	private InteractableCrownComponent __internalInteractableCrownComponent;

	private InteractableDrillerComponent __internalInteractableDrillerComponent;

	private InteractableDrillLauncherComponent __internalInteractableDrillLauncherComponent;

	private InteractableExtractorComponent __internalInteractableExtractorComponent;

	private InteractableFeedFoodToPlayer __internalInteractableFeedFoodToPlayer;

	private InteractableFlareComponent __internalInteractableFlareComponent;

	private InteractableFoodVoiceModifierComponent __internalInteractableFoodVoiceModifierComponent;

	private InteractableGravityModifierComponent __internalInteractableGravityModifierComponent;

	private InteractableGrenadeComponent __internalInteractableGrenadeComponent;

	private InteractableGunComponent __internalInteractableGunComponent;

	private InteractableHealthPotionComponent __internalInteractableHealthPotionComponent;

	private InteractableLaserGunComponent __internalInteractableLaserGunComponent;

	private InteractableLoadLevelComponent __internalInteractableLoadLevelComponent;

	private InteractableMegaphoneComponent __internalInteractableMegaphoneComponent;

	private InteractablePickupItemComponent __internalInteractablePickupItemComponent;

	private InteractablePlaySoundComponent __internalInteractablePlaySoundComponent;

	private InteractableReviveAllComponent __internalInteractableReviveAllComponent;

	private InteractableSetUnconsciousComponent __internalInteractableSetUnconsciousComponent;

	private InteractableShowCharacterEditorComponent __internalInteractableShowCharacterEditorComponent;

	private InteractableShowGameCustomizerComponent __internalInteractableShowGameCustomizerComponent;

	private InteractableShowInviteOverlayComponent __internalInteractableShowInviteOverlayComponent;

	private InteractableSpawnerComponent __internalInteractableSpawnerComponent;

	private InteractableStartDrillerComponent __internalInteractableStartDrillerComponent;

	private InteractableTeleporterComponent __internalInteractableTeleporterComponent;

	private InteractableTreasureChestComponent __internalInteractableTreasureChestComponent;

	private InteractableUnlockDogBallAchievementComponent __internalInteractableUnlockDogBallAchievementComponent;

	private InteractableWinComponent __internalInteractableWinComponent;

	private InteractableZiplineLauncherComponent __internalInteractableZiplineLauncherComponent;

	private InverseExplosionSnakeComponent __internalInverseExplosionSnakeComponent;

	private SpawnMeshOnBounceComponent __internalSpawnMeshOnBounceComponent;

	private InteractionComponent __internalInteractionComponent;

	private NetworkTransformComponent __internalNetworkTransformComponent;

	private RotateHolderComponent __internalRotateHolderComponent;

	private ChunkEntityComponent __internalChunkEntityComponent;

	private ChunkLoaderComponent __internalChunkLoaderComponent;

	private VoxelFieldInstance __internalVoxelFieldInstance;

	private TestComponent __internalTestComponent;

	private StatsRuntimeComponent __internalStatsRuntimeComponent;

	public System.Collections.Generic.Dictionary<int, IComponent> Components { get; } = new System.Collections.Generic.Dictionary<int, IComponent>(IEntity.DefaultComponentsDictCapacity);

	public NetworkComponent NetworkComponent => EcsHelper.GetComponentRef(ref __internalNetworkComponent, this, ComponentType.NetworkComponent);

	public ContactListenerComponent ContactListenerComponent => EcsHelper.GetComponentRef(ref __internalContactListenerComponent, this, ComponentType.ContactListenerComponent);

	public GameplayTagComponent GameplayTagComponent => EcsHelper.GetComponentRef(ref __internalGameplayTagComponent, this, ComponentType.GameplayTagComponent);

	public AlignWithVelocityComponent AlignWithVelocityComponent => EcsHelper.GetComponentRef(ref __internalAlignWithVelocityComponent, this, ComponentType.AlignWithVelocityComponent);

	public AnimationTreePhysicsTickComponent AnimationTreePhysicsTickComponent => EcsHelper.GetComponentRef(ref __internalAnimationTreePhysicsTickComponent, this, ComponentType.AnimationTreePhysicsTickComponent);

	public AudioPlayerComponent AudioPlayerComponent => EcsHelper.GetComponentRef(ref __internalAudioPlayerComponent, this, ComponentType.AudioPlayerComponent);

	public BatEatComponent BatEatComponent => EcsHelper.GetComponentRef(ref __internalBatEatComponent, this, ComponentType.BatEatComponent);

	public BatExplodeComponent BatExplodeComponent => EcsHelper.GetComponentRef(ref __internalBatExplodeComponent, this, ComponentType.BatExplodeComponent);

	public BatFlyingMovementComponent BatFlyingMovementComponent => EcsHelper.GetComponentRef(ref __internalBatFlyingMovementComponent, this, ComponentType.BatFlyingMovementComponent);

	public BatKickComponent BatKickComponent => EcsHelper.GetComponentRef(ref __internalBatKickComponent, this, ComponentType.BatKickComponent);

	public BiomeFlagPoleComponent BiomeFlagPoleComponent => EcsHelper.GetComponentRef(ref __internalBiomeFlagPoleComponent, this, ComponentType.BiomeFlagPoleComponent);

	public BossHealthComponent BossHealthComponent => EcsHelper.GetComponentRef(ref __internalBossHealthComponent, this, ComponentType.BossHealthComponent);

	public BuriedMineComponent BuriedMineComponent => EcsHelper.GetComponentRef(ref __internalBuriedMineComponent, this, ComponentType.BuriedMineComponent);

	public CameraShakeComponent CameraShakeComponent => EcsHelper.GetComponentRef(ref __internalCameraShakeComponent, this, ComponentType.CameraShakeComponent);

	public CameraShakeReceiverComponent CameraShakeReceiverComponent => EcsHelper.GetComponentRef(ref __internalCameraShakeReceiverComponent, this, ComponentType.CameraShakeReceiverComponent);

	public ChangeLightOverTimeComponent ChangeLightOverTimeComponent => EcsHelper.GetComponentRef(ref __internalChangeLightOverTimeComponent, this, ComponentType.ChangeLightOverTimeComponent);

	public ChangeMaterialContinuouslyComponent ChangeMaterialContinuouslyComponent => EcsHelper.GetComponentRef(ref __internalChangeMaterialContinuouslyComponent, this, ComponentType.ChangeMaterialContinuouslyComponent);

	public CheckpointStatueComponent CheckpointStatueComponent => EcsHelper.GetComponentRef(ref __internalCheckpointStatueComponent, this, ComponentType.CheckpointStatueComponent);

	public ChunkPhysicsObjectComponent ChunkPhysicsObjectComponent => EcsHelper.GetComponentRef(ref __internalChunkPhysicsObjectComponent, this, ComponentType.ChunkPhysicsObjectComponent);

	public CloudRotationComponent CloudRotationComponent => EcsHelper.GetComponentRef(ref __internalCloudRotationComponent, this, ComponentType.CloudRotationComponent);

	public CollisionSoundComponent CollisionSoundComponent => EcsHelper.GetComponentRef(ref __internalCollisionSoundComponent, this, ComponentType.CollisionSoundComponent);

	public CoreDamageCrackComponent CoreDamageCrackComponent => EcsHelper.GetComponentRef(ref __internalCoreDamageCrackComponent, this, ComponentType.CoreDamageCrackComponent);

	public CoreDeathComponent CoreDeathComponent => EcsHelper.GetComponentRef(ref __internalCoreDeathComponent, this, ComponentType.CoreDeathComponent);

	public PlayerCosmeticsComponent PlayerCosmeticsComponent => EcsHelper.GetComponentRef(ref __internalPlayerCosmeticsComponent, this, ComponentType.PlayerCosmeticsComponent);

	public CrownFloatComponent CrownFloatComponent => EcsHelper.GetComponentRef(ref __internalCrownFloatComponent, this, ComponentType.CrownFloatComponent);

	public DeathComponent DeathComponent => EcsHelper.GetComponentRef(ref __internalDeathComponent, this, ComponentType.DeathComponent);

	public DepthScoreComponent DepthScoreComponent => EcsHelper.GetComponentRef(ref __internalDepthScoreComponent, this, ComponentType.DepthScoreComponent);

	public DespawnWhenTooFarAwayComponent DespawnWhenTooFarAwayComponent => EcsHelper.GetComponentRef(ref __internalDespawnWhenTooFarAwayComponent, this, ComponentType.DespawnWhenTooFarAwayComponent);

	public DestroyEntityBelowYComponent DestroyEntityBelowYComponent => EcsHelper.GetComponentRef(ref __internalDestroyEntityBelowYComponent, this, ComponentType.DestroyEntityBelowYComponent);

	public DestroyOnDeathComponent DestroyOnDeathComponent => EcsHelper.GetComponentRef(ref __internalDestroyOnDeathComponent, this, ComponentType.DestroyOnDeathComponent);

	public DiggingMineComponent DiggingMineComponent => EcsHelper.GetComponentRef(ref __internalDiggingMineComponent, this, ComponentType.DiggingMineComponent);

	public DogBarkComponent DogBarkComponent => EcsHelper.GetComponentRef(ref __internalDogBarkComponent, this, ComponentType.DogBarkComponent);

	public EmissiveLightComponent EmissiveLightComponent => EcsHelper.GetComponentRef(ref __internalEmissiveLightComponent, this, ComponentType.EmissiveLightComponent);

	public EmoteComponent EmoteComponent => EcsHelper.GetComponentRef(ref __internalEmoteComponent, this, ComponentType.EmoteComponent);

	public EnableInteractableOnDugOut EnableInteractableOnDugOut => EcsHelper.GetComponentRef(ref __internalEnableInteractableOnDugOut, this, ComponentType.EnableInteractableOnDugOut);

	public EnemySpawnerComponent EnemySpawnerComponent => EcsHelper.GetComponentRef(ref __internalEnemySpawnerComponent, this, ComponentType.EnemySpawnerComponent);

	public ExplosionComponent ExplosionComponent => EcsHelper.GetComponentRef(ref __internalExplosionComponent, this, ComponentType.ExplosionComponent);

	public ExplosionInstanceComponent ExplosionInstanceComponent => EcsHelper.GetComponentRef(ref __internalExplosionInstanceComponent, this, ComponentType.ExplosionInstanceComponent);

	public ExplosionReceiverComponent ExplosionReceiverComponent => EcsHelper.GetComponentRef(ref __internalExplosionReceiverComponent, this, ComponentType.ExplosionReceiverComponent);

	public FirstPersonMovementComponent FirstPersonMovementComponent => EcsHelper.GetComponentRef(ref __internalFirstPersonMovementComponent, this, ComponentType.FirstPersonMovementComponent);

	public FlagPoleItemSpawnComponent FlagPoleItemSpawnComponent => EcsHelper.GetComponentRef(ref __internalFlagPoleItemSpawnComponent, this, ComponentType.FlagPoleItemSpawnComponent);

	public FlickerLightSizeComponent FlickerLightSizeComponent => EcsHelper.GetComponentRef(ref __internalFlickerLightSizeComponent, this, ComponentType.FlickerLightSizeComponent);

	public GamemodeSignComponent GamemodeSignComponent => EcsHelper.GetComponentRef(ref __internalGamemodeSignComponent, this, ComponentType.GamemodeSignComponent);

	public GameOverOnAllPlayersDeadComponent GameOverOnAllPlayersDeadComponent => EcsHelper.GetComponentRef(ref __internalGameOverOnAllPlayersDeadComponent, this, ComponentType.GameOverOnAllPlayersDeadComponent);

	public GoblinMovementComponent GoblinMovementComponent => EcsHelper.GetComponentRef(ref __internalGoblinMovementComponent, this, ComponentType.GoblinMovementComponent);

	public GoblinSpawnComponent GoblinSpawnComponent => EcsHelper.GetComponentRef(ref __internalGoblinSpawnComponent, this, ComponentType.GoblinSpawnComponent);

	public HatFallPropellerComponent HatFallPropellerComponent => EcsHelper.GetComponentRef(ref __internalHatFallPropellerComponent, this, ComponentType.HatFallPropellerComponent);

	public HealOnKillComponent HealOnKillComponent => EcsHelper.GetComponentRef(ref __internalHealOnKillComponent, this, ComponentType.HealOnKillComponent);

	public HitPointsComponent HitPointsComponent => EcsHelper.GetComponentRef(ref __internalHitPointsComponent, this, ComponentType.HitPointsComponent);

	public HudMarkerComponent HudMarkerComponent => EcsHelper.GetComponentRef(ref __internalHudMarkerComponent, this, ComponentType.HudMarkerComponent);

	public IconComponent IconComponent => EcsHelper.GetComponentRef(ref __internalIconComponent, this, ComponentType.IconComponent);

	public ImposterReplaceComponent ImposterReplaceComponent => EcsHelper.GetComponentRef(ref __internalImposterReplaceComponent, this, ComponentType.ImposterReplaceComponent);

	public InteractableAudioPlayerComponent InteractableAudioPlayerComponent => EcsHelper.GetComponentRef(ref __internalInteractableAudioPlayerComponent, this, ComponentType.InteractableAudioPlayerComponent);

	public InteractableBounceComponent InteractableBounceComponent => EcsHelper.GetComponentRef(ref __internalInteractableBounceComponent, this, ComponentType.InteractableBounceComponent);

	public InteractableChameleonBranchComponent InteractableChameleonBranchComponent => EcsHelper.GetComponentRef(ref __internalInteractableChameleonBranchComponent, this, ComponentType.InteractableChameleonBranchComponent);

	public InteractableEmissionEnergyCurveComponent InteractableEmissionEnergyCurveComponent => EcsHelper.GetComponentRef(ref __internalInteractableEmissionEnergyCurveComponent, this, ComponentType.InteractableEmissionEnergyCurveComponent);

	public InteractableExplosionComponent InteractableExplosionComponent => EcsHelper.GetComponentRef(ref __internalInteractableExplosionComponent, this, ComponentType.InteractableExplosionComponent);

	public InteractableGravityComponent InteractableGravityComponent => EcsHelper.GetComponentRef(ref __internalInteractableGravityComponent, this, ComponentType.InteractableGravityComponent);

	public InteractableNodeVisibilityComponent InteractableNodeVisibilityComponent => EcsHelper.GetComponentRef(ref __internalInteractableNodeVisibilityComponent, this, ComponentType.InteractableNodeVisibilityComponent);

	public InteractableParticleComponent InteractableParticleComponent => EcsHelper.GetComponentRef(ref __internalInteractableParticleComponent, this, ComponentType.InteractableParticleComponent);

	public InteractableScaleCurveComponent InteractableScaleCurveComponent => EcsHelper.GetComponentRef(ref __internalInteractableScaleCurveComponent, this, ComponentType.InteractableScaleCurveComponent);

	public InteractableSpinComponent InteractableSpinComponent => EcsHelper.GetComponentRef(ref __internalInteractableSpinComponent, this, ComponentType.InteractableSpinComponent);

	public InventoryComponent InventoryComponent => EcsHelper.GetComponentRef(ref __internalInventoryComponent, this, ComponentType.InventoryComponent);

	public KnockbackOnHitComponent KnockbackOnHitComponent => EcsHelper.GetComponentRef(ref __internalKnockbackOnHitComponent, this, ComponentType.KnockbackOnHitComponent);

	public LifetimeComponent LifetimeComponent => EcsHelper.GetComponentRef(ref __internalLifetimeComponent, this, ComponentType.LifetimeComponent);

	public LightBlinkComponent LightBlinkComponent => EcsHelper.GetComponentRef(ref __internalLightBlinkComponent, this, ComponentType.LightBlinkComponent);

	public LineComponent LineComponent => EcsHelper.GetComponentRef(ref __internalLineComponent, this, ComponentType.LineComponent);

	public LoadLevelVolumeComponent LoadLevelVolumeComponent => EcsHelper.GetComponentRef(ref __internalLoadLevelVolumeComponent, this, ComponentType.LoadLevelVolumeComponent);

	public MeshRandomizerComponent MeshRandomizerComponent => EcsHelper.GetComponentRef(ref __internalMeshRandomizerComponent, this, ComponentType.MeshRandomizerComponent);

	public NetworkContactComponent NetworkContactComponent => EcsHelper.GetComponentRef(ref __internalNetworkContactComponent, this, ComponentType.NetworkContactComponent);

	public NetworkEntitySpawnComponent NetworkEntitySpawnComponent => EcsHelper.GetComponentRef(ref __internalNetworkEntitySpawnComponent, this, ComponentType.NetworkEntitySpawnComponent);

	public NetworkGroupComponent NetworkGroupComponent => EcsHelper.GetComponentRef(ref __internalNetworkGroupComponent, this, ComponentType.NetworkGroupComponent);

	public NetworkVoicePlayerComponent NetworkVoicePlayerComponent => EcsHelper.GetComponentRef(ref __internalNetworkVoicePlayerComponent, this, ComponentType.NetworkVoicePlayerComponent);

	public NodeRandomizerComponent NodeRandomizerComponent => EcsHelper.GetComponentRef(ref __internalNodeRandomizerComponent, this, ComponentType.NodeRandomizerComponent);

	public NoFallDamageAreaComponent NoFallDamageAreaComponent => EcsHelper.GetComponentRef(ref __internalNoFallDamageAreaComponent, this, ComponentType.NoFallDamageAreaComponent);

	public ParticleComponent ParticleComponent => EcsHelper.GetComponentRef(ref __internalParticleComponent, this, ComponentType.ParticleComponent);

	public PickaxeHittableComponent PickaxeHittableComponent => EcsHelper.GetComponentRef(ref __internalPickaxeHittableComponent, this, ComponentType.PickaxeHittableComponent);

	public PickupItemOnDeathComponent PickupItemOnDeathComponent => EcsHelper.GetComponentRef(ref __internalPickupItemOnDeathComponent, this, ComponentType.PickupItemOnDeathComponent);

	public PlayerAmbientParticleComponent PlayerAmbientParticleComponent => EcsHelper.GetComponentRef(ref __internalPlayerAmbientParticleComponent, this, ComponentType.PlayerAmbientParticleComponent);

	public PlayerAnimationComponent PlayerAnimationComponent => EcsHelper.GetComponentRef(ref __internalPlayerAnimationComponent, this, ComponentType.PlayerAnimationComponent);

	public PlayerCameraComponent PlayerCameraComponent => EcsHelper.GetComponentRef(ref __internalPlayerCameraComponent, this, ComponentType.PlayerCameraComponent);

	public PlayerCatchComponent PlayerCatchComponent => EcsHelper.GetComponentRef(ref __internalPlayerCatchComponent, this, ComponentType.PlayerCatchComponent);

	public PlayerCheckpointComponent PlayerCheckpointComponent => EcsHelper.GetComponentRef(ref __internalPlayerCheckpointComponent, this, ComponentType.PlayerCheckpointComponent);

	public PlayerCollisionComponent PlayerCollisionComponent => EcsHelper.GetComponentRef(ref __internalPlayerCollisionComponent, this, ComponentType.PlayerCollisionComponent);

	public PlayerContactDamageComponent PlayerContactDamageComponent => EcsHelper.GetComponentRef(ref __internalPlayerContactDamageComponent, this, ComponentType.PlayerContactDamageComponent);

	public PlayerCrownComponent PlayerCrownComponent => EcsHelper.GetComponentRef(ref __internalPlayerCrownComponent, this, ComponentType.PlayerCrownComponent);

	public PlayerDamageAreaComponent PlayerDamageAreaComponent => EcsHelper.GetComponentRef(ref __internalPlayerDamageAreaComponent, this, ComponentType.PlayerDamageAreaComponent);

	public PlayerDropAdvantageComponent PlayerDropAdvantageComponent => EcsHelper.GetComponentRef(ref __internalPlayerDropAdvantageComponent, this, ComponentType.PlayerDropAdvantageComponent);

	public PlayerEmoteComponent PlayerEmoteComponent => EcsHelper.GetComponentRef(ref __internalPlayerEmoteComponent, this, ComponentType.PlayerEmoteComponent);

	public PlayerFallDamageComponent PlayerFallDamageComponent => EcsHelper.GetComponentRef(ref __internalPlayerFallDamageComponent, this, ComponentType.PlayerFallDamageComponent);

	public PlayerHandSlotComponent PlayerHandSlotComponent => EcsHelper.GetComponentRef(ref __internalPlayerHandSlotComponent, this, ComponentType.PlayerHandSlotComponent);

	public PlayerHealthComponent PlayerHealthComponent => EcsHelper.GetComponentRef(ref __internalPlayerHealthComponent, this, ComponentType.PlayerHealthComponent);

	public PlayerHealthDrainComponent PlayerHealthDrainComponent => EcsHelper.GetComponentRef(ref __internalPlayerHealthDrainComponent, this, ComponentType.PlayerHealthDrainComponent);

	public PlayerHonkComponent PlayerHonkComponent => EcsHelper.GetComponentRef(ref __internalPlayerHonkComponent, this, ComponentType.PlayerHonkComponent);

	public PlayerJourneyRecordComponent PlayerJourneyRecordComponent => EcsHelper.GetComponentRef(ref __internalPlayerJourneyRecordComponent, this, ComponentType.PlayerJourneyRecordComponent);

	public PlayerMaterialBootComponent PlayerMaterialBootComponent => EcsHelper.GetComponentRef(ref __internalPlayerMaterialBootComponent, this, ComponentType.PlayerMaterialBootComponent);

	public PlayerMeshComponent PlayerMeshComponent => EcsHelper.GetComponentRef(ref __internalPlayerMeshComponent, this, ComponentType.PlayerMeshComponent);

	public PlayerMonitorComponent PlayerMonitorComponent => EcsHelper.GetComponentRef(ref __internalPlayerMonitorComponent, this, ComponentType.PlayerMonitorComponent);

	public PlayerMovementSoundComponent PlayerMovementSoundComponent => EcsHelper.GetComponentRef(ref __internalPlayerMovementSoundComponent, this, ComponentType.PlayerMovementSoundComponent);

	public PlayerPickaxeComponent PlayerPickaxeComponent => EcsHelper.GetComponentRef(ref __internalPlayerPickaxeComponent, this, ComponentType.PlayerPickaxeComponent);

	public PlayerPingingComponent PlayerPingingComponent => EcsHelper.GetComponentRef(ref __internalPlayerPingingComponent, this, ComponentType.PlayerPingingComponent);

	public PlayerReviveComponent PlayerReviveComponent => EcsHelper.GetComponentRef(ref __internalPlayerReviveComponent, this, ComponentType.PlayerReviveComponent);

	public PlayerSkeletonComponent PlayerSkeletonComponent => EcsHelper.GetComponentRef(ref __internalPlayerSkeletonComponent, this, ComponentType.PlayerSkeletonComponent);

	public PlayerSlideEffectComponent PlayerSlideEffectComponent => EcsHelper.GetComponentRef(ref __internalPlayerSlideEffectComponent, this, ComponentType.PlayerSlideEffectComponent);

	public PlayerSpectateOnDeathComponent PlayerSpectateOnDeathComponent => EcsHelper.GetComponentRef(ref __internalPlayerSpectateOnDeathComponent, this, ComponentType.PlayerSpectateOnDeathComponent);

	public PlayerTeleportEffectComponent PlayerTeleportEffectComponent => EcsHelper.GetComponentRef(ref __internalPlayerTeleportEffectComponent, this, ComponentType.PlayerTeleportEffectComponent);

	public PlayerToastComponent PlayerToastComponent => EcsHelper.GetComponentRef(ref __internalPlayerToastComponent, this, ComponentType.PlayerToastComponent);

	public PlayerUnconsciousComponent PlayerUnconsciousComponent => EcsHelper.GetComponentRef(ref __internalPlayerUnconsciousComponent, this, ComponentType.PlayerUnconsciousComponent);

	public ProceduralCaveComponent ProceduralCaveComponent => EcsHelper.GetComponentRef(ref __internalProceduralCaveComponent, this, ComponentType.ProceduralCaveComponent);

	public ProjectileRagdollComponent ProjectileRagdollComponent => EcsHelper.GetComponentRef(ref __internalProjectileRagdollComponent, this, ComponentType.ProjectileRagdollComponent);

	public PuppyColorComponent PuppyColorComponent => EcsHelper.GetComponentRef(ref __internalPuppyColorComponent, this, ComponentType.PuppyColorComponent);

	public RagdollComponent RagdollComponent => EcsHelper.GetComponentRef(ref __internalRagdollComponent, this, ComponentType.RagdollComponent);

	public RandomBarkComponent RandomBarkComponent => EcsHelper.GetComponentRef(ref __internalRandomBarkComponent, this, ComponentType.RandomBarkComponent);

	public RandomScaleSeedPositionComponent RandomScaleSeedPositionComponent => EcsHelper.GetComponentRef(ref __internalRandomScaleSeedPositionComponent, this, ComponentType.RandomScaleSeedPositionComponent);

	public ReviveOnKillComponent ReviveOnKillComponent => EcsHelper.GetComponentRef(ref __internalReviveOnKillComponent, this, ComponentType.ReviveOnKillComponent);

	public RotateComponent RotateComponent => EcsHelper.GetComponentRef(ref __internalRotateComponent, this, ComponentType.RotateComponent);

	public ScreenshotComponent ScreenshotComponent => EcsHelper.GetComponentRef(ref __internalScreenshotComponent, this, ComponentType.ScreenshotComponent);

	public ShakeComponent ShakeComponent => EcsHelper.GetComponentRef(ref __internalShakeComponent, this, ComponentType.ShakeComponent);

	public SpawnEntityOnDeathComponent SpawnEntityOnDeathComponent => EcsHelper.GetComponentRef(ref __internalSpawnEntityOnDeathComponent, this, ComponentType.SpawnEntityOnDeathComponent);

	public SpawnGrenadesOnExplosionComponent SpawnGrenadesOnExplosionComponent => EcsHelper.GetComponentRef(ref __internalSpawnGrenadesOnExplosionComponent, this, ComponentType.SpawnGrenadesOnExplosionComponent);

	public SpittingEnemyComponent SpittingEnemyComponent => EcsHelper.GetComponentRef(ref __internalSpittingEnemyComponent, this, ComponentType.SpittingEnemyComponent);

	public StickyComponent StickyComponent => EcsHelper.GetComponentRef(ref __internalStickyComponent, this, ComponentType.StickyComponent);

	public StunAreaComponent StunAreaComponent => EcsHelper.GetComponentRef(ref __internalStunAreaComponent, this, ComponentType.StunAreaComponent);

	public TalkAnimationBlendComponent TalkAnimationBlendComponent => EcsHelper.GetComponentRef(ref __internalTalkAnimationBlendComponent, this, ComponentType.TalkAnimationBlendComponent);

	public ThrowFlareComponent ThrowFlareComponent => EcsHelper.GetComponentRef(ref __internalThrowFlareComponent, this, ComponentType.ThrowFlareComponent);

	public TrackerHatNumberComponent TrackerHatNumberComponent => EcsHelper.GetComponentRef(ref __internalTrackerHatNumberComponent, this, ComponentType.TrackerHatNumberComponent);

	public VoxelFieldComponent VoxelFieldComponent => EcsHelper.GetComponentRef(ref __internalVoxelFieldComponent, this, ComponentType.VoxelFieldComponent);

	public WaterBubbleComponent WaterBubbleComponent => EcsHelper.GetComponentRef(ref __internalWaterBubbleComponent, this, ComponentType.WaterBubbleComponent);

	public WinGameOnDeathComponent WinGameOnDeathComponent => EcsHelper.GetComponentRef(ref __internalWinGameOnDeathComponent, this, ComponentType.WinGameOnDeathComponent);

	public WorldEnvironmentBlendComponent WorldEnvironmentBlendComponent => EcsHelper.GetComponentRef(ref __internalWorldEnvironmentBlendComponent, this, ComponentType.WorldEnvironmentBlendComponent);

	public WorldEnvironmentSettingsComponent WorldEnvironmentSettingsComponent => EcsHelper.GetComponentRef(ref __internalWorldEnvironmentSettingsComponent, this, ComponentType.WorldEnvironmentSettingsComponent);

	public WormMovementComponent WormMovementComponent => EcsHelper.GetComponentRef(ref __internalWormMovementComponent, this, ComponentType.WormMovementComponent);

	public WormSpawnComponent WormSpawnComponent => EcsHelper.GetComponentRef(ref __internalWormSpawnComponent, this, ComponentType.WormSpawnComponent);

	public ZiplineComponent ZiplineComponent => EcsHelper.GetComponentRef(ref __internalZiplineComponent, this, ComponentType.ZiplineComponent);

	public ZiplineUserComponent ZiplineUserComponent => EcsHelper.GetComponentRef(ref __internalZiplineUserComponent, this, ComponentType.ZiplineUserComponent);

	public InteractableColliderTrackingComponent InteractableColliderTrackingComponent => EcsHelper.GetComponentRef(ref __internalInteractableColliderTrackingComponent, this, ComponentType.InteractableColliderTrackingComponent);

	public InteractableComponent InteractableComponent => EcsHelper.GetComponentRef(ref __internalInteractableComponent, this, ComponentType.InteractableComponent);

	public InteractableHolderComponent InteractableHolderComponent => EcsHelper.GetComponentRef(ref __internalInteractableHolderComponent, this, ComponentType.InteractableHolderComponent);

	public GenerateBlobOnContactComponent GenerateBlobOnContactComponent => EcsHelper.GetComponentRef(ref __internalGenerateBlobOnContactComponent, this, ComponentType.GenerateBlobOnContactComponent);

	public GenerateBridgeTrajectoryComponent GenerateBridgeTrajectoryComponent => EcsHelper.GetComponentRef(ref __internalGenerateBridgeTrajectoryComponent, this, ComponentType.GenerateBridgeTrajectoryComponent);

	public GenerateSpikeOnBounceComponent GenerateSpikeOnBounceComponent => EcsHelper.GetComponentRef(ref __internalGenerateSpikeOnBounceComponent, this, ComponentType.GenerateSpikeOnBounceComponent);

	public InteractableActivateFreezeBootComponent InteractableActivateFreezeBootComponent => EcsHelper.GetComponentRef(ref __internalInteractableActivateFreezeBootComponent, this, ComponentType.InteractableActivateFreezeBootComponent);

	public InteractableBatteryComponent InteractableBatteryComponent => EcsHelper.GetComponentRef(ref __internalInteractableBatteryComponent, this, ComponentType.InteractableBatteryComponent);

	public InteractableCameraComponent InteractableCameraComponent => EcsHelper.GetComponentRef(ref __internalInteractableCameraComponent, this, ComponentType.InteractableCameraComponent);

	public InteractableCrownComponent InteractableCrownComponent => EcsHelper.GetComponentRef(ref __internalInteractableCrownComponent, this, ComponentType.InteractableCrownComponent);

	public InteractableDrillerComponent InteractableDrillerComponent => EcsHelper.GetComponentRef(ref __internalInteractableDrillerComponent, this, ComponentType.InteractableDrillerComponent);

	public InteractableDrillLauncherComponent InteractableDrillLauncherComponent => EcsHelper.GetComponentRef(ref __internalInteractableDrillLauncherComponent, this, ComponentType.InteractableDrillLauncherComponent);

	public InteractableExtractorComponent InteractableExtractorComponent => EcsHelper.GetComponentRef(ref __internalInteractableExtractorComponent, this, ComponentType.InteractableExtractorComponent);

	public InteractableFeedFoodToPlayer InteractableFeedFoodToPlayer => EcsHelper.GetComponentRef(ref __internalInteractableFeedFoodToPlayer, this, ComponentType.InteractableFeedFoodToPlayer);

	public InteractableFlareComponent InteractableFlareComponent => EcsHelper.GetComponentRef(ref __internalInteractableFlareComponent, this, ComponentType.InteractableFlareComponent);

	public InteractableFoodVoiceModifierComponent InteractableFoodVoiceModifierComponent => EcsHelper.GetComponentRef(ref __internalInteractableFoodVoiceModifierComponent, this, ComponentType.InteractableFoodVoiceModifierComponent);

	public InteractableGravityModifierComponent InteractableGravityModifierComponent => EcsHelper.GetComponentRef(ref __internalInteractableGravityModifierComponent, this, ComponentType.InteractableGravityModifierComponent);

	public InteractableGrenadeComponent InteractableGrenadeComponent => EcsHelper.GetComponentRef(ref __internalInteractableGrenadeComponent, this, ComponentType.InteractableGrenadeComponent);

	public InteractableGunComponent InteractableGunComponent => EcsHelper.GetComponentRef(ref __internalInteractableGunComponent, this, ComponentType.InteractableGunComponent);

	public InteractableHealthPotionComponent InteractableHealthPotionComponent => EcsHelper.GetComponentRef(ref __internalInteractableHealthPotionComponent, this, ComponentType.InteractableHealthPotionComponent);

	public InteractableLaserGunComponent InteractableLaserGunComponent => EcsHelper.GetComponentRef(ref __internalInteractableLaserGunComponent, this, ComponentType.InteractableLaserGunComponent);

	public InteractableLoadLevelComponent InteractableLoadLevelComponent => EcsHelper.GetComponentRef(ref __internalInteractableLoadLevelComponent, this, ComponentType.InteractableLoadLevelComponent);

	public InteractableMegaphoneComponent InteractableMegaphoneComponent => EcsHelper.GetComponentRef(ref __internalInteractableMegaphoneComponent, this, ComponentType.InteractableMegaphoneComponent);

	public InteractablePickupItemComponent InteractablePickupItemComponent => EcsHelper.GetComponentRef(ref __internalInteractablePickupItemComponent, this, ComponentType.InteractablePickupItemComponent);

	public InteractablePlaySoundComponent InteractablePlaySoundComponent => EcsHelper.GetComponentRef(ref __internalInteractablePlaySoundComponent, this, ComponentType.InteractablePlaySoundComponent);

	public InteractableReviveAllComponent InteractableReviveAllComponent => EcsHelper.GetComponentRef(ref __internalInteractableReviveAllComponent, this, ComponentType.InteractableReviveAllComponent);

	public InteractableSetUnconsciousComponent InteractableSetUnconsciousComponent => EcsHelper.GetComponentRef(ref __internalInteractableSetUnconsciousComponent, this, ComponentType.InteractableSetUnconsciousComponent);

	public InteractableShowCharacterEditorComponent InteractableShowCharacterEditorComponent => EcsHelper.GetComponentRef(ref __internalInteractableShowCharacterEditorComponent, this, ComponentType.InteractableShowCharacterEditorComponent);

	public InteractableShowGameCustomizerComponent InteractableShowGameCustomizerComponent => EcsHelper.GetComponentRef(ref __internalInteractableShowGameCustomizerComponent, this, ComponentType.InteractableShowGameCustomizerComponent);

	public InteractableShowInviteOverlayComponent InteractableShowInviteOverlayComponent => EcsHelper.GetComponentRef(ref __internalInteractableShowInviteOverlayComponent, this, ComponentType.InteractableShowInviteOverlayComponent);

	public InteractableSpawnerComponent InteractableSpawnerComponent => EcsHelper.GetComponentRef(ref __internalInteractableSpawnerComponent, this, ComponentType.InteractableSpawnerComponent);

	public InteractableStartDrillerComponent InteractableStartDrillerComponent => EcsHelper.GetComponentRef(ref __internalInteractableStartDrillerComponent, this, ComponentType.InteractableStartDrillerComponent);

	public InteractableTeleporterComponent InteractableTeleporterComponent => EcsHelper.GetComponentRef(ref __internalInteractableTeleporterComponent, this, ComponentType.InteractableTeleporterComponent);

	public InteractableTreasureChestComponent InteractableTreasureChestComponent => EcsHelper.GetComponentRef(ref __internalInteractableTreasureChestComponent, this, ComponentType.InteractableTreasureChestComponent);

	public InteractableUnlockDogBallAchievementComponent InteractableUnlockDogBallAchievementComponent => EcsHelper.GetComponentRef(ref __internalInteractableUnlockDogBallAchievementComponent, this, ComponentType.InteractableUnlockDogBallAchievementComponent);

	public InteractableWinComponent InteractableWinComponent => EcsHelper.GetComponentRef(ref __internalInteractableWinComponent, this, ComponentType.InteractableWinComponent);

	public InteractableZiplineLauncherComponent InteractableZiplineLauncherComponent => EcsHelper.GetComponentRef(ref __internalInteractableZiplineLauncherComponent, this, ComponentType.InteractableZiplineLauncherComponent);

	public InverseExplosionSnakeComponent InverseExplosionSnakeComponent => EcsHelper.GetComponentRef(ref __internalInverseExplosionSnakeComponent, this, ComponentType.InverseExplosionSnakeComponent);

	public SpawnMeshOnBounceComponent SpawnMeshOnBounceComponent => EcsHelper.GetComponentRef(ref __internalSpawnMeshOnBounceComponent, this, ComponentType.SpawnMeshOnBounceComponent);

	public InteractionComponent InteractionComponent => EcsHelper.GetComponentRef(ref __internalInteractionComponent, this, ComponentType.InteractionComponent);

	public NetworkTransformComponent NetworkTransformComponent => EcsHelper.GetComponentRef(ref __internalNetworkTransformComponent, this, ComponentType.NetworkTransformComponent);

	public RotateHolderComponent RotateHolderComponent => EcsHelper.GetComponentRef(ref __internalRotateHolderComponent, this, ComponentType.RotateHolderComponent);

	public ChunkEntityComponent ChunkEntityComponent => EcsHelper.GetComponentRef(ref __internalChunkEntityComponent, this, ComponentType.ChunkEntityComponent);

	public ChunkLoaderComponent ChunkLoaderComponent => EcsHelper.GetComponentRef(ref __internalChunkLoaderComponent, this, ComponentType.ChunkLoaderComponent);

	public VoxelFieldInstance VoxelFieldInstance => EcsHelper.GetComponentRef(ref __internalVoxelFieldInstance, this, ComponentType.VoxelFieldInstance);

	public TestComponent TestComponent => EcsHelper.GetComponentRef(ref __internalTestComponent, this, ComponentType.TestComponent);

	public StatsRuntimeComponent StatsRuntimeComponent => EcsHelper.GetComponentRef(ref __internalStatsRuntimeComponent, this, ComponentType.StatsRuntimeComponent);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public void OnStart()
	{
		Network.EventManager.OnNetworkEventReceived += OnNetworkEventReceived;
	}

	public void OnDestroy()
	{
		Network.EventManager.OnNetworkEventReceived -= OnNetworkEventReceived;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 110)
		{
			NetworkEvent<Vector3, Vector3, float, byte> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, Vector3, float, byte>>();
			ShovelPosition(networkEvent.Value1, networkEvent.Value2, networkEvent.Value3, networkEvent.Value4, spawnChunk: false);
		}
		if (eventId == 134)
		{
			NetworkEvent<Vector3, float, byte> networkEvent2 = eventData.GetEvent<NetworkEvent<Vector3, float, byte>>();
			DoChangeMaterialInRadius(networkEvent2.Value1, networkEvent2.Value2, ProceduralCaveComponent.Instance.GetMaterialForId(networkEvent2.Value3));
		}
	}

	public void DoShovel(Vector3 point, Vector3 normal, byte materialId, float radius, bool spawnChunk)
	{
		MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		ShovelPosition(point, normal, radius * materialForId.DiggableRadiusMultiplier, materialId, spawnChunk);
		Network.EventManager.SendEvent(110, new NetworkEvent<Vector3, Vector3, float, byte>(point, normal, radius * materialForId.DiggableRadiusMultiplier, materialId), NetworkMessageSendOption.Reliable, "Constants.EventIdShovelPosition");
	}

	private void ShovelPosition(Vector3 pos, Vector3 normal, float radius, byte materialId, bool spawnChunk)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, radius, null, cut: true);
		MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		if (materialForId.DestructibleByPickaxe)
		{
			SpawnParticles(NumParticlesOnDig, pos, materialId, radius);
		}
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(pos, radius + 1f);
		if (!spawnChunk || !materialForId.SpawnChunkOnBreaking)
		{
			return;
		}
		ulong positionSeed = ProceduralCaveComponent.Instance.GetPositionSeed(pos.RoundToVector3I());
		if (new Pcg32(positionSeed).Next(0, 100) < materialForId.SpawnChunkChance)
		{
			NetworkSpawnResult networkSpawnResult = Network.ComponentManager.SpawnNetworkPrefab(materialForId.MaterialChunkScene);
			Node3D node3D = networkSpawnResult.RootNode as Node3D;
			IEntity entity = networkSpawnResult.RootNode as IEntity;
			node3D.GlobalPosition = pos + normal * 0.5f;
			if (entity.GenerateBlobOnContactComponent.IsValid())
			{
				entity.GenerateBlobOnContactComponent.MaterialId.Value = materialId;
			}
		}
	}

	private void SpawnParticles(int num, Vector3 pos, byte materialId, float radius)
	{
		if (ProceduralCaveComponent.Instance.IsValid() && DynamicParticleManager.Instance.IsValid())
		{
			MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
			((StandardMaterial3D)ParticleSystem.Material).AlbedoColor = materialForId.ParticleColor;
			ParticleSystem.SpawnRadius = radius / 2f;
			ParticleSystem.NumParticles = num;
			DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos);
		}
	}

	public void SpawnExplosionInNetwork(Vector3 position, float radius, float damage, float knockback, MaterialConfig material = null, bool isRandomExplosion = false)
	{
		if (Network.ComponentManager != null && !Network.IsShuttingDown)
		{
			Node3D obj = Network.ComponentManager.SpawnNetworkPrefab(ExplosionInstanceScene).RootNode as Node3D;
			IEntity entity = obj as IEntity;
			obj.GlobalPosition = position;
			entity.ExplosionInstanceComponent.ExplosionRadius.Value = radius * CustomGameManager.GetGameSettings(CustomGameSettings.ExplosionRadius, 1f);
			entity.ExplosionInstanceComponent.ExplosionDamage.Value = damage * CustomGameManager.GetGameSettings(CustomGameSettings.ExplosionDamage, 1f);
			entity.ExplosionInstanceComponent.ExplosionKnockback.Value = knockback;
			entity.ExplosionInstanceComponent.IsRandomExplosion.Value = isRandomExplosion;
			entity.ExplosionInstanceComponent.MaterialId.Value = (material.IsValid() ? material.MaterialId : (-1));
		}
	}

	public void DoExplosionDamage(Vector3 position, float radius, float damage, float knockback, MaterialConfig material = null, bool isRandomExplosion = false)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		knockback *= 10f;
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(position, radius, material, cut: true);
		IterateEntitiesInRadius(position, radius, delegate(IEntity entity)
		{
			Node3D node3D = entity as Node3D;
			float num = node3D.GlobalPosition.DistanceTo(position);
			bool flag = false;
			if (entity.HitPointsComponent.IsValid())
			{
				float num2 = damage;
				if (entity is Player)
				{
					num2 = Mathf.Lerp(damage, 0f, Mathf.Clamp(num / radius, 0f, 1f));
				}
				bool flag2 = entity.HitPointsComponent.IsDead();
				entity.HitPointsComponent.TakeDamage((ushort)num2);
				if (entity.HitPointsComponent.IsCurrentlyInvincible())
				{
					flag = true;
				}
				if (entity is Player && entity == Player.LocalPlayer && entity.DeathComponent.IsDead() && !flag2)
				{
					GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Died_By_Explosion, new GameEvent<IEntity>(Player.LocalPlayer));
				}
			}
			if (entity.ExplosionReceiverComponent.IsValid())
			{
				entity.ExplosionReceiverComponent.OnHitByExplosion(position, isRandomExplosion);
			}
			if (entity is RigidBody3DEntity rigidBody3DEntity && !flag)
			{
				float num3 = Mathf.Lerp(knockback, 0f, num);
				Vector3 vector = position - node3D.GlobalPosition;
				vector.Y = 0.5f;
				rigidBody3DEntity.ApplyCentralImpulseSafe(vector.Normalized() * num3 * rigidBody3DEntity.Mass);
			}
			if (entity.PlayerUnconsciousComponent.IsValid() && !flag)
			{
				entity.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
			}
		});
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(position, radius + 2f);
	}

	public void ChangeMaterialInRadius(Vector3 position, float radius, MaterialConfig material)
	{
		DoChangeMaterialInRadius(position, radius, material);
		Network.EventManager.SendEvent(134, new NetworkEvent<Vector3, float, byte>(position, radius, material.MaterialId), NetworkMessageSendOption.Reliable, "Constants.EventIdChangeFloorAt");
	}

	private void DoChangeMaterialInRadius(Vector3 position, float radius, MaterialConfig material)
	{
		ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(position, radius, material);
	}

	public void IterateEntitiesInRadius(Vector3 position, float radius, Action<IEntity> callback)
	{
		PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
		SphereShape3D shape = new SphereShape3D
		{
			Radius = radius
		};
		Transform3D identity = Transform3D.Identity;
		identity.Origin = position;
		PhysicsShapeQueryParameters3D parameters = new PhysicsShapeQueryParameters3D
		{
			Shape = shape,
			Transform = identity,
			CollisionMask = 553u,
			CollideWithBodies = true,
			CollideWithAreas = true
		};
		foreach (Dictionary item in directSpaceState.IntersectShape(parameters, 64))
		{
			if (item["collider"].Obj is IEntity obj)
			{
				callback(obj);
			}
		}
	}

	public void PlayWormholeAnimation(Vector3 position)
	{
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		WormHoleSound.Play(position);
		Node3D hole = WormHoleScene.Instantiate<Node3D>(PackedScene.GenEditState.Disabled);
		worldRoot.AddChild(hole, forceReadableName: false, InternalMode.Disabled);
		hole.GlobalPosition = position;
		hole.Scale = WormHoleScaleCurve.Sample(0f) * Vector3.One;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (hole.IsValid())
			{
				hole.Scale = WormHoleScaleCurve.Sample(p) * Vector3.One;
			}
		}, delegate
		{
			if (hole.IsValid())
			{
				hole.QueueFree();
			}
		}, WormHoleAnimationDuration);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DoShovel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "spawnChunk", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ShovelPosition, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "normal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "spawnChunk", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnParticles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "num", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnExplosionInNetwork, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "damage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "knockback", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "material", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "isRandomExplosion", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DoExplosionDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "damage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "knockback", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "material", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "isRandomExplosion", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ChangeMaterialInRadius, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "material", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.DoChangeMaterialInRadius, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "material", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.PlayWormholeAnimation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoShovel && args.Count == 5)
		{
			DoShovel(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<byte>(in args[2]), VariantUtils.ConvertTo<float>(in args[3]), VariantUtils.ConvertTo<bool>(in args[4]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShovelPosition && args.Count == 5)
		{
			ShovelPosition(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<byte>(in args[3]), VariantUtils.ConvertTo<bool>(in args[4]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnParticles && args.Count == 4)
		{
			SpawnParticles(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<byte>(in args[2]), VariantUtils.ConvertTo<float>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnExplosionInNetwork && args.Count == 6)
		{
			SpawnExplosionInNetwork(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3]), VariantUtils.ConvertTo<MaterialConfig>(in args[4]), VariantUtils.ConvertTo<bool>(in args[5]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoExplosionDamage && args.Count == 6)
		{
			DoExplosionDamage(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3]), VariantUtils.ConvertTo<MaterialConfig>(in args[4]), VariantUtils.ConvertTo<bool>(in args[5]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ChangeMaterialInRadius && args.Count == 3)
		{
			ChangeMaterialInRadius(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<MaterialConfig>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoChangeMaterialInRadius && args.Count == 3)
		{
			DoChangeMaterialInRadius(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<MaterialConfig>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayWormholeAnimation && args.Count == 1)
		{
			PlayWormholeAnimation(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.DoShovel)
		{
			return true;
		}
		if (method == MethodName.ShovelPosition)
		{
			return true;
		}
		if (method == MethodName.SpawnParticles)
		{
			return true;
		}
		if (method == MethodName.SpawnExplosionInNetwork)
		{
			return true;
		}
		if (method == MethodName.DoExplosionDamage)
		{
			return true;
		}
		if (method == MethodName.ChangeMaterialInRadius)
		{
			return true;
		}
		if (method == MethodName.DoChangeMaterialInRadius)
		{
			return true;
		}
		if (method == MethodName.PlayWormholeAnimation)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ExplosionInstanceScene)
		{
			ExplosionInstanceScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.NumParticlesOnDig)
		{
			NumParticlesOnDig = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			ParticleSystem = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.WormHoleScene)
		{
			WormHoleScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.WormHoleScaleCurve)
		{
			WormHoleScaleCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.WormHoleAnimationDuration)
		{
			WormHoleAnimationDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.WormHoleSound)
		{
			WormHoleSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ExplosionInstanceScene)
		{
			value = VariantUtils.CreateFrom(in ExplosionInstanceScene);
			return true;
		}
		if (name == PropertyName.NumParticlesOnDig)
		{
			value = VariantUtils.CreateFrom(in NumParticlesOnDig);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			value = VariantUtils.CreateFrom(in ParticleSystem);
			return true;
		}
		if (name == PropertyName.WormHoleScene)
		{
			value = VariantUtils.CreateFrom(in WormHoleScene);
			return true;
		}
		if (name == PropertyName.WormHoleScaleCurve)
		{
			value = VariantUtils.CreateFrom(in WormHoleScaleCurve);
			return true;
		}
		if (name == PropertyName.WormHoleAnimationDuration)
		{
			value = VariantUtils.CreateFrom(in WormHoleAnimationDuration);
			return true;
		}
		if (name == PropertyName.WormHoleSound)
		{
			value = VariantUtils.CreateFrom(in WormHoleSound);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ExplosionInstanceScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticlesOnDig, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticleSystem, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WormHoleScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WormHoleScaleCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WormHoleAnimationDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WormHoleSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ExplosionInstanceScene, Variant.From(in ExplosionInstanceScene));
		info.AddProperty(PropertyName.NumParticlesOnDig, Variant.From(in NumParticlesOnDig));
		info.AddProperty(PropertyName.ParticleSystem, Variant.From(in ParticleSystem));
		info.AddProperty(PropertyName.WormHoleScene, Variant.From(in WormHoleScene));
		info.AddProperty(PropertyName.WormHoleScaleCurve, Variant.From(in WormHoleScaleCurve));
		info.AddProperty(PropertyName.WormHoleAnimationDuration, Variant.From(in WormHoleAnimationDuration));
		info.AddProperty(PropertyName.WormHoleSound, Variant.From(in WormHoleSound));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ExplosionInstanceScene, out var value))
		{
			ExplosionInstanceScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.NumParticlesOnDig, out var value2))
		{
			NumParticlesOnDig = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSystem, out var value3))
		{
			ParticleSystem = value3.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.WormHoleScene, out var value4))
		{
			WormHoleScene = value4.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.WormHoleScaleCurve, out var value5))
		{
			WormHoleScaleCurve = value5.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.WormHoleAnimationDuration, out var value6))
		{
			WormHoleAnimationDuration = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.WormHoleSound, out var value7))
		{
			WormHoleSound = value7.As<AudioClip>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
