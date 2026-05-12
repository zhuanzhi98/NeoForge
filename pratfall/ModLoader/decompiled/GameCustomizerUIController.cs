using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Steamworks;
using Steamworks.Data;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/GameCustomizerUIController.cs")]
public class GameCustomizerUIController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public new static readonly StringName ViewDidDisappear = "ViewDidDisappear";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnGameModeChanged = "OnGameModeChanged";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName HandleTabBar = "HandleTabBar";

		public static readonly StringName SetTabActive = "SetTabActive";

		public new static readonly StringName Show = "Show";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName EnsureLeaderboardEntries = "EnsureLeaderboardEntries";

		public static readonly StringName HideAllLeaderboardEntries = "HideAllLeaderboardEntries";

		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName UpdateLeaderboard = "UpdateLeaderboard";

		public static readonly StringName UpdateSeedCountdownLabel = "UpdateSeedCountdownLabel";

		public static readonly StringName OnSelectDefaultModeButtonClicked = "OnSelectDefaultModeButtonClicked";

		public static readonly StringName OnSelectSpeedrunModeButtonClicked = "OnSelectSpeedrunModeButtonClicked";

		public static readonly StringName OnSelectCustomModeButtonClicked = "OnSelectCustomModeButtonClicked";

		public static readonly StringName OnCustomizeButtonClicked = "OnCustomizeButtonClicked";

		public static readonly StringName OnCloseButtonClicked = "OnCloseButtonClicked";

		public static readonly StringName SetLeaderboardTabActive = "SetLeaderboardTabActive";

		public static readonly StringName HandleManualScroll = "HandleManualScroll";

		public static readonly StringName ResetScrolling = "ResetScrolling";

		public static readonly StringName CreateDummyLeaderboardEntries = "CreateDummyLeaderboardEntries";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName DefaultModeButton = "DefaultModeButton";

		public static readonly StringName SpeedrunModeButton = "SpeedrunModeButton";

		public static readonly StringName CustomModeButton = "CustomModeButton";

		public static readonly StringName DefaultDescriptionControl = "DefaultDescriptionControl";

		public static readonly StringName SpeedrunDescriptionControl = "SpeedrunDescriptionControl";

		public static readonly StringName CustomDescriptionControl = "CustomDescriptionControl";

		public static readonly StringName SeedCountdownLabel = "SeedCountdownLabel";

		public static readonly StringName LeaderboardEntryPrefab = "LeaderboardEntryPrefab";

		public static readonly StringName LeaderboardScrollContainer = "LeaderboardScrollContainer";

		public static readonly StringName LeaderboardControl = "LeaderboardControl";

		public static readonly StringName LeaderboardLoading = "LeaderboardLoading";

		public static readonly StringName LeaderboardEntriesRoot = "LeaderboardEntriesRoot";

		public static readonly StringName LeaderboardTabBar = "LeaderboardTabBar";

		public static readonly StringName LeaderboardCount = "LeaderboardCount";

		public static readonly StringName ManualScrollSpeed = "ManualScrollSpeed";

		public static readonly StringName ShowDummyLeaderboardData = "ShowDummyLeaderboardData";

		public static readonly StringName CustomizeControl = "CustomizeControl";

		public static readonly StringName ButtonCustomize = "ButtonCustomize";

		public static readonly StringName ButtonView = "ButtonView";

		public static readonly StringName _lastInputSource = "_lastInputSource";

		public static readonly StringName _leaderboardMode = "_leaderboardMode";

		public static readonly StringName _currentTabIndex = "_currentTabIndex";

		public static readonly StringName _updateSeedCountdownTime = "_updateSeedCountdownTime";

		public static readonly StringName _scrollPos = "_scrollPos";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static GameCustomizerUIController Instance;

	[ExportGroup("Mode", "")]
	[Export(PropertyHint.None, "")]
	public Button DefaultModeButton;

	[Export(PropertyHint.None, "")]
	public Button SpeedrunModeButton;

	[Export(PropertyHint.None, "")]
	public Button CustomModeButton;

	[Export(PropertyHint.None, "")]
	public Control DefaultDescriptionControl;

	[Export(PropertyHint.None, "")]
	public Control SpeedrunDescriptionControl;

	[Export(PropertyHint.None, "")]
	public Control CustomDescriptionControl;

	[Export(PropertyHint.None, "")]
	public Label SeedCountdownLabel;

	[ExportGroup("Leaderboard", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene LeaderboardEntryPrefab;

	[Export(PropertyHint.None, "")]
	public ScrollContainer LeaderboardScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control LeaderboardControl;

	[Export(PropertyHint.None, "")]
	public Control LeaderboardLoading;

	[Export(PropertyHint.None, "")]
	public Control LeaderboardEntriesRoot;

	[Export(PropertyHint.None, "")]
	public TabBar LeaderboardTabBar;

	[Export(PropertyHint.None, "")]
	public int LeaderboardCount = 20;

	[Export(PropertyHint.None, "")]
	public float ManualScrollSpeed = 700f;

	[Export(PropertyHint.None, "")]
	public bool ShowDummyLeaderboardData;

	[ExportGroup("Customize", "")]
	[Export(PropertyHint.None, "")]
	public Control CustomizeControl;

	[Export(PropertyHint.None, "")]
	public Button ButtonCustomize;

	[Export(PropertyHint.None, "")]
	public Control ButtonView;

	private InputSource _lastInputSource;

	private LeaderboardMode _leaderboardMode;

	private readonly List<LeaderboardEntryUIController> _leaderboardEntries = new List<LeaderboardEntryUIController>(32);

	private int _currentTabIndex;

	private double _updateSeedCountdownTime;

	private float _scrollPos;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		ShowDummyLeaderboardData = false;
		GameEventBus.OnGameEventReceived += GameEventBusOnOnGameEventReceived;
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Combine(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
	}

	public override void _Ready()
	{
		base._Ready();
		ResetScrolling();
		LeaderboardLoading.Visible = false;
		EnsureLeaderboardEntries(20);
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		ResetScrolling();
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		ResetScrolling();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GameEventBus.OnGameEventReceived -= GameEventBusOnOnGameEventReceived;
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Remove(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
	}

	private void GameEventBusOnOnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (object.Equals(tag, GameplayTags.Game_Restart) && IsVisible())
		{
			OnCloseButtonClicked();
		}
	}

	private void OnGameModeChanged(byte index)
	{
		UpdateUI();
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		HandleManualScroll(delta);
		_updateSeedCountdownTime += delta;
		if (_updateSeedCountdownTime >= 1.0)
		{
			_updateSeedCountdownTime -= 1.0;
			UpdateSeedCountdownLabel();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible)
		{
			return;
		}
		if (GameModeManager.Instance.GetCurrentModeIndex() == 1)
		{
			HandleTabBar(LeaderboardTabBar);
		}
		if (inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				OnCloseButtonClicked();
			}, 1uL);
		}
	}

	public void HandleTabBar(TabBar tabBar)
	{
		if (Input.IsActionJustPressed(InputActions.UiTabNext))
		{
			int currentTab = tabBar.CurrentTab;
			currentTab = (currentTab + 1) % tabBar.TabCount;
			tabBar.SetCurrentTab(currentTab);
			SetTabActive(currentTab);
		}
		if (Input.IsActionJustPressed(InputActions.UiTabPrev))
		{
			int currentTab2 = tabBar.CurrentTab;
			currentTab2 = (currentTab2 - 1 + tabBar.TabCount) % tabBar.TabCount;
			tabBar.SetCurrentTab(currentTab2);
			SetTabActive(currentTab2);
		}
	}

	private void SetTabActive(int index)
	{
		if (index != _currentTabIndex)
		{
			UpdateLeaderboard((LeaderboardMode)index);
			_currentTabIndex = index;
		}
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			UpdateUI();
			InputManager.Instance.RequestShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: false);
			UpdateSeedCountdownLabel();
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			InputManager.Instance.ReleaseShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: true);
		}
		base.Hide();
	}

	private void EnsureLeaderboardEntries(int count)
	{
		int num = count - _leaderboardEntries.Count;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				LeaderboardEntryUIController leaderboardEntryUIController = LeaderboardEntryPrefab.Instantiate<LeaderboardEntryUIController>(PackedScene.GenEditState.Disabled);
				leaderboardEntryUIController.SetVisible(visible: false);
				LeaderboardEntriesRoot.AddChild(leaderboardEntryUIController, forceReadableName: false, InternalMode.Disabled);
				_leaderboardEntries.Add(leaderboardEntryUIController);
			}
		}
	}

	private void HideAllLeaderboardEntries()
	{
		LeaderboardLoading.Visible = true;
		foreach (LeaderboardEntryUIController leaderboardEntry in _leaderboardEntries)
		{
			leaderboardEntry.SetVisible(visible: false);
		}
	}

	private void UpdateUI()
	{
		switch (GameModeManager.Instance.GetCurrentModeIndex())
		{
		case 0:
			DefaultModeButton.ToggleMode = true;
			DefaultModeButton.ButtonPressed = true;
			SpeedrunModeButton.ToggleMode = false;
			CustomModeButton.ToggleMode = false;
			DefaultDescriptionControl.Visible = true;
			SpeedrunDescriptionControl.Visible = false;
			CustomDescriptionControl.Visible = false;
			if (LeaderboardControl.IsValid())
			{
				LeaderboardControl.Visible = false;
			}
			CustomizeControl.Visible = false;
			break;
		case 1:
			DefaultModeButton.ToggleMode = false;
			SpeedrunModeButton.ToggleMode = true;
			SpeedrunModeButton.ButtonPressed = true;
			CustomModeButton.ToggleMode = false;
			DefaultDescriptionControl.Visible = false;
			SpeedrunDescriptionControl.Visible = true;
			CustomDescriptionControl.Visible = false;
			if (LeaderboardControl.IsValid() && SpeedrunManager.Instance.HasLeaderboard())
			{
				LeaderboardControl.Visible = true;
				UpdateLeaderboard(_leaderboardMode);
			}
			CustomizeControl.Visible = false;
			break;
		default:
			DefaultModeButton.ToggleMode = false;
			SpeedrunModeButton.ToggleMode = false;
			CustomModeButton.ToggleMode = true;
			CustomModeButton.ButtonPressed = true;
			DefaultDescriptionControl.Visible = false;
			SpeedrunDescriptionControl.Visible = false;
			CustomDescriptionControl.Visible = true;
			if (LeaderboardControl.IsValid())
			{
				LeaderboardControl.Visible = false;
			}
			CustomizeControl.Visible = true;
			break;
		}
		bool flag = !LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority();
		DefaultModeButton.Disabled = flag;
		DefaultModeButton.FocusMode = (Control.FocusModeEnum)(flag ? 0 : 2);
		SpeedrunModeButton.Disabled = flag;
		SpeedrunModeButton.FocusMode = (Control.FocusModeEnum)(flag ? 0 : 2);
		CustomModeButton.Disabled = flag;
		CustomModeButton.FocusMode = (Control.FocusModeEnum)(flag ? 0 : 2);
		if (LevelManager.Instance.IsValid())
		{
			ButtonCustomize.Visible = LevelManager.Instance.NetworkComponent.HasAuthority();
			ButtonView.Visible = !LevelManager.Instance.NetworkComponent.HasAuthority();
		}
	}

	private async void UpdateLeaderboard(LeaderboardMode mode)
	{
		try
		{
			_leaderboardMode = mode;
			if (!SpeedrunManager.Instance.HasLeaderboard())
			{
				return;
			}
			HideAllLeaderboardEntries();
			if (ShowDummyLeaderboardData)
			{
				CreateDummyLeaderboardEntries(100);
			}
			else
			{
				LeaderboardEntry[] array = await SpeedrunManager.Instance.GetLeaderboardEntriesAsync(mode, LeaderboardCount);
				if (array != null)
				{
					int num = array.Length;
					EnsureLeaderboardEntries(num);
					SteamId userId = Steam.UserId;
					for (int i = 0; i < num; i++)
					{
						LeaderboardEntry leaderboardEntry = array[i];
						bool isLocalPlayer = (ulong)leaderboardEntry.User.Id == (ulong)userId;
						int groupSize = 1;
						if (leaderboardEntry.Details != null && leaderboardEntry.Details.Length != 0)
						{
							int num2 = leaderboardEntry.Details[0];
							if (num2 != 1)
							{
								groupSize = num2;
							}
						}
						_leaderboardEntries[i].SetVisible(visible: true);
						_leaderboardEntries[i].SetData(isLocalPlayer, leaderboardEntry.GlobalRank, leaderboardEntry.User.Name, groupSize, leaderboardEntry.Score);
					}
				}
			}
			LeaderboardLoading.Visible = false;
		}
		catch
		{
		}
	}

	private void UpdateSeedCountdownLabel()
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Helper.GetSecondsUntilNextWeek());
		string text = $"{(int)timeSpan.TotalDays:00}:{timeSpan.Hours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
		SeedCountdownLabel.Text = text;
	}

	private void OnSelectDefaultModeButtonClicked()
	{
		GameModeManager.Instance.SetMode(0);
		UpdateUI();
	}

	private void OnSelectSpeedrunModeButtonClicked()
	{
		GameModeManager.Instance.SetMode(1);
		UpdateUI();
	}

	private void OnSelectCustomModeButtonClicked()
	{
		GameModeManager.Instance.SetMode(2);
		UpdateUI();
	}

	private void OnCustomizeButtonClicked()
	{
		CustomGameModeUIController.Instance.Show();
		UpdateUI();
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	private void SetLeaderboardTabActive(int index)
	{
		LeaderboardTabBar.SetCurrentTab(index);
		UpdateLeaderboard((LeaderboardMode)index);
	}

	private void HandleManualScroll(double delta)
	{
		float num = Input.GetActionStrength(InputActions.UiScrollDown) - Input.GetActionStrength(InputActions.UiScrollUp);
		if (Mathf.Abs(num) > 0.1f)
		{
			_scrollPos += num * ManualScrollSpeed * (float)delta;
			int num2 = (int)(LeaderboardScrollContainer.GetVScrollBar().MaxValue - LeaderboardScrollContainer.GetVScrollBar().Page);
			_scrollPos = Mathf.Clamp(_scrollPos, 0f, num2);
			LeaderboardScrollContainer.ScrollVertical = (int)_scrollPos;
		}
	}

	private void ResetScrolling()
	{
		LeaderboardScrollContainer.ScrollVertical = 0;
		_scrollPos = 0f;
	}

	private void CreateDummyLeaderboardEntries(int count)
	{
		EnsureLeaderboardEntries(count);
		for (int i = 0; i < count; i++)
		{
			int groupSize = 1;
			_leaderboardEntries[i].SetVisible(visible: true);
			_leaderboardEntries[i].SetData(isLocalPlayer: false, i, "Dummy User", groupSize, 1);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(26)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGameModeChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.HandleTabBar, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tabBar", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("TabBar"), exported: false)
			}, null),
			new MethodInfo(MethodName.SetTabActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnsureLeaderboardEntries, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "count", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HideAllLeaderboardEntries, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateLeaderboard, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "mode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateSeedCountdownLabel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSelectDefaultModeButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSelectSpeedrunModeButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSelectCustomModeButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCustomizeButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCloseButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetLeaderboardTabActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleManualScroll, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetScrolling, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CreateDummyLeaderboardEntries, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "count", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ViewDidAppear && args.Count == 0)
		{
			ViewDidAppear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ViewDidDisappear && args.Count == 0)
		{
			ViewDidDisappear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGameModeChanged && args.Count == 1)
		{
			OnGameModeChanged(VariantUtils.ConvertTo<byte>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleTabBar && args.Count == 1)
		{
			HandleTabBar(VariantUtils.ConvertTo<TabBar>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetTabActive && args.Count == 1)
		{
			SetTabActive(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Show && args.Count == 0)
		{
			Show();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Hide && args.Count == 0)
		{
			Hide();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnsureLeaderboardEntries && args.Count == 1)
		{
			EnsureLeaderboardEntries(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HideAllLeaderboardEntries && args.Count == 0)
		{
			HideAllLeaderboardEntries();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateLeaderboard && args.Count == 1)
		{
			UpdateLeaderboard(VariantUtils.ConvertTo<LeaderboardMode>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateSeedCountdownLabel && args.Count == 0)
		{
			UpdateSeedCountdownLabel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSelectDefaultModeButtonClicked && args.Count == 0)
		{
			OnSelectDefaultModeButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSelectSpeedrunModeButtonClicked && args.Count == 0)
		{
			OnSelectSpeedrunModeButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSelectCustomModeButtonClicked && args.Count == 0)
		{
			OnSelectCustomModeButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCustomizeButtonClicked && args.Count == 0)
		{
			OnCustomizeButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCloseButtonClicked && args.Count == 0)
		{
			OnCloseButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLeaderboardTabActive && args.Count == 1)
		{
			SetLeaderboardTabActive(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleManualScroll && args.Count == 1)
		{
			HandleManualScroll(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetScrolling && args.Count == 0)
		{
			ResetScrolling();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CreateDummyLeaderboardEntries && args.Count == 1)
		{
			CreateDummyLeaderboardEntries(VariantUtils.ConvertTo<int>(in args[0]));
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.ViewDidAppear)
		{
			return true;
		}
		if (method == MethodName.ViewDidDisappear)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnGameModeChanged)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.HandleTabBar)
		{
			return true;
		}
		if (method == MethodName.SetTabActive)
		{
			return true;
		}
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.Hide)
		{
			return true;
		}
		if (method == MethodName.EnsureLeaderboardEntries)
		{
			return true;
		}
		if (method == MethodName.HideAllLeaderboardEntries)
		{
			return true;
		}
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		if (method == MethodName.UpdateLeaderboard)
		{
			return true;
		}
		if (method == MethodName.UpdateSeedCountdownLabel)
		{
			return true;
		}
		if (method == MethodName.OnSelectDefaultModeButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnSelectSpeedrunModeButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnSelectCustomModeButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnCustomizeButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnCloseButtonClicked)
		{
			return true;
		}
		if (method == MethodName.SetLeaderboardTabActive)
		{
			return true;
		}
		if (method == MethodName.HandleManualScroll)
		{
			return true;
		}
		if (method == MethodName.ResetScrolling)
		{
			return true;
		}
		if (method == MethodName.CreateDummyLeaderboardEntries)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.DefaultModeButton)
		{
			DefaultModeButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.SpeedrunModeButton)
		{
			SpeedrunModeButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.CustomModeButton)
		{
			CustomModeButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.DefaultDescriptionControl)
		{
			DefaultDescriptionControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.SpeedrunDescriptionControl)
		{
			SpeedrunDescriptionControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CustomDescriptionControl)
		{
			CustomDescriptionControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.SeedCountdownLabel)
		{
			SeedCountdownLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardEntryPrefab)
		{
			LeaderboardEntryPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardScrollContainer)
		{
			LeaderboardScrollContainer = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardControl)
		{
			LeaderboardControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardLoading)
		{
			LeaderboardLoading = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardEntriesRoot)
		{
			LeaderboardEntriesRoot = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardTabBar)
		{
			LeaderboardTabBar = VariantUtils.ConvertTo<TabBar>(in value);
			return true;
		}
		if (name == PropertyName.LeaderboardCount)
		{
			LeaderboardCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ManualScrollSpeed)
		{
			ManualScrollSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShowDummyLeaderboardData)
		{
			ShowDummyLeaderboardData = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CustomizeControl)
		{
			CustomizeControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ButtonCustomize)
		{
			ButtonCustomize = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ButtonView)
		{
			ButtonView = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			_lastInputSource = VariantUtils.ConvertTo<InputSource>(in value);
			return true;
		}
		if (name == PropertyName._leaderboardMode)
		{
			_leaderboardMode = VariantUtils.ConvertTo<LeaderboardMode>(in value);
			return true;
		}
		if (name == PropertyName._currentTabIndex)
		{
			_currentTabIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._updateSeedCountdownTime)
		{
			_updateSeedCountdownTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._scrollPos)
		{
			_scrollPos = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DefaultModeButton)
		{
			value = VariantUtils.CreateFrom(in DefaultModeButton);
			return true;
		}
		if (name == PropertyName.SpeedrunModeButton)
		{
			value = VariantUtils.CreateFrom(in SpeedrunModeButton);
			return true;
		}
		if (name == PropertyName.CustomModeButton)
		{
			value = VariantUtils.CreateFrom(in CustomModeButton);
			return true;
		}
		if (name == PropertyName.DefaultDescriptionControl)
		{
			value = VariantUtils.CreateFrom(in DefaultDescriptionControl);
			return true;
		}
		if (name == PropertyName.SpeedrunDescriptionControl)
		{
			value = VariantUtils.CreateFrom(in SpeedrunDescriptionControl);
			return true;
		}
		if (name == PropertyName.CustomDescriptionControl)
		{
			value = VariantUtils.CreateFrom(in CustomDescriptionControl);
			return true;
		}
		if (name == PropertyName.SeedCountdownLabel)
		{
			value = VariantUtils.CreateFrom(in SeedCountdownLabel);
			return true;
		}
		if (name == PropertyName.LeaderboardEntryPrefab)
		{
			value = VariantUtils.CreateFrom(in LeaderboardEntryPrefab);
			return true;
		}
		if (name == PropertyName.LeaderboardScrollContainer)
		{
			value = VariantUtils.CreateFrom(in LeaderboardScrollContainer);
			return true;
		}
		if (name == PropertyName.LeaderboardControl)
		{
			value = VariantUtils.CreateFrom(in LeaderboardControl);
			return true;
		}
		if (name == PropertyName.LeaderboardLoading)
		{
			value = VariantUtils.CreateFrom(in LeaderboardLoading);
			return true;
		}
		if (name == PropertyName.LeaderboardEntriesRoot)
		{
			value = VariantUtils.CreateFrom(in LeaderboardEntriesRoot);
			return true;
		}
		if (name == PropertyName.LeaderboardTabBar)
		{
			value = VariantUtils.CreateFrom(in LeaderboardTabBar);
			return true;
		}
		if (name == PropertyName.LeaderboardCount)
		{
			value = VariantUtils.CreateFrom(in LeaderboardCount);
			return true;
		}
		if (name == PropertyName.ManualScrollSpeed)
		{
			value = VariantUtils.CreateFrom(in ManualScrollSpeed);
			return true;
		}
		if (name == PropertyName.ShowDummyLeaderboardData)
		{
			value = VariantUtils.CreateFrom(in ShowDummyLeaderboardData);
			return true;
		}
		if (name == PropertyName.CustomizeControl)
		{
			value = VariantUtils.CreateFrom(in CustomizeControl);
			return true;
		}
		if (name == PropertyName.ButtonCustomize)
		{
			value = VariantUtils.CreateFrom(in ButtonCustomize);
			return true;
		}
		if (name == PropertyName.ButtonView)
		{
			value = VariantUtils.CreateFrom(in ButtonView);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			value = VariantUtils.CreateFrom(in _lastInputSource);
			return true;
		}
		if (name == PropertyName._leaderboardMode)
		{
			value = VariantUtils.CreateFrom(in _leaderboardMode);
			return true;
		}
		if (name == PropertyName._currentTabIndex)
		{
			value = VariantUtils.CreateFrom(in _currentTabIndex);
			return true;
		}
		if (name == PropertyName._updateSeedCountdownTime)
		{
			value = VariantUtils.CreateFrom(in _updateSeedCountdownTime);
			return true;
		}
		if (name == PropertyName._scrollPos)
		{
			value = VariantUtils.CreateFrom(in _scrollPos);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mode", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DefaultModeButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpeedrunModeButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomModeButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DefaultDescriptionControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpeedrunDescriptionControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomDescriptionControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SeedCountdownLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Leaderboard", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeaderboardEntryPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeaderboardScrollContainer, PropertyHint.NodeType, "ScrollContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeaderboardControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeaderboardLoading, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeaderboardEntriesRoot, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeaderboardTabBar, PropertyHint.NodeType, "TabBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.LeaderboardCount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ManualScrollSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowDummyLeaderboardData, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Customize", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomizeControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonCustomize, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonView, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._leaderboardMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentTabIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._updateSeedCountdownTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._scrollPos, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DefaultModeButton, Variant.From(in DefaultModeButton));
		info.AddProperty(PropertyName.SpeedrunModeButton, Variant.From(in SpeedrunModeButton));
		info.AddProperty(PropertyName.CustomModeButton, Variant.From(in CustomModeButton));
		info.AddProperty(PropertyName.DefaultDescriptionControl, Variant.From(in DefaultDescriptionControl));
		info.AddProperty(PropertyName.SpeedrunDescriptionControl, Variant.From(in SpeedrunDescriptionControl));
		info.AddProperty(PropertyName.CustomDescriptionControl, Variant.From(in CustomDescriptionControl));
		info.AddProperty(PropertyName.SeedCountdownLabel, Variant.From(in SeedCountdownLabel));
		info.AddProperty(PropertyName.LeaderboardEntryPrefab, Variant.From(in LeaderboardEntryPrefab));
		info.AddProperty(PropertyName.LeaderboardScrollContainer, Variant.From(in LeaderboardScrollContainer));
		info.AddProperty(PropertyName.LeaderboardControl, Variant.From(in LeaderboardControl));
		info.AddProperty(PropertyName.LeaderboardLoading, Variant.From(in LeaderboardLoading));
		info.AddProperty(PropertyName.LeaderboardEntriesRoot, Variant.From(in LeaderboardEntriesRoot));
		info.AddProperty(PropertyName.LeaderboardTabBar, Variant.From(in LeaderboardTabBar));
		info.AddProperty(PropertyName.LeaderboardCount, Variant.From(in LeaderboardCount));
		info.AddProperty(PropertyName.ManualScrollSpeed, Variant.From(in ManualScrollSpeed));
		info.AddProperty(PropertyName.ShowDummyLeaderboardData, Variant.From(in ShowDummyLeaderboardData));
		info.AddProperty(PropertyName.CustomizeControl, Variant.From(in CustomizeControl));
		info.AddProperty(PropertyName.ButtonCustomize, Variant.From(in ButtonCustomize));
		info.AddProperty(PropertyName.ButtonView, Variant.From(in ButtonView));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
		info.AddProperty(PropertyName._leaderboardMode, Variant.From(in _leaderboardMode));
		info.AddProperty(PropertyName._currentTabIndex, Variant.From(in _currentTabIndex));
		info.AddProperty(PropertyName._updateSeedCountdownTime, Variant.From(in _updateSeedCountdownTime));
		info.AddProperty(PropertyName._scrollPos, Variant.From(in _scrollPos));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DefaultModeButton, out var value))
		{
			DefaultModeButton = value.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.SpeedrunModeButton, out var value2))
		{
			SpeedrunModeButton = value2.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.CustomModeButton, out var value3))
		{
			CustomModeButton = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.DefaultDescriptionControl, out var value4))
		{
			DefaultDescriptionControl = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.SpeedrunDescriptionControl, out var value5))
		{
			SpeedrunDescriptionControl = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CustomDescriptionControl, out var value6))
		{
			CustomDescriptionControl = value6.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.SeedCountdownLabel, out var value7))
		{
			SeedCountdownLabel = value7.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardEntryPrefab, out var value8))
		{
			LeaderboardEntryPrefab = value8.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardScrollContainer, out var value9))
		{
			LeaderboardScrollContainer = value9.As<ScrollContainer>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardControl, out var value10))
		{
			LeaderboardControl = value10.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardLoading, out var value11))
		{
			LeaderboardLoading = value11.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardEntriesRoot, out var value12))
		{
			LeaderboardEntriesRoot = value12.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardTabBar, out var value13))
		{
			LeaderboardTabBar = value13.As<TabBar>();
		}
		if (info.TryGetProperty(PropertyName.LeaderboardCount, out var value14))
		{
			LeaderboardCount = value14.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ManualScrollSpeed, out var value15))
		{
			ManualScrollSpeed = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShowDummyLeaderboardData, out var value16))
		{
			ShowDummyLeaderboardData = value16.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CustomizeControl, out var value17))
		{
			CustomizeControl = value17.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ButtonCustomize, out var value18))
		{
			ButtonCustomize = value18.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ButtonView, out var value19))
		{
			ButtonView = value19.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value20))
		{
			_lastInputSource = value20.As<InputSource>();
		}
		if (info.TryGetProperty(PropertyName._leaderboardMode, out var value21))
		{
			_leaderboardMode = value21.As<LeaderboardMode>();
		}
		if (info.TryGetProperty(PropertyName._currentTabIndex, out var value22))
		{
			_currentTabIndex = value22.As<int>();
		}
		if (info.TryGetProperty(PropertyName._updateSeedCountdownTime, out var value23))
		{
			_updateSeedCountdownTime = value23.As<double>();
		}
		if (info.TryGetProperty(PropertyName._scrollPos, out var value24))
		{
			_scrollPos = value24.As<float>();
		}
	}
}
