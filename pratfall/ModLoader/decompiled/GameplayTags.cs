using Godot;

public class GameplayTags
{
	public static readonly GameplayTag Challenge_Win;

	public static readonly GameplayTag Collision_Ignore_Player;

	public static readonly GameplayTag Curse_Lollypop;

	public static readonly GameplayTag Debug_Godmode;

	public static readonly GameplayTag Demo_Win;

	public static readonly GameplayTag Game_Restart;

	public static readonly GameplayTag Harvestable_Wood;

	public static readonly GameplayTag Harvestable_Revive;

	public static readonly GameplayTag Harvestable_Stone;

	public static readonly GameplayTag Material_Glass;

	public static readonly GameplayTag Material_Metal;

	public static readonly GameplayTag Material_None;

	public static readonly GameplayTag Material_Organic;

	public static readonly GameplayTag Material_Sand;

	public static readonly GameplayTag Material_Stone;

	public static readonly GameplayTag Material_Wood;

	public static readonly GameplayTag Stats_Gameplay_Ate;

	public static readonly GameplayTag Stats_Gameplay_Ate_Freeze_Pop;

	public static readonly GameplayTag Stats_Gameplay_Ate_Grape_Juice;

	public static readonly GameplayTag Stats_Gameplay_Ball_For_Dog;

	public static readonly GameplayTag Stats_Gameplay_Bat_Hit;

	public static readonly GameplayTag Stats_Gameplay_Caught_Player;

	public static readonly GameplayTag Stats_Gameplay_Depth_Reached;

	public static readonly GameplayTag Stats_Gameplay_Died_By_Explosion;

	public static readonly GameplayTag Stats_Gameplay_Fall_Damage;

	public static readonly GameplayTag Stats_Gameplay_Finish_Game;

	public static readonly GameplayTag Stats_Gameplay_Heal;

	public static readonly GameplayTag Stats_Gameplay_New_Depth;

	public static readonly GameplayTag Stats_Gameplay_Open_Package;

	public static readonly GameplayTag Stats_Gameplay_Player_Damage;

	public static readonly GameplayTag Stats_Gameplay_Player_Death;

	public static readonly GameplayTag Stats_Gameplay_Revived_Player_Direct;

	public static readonly GameplayTag Stats_Gameplay_Revived_Player_Statue;

	public static readonly GameplayTag Stats_Gameplay_Stick_Chameleon_Grenade;

	public static readonly GameplayTag Stats_Gameplay_Stuck_Sticky_Bomb;

	public static readonly GameplayTag Stats_Gameplay_Threw_Flare;

	public static readonly GameplayTag Stats_Gameplay_Unconscious;

	public static readonly GameplayTag Stats_Gameplay_Win;

	public static readonly GameplayTag Stats_Gameplay_Worm_Hit;

	public static readonly GameplayTag Stats_Unlocked;

	static GameplayTags()
	{
		Challenge_Win = GD.Load<GameplayTag>("res://data/gameplay_tags/challenge_win.tres");
		Collision_Ignore_Player = GD.Load<GameplayTag>("res://data/gameplay_tags/collision_ignore_player.tres");
		Curse_Lollypop = GD.Load<GameplayTag>("res://data/gameplay_tags/curse_lollypop.tres");
		Debug_Godmode = GD.Load<GameplayTag>("res://data/gameplay_tags/debug_godmode_tag.tres");
		Demo_Win = GD.Load<GameplayTag>("res://data/gameplay_tags/demo_win.tres");
		Game_Restart = GD.Load<GameplayTag>("res://data/gameplay_tags/game_restart.tres");
		Harvestable_Wood = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_health.tres");
		Harvestable_Revive = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_revive.tres");
		Harvestable_Stone = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_stone.tres");
		Material_Glass = GD.Load<GameplayTag>("res://data/gameplay_tags/material_glass.tres");
		Material_Metal = GD.Load<GameplayTag>("res://data/gameplay_tags/material_metal.tres");
		Material_None = GD.Load<GameplayTag>("res://data/gameplay_tags/material_none.tres");
		Material_Organic = GD.Load<GameplayTag>("res://data/gameplay_tags/material_organic.tres");
		Material_Sand = GD.Load<GameplayTag>("res://data/gameplay_tags/material_sand.tres");
		Material_Stone = GD.Load<GameplayTag>("res://data/gameplay_tags/material_stone.tres");
		Material_Wood = GD.Load<GameplayTag>("res://data/gameplay_tags/material_wood.tres");
		Stats_Gameplay_Ate = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ate.tres");
		Stats_Gameplay_Ate_Freeze_Pop = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ate_freeze_pop.tres");
		Stats_Gameplay_Ate_Grape_Juice = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ate_grape_juice.tres");
		Stats_Gameplay_Ball_For_Dog = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ball_for_dog.tres");
		Stats_Gameplay_Bat_Hit = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_bat_hit.tres");
		Stats_Gameplay_Caught_Player = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_caught_player.tres");
		Stats_Gameplay_Depth_Reached = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_depth_reached.tres");
		Stats_Gameplay_Died_By_Explosion = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_died_by_explosion.tres");
		Stats_Gameplay_Fall_Damage = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_fall_damage.tres");
		Stats_Gameplay_Finish_Game = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_finish_game.tres");
		Stats_Gameplay_Heal = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_heal.tres");
		Stats_Gameplay_New_Depth = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_new_depth.tres");
		Stats_Gameplay_Open_Package = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_open_package.tres");
		Stats_Gameplay_Player_Damage = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_player_damage.tres");
		Stats_Gameplay_Player_Death = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_player_death.tres");
		Stats_Gameplay_Revived_Player_Direct = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_revived_player_direct.tres");
		Stats_Gameplay_Revived_Player_Statue = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_revived_player_statue.tres");
		Stats_Gameplay_Stick_Chameleon_Grenade = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_stick_chameleon_grenade.tres");
		Stats_Gameplay_Stuck_Sticky_Bomb = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_stuck_sticky_bomb.tres");
		Stats_Gameplay_Threw_Flare = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_threw_flare.tres");
		Stats_Gameplay_Unconscious = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_unconscious.tres");
		Stats_Gameplay_Win = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_win.tres");
		Stats_Gameplay_Worm_Hit = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_worm_hit.tres");
		Stats_Unlocked = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_unlocked.tres");
	}

	public static void PreloadAll()
	{
		_ = Challenge_Win;
		_ = Collision_Ignore_Player;
		_ = Curse_Lollypop;
		_ = Debug_Godmode;
		_ = Demo_Win;
		_ = Game_Restart;
		_ = Harvestable_Wood;
		_ = Harvestable_Revive;
		_ = Harvestable_Stone;
		_ = Material_Glass;
		_ = Material_Metal;
		_ = Material_None;
		_ = Material_Organic;
		_ = Material_Sand;
		_ = Material_Stone;
		_ = Material_Wood;
		_ = Stats_Gameplay_Ate;
		_ = Stats_Gameplay_Ate_Freeze_Pop;
		_ = Stats_Gameplay_Ate_Grape_Juice;
		_ = Stats_Gameplay_Ball_For_Dog;
		_ = Stats_Gameplay_Bat_Hit;
		_ = Stats_Gameplay_Caught_Player;
		_ = Stats_Gameplay_Depth_Reached;
		_ = Stats_Gameplay_Died_By_Explosion;
		_ = Stats_Gameplay_Fall_Damage;
		_ = Stats_Gameplay_Finish_Game;
		_ = Stats_Gameplay_Heal;
		_ = Stats_Gameplay_New_Depth;
		_ = Stats_Gameplay_Open_Package;
		_ = Stats_Gameplay_Player_Damage;
		_ = Stats_Gameplay_Player_Death;
		_ = Stats_Gameplay_Revived_Player_Direct;
		_ = Stats_Gameplay_Revived_Player_Statue;
		_ = Stats_Gameplay_Stick_Chameleon_Grenade;
		_ = Stats_Gameplay_Stuck_Sticky_Bomb;
		_ = Stats_Gameplay_Threw_Flare;
		_ = Stats_Gameplay_Unconscious;
		_ = Stats_Gameplay_Win;
		_ = Stats_Gameplay_Worm_Hit;
		_ = Stats_Unlocked;
	}
}
