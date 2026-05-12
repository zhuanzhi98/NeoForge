using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/gameplay/components/SpectatorCamera.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/entity.svg")]
public class SpectatorCamera : Node3D, IEntity, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName Spectate = "Spectate";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public static readonly StringName ProcessLookInput = "ProcessLookInput";

		public static readonly StringName SwitchSpectatedPlayer = "SwitchSpectatedPlayer";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName UpdateCameraPosition = "UpdateCameraPosition";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Camera = "Camera";

		public static readonly StringName CameraParent = "CameraParent";

		public static readonly StringName MouseSensitivity = "MouseSensitivity";

		public static readonly StringName GamepadSensitivity = "GamepadSensitivity";

		public static readonly StringName CameraDistance = "CameraDistance";

		public static readonly StringName CameraMinDistance = "CameraMinDistance";

		public static readonly StringName CameraMaxDistance = "CameraMaxDistance";

		public static readonly StringName CameraZoomSpeed = "CameraZoomSpeed";

		public static readonly StringName VerticalRotationMin = "VerticalRotationMin";

		public static readonly StringName VerticalRotationMax = "VerticalRotationMax";

		public static readonly StringName CameraCollisionOffset = "CameraCollisionOffset";

		public static readonly StringName PositionLerpSpeed = "PositionLerpSpeed";

		public static readonly StringName RotationLerpSpeed = "RotationLerpSpeed";

		public static readonly StringName CameraPositionLerpSpeed = "CameraPositionLerpSpeed";

		public static readonly StringName TargetOffset = "TargetOffset";

		public static readonly StringName AllowedToSpectateOtherPlayers = "AllowedToSpectateOtherPlayers";

		public static readonly StringName _cameraRotationX = "_cameraRotationX";

		public static readonly StringName _cameraRotationY = "_cameraRotationY";

		public static readonly StringName _currentCameraDistance = "_currentCameraDistance";

		public static readonly StringName _spectatedNode = "_spectatedNode";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public Node3D CameraParent;

	[ExportGroup("Camera", "")]
	[Export(PropertyHint.None, "")]
	public float MouseSensitivity = 0.001f;

	[Export(PropertyHint.None, "")]
	public float GamepadSensitivity = 2f;

	[Export(PropertyHint.None, "")]
	public float CameraDistance = 6f;

	[Export(PropertyHint.None, "")]
	public float CameraMinDistance = 1f;

	[Export(PropertyHint.None, "")]
	public float CameraMaxDistance = 6f;

	[Export(PropertyHint.None, "")]
	public float CameraZoomSpeed = 2f;

	[Export(PropertyHint.None, "")]
	public float VerticalRotationMin = -60f;

	[Export(PropertyHint.None, "")]
	public float VerticalRotationMax = 60f;

	[Export(PropertyHint.None, "")]
	public float CameraCollisionOffset = 0.2f;

	[Export(PropertyHint.None, "")]
	public float PositionLerpSpeed = 5f;

	[Export(PropertyHint.None, "")]
	public float RotationLerpSpeed = 5f;

	[Export(PropertyHint.None, "")]
	public float CameraPositionLerpSpeed = 10f;

	[Export(PropertyHint.None, "")]
	public Vector3 TargetOffset = new Vector3(0f, 1.2f, 0f);

	public bool AllowedToSpectateOtherPlayers;

	private float _cameraRotationX;

	private float _cameraRotationY;

	private float _currentCameraDistance;

	private Node3D _spectatedNode;

	public readonly NetworkVarNetworkComponent OwningPlayerNetworkCmp = new NetworkVarNetworkComponent();

	private readonly NetworkVarVector3 _cameraPosition = new NetworkVarVector3();

	private readonly NetworkVarVector3 _cameraCenterPosition = new NetworkVarVector3();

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

	public void OnReady()
	{
		NetworkComponent.RegisterVar(OwningPlayerNetworkCmp);
		NetworkComponent.RegisterVar(_cameraPosition);
		NetworkComponent.RegisterVar(_cameraCenterPosition);
		if (NetworkComponent.HasAuthority() && !FreeFlyCamera.Instance.IsValid())
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
			_currentCameraDistance = CameraDistance;
			Camera.Current = true;
			CameraParent.Reparent(GetParent());
			PlayerHudController.Instance.ClearInteraction();
		}
		else
		{
			Camera.QueueFree();
			Camera = null;
		}
	}

	public void OnDestroy()
	{
		if (Camera.IsValid())
		{
			PlayerHudController.Instance.PlayerHealthBar.SetTargetEntity(null);
			InventoryUIController.Instance.SetTargetPlayer(Player.LocalPlayer);
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.ChunkLoaderComponent.IsValid())
			{
				Player.LocalPlayer.ChunkLoaderComponent.SetVisuallyLoadMesh(load: true);
			}
			Camera.QueueFree();
		}
		if (OwningPlayerNetworkCmp.Value.IsValid())
		{
			OwningPlayerNetworkCmp.Value.Entity.NetworkVoicePlayerComponent.SetAudioPosition(Vector3.Zero, local: true, Basis.Identity);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public void Spectate(Node3D node)
	{
		if (FreeFlyCamera.Instance.IsValid())
		{
			return;
		}
		base.GlobalPosition = node.GlobalPosition + TargetOffset;
		if (_spectatedNode is Player player && player.IsValid() && !player.IsLocalPlayer() && player.ChunkLoaderComponent.IsValid())
		{
			player.ChunkLoaderComponent.SetVisuallyLoadMesh(load: false);
		}
		_spectatedNode = node;
		Player player2 = node as Player;
		if (player2.IsValid())
		{
			if (player2.ChunkLoaderComponent.IsValid())
			{
				player2.ChunkLoaderComponent.SetVisuallyLoadMesh(load: true);
			}
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer != player2 && Player.LocalPlayer.ChunkLoaderComponent.IsValid())
			{
				Player.LocalPlayer.ChunkLoaderComponent.SetVisuallyLoadMesh(load: false);
			}
			if (player2.IsLocalPlayer())
			{
				PlayerHudController.Instance.SetSpectatorName(Localization.YourselfText);
			}
			else
			{
				PlayerHudController.Instance.SetSpectatorName(player2.GetPlayerName());
			}
			PlayerHudController.Instance.PlayerHealthBar.SetTargetEntity(player2);
			InventoryUIController.Instance.SetTargetPlayer(player2);
		}
		else
		{
			PlayerHudController.Instance.SetSpectatorName(node.Name);
		}
	}

	public override void _Process(double delta)
	{
		if (OwningPlayerNetworkCmp.Value.IsValid())
		{
			Vector3 vector = _cameraCenterPosition.Value - _cameraPosition.Value;
			Basis basis = Basis.Identity;
			if (vector.Length() > 0.01f)
			{
				basis = Basis.LookingAt(-vector.Normalized(), Vector3.Up);
			}
			Vector3 globalPosition = OwningPlayerNetworkCmp.Value.Entity.NetworkVoicePlayerComponent.AudioPlayerParent.GlobalPosition;
			Basis globalBasis = OwningPlayerNetworkCmp.Value.Entity.NetworkVoicePlayerComponent.AudioPlayerParent.GlobalBasis;
			Vector3 pos = globalPosition.Lerp(_cameraPosition.Value, (float)delta * PositionLerpSpeed);
			basis = globalBasis.Orthonormalized().Slerp(basis.Orthonormalized(), (float)delta * RotationLerpSpeed);
			if (basis.IsFinite())
			{
				OwningPlayerNetworkCmp.Value.Entity.NetworkVoicePlayerComponent.SetAudioPosition(pos, local: false, basis);
			}
		}
		if (!NetworkComponent.HasAuthority() || InputManager.IsCursorVisible)
		{
			return;
		}
		if (AllowedToSpectateOtherPlayers)
		{
			if (Input.IsActionJustPressed(InputActions.SpectatorPrevious))
			{
				SwitchSpectatedPlayer(-1);
			}
			if (Input.IsActionJustPressed(InputActions.SpectatorNext))
			{
				SwitchSpectatedPlayer(1);
			}
		}
		ProcessLookInput(delta);
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		UpdateCameraPosition(delta);
	}

	private void ProcessLookInput(double delta)
	{
		Vector2 vector = Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown);
		if (SettingsManager.Current.Input.InvertXAxis)
		{
			vector.X *= -1f;
		}
		if (SettingsManager.Current.Input.InvertYAxis)
		{
			vector.Y *= -1f;
		}
		if (vector.LengthSquared() > 0.0001f)
		{
			_cameraRotationX -= vector.Y * (float)delta * GamepadSensitivity * SettingsManager.Current.Input.GamepadCameraSensitivity;
			_cameraRotationY -= vector.X * (float)delta * GamepadSensitivity * SettingsManager.Current.Input.GamepadCameraSensitivity;
			_cameraRotationX = Mathf.Clamp(_cameraRotationX, Mathf.DegToRad(VerticalRotationMin), Mathf.DegToRad(VerticalRotationMax));
		}
	}

	private void SwitchSpectatedPlayer(int direction)
	{
		List<Player> allPlayer = PlayerManager.Instance.GetAllPlayer();
		int num = 0;
		for (int i = 0; i < allPlayer.Count; i++)
		{
			if (allPlayer[i] == _spectatedNode)
			{
				num = i;
				break;
			}
		}
		num = (num + direction + allPlayer.Count) % allPlayer.Count;
		Spectate(allPlayer[num]);
	}

	public override void _Input(InputEvent inputEvent)
	{
		if (NetworkComponent.HasAuthority() && !InputManager.IsCursorVisible && inputEvent is InputEventMouseMotion inputEventMouseMotion)
		{
			Vector2 vector = inputEventMouseMotion.Relative * MouseSensitivity * SettingsManager.Current.Input.MouseSensitivity;
			if (SettingsManager.Current.Input.InvertXAxis)
			{
				vector.X *= -1f;
			}
			if (SettingsManager.Current.Input.InvertYAxis)
			{
				vector.Y *= -1f;
			}
			_cameraRotationX -= vector.Y;
			_cameraRotationY -= vector.X;
			_cameraRotationX = Mathf.Clamp(_cameraRotationX, Mathf.DegToRad(VerticalRotationMin), Mathf.DegToRad(VerticalRotationMax));
		}
	}

	private void UpdateCameraPosition(double delta)
	{
		if (FreeFlyCamera.Instance.IsValid())
		{
			return;
		}
		Vector3 vector = new Vector3(Mathf.Sin(_cameraRotationY) * Mathf.Cos(_cameraRotationX), 0f - Mathf.Sin(_cameraRotationX), Mathf.Cos(_cameraRotationY) * Mathf.Cos(_cameraRotationX));
		if (!InputManager.IsCursorVisible)
		{
			float num = 0f;
			if (InputManager.LastInputType == InputType.Gamepad)
			{
				num = Input.GetAxis(InputActions.SpectateZoomIn, InputActions.SpectateZoomOut);
			}
			else
			{
				if (Input.IsActionPressed(InputActions.SpectateZoomIn) || Input.IsActionJustPressed(InputActions.SpectateZoomIn))
				{
					num = -20f;
				}
				if (Input.IsActionPressed(InputActions.SpectateZoomOut) || Input.IsActionJustPressed(InputActions.SpectateZoomOut))
				{
					num = 20f;
				}
			}
			CameraDistance = Mathf.Clamp(CameraDistance + num * (float)delta * CameraZoomSpeed, CameraMinDistance, CameraMaxDistance);
		}
		_currentCameraDistance = CameraDistance;
		if (_spectatedNode.IsValid())
		{
			base.GlobalPosition = base.GlobalPosition.Lerp(_spectatedNode.GlobalPosition + TargetOffset, (float)delta * CameraPositionLerpSpeed);
		}
		Vector3 vector2 = base.GlobalPosition + vector * CameraDistance;
		if (Camera.IsValid() && vector2.IsFinite())
		{
			CameraParent.GlobalPosition = vector2;
			CameraParent.LookAtSafe(base.GlobalPosition, Vector3.Up);
			_cameraPosition.Value = vector2;
			_cameraCenterPosition.Value = base.GlobalPosition;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Spectate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ProcessLookInput, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SwitchSpectatedPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "direction", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateCameraPosition, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Spectate && args.Count == 1)
		{
			Spectate(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ProcessLookInput && args.Count == 1)
		{
			ProcessLookInput(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SwitchSpectatedPlayer && args.Count == 1)
		{
			SwitchSpectatedPlayer(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCameraPosition && args.Count == 1)
		{
			UpdateCameraPosition(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.Spectate)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		if (method == MethodName.ProcessLookInput)
		{
			return true;
		}
		if (method == MethodName.SwitchSpectatedPlayer)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.UpdateCameraPosition)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == PropertyName.CameraParent)
		{
			CameraParent = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.MouseSensitivity)
		{
			MouseSensitivity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.GamepadSensitivity)
		{
			GamepadSensitivity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CameraDistance)
		{
			CameraDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CameraMinDistance)
		{
			CameraMinDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CameraMaxDistance)
		{
			CameraMaxDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CameraZoomSpeed)
		{
			CameraZoomSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.VerticalRotationMin)
		{
			VerticalRotationMin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.VerticalRotationMax)
		{
			VerticalRotationMax = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CameraCollisionOffset)
		{
			CameraCollisionOffset = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PositionLerpSpeed)
		{
			PositionLerpSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RotationLerpSpeed)
		{
			RotationLerpSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CameraPositionLerpSpeed)
		{
			CameraPositionLerpSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.TargetOffset)
		{
			TargetOffset = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.AllowedToSpectateOtherPlayers)
		{
			AllowedToSpectateOtherPlayers = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._cameraRotationX)
		{
			_cameraRotationX = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._cameraRotationY)
		{
			_cameraRotationY = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentCameraDistance)
		{
			_currentCameraDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._spectatedNode)
		{
			_spectatedNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.CameraParent)
		{
			value = VariantUtils.CreateFrom(in CameraParent);
			return true;
		}
		if (name == PropertyName.MouseSensitivity)
		{
			value = VariantUtils.CreateFrom(in MouseSensitivity);
			return true;
		}
		if (name == PropertyName.GamepadSensitivity)
		{
			value = VariantUtils.CreateFrom(in GamepadSensitivity);
			return true;
		}
		if (name == PropertyName.CameraDistance)
		{
			value = VariantUtils.CreateFrom(in CameraDistance);
			return true;
		}
		if (name == PropertyName.CameraMinDistance)
		{
			value = VariantUtils.CreateFrom(in CameraMinDistance);
			return true;
		}
		if (name == PropertyName.CameraMaxDistance)
		{
			value = VariantUtils.CreateFrom(in CameraMaxDistance);
			return true;
		}
		if (name == PropertyName.CameraZoomSpeed)
		{
			value = VariantUtils.CreateFrom(in CameraZoomSpeed);
			return true;
		}
		if (name == PropertyName.VerticalRotationMin)
		{
			value = VariantUtils.CreateFrom(in VerticalRotationMin);
			return true;
		}
		if (name == PropertyName.VerticalRotationMax)
		{
			value = VariantUtils.CreateFrom(in VerticalRotationMax);
			return true;
		}
		if (name == PropertyName.CameraCollisionOffset)
		{
			value = VariantUtils.CreateFrom(in CameraCollisionOffset);
			return true;
		}
		if (name == PropertyName.PositionLerpSpeed)
		{
			value = VariantUtils.CreateFrom(in PositionLerpSpeed);
			return true;
		}
		if (name == PropertyName.RotationLerpSpeed)
		{
			value = VariantUtils.CreateFrom(in RotationLerpSpeed);
			return true;
		}
		if (name == PropertyName.CameraPositionLerpSpeed)
		{
			value = VariantUtils.CreateFrom(in CameraPositionLerpSpeed);
			return true;
		}
		if (name == PropertyName.TargetOffset)
		{
			value = VariantUtils.CreateFrom(in TargetOffset);
			return true;
		}
		if (name == PropertyName.AllowedToSpectateOtherPlayers)
		{
			value = VariantUtils.CreateFrom(in AllowedToSpectateOtherPlayers);
			return true;
		}
		if (name == PropertyName._cameraRotationX)
		{
			value = VariantUtils.CreateFrom(in _cameraRotationX);
			return true;
		}
		if (name == PropertyName._cameraRotationY)
		{
			value = VariantUtils.CreateFrom(in _cameraRotationY);
			return true;
		}
		if (name == PropertyName._currentCameraDistance)
		{
			value = VariantUtils.CreateFrom(in _currentCameraDistance);
			return true;
		}
		if (name == PropertyName._spectatedNode)
		{
			value = VariantUtils.CreateFrom(in _spectatedNode);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CameraParent, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Camera", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MouseSensitivity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GamepadSensitivity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CameraDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CameraMinDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CameraMaxDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CameraZoomSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VerticalRotationMin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VerticalRotationMax, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CameraCollisionOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PositionLerpSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RotationLerpSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CameraPositionLerpSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.TargetOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AllowedToSpectateOtherPlayers, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._cameraRotationX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._cameraRotationY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentCameraDistance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._spectatedNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.CameraParent, Variant.From(in CameraParent));
		info.AddProperty(PropertyName.MouseSensitivity, Variant.From(in MouseSensitivity));
		info.AddProperty(PropertyName.GamepadSensitivity, Variant.From(in GamepadSensitivity));
		info.AddProperty(PropertyName.CameraDistance, Variant.From(in CameraDistance));
		info.AddProperty(PropertyName.CameraMinDistance, Variant.From(in CameraMinDistance));
		info.AddProperty(PropertyName.CameraMaxDistance, Variant.From(in CameraMaxDistance));
		info.AddProperty(PropertyName.CameraZoomSpeed, Variant.From(in CameraZoomSpeed));
		info.AddProperty(PropertyName.VerticalRotationMin, Variant.From(in VerticalRotationMin));
		info.AddProperty(PropertyName.VerticalRotationMax, Variant.From(in VerticalRotationMax));
		info.AddProperty(PropertyName.CameraCollisionOffset, Variant.From(in CameraCollisionOffset));
		info.AddProperty(PropertyName.PositionLerpSpeed, Variant.From(in PositionLerpSpeed));
		info.AddProperty(PropertyName.RotationLerpSpeed, Variant.From(in RotationLerpSpeed));
		info.AddProperty(PropertyName.CameraPositionLerpSpeed, Variant.From(in CameraPositionLerpSpeed));
		info.AddProperty(PropertyName.TargetOffset, Variant.From(in TargetOffset));
		info.AddProperty(PropertyName.AllowedToSpectateOtherPlayers, Variant.From(in AllowedToSpectateOtherPlayers));
		info.AddProperty(PropertyName._cameraRotationX, Variant.From(in _cameraRotationX));
		info.AddProperty(PropertyName._cameraRotationY, Variant.From(in _cameraRotationY));
		info.AddProperty(PropertyName._currentCameraDistance, Variant.From(in _currentCameraDistance));
		info.AddProperty(PropertyName._spectatedNode, Variant.From(in _spectatedNode));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Camera, out var value))
		{
			Camera = value.As<Camera3D>();
		}
		if (info.TryGetProperty(PropertyName.CameraParent, out var value2))
		{
			CameraParent = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.MouseSensitivity, out var value3))
		{
			MouseSensitivity = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GamepadSensitivity, out var value4))
		{
			GamepadSensitivity = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CameraDistance, out var value5))
		{
			CameraDistance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CameraMinDistance, out var value6))
		{
			CameraMinDistance = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CameraMaxDistance, out var value7))
		{
			CameraMaxDistance = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CameraZoomSpeed, out var value8))
		{
			CameraZoomSpeed = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.VerticalRotationMin, out var value9))
		{
			VerticalRotationMin = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.VerticalRotationMax, out var value10))
		{
			VerticalRotationMax = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CameraCollisionOffset, out var value11))
		{
			CameraCollisionOffset = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PositionLerpSpeed, out var value12))
		{
			PositionLerpSpeed = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RotationLerpSpeed, out var value13))
		{
			RotationLerpSpeed = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CameraPositionLerpSpeed, out var value14))
		{
			CameraPositionLerpSpeed = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.TargetOffset, out var value15))
		{
			TargetOffset = value15.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.AllowedToSpectateOtherPlayers, out var value16))
		{
			AllowedToSpectateOtherPlayers = value16.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._cameraRotationX, out var value17))
		{
			_cameraRotationX = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName._cameraRotationY, out var value18))
		{
			_cameraRotationY = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentCameraDistance, out var value19))
		{
			_currentCameraDistance = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName._spectatedNode, out var value20))
		{
			_spectatedNode = value20.As<Node3D>();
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
