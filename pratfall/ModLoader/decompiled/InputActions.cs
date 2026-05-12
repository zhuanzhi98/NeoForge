using System.Collections.Generic;
using Godot;

public static class InputActions
{
	public static readonly string[] IgnoreActionNamesStartWith = new string[3] { "ui_", "debug_", "_" };

	public static readonly List<InputSettingsAction> CachedActionNames = new List<InputSettingsAction>(32);

	private static readonly Dictionary<string, string> InputActionNameOverrides = new Dictionary<string, string>
	{
		{ "primary_action", "Use / Eat (hold)" },
		{ "drop_item", "Drop / Throw (hold)" },
		{ "spectator_previous", "Spectate Previous Player" },
		{ "spectator_next", "Spectate Next Player" },
		{ "catch", "Catch (hold)" },
		{ "ping", "Ping A Point" },
		{ "honk", "Squeeze Dog Toy" },
		{ "throw_flare", "Throw Glowstick" }
	};

	public static (string, string)[] AllActions = new(string, string)[55]
	{
		("ui_accept", "Ui Accept"),
		("ui_cancel", "Ui Cancel"),
		("ui_focus_next", "Ui Focus Next"),
		("ui_focus_prev", "Ui Focus Prev"),
		("ui_left", "Ui Left"),
		("ui_right", "Ui Right"),
		("ui_up", "Ui Up"),
		("ui_down", "Ui Down"),
		("move_left", "Move Left"),
		("move_right", "Move Right"),
		("move_forward", "Move Forward"),
		("move_backward", "Move Backward"),
		("primary_action", "Primary Action"),
		("sprint", "Sprint"),
		("sprint_toggle", "Sprint Toggle"),
		("jump", "Jump"),
		("interact", "Interact"),
		("drop_item", "Drop Item"),
		("emote", "Emote"),
		("spectator_previous", "Spectator Previous"),
		("spectator_next", "Spectator Next"),
		("debug_window_increase_size", "Debug Window Increase Size"),
		("debug_window_fullscreen", "Debug Window Fullscreen"),
		("_rotate", " Rotate"),
		("_toggle_pause_menu", " Toggle Pause Menu"),
		("look_left", "Look Left"),
		("look_right", "Look Right"),
		("look_up", "Look Up"),
		("look_down", "Look Down"),
		("catch", "Catch"),
		("catch_toggle", "Catch Toggle"),
		("throw_flare", "Throw Flare"),
		("debug_toggle_freeflycam", "Debug Toggle Freeflycam"),
		("ui_listen_cancel", "Ui Listen Cancel"),
		("item_select_next", "Item Select Next"),
		("item_select_previous", "Item Select Previous"),
		("item_select_1", "Item Select 1"),
		("item_select_2", "Item Select 2"),
		("item_select_3", "Item Select 3"),
		("item_stash", "Item Stash"),
		("use_pickaxe", "Use Pickaxe"),
		("ping", "Ping"),
		("ui_reset_option", "Ui Reset Option"),
		("honk", "Honk"),
		("debug_toggle_hud", "Debug Toggle Hud"),
		("ui_reset_category_option", "Ui Reset Category Option"),
		("debug_reload_editor_data", "Debug Reload Editor Data"),
		("spectate_zoom_in", "Spectate Zoom In"),
		("spectate_zoom_out", "Spectate Zoom Out"),
		("debug_reload_level", "Debug Reload Level"),
		("debug_change_language", "Debug Change Language"),
		("ui_tab_next", "Ui Tab Next"),
		("ui_tab_prev", "Ui Tab Prev"),
		("ui_scroll_up", "Ui Scroll Up"),
		("ui_scroll_down", "Ui Scroll Down")
	};

	public static readonly StringName UiAccept = new StringName("ui_accept");

	public static readonly StringName UiCancel = new StringName("ui_cancel");

	public static readonly StringName UiFocusNext = new StringName("ui_focus_next");

	public static readonly StringName UiFocusPrev = new StringName("ui_focus_prev");

	public static readonly StringName UiLeft = new StringName("ui_left");

	public static readonly StringName UiRight = new StringName("ui_right");

	public static readonly StringName UiUp = new StringName("ui_up");

	public static readonly StringName UiDown = new StringName("ui_down");

	public static readonly StringName MoveLeft = new StringName("move_left");

	public static readonly StringName MoveRight = new StringName("move_right");

	public static readonly StringName MoveForward = new StringName("move_forward");

	public static readonly StringName MoveBackward = new StringName("move_backward");

	public static readonly StringName PrimaryAction = new StringName("primary_action");

	public static readonly StringName Sprint = new StringName("sprint");

	public static readonly StringName SprintToggle = new StringName("sprint_toggle");

	public static readonly StringName Jump = new StringName("jump");

	public static readonly StringName Interact = new StringName("interact");

	public static readonly StringName DropItem = new StringName("drop_item");

	public static readonly StringName Emote = new StringName("emote");

	public static readonly StringName SpectatorPrevious = new StringName("spectator_previous");

	public static readonly StringName SpectatorNext = new StringName("spectator_next");

	public static readonly StringName DebugWindowIncreaseSize = new StringName("debug_window_increase_size");

	public static readonly StringName DebugWindowFullscreen = new StringName("debug_window_fullscreen");

	public static readonly StringName Rotate = new StringName("_rotate");

	public static readonly StringName TogglePauseMenu = new StringName("_toggle_pause_menu");

	public static readonly StringName LookLeft = new StringName("look_left");

	public static readonly StringName LookRight = new StringName("look_right");

	public static readonly StringName LookUp = new StringName("look_up");

	public static readonly StringName LookDown = new StringName("look_down");

	public static readonly StringName Catch = new StringName("catch");

	public static readonly StringName CatchToggle = new StringName("catch_toggle");

	public static readonly StringName ThrowFlare = new StringName("throw_flare");

	public static readonly StringName DebugToggleFreeflycam = new StringName("debug_toggle_freeflycam");

	public static readonly StringName UiListenCancel = new StringName("ui_listen_cancel");

	public static readonly StringName ItemSelectNext = new StringName("item_select_next");

	public static readonly StringName ItemSelectPrevious = new StringName("item_select_previous");

	public static readonly StringName ItemSelect1 = new StringName("item_select_1");

	public static readonly StringName ItemSelect2 = new StringName("item_select_2");

	public static readonly StringName ItemSelect3 = new StringName("item_select_3");

	public static readonly StringName ItemStash = new StringName("item_stash");

	public static readonly StringName UsePickaxe = new StringName("use_pickaxe");

	public static readonly StringName Ping = new StringName("ping");

	public static readonly StringName UiResetOption = new StringName("ui_reset_option");

	public static readonly StringName Honk = new StringName("honk");

	public static readonly StringName DebugToggleHud = new StringName("debug_toggle_hud");

	public static readonly StringName UiResetCategoryOption = new StringName("ui_reset_category_option");

	public static readonly StringName DebugReloadEditorData = new StringName("debug_reload_editor_data");

	public static readonly StringName SpectateZoomIn = new StringName("spectate_zoom_in");

	public static readonly StringName SpectateZoomOut = new StringName("spectate_zoom_out");

	public static readonly StringName DebugReloadLevel = new StringName("debug_reload_level");

	public static readonly StringName DebugChangeLanguage = new StringName("debug_change_language");

	public static readonly StringName UiTabNext = new StringName("ui_tab_next");

	public static readonly StringName UiTabPrev = new StringName("ui_tab_prev");

	public static readonly StringName UiScrollUp = new StringName("ui_scroll_up");

	public static readonly StringName UiScrollDown = new StringName("ui_scroll_down");

	public static void Setup()
	{
		CachedActionNames.Clear();
		for (int i = 0; i < AllActions.Length; i++)
		{
			string item = AllActions[i].Item1;
			StringName actionName = new StringName(item);
			StringName inputActionName = GetInputActionName(item);
			bool flag = false;
			string[] ignoreActionNamesStartWith = IgnoreActionNamesStartWith;
			foreach (string value in ignoreActionNamesStartWith)
			{
				if (item.StartsWith(value))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CachedActionNames.Add(new InputSettingsAction(actionName, inputActionName));
			}
		}
	}

	public static StringName GetInputActionName(string inputActionName)
	{
		if (InputActionNameOverrides.TryGetValue(inputActionName, out var value))
		{
			return new StringName(value);
		}
		return new StringName(Helper.SnakeToTitle(inputActionName));
	}
}
