using System.Runtime.CompilerServices;
using Godot;

public static class EcsHelper
{
	public static IEntity GetParentEntity(Node node)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node parent = node.GetParent();
		while (parent.IsValid())
		{
			if (parent is IEntity result)
			{
				return result;
			}
			parent = parent.GetParent();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IEntity GetEntityRef(ref IEntity entity, Node node)
	{
		if (!entity.IsEntityValid())
		{
			entity = GetParentEntity(node);
		}
		return entity;
	}

	public static T CastEntityTo<T>(IEntity entity) where T : class
	{
		if (!entity.IsEntityValid())
		{
			GD.PushError("Entity is not valid, cast failed");
			return null;
		}
		T obj = entity as T;
		if (obj == null)
		{
			if (entity is Node node)
			{
				GD.PushError($"Entity cast failed:\nEntity {node.Name} is type {entity?.GetType()} and not of type {typeof(T)}");
				return obj;
			}
			GD.PushError($"Entity cast failed:\nEntity {entity} is type {entity?.GetType()} and not of type {typeof(T)}");
		}
		return obj;
	}

	public static void RegisterComponent<T>(T component, IEntity entity) where T : class, IComponent
	{
		if (entity.IsEntityValid())
		{
			entity.Components[(int)component.GetComponentType()] = component;
		}
	}

	public static void RegisterComponent<T>(T component) where T : class, IComponent
	{
		IEntity entity = component.Entity;
		if (entity.IsEntityValid())
		{
			entity.Components[(int)component.GetComponentType()] = component;
		}
	}

	public static T FindComponentRecursive<T>(Node node, bool includeRoot = true) where T : class, IComponent
	{
		if (!node.IsValid())
		{
			return null;
		}
		if (includeRoot && node is T result)
		{
			return result;
		}
		foreach (Node child in node.GetChildren())
		{
			if (!(child is IEntity))
			{
				T val = FindComponentRecursive<T>(child);
				if (val.IsComponentValid())
				{
					return val;
				}
			}
		}
		return null;
	}

	public static T GetComponentRef<T>(ref T component, Node node, ComponentType componentType) where T : Node, IComponent
	{
		if (!component.IsValid())
		{
			if (node is IEntity entity && entity.Components.TryGetValue((int)componentType, out var value))
			{
				component = (T)value;
			}
			if (!component.IsValid())
			{
				component = FindComponentRecursive<T>(node);
			}
		}
		return component;
	}

	public static IComponent GetComponent(IEntity entity, ComponentType componentType)
	{
		return componentType switch
		{
			ComponentType.NetworkComponent => entity.NetworkComponent, 
			ComponentType.ContactListenerComponent => entity.ContactListenerComponent, 
			ComponentType.GameplayTagComponent => entity.GameplayTagComponent, 
			ComponentType.AlignWithVelocityComponent => entity.AlignWithVelocityComponent, 
			ComponentType.AnimationTreePhysicsTickComponent => entity.AnimationTreePhysicsTickComponent, 
			ComponentType.AudioPlayerComponent => entity.AudioPlayerComponent, 
			ComponentType.BatEatComponent => entity.BatEatComponent, 
			ComponentType.BatExplodeComponent => entity.BatExplodeComponent, 
			ComponentType.BatFlyingMovementComponent => entity.BatFlyingMovementComponent, 
			ComponentType.BatKickComponent => entity.BatKickComponent, 
			ComponentType.BiomeFlagPoleComponent => entity.BiomeFlagPoleComponent, 
			ComponentType.BossHealthComponent => entity.BossHealthComponent, 
			ComponentType.BuriedMineComponent => entity.BuriedMineComponent, 
			ComponentType.CameraShakeComponent => entity.CameraShakeComponent, 
			ComponentType.CameraShakeReceiverComponent => entity.CameraShakeReceiverComponent, 
			ComponentType.ChangeLightOverTimeComponent => entity.ChangeLightOverTimeComponent, 
			ComponentType.ChangeMaterialContinuouslyComponent => entity.ChangeMaterialContinuouslyComponent, 
			ComponentType.CheckpointStatueComponent => entity.CheckpointStatueComponent, 
			ComponentType.ChunkPhysicsObjectComponent => entity.ChunkPhysicsObjectComponent, 
			ComponentType.CloudRotationComponent => entity.CloudRotationComponent, 
			ComponentType.CollisionSoundComponent => entity.CollisionSoundComponent, 
			ComponentType.CoreDamageCrackComponent => entity.CoreDamageCrackComponent, 
			ComponentType.CoreDeathComponent => entity.CoreDeathComponent, 
			ComponentType.PlayerCosmeticsComponent => entity.PlayerCosmeticsComponent, 
			ComponentType.CrownFloatComponent => entity.CrownFloatComponent, 
			ComponentType.DeathComponent => entity.DeathComponent, 
			ComponentType.DepthScoreComponent => entity.DepthScoreComponent, 
			ComponentType.DespawnWhenTooFarAwayComponent => entity.DespawnWhenTooFarAwayComponent, 
			ComponentType.DestroyEntityBelowYComponent => entity.DestroyEntityBelowYComponent, 
			ComponentType.DestroyOnDeathComponent => entity.DestroyOnDeathComponent, 
			ComponentType.DiggingMineComponent => entity.DiggingMineComponent, 
			ComponentType.DogBarkComponent => entity.DogBarkComponent, 
			ComponentType.EmissiveLightComponent => entity.EmissiveLightComponent, 
			ComponentType.EmoteComponent => entity.EmoteComponent, 
			ComponentType.EnableInteractableOnDugOut => entity.EnableInteractableOnDugOut, 
			ComponentType.EnemySpawnerComponent => entity.EnemySpawnerComponent, 
			ComponentType.ExplosionComponent => entity.ExplosionComponent, 
			ComponentType.ExplosionInstanceComponent => entity.ExplosionInstanceComponent, 
			ComponentType.ExplosionReceiverComponent => entity.ExplosionReceiverComponent, 
			ComponentType.FirstPersonMovementComponent => entity.FirstPersonMovementComponent, 
			ComponentType.FlagPoleItemSpawnComponent => entity.FlagPoleItemSpawnComponent, 
			ComponentType.FlickerLightSizeComponent => entity.FlickerLightSizeComponent, 
			ComponentType.GamemodeSignComponent => entity.GamemodeSignComponent, 
			ComponentType.GameOverOnAllPlayersDeadComponent => entity.GameOverOnAllPlayersDeadComponent, 
			ComponentType.GoblinMovementComponent => entity.GoblinMovementComponent, 
			ComponentType.GoblinSpawnComponent => entity.GoblinSpawnComponent, 
			ComponentType.HatFallPropellerComponent => entity.HatFallPropellerComponent, 
			ComponentType.HealOnKillComponent => entity.HealOnKillComponent, 
			ComponentType.HitPointsComponent => entity.HitPointsComponent, 
			ComponentType.HudMarkerComponent => entity.HudMarkerComponent, 
			ComponentType.IconComponent => entity.IconComponent, 
			ComponentType.ImposterReplaceComponent => entity.ImposterReplaceComponent, 
			ComponentType.InteractableAudioPlayerComponent => entity.InteractableAudioPlayerComponent, 
			ComponentType.InteractableBounceComponent => entity.InteractableBounceComponent, 
			ComponentType.InteractableChameleonBranchComponent => entity.InteractableChameleonBranchComponent, 
			ComponentType.InteractableEmissionEnergyCurveComponent => entity.InteractableEmissionEnergyCurveComponent, 
			ComponentType.InteractableExplosionComponent => entity.InteractableExplosionComponent, 
			ComponentType.InteractableGravityComponent => entity.InteractableGravityComponent, 
			ComponentType.InteractableNodeVisibilityComponent => entity.InteractableNodeVisibilityComponent, 
			ComponentType.InteractableParticleComponent => entity.InteractableParticleComponent, 
			ComponentType.InteractableScaleCurveComponent => entity.InteractableScaleCurveComponent, 
			ComponentType.InteractableSpinComponent => entity.InteractableSpinComponent, 
			ComponentType.InventoryComponent => entity.InventoryComponent, 
			ComponentType.KnockbackOnHitComponent => entity.KnockbackOnHitComponent, 
			ComponentType.LifetimeComponent => entity.LifetimeComponent, 
			ComponentType.LightBlinkComponent => entity.LightBlinkComponent, 
			ComponentType.LineComponent => entity.LineComponent, 
			ComponentType.LoadLevelVolumeComponent => entity.LoadLevelVolumeComponent, 
			ComponentType.MeshRandomizerComponent => entity.MeshRandomizerComponent, 
			ComponentType.NetworkContactComponent => entity.NetworkContactComponent, 
			ComponentType.NetworkEntitySpawnComponent => entity.NetworkEntitySpawnComponent, 
			ComponentType.NetworkGroupComponent => entity.NetworkGroupComponent, 
			ComponentType.NetworkVoicePlayerComponent => entity.NetworkVoicePlayerComponent, 
			ComponentType.NodeRandomizerComponent => entity.NodeRandomizerComponent, 
			ComponentType.NoFallDamageAreaComponent => entity.NoFallDamageAreaComponent, 
			ComponentType.ParticleComponent => entity.ParticleComponent, 
			ComponentType.PickaxeHittableComponent => entity.PickaxeHittableComponent, 
			ComponentType.PickupItemOnDeathComponent => entity.PickupItemOnDeathComponent, 
			ComponentType.PlayerAmbientParticleComponent => entity.PlayerAmbientParticleComponent, 
			ComponentType.PlayerAnimationComponent => entity.PlayerAnimationComponent, 
			ComponentType.PlayerCameraComponent => entity.PlayerCameraComponent, 
			ComponentType.PlayerCatchComponent => entity.PlayerCatchComponent, 
			ComponentType.PlayerCheckpointComponent => entity.PlayerCheckpointComponent, 
			ComponentType.PlayerCollisionComponent => entity.PlayerCollisionComponent, 
			ComponentType.PlayerContactDamageComponent => entity.PlayerContactDamageComponent, 
			ComponentType.PlayerCrownComponent => entity.PlayerCrownComponent, 
			ComponentType.PlayerDamageAreaComponent => entity.PlayerDamageAreaComponent, 
			ComponentType.PlayerDropAdvantageComponent => entity.PlayerDropAdvantageComponent, 
			ComponentType.PlayerEmoteComponent => entity.PlayerEmoteComponent, 
			ComponentType.PlayerFallDamageComponent => entity.PlayerFallDamageComponent, 
			ComponentType.PlayerHandSlotComponent => entity.PlayerHandSlotComponent, 
			ComponentType.PlayerHealthComponent => entity.PlayerHealthComponent, 
			ComponentType.PlayerHealthDrainComponent => entity.PlayerHealthDrainComponent, 
			ComponentType.PlayerHonkComponent => entity.PlayerHonkComponent, 
			ComponentType.PlayerJourneyRecordComponent => entity.PlayerJourneyRecordComponent, 
			ComponentType.PlayerMaterialBootComponent => entity.PlayerMaterialBootComponent, 
			ComponentType.PlayerMeshComponent => entity.PlayerMeshComponent, 
			ComponentType.PlayerMonitorComponent => entity.PlayerMonitorComponent, 
			ComponentType.PlayerMovementSoundComponent => entity.PlayerMovementSoundComponent, 
			ComponentType.PlayerPickaxeComponent => entity.PlayerPickaxeComponent, 
			ComponentType.PlayerPingingComponent => entity.PlayerPingingComponent, 
			ComponentType.PlayerReviveComponent => entity.PlayerReviveComponent, 
			ComponentType.PlayerSkeletonComponent => entity.PlayerSkeletonComponent, 
			ComponentType.PlayerSlideEffectComponent => entity.PlayerSlideEffectComponent, 
			ComponentType.PlayerSpectateOnDeathComponent => entity.PlayerSpectateOnDeathComponent, 
			ComponentType.PlayerTeleportEffectComponent => entity.PlayerTeleportEffectComponent, 
			ComponentType.PlayerToastComponent => entity.PlayerToastComponent, 
			ComponentType.PlayerUnconsciousComponent => entity.PlayerUnconsciousComponent, 
			ComponentType.ProceduralCaveComponent => entity.ProceduralCaveComponent, 
			ComponentType.ProjectileRagdollComponent => entity.ProjectileRagdollComponent, 
			ComponentType.PuppyColorComponent => entity.PuppyColorComponent, 
			ComponentType.RagdollComponent => entity.RagdollComponent, 
			ComponentType.RandomBarkComponent => entity.RandomBarkComponent, 
			ComponentType.RandomScaleSeedPositionComponent => entity.RandomScaleSeedPositionComponent, 
			ComponentType.ReviveOnKillComponent => entity.ReviveOnKillComponent, 
			ComponentType.RotateComponent => entity.RotateComponent, 
			ComponentType.ScreenshotComponent => entity.ScreenshotComponent, 
			ComponentType.ShakeComponent => entity.ShakeComponent, 
			ComponentType.SpawnEntityOnDeathComponent => entity.SpawnEntityOnDeathComponent, 
			ComponentType.SpawnGrenadesOnExplosionComponent => entity.SpawnGrenadesOnExplosionComponent, 
			ComponentType.SpittingEnemyComponent => entity.SpittingEnemyComponent, 
			ComponentType.StickyComponent => entity.StickyComponent, 
			ComponentType.StunAreaComponent => entity.StunAreaComponent, 
			ComponentType.TalkAnimationBlendComponent => entity.TalkAnimationBlendComponent, 
			ComponentType.ThrowFlareComponent => entity.ThrowFlareComponent, 
			ComponentType.TrackerHatNumberComponent => entity.TrackerHatNumberComponent, 
			ComponentType.VoxelFieldComponent => entity.VoxelFieldComponent, 
			ComponentType.WaterBubbleComponent => entity.WaterBubbleComponent, 
			ComponentType.WinGameOnDeathComponent => entity.WinGameOnDeathComponent, 
			ComponentType.WorldEnvironmentBlendComponent => entity.WorldEnvironmentBlendComponent, 
			ComponentType.WorldEnvironmentSettingsComponent => entity.WorldEnvironmentSettingsComponent, 
			ComponentType.WormMovementComponent => entity.WormMovementComponent, 
			ComponentType.WormSpawnComponent => entity.WormSpawnComponent, 
			ComponentType.ZiplineComponent => entity.ZiplineComponent, 
			ComponentType.ZiplineUserComponent => entity.ZiplineUserComponent, 
			ComponentType.InteractableColliderTrackingComponent => entity.InteractableColliderTrackingComponent, 
			ComponentType.InteractableComponent => entity.InteractableComponent, 
			ComponentType.InteractableHolderComponent => entity.InteractableHolderComponent, 
			ComponentType.GenerateBlobOnContactComponent => entity.GenerateBlobOnContactComponent, 
			ComponentType.GenerateBridgeTrajectoryComponent => entity.GenerateBridgeTrajectoryComponent, 
			ComponentType.GenerateSpikeOnBounceComponent => entity.GenerateSpikeOnBounceComponent, 
			ComponentType.InteractableActivateFreezeBootComponent => entity.InteractableActivateFreezeBootComponent, 
			ComponentType.InteractableBatteryComponent => entity.InteractableBatteryComponent, 
			ComponentType.InteractableCameraComponent => entity.InteractableCameraComponent, 
			ComponentType.InteractableCrownComponent => entity.InteractableCrownComponent, 
			ComponentType.InteractableDrillerComponent => entity.InteractableDrillerComponent, 
			ComponentType.InteractableDrillLauncherComponent => entity.InteractableDrillLauncherComponent, 
			ComponentType.InteractableExtractorComponent => entity.InteractableExtractorComponent, 
			ComponentType.InteractableFeedFoodToPlayer => entity.InteractableFeedFoodToPlayer, 
			ComponentType.InteractableFlareComponent => entity.InteractableFlareComponent, 
			ComponentType.InteractableFoodVoiceModifierComponent => entity.InteractableFoodVoiceModifierComponent, 
			ComponentType.InteractableGravityModifierComponent => entity.InteractableGravityModifierComponent, 
			ComponentType.InteractableGrenadeComponent => entity.InteractableGrenadeComponent, 
			ComponentType.InteractableGunComponent => entity.InteractableGunComponent, 
			ComponentType.InteractableHealthPotionComponent => entity.InteractableHealthPotionComponent, 
			ComponentType.InteractableLaserGunComponent => entity.InteractableLaserGunComponent, 
			ComponentType.InteractableLoadLevelComponent => entity.InteractableLoadLevelComponent, 
			ComponentType.InteractableMegaphoneComponent => entity.InteractableMegaphoneComponent, 
			ComponentType.InteractablePickupItemComponent => entity.InteractablePickupItemComponent, 
			ComponentType.InteractablePlaySoundComponent => entity.InteractablePlaySoundComponent, 
			ComponentType.InteractableReviveAllComponent => entity.InteractableReviveAllComponent, 
			ComponentType.InteractableSetUnconsciousComponent => entity.InteractableSetUnconsciousComponent, 
			ComponentType.InteractableShowCharacterEditorComponent => entity.InteractableShowCharacterEditorComponent, 
			ComponentType.InteractableShowGameCustomizerComponent => entity.InteractableShowGameCustomizerComponent, 
			ComponentType.InteractableShowInviteOverlayComponent => entity.InteractableShowInviteOverlayComponent, 
			ComponentType.InteractableSpawnerComponent => entity.InteractableSpawnerComponent, 
			ComponentType.InteractableStartDrillerComponent => entity.InteractableStartDrillerComponent, 
			ComponentType.InteractableTeleporterComponent => entity.InteractableTeleporterComponent, 
			ComponentType.InteractableTreasureChestComponent => entity.InteractableTreasureChestComponent, 
			ComponentType.InteractableUnlockDogBallAchievementComponent => entity.InteractableUnlockDogBallAchievementComponent, 
			ComponentType.InteractableWinComponent => entity.InteractableWinComponent, 
			ComponentType.InteractableZiplineLauncherComponent => entity.InteractableZiplineLauncherComponent, 
			ComponentType.InverseExplosionSnakeComponent => entity.InverseExplosionSnakeComponent, 
			ComponentType.SpawnMeshOnBounceComponent => entity.SpawnMeshOnBounceComponent, 
			ComponentType.InteractionComponent => entity.InteractionComponent, 
			ComponentType.NetworkTransformComponent => entity.NetworkTransformComponent, 
			ComponentType.RotateHolderComponent => entity.RotateHolderComponent, 
			ComponentType.ChunkEntityComponent => entity.ChunkEntityComponent, 
			ComponentType.ChunkLoaderComponent => entity.ChunkLoaderComponent, 
			ComponentType.VoxelFieldInstance => entity.VoxelFieldInstance, 
			ComponentType.TestComponent => entity.TestComponent, 
			ComponentType.StatsRuntimeComponent => entity.StatsRuntimeComponent, 
			_ => null, 
		};
	}
}
