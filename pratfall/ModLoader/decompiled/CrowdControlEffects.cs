using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/crowdcontrol/CrowdControlEffects.cs")]
public class CrowdControlEffects : Node
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEffectTriggered = "OnEffectTriggered";

		public static readonly StringName OnEffectTriggeredGiveItem = "OnEffectTriggeredGiveItem";

		public static readonly StringName OnParameterEffectTriggered = "OnParameterEffectTriggered";

		public static readonly StringName OnBidWarEffectTriggered = "OnBidWarEffectTriggered";

		public static readonly StringName OnTimedEffectChanged = "OnTimedEffectChanged";

		public static readonly StringName ShowToast = "ShowToast";

		public static readonly StringName ShowToastForNonLocalPlayer = "ShowToastForNonLocalPlayer";

		public static readonly StringName CanEffectBeRun = "CanEffectBeRun";

		public static readonly StringName HandleEffectFloorMaterial = "HandleEffectFloorMaterial";

		public static readonly StringName GiveItemToPlayer = "GiveItemToPlayer";

		public static readonly StringName SpawnSceneInFront = "SpawnSceneInFront";
	}

	public new class PropertyName : Node.PropertyName
	{
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static CCEffectResult OnEffectTriggered(string id, string username, string eventName)
	{
		CCEffectResult cCEffectResult = CCEffectResult.FAILURE;
		switch (id)
		{
		case "jump":
			if (!Player.LocalPlayer.FirstPersonMovementComponent.IsGrounded)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.FirstPersonMovementComponent.Jump();
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "bonk":
			Player.LocalPlayer.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "bonk_random":
		{
			Player randomPlayer3 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead() && !player.PlayerUnconsciousComponent.IsUnconscious);
			if (randomPlayer3 == null)
			{
				return CCEffectResult.FAILURE;
			}
			randomPlayer3.PlayerUnconsciousComponent.RequestSetUnconsciousFor(3f);
			ShowToastForNonLocalPlayer(randomPlayer3, username, eventName);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "dig_down":
		{
			Vector3 globalPosition2 = Player.LocalPlayer.GlobalPosition;
			if (!ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(globalPosition2 + Vector3.Up * 0.01f, Vector3.Down, out var materialId2))
			{
				return CCEffectResult.RETRY;
			}
			ExplosionManager.Instance.DoShovel(globalPosition2, Vector3.Up, materialId2, 1f, spawnChunk: false);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "dig_down_random":
		{
			Player randomPlayer2 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead() && !player.PlayerUnconsciousComponent.IsUnconscious);
			if (randomPlayer2 == null)
			{
				return CCEffectResult.FAILURE;
			}
			Vector3 globalPosition = randomPlayer2.GlobalPosition;
			if (!ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(globalPosition + Vector3.Up * 0.01f, Vector3.Down, out var materialId))
			{
				return CCEffectResult.RETRY;
			}
			ExplosionManager.Instance.DoShovel(globalPosition, Vector3.Up, materialId, 1f, spawnChunk: false);
			ShowToastForNonLocalPlayer(randomPlayer2, username, eventName);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "drop_all":
			if (Player.LocalPlayer.InventoryComponent.GetItemCountInInventory() == 0)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.InventoryComponent.DropInventory();
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "drop_all_random":
		{
			Player randomPlayer4 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead());
			if (randomPlayer4 == null)
			{
				return CCEffectResult.FAILURE;
			}
			if (randomPlayer4.InventoryComponent.GetItemCountInInventory() == 0)
			{
				return CCEffectResult.RETRY;
			}
			randomPlayer4.InventoryComponent.RequestDropInventory();
			ShowToastForNonLocalPlayer(randomPlayer4, username, eventName);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "floor_cheese":
		case "floor_cloud":
		case "floor_foam":
		case "floor_ice":
		case "floor_lava":
			cCEffectResult = HandleEffectFloorMaterial(id);
			break;
		case "freeze_pop":
		{
			PlayerMaterialBootComponent target = null;
			Helper.IterateChildrenRecursively(Player.LocalPlayer, (Node node) => false, delegate(PlayerMaterialBootComponent cmp)
			{
				if (cmp.GameplayTag == GameplayTags.Curse_Lollypop)
				{
					target = cmp;
				}
			});
			if (target == null || target.Enabled)
			{
				return CCEffectResult.RETRY;
			}
			target.EnableForSeconds(60f);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "freeze_pop_random":
		{
			Player randomPlayer6 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead());
			if (randomPlayer6 == null)
			{
				return CCEffectResult.FAILURE;
			}
			PlayerMaterialBootComponent target2 = null;
			Helper.IterateChildrenRecursively(randomPlayer6, (Node node) => false, delegate(PlayerMaterialBootComponent cmp)
			{
				if (cmp.GameplayTag == GameplayTags.Curse_Lollypop)
				{
					target2 = cmp;
				}
			});
			if (target2 == null || target2.IsEnabled)
			{
				return CCEffectResult.RETRY;
			}
			target2.RequestEnableForSeconds(60f);
			ShowToastForNonLocalPlayer(randomPlayer6, username, eventName);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "give_food":
			cCEffectResult = GiveItemToPlayer(GameController.Instance.FoodDropPool.GetRandomScene(GD.Randi()));
			break;
		case "heal":
			if (Player.LocalPlayer.PlayerHealthComponent.CurrentTotalHealth >= 140)
			{
				return CCEffectResult.FAILURE;
			}
			Player.LocalPlayer.HitPointsComponent.Heal(150);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "honk":
			Player.LocalPlayer.PlayerHonkComponent.DoHonk(5f);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "kill":
			Player.LocalPlayer.HitPointsComponent.TakeDamage(150);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "kill_random":
		{
			Player randomPlayer = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead());
			if (randomPlayer == null)
			{
				return CCEffectResult.FAILURE;
			}
			randomPlayer.HitPointsComponent.RequestDamage(150);
			ShowToastForNonLocalPlayer(randomPlayer, username, eventName);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "revive":
			if (!Player.LocalPlayer.DeathComponent.IsDead())
			{
				return CCEffectResult.FAILURE;
			}
			Player.LocalPlayer.PlayerReviveComponent.RequestRevive(Player.LocalPlayer.GlobalPosition, 150, freeze: false);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "revive_random":
		{
			Player randomPlayer5 = GetRandomPlayer((Player player) => player.DeathComponent.IsDead());
			if (randomPlayer5 == null)
			{
				return CCEffectResult.FAILURE;
			}
			randomPlayer5.PlayerReviveComponent.RequestRevive(randomPlayer5.GlobalPosition, 150, freeze: false);
			ShowToastForNonLocalPlayer(randomPlayer5, username, eventName);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		}
		case "spawn_bomb":
			cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneGrenade, randomPlayer: false, username, eventName);
			break;
		case "spawn_bomb_random":
			cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneGrenade, randomPlayer: true, username, eventName);
			break;
		case "spawn_digging_mine":
			cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneDiggingMine, randomPlayer: false, username, eventName);
			break;
		case "spawn_digging_mine_random":
			cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneDiggingMine, randomPlayer: true, username, eventName);
			break;
		case "spawn_package":
			cCEffectResult = SpawnSceneInFront(GameController.Instance.ScenePackage, randomPlayer: false, username, eventName);
			break;
		case "spawn_rare_package":
			cCEffectResult = SpawnSceneInFront(GameController.Instance.ScenePackageRare, randomPlayer: false, username, eventName);
			break;
		case "step_backwards":
			Player.LocalPlayer.FirstPersonMovementComponent.DoOneStep(-1f);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "step_forwards":
			Player.LocalPlayer.FirstPersonMovementComponent.DoOneStep(1f);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "throw_current":
			if (!Player.LocalPlayer.InteractableHolderComponent.CurrentlyHeldInteractable.IsValid())
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.InteractableHolderComponent.DropCurrentlyHeldInteractable(20f);
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "throw_flare":
			if (Player.LocalPlayer.ThrowFlareComponent.CurrentFlares == 0)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.ThrowFlareComponent.DoThrowFlare();
			cCEffectResult = CCEffectResult.SUCCESS;
			break;
		case "throw_random":
		{
			int num3 = GD.RandRange(0, 2);
			for (int num4 = 0; num4 <= 2; num4++)
			{
				int slot = (num3 + num4) % 3;
				if (Player.LocalPlayer.InventoryComponent.GetInteractable(slot).IsValid())
				{
					Player.LocalPlayer.InventoryComponent.SelectSlot(slot);
					Player.LocalPlayer.InteractableHolderComponent.DropCurrentlyHeldInteractable(20f);
					cCEffectResult = CCEffectResult.SUCCESS;
					break;
				}
			}
			break;
		}
		case "trigger_worm":
			if (WorldEntity.Instance.IsValid())
			{
				if (WorldEntity.Instance.WormSpawnComponent.IsQuakeRunning)
				{
					return CCEffectResult.RETRY;
				}
				WorldEntity.Instance.WormSpawnComponent.TriggerWorm();
				cCEffectResult = CCEffectResult.SUCCESS;
			}
			break;
		case "spawn_bats_kick":
		{
			for (int num2 = 0; num2 < 3; num2++)
			{
				cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneBatKick, randomPlayer: false, username, eventName);
			}
			break;
		}
		case "spawn_bats_bomb":
		{
			for (int num = 0; num < 3; num++)
			{
				cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneBatExplode, randomPlayer: false, username, eventName);
			}
			break;
		}
		case "spawn_bats_eat":
		{
			for (int i = 0; i < 3; i++)
			{
				cCEffectResult = SpawnSceneInFront(GameController.Instance.SceneBatEat, randomPlayer: false, username, eventName);
			}
			break;
		}
		}
		if (cCEffectResult == CCEffectResult.SUCCESS)
		{
			ShowToast(username, eventName);
		}
		return cCEffectResult;
	}

	public static CCEffectResult OnEffectTriggeredGiveItem(string id, PackedScene scene, string username, string eventName)
	{
		CCEffectResult num = GiveItemToPlayer(scene);
		if (num == CCEffectResult.SUCCESS)
		{
			ShowToast(username, eventName);
		}
		return num;
	}

	public static CCEffectResult OnParameterEffectTriggered(string id, Variant parameter, string username, string eventName)
	{
		return CCEffectResult.SUCCESS;
	}

	public static CCEffectResult OnBidWarEffectTriggered(string id, string bid, string username, string eventName)
	{
		return CCEffectResult.SUCCESS;
	}

	public static CCEffectResult OnTimedEffectChanged(string id, TimedEffectType type, string username, string eventName)
	{
		CCEffectResult cCEffectResult = CCEffectResult.FAILURE;
		if (id == "use_pickaxe")
		{
			switch (type)
			{
			case TimedEffectType.Start:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = true;
				break;
			case TimedEffectType.Stop:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = false;
				break;
			case TimedEffectType.Pause:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = false;
				break;
			case TimedEffectType.Resume:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = true;
				break;
			}
			cCEffectResult = CCEffectResult.SUCCESS;
		}
		if (cCEffectResult == CCEffectResult.SUCCESS)
		{
			ShowToast(username, eventName);
		}
		return cCEffectResult;
	}

	private static void ShowToast(string username, string eventName)
	{
		ToastUIController.Instance.Show(string.Format(Localization.ToastCrowdControlEffectText, username, eventName));
		CrowdControlManager.Instance.EffectTriggeredSound.Play(Player.LocalPlayer.GlobalPosition);
	}

	private static void ShowToastForNonLocalPlayer(Player player, string username, string eventName)
	{
		if (player != Player.LocalPlayer)
		{
			player.PlayerToastComponent.ShowToast(allPlayers: false, string.Format(Localization.ToastCrowdControlEffectText, username, eventName));
		}
	}

	public static bool CanEffectBeRun(string id, bool allowedInHub, bool allowedWhileUnconscious)
	{
		if (!WorldEntity.Instance.IsValid())
		{
			return false;
		}
		if (LoadingScreenManager.Instance.IsValid() && LoadingScreenManager.Instance.IsVisible)
		{
			return false;
		}
		if (WorldEntity.Instance.IsHub && !allowedInHub)
		{
			return false;
		}
		if (!Player.LocalPlayer.IsValid())
		{
			return false;
		}
		if (Player.LocalPlayer.PlayerUnconsciousComponent.IsUnconscious && !allowedWhileUnconscious)
		{
			return false;
		}
		if (GameModeManager.Instance.IsValid() && GameModeManager.Instance.GetCurrentMode().IsValid() && !GameModeManager.Instance.GetCurrentMode().GetAllowCrowdControl())
		{
			return false;
		}
		return true;
	}

	private static CCEffectResult HandleEffectFloorMaterial(string id)
	{
		if (!Player.LocalPlayer.FirstPersonMovementComponent.IsGrounded)
		{
			return CCEffectResult.RETRY;
		}
		MaterialConfig material = null;
		if (id == "floor_cheese")
		{
			material = ProceduralCaveComponent.Instance.GetMaterialForId(10);
		}
		if (id == "floor_cloud")
		{
			material = ProceduralCaveComponent.Instance.GetMaterialForId(13);
		}
		if (id == "floor_foam")
		{
			material = ProceduralCaveComponent.Instance.GetMaterialForId(5);
		}
		if (id == "floor_ice")
		{
			material = ProceduralCaveComponent.Instance.GetMaterialForId(4);
		}
		if (id == "floor_lava")
		{
			material = ProceduralCaveComponent.Instance.GetMaterialForId(8);
		}
		ExplosionManager.Instance.ChangeMaterialInRadius(Player.LocalPlayer.GlobalPosition, 4f, material);
		return CCEffectResult.SUCCESS;
	}

	private static CCEffectResult GiveItemToPlayer(PackedScene scene)
	{
		IEntity entity = Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as IEntity;
		Player.LocalPlayer.InteractableHolderComponent.PickupInteractable(entity.InteractableComponent);
		return CCEffectResult.SUCCESS;
	}

	private static Player GetRandomPlayer(Func<Player, bool> filter)
	{
		List<Player> allPlayer = PlayerManager.Instance.GetAllPlayer();
		int num = GD.RandRange(0, allPlayer.Count - 1);
		for (int i = 0; i < allPlayer.Count; i++)
		{
			Player player = allPlayer[(i + num) % allPlayer.Count];
			if (player.IsValid() && filter(player))
			{
				return player;
			}
		}
		return null;
	}

	private static CCEffectResult SpawnSceneInFront(PackedScene scene, bool randomPlayer, string username, string eventName)
	{
		Player player = Player.LocalPlayer;
		if (randomPlayer)
		{
			player = GetRandomPlayer((Player p) => !p.DeathComponent.IsDead());
			if (player == null)
			{
				return CCEffectResult.FAILURE;
			}
		}
		Node3D holdTransform = player.InteractableHolderComponent.HoldTransform;
		Vector3 vector = holdTransform.GlobalPosition + holdTransform.GlobalBasis.Z * 1f;
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(vector, holdTransform.GlobalBasis.Z, out var materialId);
		ExplosionManager.Instance.DoShovel(vector, holdTransform.GlobalBasis.Z, materialId, 2f, spawnChunk: false);
		NetworkSpawnResult networkSpawnResult = Network.ComponentManager.SpawnNetworkPrefab(scene);
		Node3D node3D = networkSpawnResult.RootNode as Node3D;
		IEntity entity = networkSpawnResult.RootNode as IEntity;
		node3D.GlobalPosition = vector;
		if (entity.InteractableTreasureChestComponent.IsValid())
		{
			entity.InteractableTreasureChestComponent.MakeInteractableImmediately.Value = true;
		}
		if (entity.ChunkEntityComponent.IsValid())
		{
			entity.ChunkEntityComponent.SkipChunkCheckOnStart.Value = true;
		}
		ShowToastForNonLocalPlayer(player, username, eventName);
		return CCEffectResult.SUCCESS;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName.OnEffectTriggered, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnEffectTriggeredGiveItem, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnParameterEffectTriggered, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Nil, "parameter", PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.NilIsVariant, exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnBidWarEffectTriggered, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "bid", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnTimedEffectChanged, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "type", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ShowToast, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ShowToastForNonLocalPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CanEffectBeRun, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "allowedInHub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "allowedWhileUnconscious", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleEffectFloorMaterial, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GiveItemToPlayer, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnSceneInFront, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "randomPlayer", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEffectTriggered && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnEffectTriggered(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2])));
			return true;
		}
		if (method == MethodName.OnEffectTriggeredGiveItem && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnEffectTriggeredGiveItem(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<PackedScene>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.OnParameterEffectTriggered && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnParameterEffectTriggered(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<Variant>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.OnBidWarEffectTriggered && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnBidWarEffectTriggered(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.OnTimedEffectChanged && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnTimedEffectChanged(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<TimedEffectType>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.ShowToast && args.Count == 2)
		{
			ShowToast(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowToastForNonLocalPlayer && args.Count == 3)
		{
			ShowToastForNonLocalPlayer(VariantUtils.ConvertTo<Player>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CanEffectBeRun && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<bool>(CanEffectBeRun(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2])));
			return true;
		}
		if (method == MethodName.HandleEffectFloorMaterial && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(HandleEffectFloorMaterial(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.GiveItemToPlayer && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(GiveItemToPlayer(VariantUtils.ConvertTo<PackedScene>(in args[0])));
			return true;
		}
		if (method == MethodName.SpawnSceneInFront && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(SpawnSceneInFront(VariantUtils.ConvertTo<PackedScene>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEffectTriggered && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnEffectTriggered(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2])));
			return true;
		}
		if (method == MethodName.OnEffectTriggeredGiveItem && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnEffectTriggeredGiveItem(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<PackedScene>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.OnParameterEffectTriggered && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnParameterEffectTriggered(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<Variant>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.OnBidWarEffectTriggered && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnBidWarEffectTriggered(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.OnTimedEffectChanged && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(OnTimedEffectChanged(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<TimedEffectType>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		if (method == MethodName.ShowToast && args.Count == 2)
		{
			ShowToast(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowToastForNonLocalPlayer && args.Count == 3)
		{
			ShowToastForNonLocalPlayer(VariantUtils.ConvertTo<Player>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CanEffectBeRun && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<bool>(CanEffectBeRun(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2])));
			return true;
		}
		if (method == MethodName.HandleEffectFloorMaterial && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(HandleEffectFloorMaterial(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.GiveItemToPlayer && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(GiveItemToPlayer(VariantUtils.ConvertTo<PackedScene>(in args[0])));
			return true;
		}
		if (method == MethodName.SpawnSceneInFront && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(SpawnSceneInFront(VariantUtils.ConvertTo<PackedScene>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<string>(in args[3])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnEffectTriggered)
		{
			return true;
		}
		if (method == MethodName.OnEffectTriggeredGiveItem)
		{
			return true;
		}
		if (method == MethodName.OnParameterEffectTriggered)
		{
			return true;
		}
		if (method == MethodName.OnBidWarEffectTriggered)
		{
			return true;
		}
		if (method == MethodName.OnTimedEffectChanged)
		{
			return true;
		}
		if (method == MethodName.ShowToast)
		{
			return true;
		}
		if (method == MethodName.ShowToastForNonLocalPlayer)
		{
			return true;
		}
		if (method == MethodName.CanEffectBeRun)
		{
			return true;
		}
		if (method == MethodName.HandleEffectFloorMaterial)
		{
			return true;
		}
		if (method == MethodName.GiveItemToPlayer)
		{
			return true;
		}
		if (method == MethodName.SpawnSceneInFront)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
