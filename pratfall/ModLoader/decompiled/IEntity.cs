using System.Collections.Generic;

public interface IEntity
{
	static int DefaultComponentsDictCapacity = 32;

	Dictionary<int, IComponent> Components { get; }

	NetworkComponent NetworkComponent { get; }

	ContactListenerComponent ContactListenerComponent { get; }

	GameplayTagComponent GameplayTagComponent { get; }

	AlignWithVelocityComponent AlignWithVelocityComponent { get; }

	AnimationTreePhysicsTickComponent AnimationTreePhysicsTickComponent { get; }

	AudioPlayerComponent AudioPlayerComponent { get; }

	BatEatComponent BatEatComponent { get; }

	BatExplodeComponent BatExplodeComponent { get; }

	BatFlyingMovementComponent BatFlyingMovementComponent { get; }

	BatKickComponent BatKickComponent { get; }

	BiomeFlagPoleComponent BiomeFlagPoleComponent { get; }

	BossHealthComponent BossHealthComponent { get; }

	BuriedMineComponent BuriedMineComponent { get; }

	CameraShakeComponent CameraShakeComponent { get; }

	CameraShakeReceiverComponent CameraShakeReceiverComponent { get; }

	ChangeLightOverTimeComponent ChangeLightOverTimeComponent { get; }

	ChangeMaterialContinuouslyComponent ChangeMaterialContinuouslyComponent { get; }

	CheckpointStatueComponent CheckpointStatueComponent { get; }

	ChunkPhysicsObjectComponent ChunkPhysicsObjectComponent { get; }

	CloudRotationComponent CloudRotationComponent { get; }

	CollisionSoundComponent CollisionSoundComponent { get; }

	CoreDamageCrackComponent CoreDamageCrackComponent { get; }

	CoreDeathComponent CoreDeathComponent { get; }

	PlayerCosmeticsComponent PlayerCosmeticsComponent { get; }

	CrownFloatComponent CrownFloatComponent { get; }

	DeathComponent DeathComponent { get; }

	DepthScoreComponent DepthScoreComponent { get; }

	DespawnWhenTooFarAwayComponent DespawnWhenTooFarAwayComponent { get; }

	DestroyEntityBelowYComponent DestroyEntityBelowYComponent { get; }

	DestroyOnDeathComponent DestroyOnDeathComponent { get; }

	DiggingMineComponent DiggingMineComponent { get; }

	DogBarkComponent DogBarkComponent { get; }

	EmissiveLightComponent EmissiveLightComponent { get; }

	EmoteComponent EmoteComponent { get; }

	EnableInteractableOnDugOut EnableInteractableOnDugOut { get; }

	EnemySpawnerComponent EnemySpawnerComponent { get; }

	ExplosionComponent ExplosionComponent { get; }

	ExplosionInstanceComponent ExplosionInstanceComponent { get; }

	ExplosionReceiverComponent ExplosionReceiverComponent { get; }

	FirstPersonMovementComponent FirstPersonMovementComponent { get; }

	FlagPoleItemSpawnComponent FlagPoleItemSpawnComponent { get; }

	FlickerLightSizeComponent FlickerLightSizeComponent { get; }

	GamemodeSignComponent GamemodeSignComponent { get; }

	GameOverOnAllPlayersDeadComponent GameOverOnAllPlayersDeadComponent { get; }

	GoblinMovementComponent GoblinMovementComponent { get; }

	GoblinSpawnComponent GoblinSpawnComponent { get; }

	HatFallPropellerComponent HatFallPropellerComponent { get; }

	HealOnKillComponent HealOnKillComponent { get; }

	HitPointsComponent HitPointsComponent { get; }

	HudMarkerComponent HudMarkerComponent { get; }

	IconComponent IconComponent { get; }

	ImposterReplaceComponent ImposterReplaceComponent { get; }

	InteractableAudioPlayerComponent InteractableAudioPlayerComponent { get; }

	InteractableBounceComponent InteractableBounceComponent { get; }

	InteractableChameleonBranchComponent InteractableChameleonBranchComponent { get; }

	InteractableEmissionEnergyCurveComponent InteractableEmissionEnergyCurveComponent { get; }

	InteractableExplosionComponent InteractableExplosionComponent { get; }

	InteractableGravityComponent InteractableGravityComponent { get; }

	InteractableNodeVisibilityComponent InteractableNodeVisibilityComponent { get; }

	InteractableParticleComponent InteractableParticleComponent { get; }

	InteractableScaleCurveComponent InteractableScaleCurveComponent { get; }

	InteractableSpinComponent InteractableSpinComponent { get; }

	InventoryComponent InventoryComponent { get; }

	KnockbackOnHitComponent KnockbackOnHitComponent { get; }

	LifetimeComponent LifetimeComponent { get; }

	LightBlinkComponent LightBlinkComponent { get; }

	LineComponent LineComponent { get; }

	LoadLevelVolumeComponent LoadLevelVolumeComponent { get; }

	MeshRandomizerComponent MeshRandomizerComponent { get; }

	NetworkContactComponent NetworkContactComponent { get; }

	NetworkEntitySpawnComponent NetworkEntitySpawnComponent { get; }

	NetworkGroupComponent NetworkGroupComponent { get; }

	NetworkVoicePlayerComponent NetworkVoicePlayerComponent { get; }

	NodeRandomizerComponent NodeRandomizerComponent { get; }

	NoFallDamageAreaComponent NoFallDamageAreaComponent { get; }

	ParticleComponent ParticleComponent { get; }

	PickaxeHittableComponent PickaxeHittableComponent { get; }

	PickupItemOnDeathComponent PickupItemOnDeathComponent { get; }

	PlayerAmbientParticleComponent PlayerAmbientParticleComponent { get; }

	PlayerAnimationComponent PlayerAnimationComponent { get; }

	PlayerCameraComponent PlayerCameraComponent { get; }

	PlayerCatchComponent PlayerCatchComponent { get; }

	PlayerCheckpointComponent PlayerCheckpointComponent { get; }

	PlayerCollisionComponent PlayerCollisionComponent { get; }

	PlayerContactDamageComponent PlayerContactDamageComponent { get; }

	PlayerCrownComponent PlayerCrownComponent { get; }

	PlayerDamageAreaComponent PlayerDamageAreaComponent { get; }

	PlayerDropAdvantageComponent PlayerDropAdvantageComponent { get; }

	PlayerEmoteComponent PlayerEmoteComponent { get; }

	PlayerFallDamageComponent PlayerFallDamageComponent { get; }

	PlayerHandSlotComponent PlayerHandSlotComponent { get; }

	PlayerHealthComponent PlayerHealthComponent { get; }

	PlayerHealthDrainComponent PlayerHealthDrainComponent { get; }

	PlayerHonkComponent PlayerHonkComponent { get; }

	PlayerJourneyRecordComponent PlayerJourneyRecordComponent { get; }

	PlayerMaterialBootComponent PlayerMaterialBootComponent { get; }

	PlayerMeshComponent PlayerMeshComponent { get; }

	PlayerMonitorComponent PlayerMonitorComponent { get; }

	PlayerMovementSoundComponent PlayerMovementSoundComponent { get; }

	PlayerPickaxeComponent PlayerPickaxeComponent { get; }

	PlayerPingingComponent PlayerPingingComponent { get; }

	PlayerReviveComponent PlayerReviveComponent { get; }

	PlayerSkeletonComponent PlayerSkeletonComponent { get; }

	PlayerSlideEffectComponent PlayerSlideEffectComponent { get; }

	PlayerSpectateOnDeathComponent PlayerSpectateOnDeathComponent { get; }

	PlayerTeleportEffectComponent PlayerTeleportEffectComponent { get; }

	PlayerToastComponent PlayerToastComponent { get; }

	PlayerUnconsciousComponent PlayerUnconsciousComponent { get; }

	ProceduralCaveComponent ProceduralCaveComponent { get; }

	ProjectileRagdollComponent ProjectileRagdollComponent { get; }

	PuppyColorComponent PuppyColorComponent { get; }

	RagdollComponent RagdollComponent { get; }

	RandomBarkComponent RandomBarkComponent { get; }

	RandomScaleSeedPositionComponent RandomScaleSeedPositionComponent { get; }

	ReviveOnKillComponent ReviveOnKillComponent { get; }

	RotateComponent RotateComponent { get; }

	ScreenshotComponent ScreenshotComponent { get; }

	ShakeComponent ShakeComponent { get; }

	SpawnEntityOnDeathComponent SpawnEntityOnDeathComponent { get; }

	SpawnGrenadesOnExplosionComponent SpawnGrenadesOnExplosionComponent { get; }

	SpittingEnemyComponent SpittingEnemyComponent { get; }

	StickyComponent StickyComponent { get; }

	StunAreaComponent StunAreaComponent { get; }

	TalkAnimationBlendComponent TalkAnimationBlendComponent { get; }

	ThrowFlareComponent ThrowFlareComponent { get; }

	TrackerHatNumberComponent TrackerHatNumberComponent { get; }

	VoxelFieldComponent VoxelFieldComponent { get; }

	WaterBubbleComponent WaterBubbleComponent { get; }

	WinGameOnDeathComponent WinGameOnDeathComponent { get; }

	WorldEnvironmentBlendComponent WorldEnvironmentBlendComponent { get; }

	WorldEnvironmentSettingsComponent WorldEnvironmentSettingsComponent { get; }

	WormMovementComponent WormMovementComponent { get; }

	WormSpawnComponent WormSpawnComponent { get; }

	ZiplineComponent ZiplineComponent { get; }

	ZiplineUserComponent ZiplineUserComponent { get; }

	InteractableColliderTrackingComponent InteractableColliderTrackingComponent { get; }

	InteractableComponent InteractableComponent { get; }

	InteractableHolderComponent InteractableHolderComponent { get; }

	GenerateBlobOnContactComponent GenerateBlobOnContactComponent { get; }

	GenerateBridgeTrajectoryComponent GenerateBridgeTrajectoryComponent { get; }

	GenerateSpikeOnBounceComponent GenerateSpikeOnBounceComponent { get; }

	InteractableActivateFreezeBootComponent InteractableActivateFreezeBootComponent { get; }

	InteractableBatteryComponent InteractableBatteryComponent { get; }

	InteractableCameraComponent InteractableCameraComponent { get; }

	InteractableCrownComponent InteractableCrownComponent { get; }

	InteractableDrillerComponent InteractableDrillerComponent { get; }

	InteractableDrillLauncherComponent InteractableDrillLauncherComponent { get; }

	InteractableExtractorComponent InteractableExtractorComponent { get; }

	InteractableFeedFoodToPlayer InteractableFeedFoodToPlayer { get; }

	InteractableFlareComponent InteractableFlareComponent { get; }

	InteractableFoodVoiceModifierComponent InteractableFoodVoiceModifierComponent { get; }

	InteractableGravityModifierComponent InteractableGravityModifierComponent { get; }

	InteractableGrenadeComponent InteractableGrenadeComponent { get; }

	InteractableGunComponent InteractableGunComponent { get; }

	InteractableHealthPotionComponent InteractableHealthPotionComponent { get; }

	InteractableLaserGunComponent InteractableLaserGunComponent { get; }

	InteractableLoadLevelComponent InteractableLoadLevelComponent { get; }

	InteractableMegaphoneComponent InteractableMegaphoneComponent { get; }

	InteractablePickupItemComponent InteractablePickupItemComponent { get; }

	InteractablePlaySoundComponent InteractablePlaySoundComponent { get; }

	InteractableReviveAllComponent InteractableReviveAllComponent { get; }

	InteractableSetUnconsciousComponent InteractableSetUnconsciousComponent { get; }

	InteractableShowCharacterEditorComponent InteractableShowCharacterEditorComponent { get; }

	InteractableShowGameCustomizerComponent InteractableShowGameCustomizerComponent { get; }

	InteractableShowInviteOverlayComponent InteractableShowInviteOverlayComponent { get; }

	InteractableSpawnerComponent InteractableSpawnerComponent { get; }

	InteractableStartDrillerComponent InteractableStartDrillerComponent { get; }

	InteractableTeleporterComponent InteractableTeleporterComponent { get; }

	InteractableTreasureChestComponent InteractableTreasureChestComponent { get; }

	InteractableUnlockDogBallAchievementComponent InteractableUnlockDogBallAchievementComponent { get; }

	InteractableWinComponent InteractableWinComponent { get; }

	InteractableZiplineLauncherComponent InteractableZiplineLauncherComponent { get; }

	InverseExplosionSnakeComponent InverseExplosionSnakeComponent { get; }

	SpawnMeshOnBounceComponent SpawnMeshOnBounceComponent { get; }

	InteractionComponent InteractionComponent { get; }

	NetworkTransformComponent NetworkTransformComponent { get; }

	RotateHolderComponent RotateHolderComponent { get; }

	ChunkEntityComponent ChunkEntityComponent { get; }

	ChunkLoaderComponent ChunkLoaderComponent { get; }

	VoxelFieldInstance VoxelFieldInstance { get; }

	TestComponent TestComponent { get; }

	StatsRuntimeComponent StatsRuntimeComponent { get; }
}
