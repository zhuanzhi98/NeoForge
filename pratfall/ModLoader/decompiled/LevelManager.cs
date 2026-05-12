#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/gameplay/manager/LevelManager.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/entity.svg")]
public class LevelManager : Node, IEntity
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName GetLevelPrefabs = "GetLevelPrefabs";

		public static readonly StringName RequestLevelLoad = "RequestLevelLoad";

		public static readonly StringName HasEveryPlayerLoadedLevelWithIndex = "HasEveryPlayerLoadedLevelWithIndex";

		public static readonly StringName SetupNetworkRoots = "SetupNetworkRoots";

		public static readonly StringName GetLevelPrefab = "GetLevelPrefab";

		public static readonly StringName GetCurrentNetworkRoot = "GetCurrentNetworkRoot";

		public static readonly StringName ClearAllChildren = "ClearAllChildren";

		public static readonly StringName UnloadCurrentLevel = "UnloadCurrentLevel";

		public static readonly StringName AckUnloadPlayer = "AckUnloadPlayer";

		public static readonly StringName CheckForLevelUnloadCompleted = "CheckForLevelUnloadCompleted";

		public static readonly StringName SetLevelActive = "SetLevelActive";

		public static readonly StringName BeginLevelUnload = "BeginLevelUnload";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CurrentLevelIndex = "CurrentLevelIndex";

		public static readonly StringName LevelPrefabs = "LevelPrefabs";

		public static readonly StringName WorldRoot = "WorldRoot";

		public static readonly StringName PersistentWorldRoot = "PersistentWorldRoot";

		public static readonly StringName _currentLevel = "_currentLevel";

		public static readonly StringName _currentActiveLevelIndex = "_currentActiveLevelIndex";

		public static readonly StringName _inLevelUnloadOperation = "_inLevelUnloadOperation";

		public static readonly StringName _nextLevelIndex = "_nextLevelIndex";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static LevelManager Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene[] LevelPrefabs;

	[Export(PropertyHint.None, "")]
	public Node3D WorldRoot;

	[Export(PropertyHint.None, "")]
	public Node PersistentWorldRoot;

	public Action OnPreLevelUnload;

	public Action OnPostLevelLoad;

	private const byte InvalidLevelIndex = byte.MaxValue;

	private readonly NetworkVarByte _activeWorldIndex = new NetworkVarByte(byte.MaxValue);

	private Node3D _currentLevel;

	private readonly Dictionary<byte, Node3D> _networkRoots = new Dictionary<byte, Node3D>();

	private readonly Dictionary<string, byte> _playerActiveLevel = new Dictionary<string, byte>(8);

	private int _currentActiveLevelIndex = 255;

	private bool _inLevelUnloadOperation;

	private byte _nextLevelIndex;

	private readonly List<byte> _playersToAckUnload = new List<byte>(8);

	private readonly NetworkVarString _sessionIdGameplay = new NetworkVarString();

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

	public byte CurrentLevelIndex { get; private set; }

	public Dictionary<int, IComponent> Components { get; } = new Dictionary<int, IComponent>(IEntity.DefaultComponentsDictCapacity);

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

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		Analytics.Track("GameSceneLoaded");
		SetupNetworkRoots();
		NetworkComponent.RegisterVar(_activeWorldIndex);
		NetworkComponent.RegisterVar(_sessionIdGameplay);
		_activeWorldIndex.OnRemoteValueChanged += SetLevelActive;
		_sessionIdGameplay.OnValueChanged += delegate(string s)
		{
			GameController.Instance.SetGameplaySessionId(Guid.Parse(s));
		};
		if (NetworkComponent.HasAuthority())
		{
			SetLevelActive(0);
			_sessionIdGameplay.Value = Guid.NewGuid().ToString();
		}
		foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
		{
			if (lobbyMember != null)
			{
				_playerActiveLevel[lobbyMember.GetUserId()] = byte.MaxValue;
			}
		}
		if (MainMenuAmbienceAudio.Instance.IsValid())
		{
			MainMenuAmbienceAudio.Instance.SetPlaying(isPlaying: false);
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		Network.ComponentManager.OnGetNetworkSpawnParent += GetCurrentNetworkRoot;
		NetworkComponent networkComponent = NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		NetworkLobbyManagerBase lobbyManager = Network.LobbyManager;
		lobbyManager.OnMemberJoined = (Action<INetworkLobbyMember>)Delegate.Combine(lobbyManager.OnMemberJoined, new Action<INetworkLobbyMember>(OnNetworkPlayerJoined));
		NetworkLobbyManagerBase lobbyManager2 = Network.LobbyManager;
		lobbyManager2.OnMemberLeft = (Action<INetworkLobbyMember>)Delegate.Combine(lobbyManager2.OnMemberLeft, new Action<INetworkLobbyMember>(OnNetworkPlayerLeft));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Network.ComponentManager.OnGetNetworkSpawnParent -= GetCurrentNetworkRoot;
		NetworkComponent networkComponent = NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		NetworkLobbyManagerBase lobbyManager = Network.LobbyManager;
		lobbyManager.OnMemberJoined = (Action<INetworkLobbyMember>)Delegate.Remove(lobbyManager.OnMemberJoined, new Action<INetworkLobbyMember>(OnNetworkPlayerJoined));
		NetworkLobbyManagerBase lobbyManager2 = Network.LobbyManager;
		lobbyManager2.OnMemberLeft = (Action<INetworkLobbyMember>)Delegate.Remove(lobbyManager2.OnMemberLeft, new Action<INetworkLobbyMember>(OnNetworkPlayerLeft));
	}

	private void OnNetworkPlayerJoined(INetworkLobbyMember member)
	{
		_playerActiveLevel[member.GetUserId()] = byte.MaxValue;
		CheckForLevelUnloadCompleted();
	}

	private void OnNetworkPlayerLeft(INetworkLobbyMember member)
	{
		_playerActiveLevel.Remove(member.GetUserId());
		CheckForLevelUnloadCompleted();
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		switch (eventId)
		{
		case 103:
			if (NetworkComponent.HasAuthority())
			{
				BeginLevelUnload(eventData.GetEvent<NetworkEvent<byte>>().Value);
			}
			break;
		case 119:
		{
			NetworkEvent<string, byte> networkEvent = eventData.GetEvent<NetworkEvent<string, byte>>();
			_playerActiveLevel[networkEvent.Value1] = networkEvent.Value2;
			break;
		}
		case 120:
			UnloadCurrentLevel();
			break;
		case 121:
			if (NetworkComponent.HasAuthority())
			{
				AckUnloadPlayer(eventData.GetEvent<NetworkEvent<byte>>().Value);
			}
			break;
		case 148:
			SetLevelActive(eventData.GetEvent<NetworkEvent<byte>>().Value);
			break;
		}
	}

	public PackedScene[] GetLevelPrefabs()
	{
		return LevelPrefabs;
	}

	public static bool GetActiveWorldRoot(out Node3D worldRoot)
	{
		if (Instance.IsValid() && Instance._currentLevel.IsValid())
		{
			worldRoot = Instance._currentLevel;
			return true;
		}
		worldRoot = null;
		return false;
	}

	public void RequestLevelLoad(byte index)
	{
		if (NetworkComponent.IsValid())
		{
			if (NetworkComponent.HasAuthority())
			{
				BeginLevelUnload(index);
				return;
			}
			NetworkEvent<byte> networkEvent = new NetworkEvent<byte>
			{
				Value = index
			};
			NetworkComponent.SendEvent(103, networkEvent, NetworkMessageSendOption.Reliable, "Constants.EventIdRequestLevelLoad");
		}
	}

	public bool HasEveryPlayerLoadedLevelWithIndex(byte index)
	{
		if (_currentActiveLevelIndex != index && Network.LobbyManager != null && Network.LobbyManager.LocalLobbyMember != null)
		{
			string userId = Network.LobbyManager.LocalLobbyMember.GetUserId();
			_currentActiveLevelIndex = index;
			_playerActiveLevel[userId] = index;
			NetworkComponent.SendEvent(119, new NetworkEvent<string, byte>(userId, index), NetworkMessageSendOption.Reliable, "Constants.EventIdLoadedLevel");
		}
		if (index == 0)
		{
			return true;
		}
		foreach (byte value in _playerActiveLevel.Values)
		{
			if (value != index)
			{
				return false;
			}
		}
		return true;
	}

	public Dictionary<string, byte> GetPlayerActiveLevelDict()
	{
		return _playerActiveLevel;
	}

	private void SetupNetworkRoots()
	{
		for (int i = 0; i < LevelPrefabs.Length; i++)
		{
			Node3D node3D = new Node3D();
			node3D.Name = new StringName($"NetworkRoot_{i}");
			WorldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			_networkRoots.Add((byte)i, node3D);
		}
	}

	private PackedScene GetLevelPrefab(byte index)
	{
		return LevelPrefabs[index];
	}

	private Node3D GetCurrentNetworkRoot()
	{
		return _networkRoots[CurrentLevelIndex];
	}

	private void ClearAllChildren(Node3D node)
	{
		foreach (Node child in node.GetChildren())
		{
			child.Free();
		}
	}

	private void UnloadCurrentLevel()
	{
		if (_currentLevel.IsValid())
		{
			Network.SceneComponentManager.BeginSceneChange();
			OnPreLevelUnload?.Invoke();
			ClearAllChildren(_networkRoots[CurrentLevelIndex]);
			_currentLevel.Free();
			Network.SceneComponentManager.EndSceneChange();
		}
		if (Network.LobbyManager.LocalLobbyMember != null)
		{
			if (!NetworkComponent.HasAuthority())
			{
				NetworkComponent.SendEvent(121, new NetworkEvent<byte>(Network.LobbyManager.LocalLobbyMember.Index), NetworkMessageSendOption.Reliable, "Constants.EventIdUnloadLevelAck");
			}
			else
			{
				AckUnloadPlayer(Network.LobbyManager.LocalLobbyMember.Index);
			}
		}
	}

	private void AckUnloadPlayer(byte playerId)
	{
		_playersToAckUnload.Remove(playerId);
		CheckForLevelUnloadCompleted();
	}

	private void CheckForLevelUnloadCompleted()
	{
		if (_inLevelUnloadOperation && _playersToAckUnload.Count == 0)
		{
			SetLevelActive(_nextLevelIndex);
		}
	}

	private void SetLevelActive(byte index)
	{
		_inLevelUnloadOperation = false;
		Network.SceneComponentManager.BeginSceneChange();
		if (NetworkComponent.HasAuthority())
		{
			if (_activeWorldIndex.Value != index)
			{
				_activeWorldIndex.Value = index;
			}
			else
			{
				NetworkComponent.SendEvent(148, new NetworkEvent<byte>(index), NetworkMessageSendOption.Reliable, "Constants.EventIdSetLevelActive");
			}
		}
		PackedScene levelPrefab = GetLevelPrefab(index);
		if (!levelPrefab.IsValid())
		{
			Log.Error($"Level not found:\n{index}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LevelManager.cs", 315);
			return;
		}
		CurrentLevelIndex = index;
		_currentLevel = levelPrefab.Instantiate(PackedScene.GenEditState.Disabled) as Node3D;
		WorldRoot.AddChild(_currentLevel, forceReadableName: false, InternalMode.Disabled);
		Network.SceneComponentManager.EndSceneChange();
		OnPostLevelLoad?.Invoke();
		if (!PlayerManager.Instance.IsValid())
		{
			return;
		}
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.IsValid() && item.NetworkVoicePlayerComponent.IsValid())
			{
				item.NetworkVoicePlayerComponent.ResetAudioBus();
				item.NetworkVoicePlayerComponent.ResetVoiceEffect();
			}
		}
	}

	private void BeginLevelUnload(byte levelId)
	{
		_inLevelUnloadOperation = true;
		_nextLevelIndex = levelId;
		_playersToAckUnload.Clear();
		foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
		{
			_playersToAckUnload.Add(lobbyMember.Index);
		}
		UnloadCurrentLevel();
		NetworkComponent.SendEvent(120, NetworkMessageSendOption.Reliable, "Constants.EventIdUnloadLevel");
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(15)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetLevelPrefabs, new PropertyInfo(Variant.Type.Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RequestLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HasEveryPlayerLoadedLevelWithIndex, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupNetworkRoots, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetLevelPrefab, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetCurrentNetworkRoot, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearAllChildren, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.UnloadCurrentLevel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AckUnloadPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "playerId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckForLevelUnloadCompleted, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetLevelActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.BeginLevelUnload, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "levelId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetLevelPrefabs && args.Count == 0)
		{
			PackedScene[] levelPrefabs = GetLevelPrefabs();
			GodotObject[] array = levelPrefabs;
			ret = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (method == MethodName.RequestLevelLoad && args.Count == 1)
		{
			RequestLevelLoad(VariantUtils.ConvertTo<byte>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HasEveryPlayerLoadedLevelWithIndex && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(HasEveryPlayerLoadedLevelWithIndex(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		if (method == MethodName.SetupNetworkRoots && args.Count == 0)
		{
			SetupNetworkRoots();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetLevelPrefab && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<PackedScene>(GetLevelPrefab(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		if (method == MethodName.GetCurrentNetworkRoot && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Node3D>(GetCurrentNetworkRoot());
			return true;
		}
		if (method == MethodName.ClearAllChildren && args.Count == 1)
		{
			ClearAllChildren(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnloadCurrentLevel && args.Count == 0)
		{
			UnloadCurrentLevel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AckUnloadPlayer && args.Count == 1)
		{
			AckUnloadPlayer(VariantUtils.ConvertTo<byte>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckForLevelUnloadCompleted && args.Count == 0)
		{
			CheckForLevelUnloadCompleted();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLevelActive && args.Count == 1)
		{
			SetLevelActive(VariantUtils.ConvertTo<byte>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.BeginLevelUnload && args.Count == 1)
		{
			BeginLevelUnload(VariantUtils.ConvertTo<byte>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.GetLevelPrefabs)
		{
			return true;
		}
		if (method == MethodName.RequestLevelLoad)
		{
			return true;
		}
		if (method == MethodName.HasEveryPlayerLoadedLevelWithIndex)
		{
			return true;
		}
		if (method == MethodName.SetupNetworkRoots)
		{
			return true;
		}
		if (method == MethodName.GetLevelPrefab)
		{
			return true;
		}
		if (method == MethodName.GetCurrentNetworkRoot)
		{
			return true;
		}
		if (method == MethodName.ClearAllChildren)
		{
			return true;
		}
		if (method == MethodName.UnloadCurrentLevel)
		{
			return true;
		}
		if (method == MethodName.AckUnloadPlayer)
		{
			return true;
		}
		if (method == MethodName.CheckForLevelUnloadCompleted)
		{
			return true;
		}
		if (method == MethodName.SetLevelActive)
		{
			return true;
		}
		if (method == MethodName.BeginLevelUnload)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.CurrentLevelIndex)
		{
			CurrentLevelIndex = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		if (name == PropertyName.LevelPrefabs)
		{
			LevelPrefabs = VariantUtils.ConvertToSystemArrayOfGodotObject<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.WorldRoot)
		{
			WorldRoot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.PersistentWorldRoot)
		{
			PersistentWorldRoot = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName._currentLevel)
		{
			_currentLevel = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._currentActiveLevelIndex)
		{
			_currentActiveLevelIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._inLevelUnloadOperation)
		{
			_inLevelUnloadOperation = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._nextLevelIndex)
		{
			_nextLevelIndex = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentLevelIndex)
		{
			value = VariantUtils.CreateFrom<byte>(CurrentLevelIndex);
			return true;
		}
		if (name == PropertyName.LevelPrefabs)
		{
			GodotObject[] levelPrefabs = LevelPrefabs;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(levelPrefabs);
			return true;
		}
		if (name == PropertyName.WorldRoot)
		{
			value = VariantUtils.CreateFrom(in WorldRoot);
			return true;
		}
		if (name == PropertyName.PersistentWorldRoot)
		{
			value = VariantUtils.CreateFrom(in PersistentWorldRoot);
			return true;
		}
		if (name == PropertyName._currentLevel)
		{
			value = VariantUtils.CreateFrom(in _currentLevel);
			return true;
		}
		if (name == PropertyName._currentActiveLevelIndex)
		{
			value = VariantUtils.CreateFrom(in _currentActiveLevelIndex);
			return true;
		}
		if (name == PropertyName._inLevelUnloadOperation)
		{
			value = VariantUtils.CreateFrom(in _inLevelUnloadOperation);
			return true;
		}
		if (name == PropertyName._nextLevelIndex)
		{
			value = VariantUtils.CreateFrom(in _nextLevelIndex);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.LevelPrefabs, PropertyHint.TypeString, "24/17:PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WorldRoot, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PersistentWorldRoot, PropertyHint.NodeType, "Node", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CurrentLevelIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentLevel, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentActiveLevelIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._inLevelUnloadOperation, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._nextLevelIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CurrentLevelIndex, Variant.From<byte>(CurrentLevelIndex));
		StringName levelPrefabs = PropertyName.LevelPrefabs;
		GodotObject[] levelPrefabs2 = LevelPrefabs;
		info.AddProperty(levelPrefabs, Variant.CreateFrom(levelPrefabs2));
		info.AddProperty(PropertyName.WorldRoot, Variant.From(in WorldRoot));
		info.AddProperty(PropertyName.PersistentWorldRoot, Variant.From(in PersistentWorldRoot));
		info.AddProperty(PropertyName._currentLevel, Variant.From(in _currentLevel));
		info.AddProperty(PropertyName._currentActiveLevelIndex, Variant.From(in _currentActiveLevelIndex));
		info.AddProperty(PropertyName._inLevelUnloadOperation, Variant.From(in _inLevelUnloadOperation));
		info.AddProperty(PropertyName._nextLevelIndex, Variant.From(in _nextLevelIndex));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CurrentLevelIndex, out var value))
		{
			CurrentLevelIndex = value.As<byte>();
		}
		if (info.TryGetProperty(PropertyName.LevelPrefabs, out var value2))
		{
			LevelPrefabs = value2.AsGodotObjectArray<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.WorldRoot, out var value3))
		{
			WorldRoot = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.PersistentWorldRoot, out var value4))
		{
			PersistentWorldRoot = value4.As<Node>();
		}
		if (info.TryGetProperty(PropertyName._currentLevel, out var value5))
		{
			_currentLevel = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._currentActiveLevelIndex, out var value6))
		{
			_currentActiveLevelIndex = value6.As<int>();
		}
		if (info.TryGetProperty(PropertyName._inLevelUnloadOperation, out var value7))
		{
			_inLevelUnloadOperation = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._nextLevelIndex, out var value8))
		{
			_nextLevelIndex = value8.As<byte>();
		}
	}
}
