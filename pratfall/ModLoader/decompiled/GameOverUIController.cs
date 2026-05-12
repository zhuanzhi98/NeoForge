using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/GameOverUIController.cs")]
public class GameOverUIController : UIViewControllerBase, ILifecycleHandler
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName Show = "Show";

		public static readonly StringName OnLastRunTimeChanged = "OnLastRunTimeChanged";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName OnRestartButtonClicked = "OnRestartButtonClicked";

		public static readonly StringName OnQuickRestartButtonClicked = "OnQuickRestartButtonClicked";

		public static readonly StringName OnReviveAndContinueButtonClicked = "OnReviveAndContinueButtonClicked";

		public static readonly StringName OnBackToMainMenuButtonClicked = "OnBackToMainMenuButtonClicked";

		public static readonly StringName RevivePlayers = "RevivePlayers";

		public static readonly StringName CloseUIForOtherPlayers = "CloseUIForOtherPlayers";

		public static readonly StringName ShowJourneyAgain = "ShowJourneyAgain";

		public static readonly StringName SaveGif = "SaveGif";

		public static readonly StringName GetRunDuration = "GetRunDuration";

		public static readonly StringName UpdateStatsTime = "UpdateStatsTime";

		public static readonly StringName LoadStats = "LoadStats";

		public static readonly StringName LoadStatsWithLabel = "LoadStatsWithLabel";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName RestartButton = "RestartButton";

		public static readonly StringName QuickRestartButton = "QuickRestartButton";

		public static readonly StringName GifExportButton = "GifExportButton";

		public static readonly StringName ReviveAndContinueButton = "ReviveAndContinueButton";

		public static readonly StringName JourneyGraph = "JourneyGraph";

		public static readonly StringName AchievementSummaryUIController = "AchievementSummaryUIController";

		public static readonly StringName HeadlineLost = "HeadlineLost";

		public static readonly StringName HeadlineWon = "HeadlineWon";

		public static readonly StringName CoinTexture = "CoinTexture";

		public static readonly StringName CoinTextureLost = "CoinTextureLost";

		public static readonly StringName CoinTextureWon = "CoinTextureWon";

		public static readonly StringName DepthLabelBig = "DepthLabelBig";

		public static readonly StringName DepthLabelSmall = "DepthLabelSmall";

		public static readonly StringName ColorLost = "ColorLost";

		public static readonly StringName ColorWon = "ColorWon";

		public static readonly StringName ColorNormal = "ColorNormal";

		public static readonly StringName ConfettiOverlay = "ConfettiOverlay";

		public static readonly StringName ChallengeModeControls = "ChallengeModeControls";

		public static readonly StringName WeeklyRankLabel = "WeeklyRankLabel";

		public static readonly StringName WeeklyBestTimeLabel = "WeeklyBestTimeLabel";

		public static readonly StringName ModeLabel = "ModeLabel";

		public static readonly StringName StatsLabelTime = "StatsLabelTime";

		public static readonly StringName StatsTime = "StatsTime";

		public static readonly StringName StatsLabelDeaths = "StatsLabelDeaths";

		public static readonly StringName StatsDeaths = "StatsDeaths";

		public static readonly StringName StatsLabelPlayersCaught = "StatsLabelPlayersCaught";

		public static readonly StringName StatsPlayersCaught = "StatsPlayersCaught";

		public static readonly StringName StatsLabelPlayersDirectlyRevived = "StatsLabelPlayersDirectlyRevived";

		public static readonly StringName StatsPlayersDirectlyRevived = "StatsPlayersDirectlyRevived";

		public static readonly StringName StatsLabelTotalDamage = "StatsLabelTotalDamage";

		public static readonly StringName StatsTotalDamage = "StatsTotalDamage";

		public static readonly StringName StatsLabelHealed = "StatsLabelHealed";

		public static readonly StringName StatsHealed = "StatsHealed";

		public static readonly StringName StatsLabelPackagesOpened = "StatsLabelPackagesOpened";

		public static readonly StringName StatsPackagesOpened = "StatsPackagesOpened";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static GameOverUIController Instance;

	public static string GifExportPath;

	[Export(PropertyHint.None, "")]
	public Button RestartButton;

	[Export(PropertyHint.None, "")]
	public Button QuickRestartButton;

	[Export(PropertyHint.None, "")]
	public Button GifExportButton;

	[Export(PropertyHint.None, "")]
	public Button ReviveAndContinueButton;

	[Export(PropertyHint.None, "")]
	public PlayerJourneyGraph JourneyGraph;

	[Export(PropertyHint.None, "")]
	public AchievementSummaryUIController AchievementSummaryUIController;

	[Export(PropertyHint.None, "")]
	public Control HeadlineLost;

	[Export(PropertyHint.None, "")]
	public Control HeadlineWon;

	[Export(PropertyHint.None, "")]
	public TextureRect CoinTexture;

	[Export(PropertyHint.None, "")]
	public Texture2D CoinTextureLost;

	[Export(PropertyHint.None, "")]
	public Texture2D CoinTextureWon;

	[Export(PropertyHint.None, "")]
	public Label DepthLabelBig;

	[Export(PropertyHint.None, "")]
	public Label DepthLabelSmall;

	[Export(PropertyHint.None, "")]
	public Color ColorLost;

	[Export(PropertyHint.None, "")]
	public Color ColorWon;

	[Export(PropertyHint.None, "")]
	public Color ColorNormal;

	[Export(PropertyHint.None, "")]
	public Control ConfettiOverlay;

	[Export(PropertyHint.None, "")]
	public Control[] ChallengeModeControls;

	[Export(PropertyHint.None, "")]
	public Label WeeklyRankLabel;

	[Export(PropertyHint.None, "")]
	public Label WeeklyBestTimeLabel;

	[Export(PropertyHint.None, "")]
	public Label ModeLabel;

	[ExportGroup("Stats", "")]
	[Export(PropertyHint.None, "")]
	public Label StatsLabelTime;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsTime;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelDeaths;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsDeaths;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelPlayersCaught;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsPlayersCaught;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelPlayersDirectlyRevived;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsPlayersDirectlyRevived;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelTotalDamage;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsTotalDamage;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelHealed;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsHealed;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelPackagesOpened;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsPackagesOpened;

	private static readonly StringName FontColorStringName = new StringName("font_color");

	public void OnReady()
	{
		PlayerJourneyGraph journeyGraph = JourneyGraph;
		journeyGraph.OnDepthChanged = (Action<float>)Delegate.Combine(journeyGraph.OnDepthChanged, (Action<float>)delegate(float depth)
		{
			int value = Helper.ConvertMetersToFeet(depth);
			if (SettingsManager.Current.General.UseMetricUnits)
			{
				DepthLabelBig.Text = $"{(int)depth}m";
				DepthLabelSmall.Text = $"{value}ft";
			}
			else
			{
				DepthLabelBig.Text = $"{value}ft";
				DepthLabelSmall.Text = $"{(int)depth}m";
			}
		});
		if (!Game.Platform.IsSupportingDirectFileAccess())
		{
			GifExportButton.Visible = false;
		}
		ReviveAndContinueButton.Visible = false;
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 116)
		{
			Hide();
		}
	}

	public void Show(bool success)
	{
		if (!IsVisible())
		{
			GameModeManager.Instance.OnGameModeEnd(success);
			SpeedrunManager instance = SpeedrunManager.Instance;
			instance.OnLastRunTimeChanged = (Action<ulong>)Delegate.Combine(instance.OnLastRunTimeChanged, new Action<ulong>(OnLastRunTimeChanged));
			MusicManager.Instance.FadeToMusic(MusicType.EndScreen);
			HeadlineLost.Visible = !success;
			HeadlineWon.Visible = success;
			ConfettiOverlay.Visible = success;
			CoinTexture.Texture = (success ? CoinTextureWon : CoinTextureLost);
			DepthLabelBig.AddThemeColorOverride(FontColorStringName, success ? ColorWon : ColorLost);
			if (PauseMenuUIViewController.Instance.IsValid() && PauseMenuUIViewController.Instance.IsVisible())
			{
				PauseMenuUIViewController.Instance.Hide();
			}
			if (Player.LocalPlayer.IsValid())
			{
				Analytics.Track("GameOver:Depth", new AnalyticsDepthData((int)Player.LocalPlayer.DepthScoreComponent.MaxDepth, PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex()));
				if (PlayerManager.Instance.IsValid() && GameController.Instance.IsValid() && GameModeManager.Instance.IsValid())
				{
					Analytics.Track("RunFinish", new AnalyticsRunFinish(PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex(), GetRunDuration()));
				}
			}
			Analytics.Track("GameOver:PlayerNum", new AnalyticsPlayerNumData(PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run));
			NetworkComponent networkComponent = LevelManager.Instance.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
			InputManager.Instance.RequestShowCursor(this);
			RestartButton.Disabled = !LevelManager.Instance.NetworkComponent.HasAuthority();
			ReviveAndContinueButton.Disabled = !LevelManager.Instance.NetworkComponent.HasAuthority();
			DepthLabelBig.Text = "0";
			DepthLabelSmall.Text = "0";
			WaitFrameJob.Create(delegate
			{
				JourneyGraph.Load();
			}, 1uL);
			AchievementSummaryUIController.UpdateUI();
			foreach (Player item in PlayerManager.Instance.GetAllPlayer())
			{
				item.NetworkVoicePlayerComponent.Spatial3DEnabled = false;
			}
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			bool flag = currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun;
			Control[] challengeModeControls = ChallengeModeControls;
			for (int num = 0; num < challengeModeControls.Length; num++)
			{
				challengeModeControls[num].Visible = flag;
			}
			if (currentMode.IsValid())
			{
				if (currentMode.ModeType == GameModeType.Default)
				{
					ModeLabel.Text = Localization.ModeNameStandardText;
				}
				if (currentMode.ModeType == GameModeType.Speedrun)
				{
					ModeLabel.Text = Localization.ModeNameChallengeText;
				}
				if (currentMode.ModeType == GameModeType.Custom)
				{
					ModeLabel.Text = Localization.GameModeCustom;
				}
			}
			else
			{
				ModeLabel.Text = Localization.ModeNameStandardText;
			}
			LoadStats(success);
			if (flag)
			{
				WeeklyRankLabel.Text = "-";
				WeeklyBestTimeLabel.Text = "-";
				SpeedrunManager.Instance.GetCurrentRank(delegate(bool result, int rank, int bestTime)
				{
					if (result)
					{
						WeeklyRankLabel.Text = rank.ToString();
						WeeklyBestTimeLabel.Text = SpeedrunUIController.FormatHhMmSsFff((ulong)bestTime);
						WeeklyBestTimeLabel.AddThemeColorOverride(FontColorStringName, (StatsLabelTime.Text == WeeklyBestTimeLabel.Text) ? ColorWon : ColorNormal);
					}
				});
			}
			GameModeBaseConfig currentMode2 = GameModeManager.Instance.GetCurrentMode();
			if (currentMode2.IsValid())
			{
				QuickRestartButton.Visible = currentMode2.ModeType == GameModeType.Speedrun;
				QuickRestartButton.Disabled = !LevelManager.Instance.NetworkComponent.HasAuthority();
				if (SystemArguments.HasFlag("--QuickRestart"))
				{
					QuickRestartButton.Visible = true;
				}
			}
			else
			{
				QuickRestartButton.Visible = false;
			}
		}
		base.Show();
	}

	private void OnLastRunTimeChanged(ulong obj)
	{
		if (this.IsValid())
		{
			UpdateStatsTime();
		}
	}

	public override void Hide()
	{
		if (PauseMenuUIViewController.Instance.IsValid() && PauseMenuUIViewController.Instance.IsVisible())
		{
			PauseMenuUIViewController.Instance.Hide();
		}
		if (DialogUIViewController.Instance.IsValid() && DialogUIViewController.Instance.IsVisible())
		{
			DialogUIViewController.Instance.Hide();
		}
		if (IsVisible())
		{
			SpeedrunManager instance = SpeedrunManager.Instance;
			instance.OnLastRunTimeChanged = (Action<ulong>)Delegate.Remove(instance.OnLastRunTimeChanged, new Action<ulong>(OnLastRunTimeChanged));
			NetworkComponent networkComponent = LevelManager.Instance.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
			InputManager.Instance.ReleaseShowCursor(this);
			foreach (Player item in PlayerManager.Instance.GetAllPlayer())
			{
				item.NetworkVoicePlayerComponent.Spatial3DEnabled = true;
				item.NetworkVoicePlayerComponent.SetAudioPosition(Vector3.Zero, local: true, Basis.Identity);
			}
		}
		base.Hide();
	}

	private void OnRestartButtonClicked()
	{
		if (!LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			return;
		}
		Hide();
		CloseUIForOtherPlayers();
		GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(value: false));
		Network.EventManager.SendEvent(117, new NetworkEvent<bool>(value: false), NetworkMessageSendOption.Reliable, "Constants.EventIdGameRestart");
		LoadingScreenManager.Instance.ShowLoadingScreen(animated: true, delegate
		{
			if (LevelManager.Instance.IsValid())
			{
				LevelManager.Instance.RequestLevelLoad(0);
			}
		});
	}

	private void OnQuickRestartButtonClicked()
	{
		Hide();
		CloseUIForOtherPlayers();
		GameController.Instance.QuickRestart();
	}

	private void OnReviveAndContinueButtonClicked()
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			Hide();
			CloseUIForOtherPlayers();
			RevivePlayers();
			WorldEntity.Instance.GameOverOnAllPlayersDeadComponent.Reset();
		}
	}

	private void OnBackToMainMenuButtonClicked()
	{
		DialogHelper.ShowBackToMainMenuDialog();
	}

	private void RevivePlayers(bool atStart = false)
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			int health = item.HitPointsComponent.MaxHitPoints + item.PlayerHealthComponent.MaxFoodValue;
			item.PlayerReviveComponent.RequestRevive(atStart ? Vector3.Zero : item.GlobalPosition, health, freeze: false);
		}
	}

	private void CloseUIForOtherPlayers()
	{
		LevelManager.Instance.NetworkComponent.SendEvent(116, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdCloseGameOverUI");
	}

	private void ShowJourneyAgain()
	{
		JourneyGraph.Load();
	}

	private void SaveGif()
	{
		if (!GameOverGifCaptureUIController.Instance.IsValid())
		{
			return;
		}
		GameOverGifCaptureUIController.Instance.Capture(delegate(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				GifExportPath = path;
			}
		});
	}

	private float GetRunDuration()
	{
		if (!Player.LocalPlayer.IsValid() || !Player.LocalPlayer.StatsRuntimeComponent.IsValid() || !StatsTime.IsValid())
		{
			return -1f;
		}
		StatsRuntimeBehavior statsRuntimeBehavior = Player.LocalPlayer.StatsRuntimeComponent.GetStatsRuntimeBehavior(StatsTime);
		if (statsRuntimeBehavior != null)
		{
			statsRuntimeBehavior.GetProgress(out var current, out var _);
			return current;
		}
		return -1f;
	}

	private void UpdateStatsTime()
	{
		try
		{
			if (!Player.LocalPlayer.IsValid() || !Player.LocalPlayer.StatsRuntimeComponent.IsValid() || !StatsTime.IsValid() || !GameModeManager.Instance.IsValid() || !SpeedrunManager.Instance.IsValid())
			{
				return;
			}
			StatsRuntimeBehavior statsRuntimeBehavior = Player.LocalPlayer.StatsRuntimeComponent.GetStatsRuntimeBehavior(StatsTime);
			if (statsRuntimeBehavior.IsValid())
			{
				statsRuntimeBehavior.GetProgress(out var current, out var _);
				ulong totalMs = (ulong)(current * 1000f);
				GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
				if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
				{
					totalMs = SpeedrunManager.Instance.LastRunTime;
				}
				StatsLabelTime.Text = SpeedrunUIController.FormatHhMmSsFff(totalMs);
			}
		}
		catch
		{
		}
	}

	private void LoadStats(bool success)
	{
		if (Player.LocalPlayer.IsValid())
		{
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
			{
				StatsLabelTime.AddThemeColorOverride(FontColorStringName, success ? ColorNormal : ColorLost);
			}
			else
			{
				StatsLabelTime.AddThemeColorOverride(FontColorStringName, ColorNormal);
			}
			UpdateStatsTime();
			LoadStatsWithLabel(StatsLabelDeaths, StatsDeaths);
			LoadStatsWithLabel(StatsLabelPlayersCaught, StatsPlayersCaught);
			LoadStatsWithLabel(StatsLabelPlayersDirectlyRevived, StatsPlayersDirectlyRevived);
			LoadStatsWithLabel(StatsLabelTotalDamage, StatsTotalDamage);
			LoadStatsWithLabel(StatsLabelHealed, StatsHealed);
			LoadStatsWithLabel(StatsLabelPackagesOpened, StatsPackagesOpened);
		}
	}

	private void LoadStatsWithLabel(Label label, StatsConfig statsConfig)
	{
		StatsRuntimeBehavior statsRuntimeBehavior = Player.LocalPlayer.StatsRuntimeComponent.GetStatsRuntimeBehavior(statsConfig);
		if (statsRuntimeBehavior != null)
		{
			statsRuntimeBehavior.GetProgress(out var current, out var _);
			label.Text = ((int)current).ToString();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "success", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnLastRunTimeChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnRestartButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnQuickRestartButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReviveAndContinueButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnBackToMainMenuButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RevivePlayers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "atStart", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CloseUIForOtherPlayers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowJourneyAgain, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SaveGif, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetRunDuration, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateStatsTime, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoadStats, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "success", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.LoadStatsWithLabel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "label", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false),
				new PropertyInfo(Variant.Type.Object, "statsConfig", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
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
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Show && args.Count == 1)
		{
			Show(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnLastRunTimeChanged && args.Count == 1)
		{
			OnLastRunTimeChanged(VariantUtils.ConvertTo<ulong>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Hide && args.Count == 0)
		{
			Hide();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRestartButtonClicked && args.Count == 0)
		{
			OnRestartButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnQuickRestartButtonClicked && args.Count == 0)
		{
			OnQuickRestartButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnReviveAndContinueButtonClicked && args.Count == 0)
		{
			OnReviveAndContinueButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnBackToMainMenuButtonClicked && args.Count == 0)
		{
			OnBackToMainMenuButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RevivePlayers && args.Count == 1)
		{
			RevivePlayers(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CloseUIForOtherPlayers && args.Count == 0)
		{
			CloseUIForOtherPlayers();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowJourneyAgain && args.Count == 0)
		{
			ShowJourneyAgain();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SaveGif && args.Count == 0)
		{
			SaveGif();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetRunDuration && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetRunDuration());
			return true;
		}
		if (method == MethodName.UpdateStatsTime && args.Count == 0)
		{
			UpdateStatsTime();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadStats && args.Count == 1)
		{
			LoadStats(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadStatsWithLabel && args.Count == 2)
		{
			LoadStatsWithLabel(VariantUtils.ConvertTo<Label>(in args[0]), VariantUtils.ConvertTo<StatsConfig>(in args[1]));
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
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.OnLastRunTimeChanged)
		{
			return true;
		}
		if (method == MethodName.Hide)
		{
			return true;
		}
		if (method == MethodName.OnRestartButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnQuickRestartButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnReviveAndContinueButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnBackToMainMenuButtonClicked)
		{
			return true;
		}
		if (method == MethodName.RevivePlayers)
		{
			return true;
		}
		if (method == MethodName.CloseUIForOtherPlayers)
		{
			return true;
		}
		if (method == MethodName.ShowJourneyAgain)
		{
			return true;
		}
		if (method == MethodName.SaveGif)
		{
			return true;
		}
		if (method == MethodName.GetRunDuration)
		{
			return true;
		}
		if (method == MethodName.UpdateStatsTime)
		{
			return true;
		}
		if (method == MethodName.LoadStats)
		{
			return true;
		}
		if (method == MethodName.LoadStatsWithLabel)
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
		if (name == PropertyName.RestartButton)
		{
			RestartButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.QuickRestartButton)
		{
			QuickRestartButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.GifExportButton)
		{
			GifExportButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ReviveAndContinueButton)
		{
			ReviveAndContinueButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.JourneyGraph)
		{
			JourneyGraph = VariantUtils.ConvertTo<PlayerJourneyGraph>(in value);
			return true;
		}
		if (name == PropertyName.AchievementSummaryUIController)
		{
			AchievementSummaryUIController = VariantUtils.ConvertTo<AchievementSummaryUIController>(in value);
			return true;
		}
		if (name == PropertyName.HeadlineLost)
		{
			HeadlineLost = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.HeadlineWon)
		{
			HeadlineWon = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CoinTexture)
		{
			CoinTexture = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.CoinTextureLost)
		{
			CoinTextureLost = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.CoinTextureWon)
		{
			CoinTextureWon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.DepthLabelBig)
		{
			DepthLabelBig = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.DepthLabelSmall)
		{
			DepthLabelSmall = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.ColorLost)
		{
			ColorLost = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.ColorWon)
		{
			ColorWon = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.ColorNormal)
		{
			ColorNormal = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.ConfettiOverlay)
		{
			ConfettiOverlay = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ChallengeModeControls)
		{
			ChallengeModeControls = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
			return true;
		}
		if (name == PropertyName.WeeklyRankLabel)
		{
			WeeklyRankLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.WeeklyBestTimeLabel)
		{
			WeeklyBestTimeLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.ModeLabel)
		{
			ModeLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelTime)
		{
			StatsLabelTime = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsTime)
		{
			StatsTime = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelDeaths)
		{
			StatsLabelDeaths = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsDeaths)
		{
			StatsDeaths = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelPlayersCaught)
		{
			StatsLabelPlayersCaught = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsPlayersCaught)
		{
			StatsPlayersCaught = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelPlayersDirectlyRevived)
		{
			StatsLabelPlayersDirectlyRevived = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsPlayersDirectlyRevived)
		{
			StatsPlayersDirectlyRevived = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelTotalDamage)
		{
			StatsLabelTotalDamage = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsTotalDamage)
		{
			StatsTotalDamage = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelHealed)
		{
			StatsLabelHealed = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsHealed)
		{
			StatsHealed = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.StatsLabelPackagesOpened)
		{
			StatsLabelPackagesOpened = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.StatsPackagesOpened)
		{
			StatsPackagesOpened = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RestartButton)
		{
			value = VariantUtils.CreateFrom(in RestartButton);
			return true;
		}
		if (name == PropertyName.QuickRestartButton)
		{
			value = VariantUtils.CreateFrom(in QuickRestartButton);
			return true;
		}
		if (name == PropertyName.GifExportButton)
		{
			value = VariantUtils.CreateFrom(in GifExportButton);
			return true;
		}
		if (name == PropertyName.ReviveAndContinueButton)
		{
			value = VariantUtils.CreateFrom(in ReviveAndContinueButton);
			return true;
		}
		if (name == PropertyName.JourneyGraph)
		{
			value = VariantUtils.CreateFrom(in JourneyGraph);
			return true;
		}
		if (name == PropertyName.AchievementSummaryUIController)
		{
			value = VariantUtils.CreateFrom(in AchievementSummaryUIController);
			return true;
		}
		if (name == PropertyName.HeadlineLost)
		{
			value = VariantUtils.CreateFrom(in HeadlineLost);
			return true;
		}
		if (name == PropertyName.HeadlineWon)
		{
			value = VariantUtils.CreateFrom(in HeadlineWon);
			return true;
		}
		if (name == PropertyName.CoinTexture)
		{
			value = VariantUtils.CreateFrom(in CoinTexture);
			return true;
		}
		if (name == PropertyName.CoinTextureLost)
		{
			value = VariantUtils.CreateFrom(in CoinTextureLost);
			return true;
		}
		if (name == PropertyName.CoinTextureWon)
		{
			value = VariantUtils.CreateFrom(in CoinTextureWon);
			return true;
		}
		if (name == PropertyName.DepthLabelBig)
		{
			value = VariantUtils.CreateFrom(in DepthLabelBig);
			return true;
		}
		if (name == PropertyName.DepthLabelSmall)
		{
			value = VariantUtils.CreateFrom(in DepthLabelSmall);
			return true;
		}
		if (name == PropertyName.ColorLost)
		{
			value = VariantUtils.CreateFrom(in ColorLost);
			return true;
		}
		if (name == PropertyName.ColorWon)
		{
			value = VariantUtils.CreateFrom(in ColorWon);
			return true;
		}
		if (name == PropertyName.ColorNormal)
		{
			value = VariantUtils.CreateFrom(in ColorNormal);
			return true;
		}
		if (name == PropertyName.ConfettiOverlay)
		{
			value = VariantUtils.CreateFrom(in ConfettiOverlay);
			return true;
		}
		if (name == PropertyName.ChallengeModeControls)
		{
			GodotObject[] challengeModeControls = ChallengeModeControls;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(challengeModeControls);
			return true;
		}
		if (name == PropertyName.WeeklyRankLabel)
		{
			value = VariantUtils.CreateFrom(in WeeklyRankLabel);
			return true;
		}
		if (name == PropertyName.WeeklyBestTimeLabel)
		{
			value = VariantUtils.CreateFrom(in WeeklyBestTimeLabel);
			return true;
		}
		if (name == PropertyName.ModeLabel)
		{
			value = VariantUtils.CreateFrom(in ModeLabel);
			return true;
		}
		if (name == PropertyName.StatsLabelTime)
		{
			value = VariantUtils.CreateFrom(in StatsLabelTime);
			return true;
		}
		if (name == PropertyName.StatsTime)
		{
			value = VariantUtils.CreateFrom(in StatsTime);
			return true;
		}
		if (name == PropertyName.StatsLabelDeaths)
		{
			value = VariantUtils.CreateFrom(in StatsLabelDeaths);
			return true;
		}
		if (name == PropertyName.StatsDeaths)
		{
			value = VariantUtils.CreateFrom(in StatsDeaths);
			return true;
		}
		if (name == PropertyName.StatsLabelPlayersCaught)
		{
			value = VariantUtils.CreateFrom(in StatsLabelPlayersCaught);
			return true;
		}
		if (name == PropertyName.StatsPlayersCaught)
		{
			value = VariantUtils.CreateFrom(in StatsPlayersCaught);
			return true;
		}
		if (name == PropertyName.StatsLabelPlayersDirectlyRevived)
		{
			value = VariantUtils.CreateFrom(in StatsLabelPlayersDirectlyRevived);
			return true;
		}
		if (name == PropertyName.StatsPlayersDirectlyRevived)
		{
			value = VariantUtils.CreateFrom(in StatsPlayersDirectlyRevived);
			return true;
		}
		if (name == PropertyName.StatsLabelTotalDamage)
		{
			value = VariantUtils.CreateFrom(in StatsLabelTotalDamage);
			return true;
		}
		if (name == PropertyName.StatsTotalDamage)
		{
			value = VariantUtils.CreateFrom(in StatsTotalDamage);
			return true;
		}
		if (name == PropertyName.StatsLabelHealed)
		{
			value = VariantUtils.CreateFrom(in StatsLabelHealed);
			return true;
		}
		if (name == PropertyName.StatsHealed)
		{
			value = VariantUtils.CreateFrom(in StatsHealed);
			return true;
		}
		if (name == PropertyName.StatsLabelPackagesOpened)
		{
			value = VariantUtils.CreateFrom(in StatsLabelPackagesOpened);
			return true;
		}
		if (name == PropertyName.StatsPackagesOpened)
		{
			value = VariantUtils.CreateFrom(in StatsPackagesOpened);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.RestartButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.QuickRestartButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GifExportButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ReviveAndContinueButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.JourneyGraph, PropertyHint.NodeType, "PlayerJourneyGraph", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AchievementSummaryUIController, PropertyHint.NodeType, "AchievementSummaryUIController", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeadlineLost, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeadlineWon, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CoinTexture, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CoinTextureLost, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CoinTextureWon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DepthLabelBig, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DepthLabelSmall, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.ColorLost, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.ColorWon, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.ColorNormal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ConfettiOverlay, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.ChallengeModeControls, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WeeklyRankLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WeeklyBestTimeLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ModeLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Stats", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelTime, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsTime, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelDeaths, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsDeaths, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelPlayersCaught, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsPlayersCaught, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelPlayersDirectlyRevived, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsPlayersDirectlyRevived, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelTotalDamage, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsTotalDamage, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelHealed, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsHealed, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsLabelPackagesOpened, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StatsPackagesOpened, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RestartButton, Variant.From(in RestartButton));
		info.AddProperty(PropertyName.QuickRestartButton, Variant.From(in QuickRestartButton));
		info.AddProperty(PropertyName.GifExportButton, Variant.From(in GifExportButton));
		info.AddProperty(PropertyName.ReviveAndContinueButton, Variant.From(in ReviveAndContinueButton));
		info.AddProperty(PropertyName.JourneyGraph, Variant.From(in JourneyGraph));
		info.AddProperty(PropertyName.AchievementSummaryUIController, Variant.From(in AchievementSummaryUIController));
		info.AddProperty(PropertyName.HeadlineLost, Variant.From(in HeadlineLost));
		info.AddProperty(PropertyName.HeadlineWon, Variant.From(in HeadlineWon));
		info.AddProperty(PropertyName.CoinTexture, Variant.From(in CoinTexture));
		info.AddProperty(PropertyName.CoinTextureLost, Variant.From(in CoinTextureLost));
		info.AddProperty(PropertyName.CoinTextureWon, Variant.From(in CoinTextureWon));
		info.AddProperty(PropertyName.DepthLabelBig, Variant.From(in DepthLabelBig));
		info.AddProperty(PropertyName.DepthLabelSmall, Variant.From(in DepthLabelSmall));
		info.AddProperty(PropertyName.ColorLost, Variant.From(in ColorLost));
		info.AddProperty(PropertyName.ColorWon, Variant.From(in ColorWon));
		info.AddProperty(PropertyName.ColorNormal, Variant.From(in ColorNormal));
		info.AddProperty(PropertyName.ConfettiOverlay, Variant.From(in ConfettiOverlay));
		StringName challengeModeControls = PropertyName.ChallengeModeControls;
		GodotObject[] challengeModeControls2 = ChallengeModeControls;
		info.AddProperty(challengeModeControls, Variant.CreateFrom(challengeModeControls2));
		info.AddProperty(PropertyName.WeeklyRankLabel, Variant.From(in WeeklyRankLabel));
		info.AddProperty(PropertyName.WeeklyBestTimeLabel, Variant.From(in WeeklyBestTimeLabel));
		info.AddProperty(PropertyName.ModeLabel, Variant.From(in ModeLabel));
		info.AddProperty(PropertyName.StatsLabelTime, Variant.From(in StatsLabelTime));
		info.AddProperty(PropertyName.StatsTime, Variant.From(in StatsTime));
		info.AddProperty(PropertyName.StatsLabelDeaths, Variant.From(in StatsLabelDeaths));
		info.AddProperty(PropertyName.StatsDeaths, Variant.From(in StatsDeaths));
		info.AddProperty(PropertyName.StatsLabelPlayersCaught, Variant.From(in StatsLabelPlayersCaught));
		info.AddProperty(PropertyName.StatsPlayersCaught, Variant.From(in StatsPlayersCaught));
		info.AddProperty(PropertyName.StatsLabelPlayersDirectlyRevived, Variant.From(in StatsLabelPlayersDirectlyRevived));
		info.AddProperty(PropertyName.StatsPlayersDirectlyRevived, Variant.From(in StatsPlayersDirectlyRevived));
		info.AddProperty(PropertyName.StatsLabelTotalDamage, Variant.From(in StatsLabelTotalDamage));
		info.AddProperty(PropertyName.StatsTotalDamage, Variant.From(in StatsTotalDamage));
		info.AddProperty(PropertyName.StatsLabelHealed, Variant.From(in StatsLabelHealed));
		info.AddProperty(PropertyName.StatsHealed, Variant.From(in StatsHealed));
		info.AddProperty(PropertyName.StatsLabelPackagesOpened, Variant.From(in StatsLabelPackagesOpened));
		info.AddProperty(PropertyName.StatsPackagesOpened, Variant.From(in StatsPackagesOpened));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RestartButton, out var value))
		{
			RestartButton = value.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.QuickRestartButton, out var value2))
		{
			QuickRestartButton = value2.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.GifExportButton, out var value3))
		{
			GifExportButton = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ReviveAndContinueButton, out var value4))
		{
			ReviveAndContinueButton = value4.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.JourneyGraph, out var value5))
		{
			JourneyGraph = value5.As<PlayerJourneyGraph>();
		}
		if (info.TryGetProperty(PropertyName.AchievementSummaryUIController, out var value6))
		{
			AchievementSummaryUIController = value6.As<AchievementSummaryUIController>();
		}
		if (info.TryGetProperty(PropertyName.HeadlineLost, out var value7))
		{
			HeadlineLost = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.HeadlineWon, out var value8))
		{
			HeadlineWon = value8.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CoinTexture, out var value9))
		{
			CoinTexture = value9.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.CoinTextureLost, out var value10))
		{
			CoinTextureLost = value10.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.CoinTextureWon, out var value11))
		{
			CoinTextureWon = value11.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.DepthLabelBig, out var value12))
		{
			DepthLabelBig = value12.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.DepthLabelSmall, out var value13))
		{
			DepthLabelSmall = value13.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.ColorLost, out var value14))
		{
			ColorLost = value14.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.ColorWon, out var value15))
		{
			ColorWon = value15.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.ColorNormal, out var value16))
		{
			ColorNormal = value16.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.ConfettiOverlay, out var value17))
		{
			ConfettiOverlay = value17.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ChallengeModeControls, out var value18))
		{
			ChallengeModeControls = value18.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName.WeeklyRankLabel, out var value19))
		{
			WeeklyRankLabel = value19.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.WeeklyBestTimeLabel, out var value20))
		{
			WeeklyBestTimeLabel = value20.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.ModeLabel, out var value21))
		{
			ModeLabel = value21.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelTime, out var value22))
		{
			StatsLabelTime = value22.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsTime, out var value23))
		{
			StatsTime = value23.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelDeaths, out var value24))
		{
			StatsLabelDeaths = value24.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsDeaths, out var value25))
		{
			StatsDeaths = value25.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelPlayersCaught, out var value26))
		{
			StatsLabelPlayersCaught = value26.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsPlayersCaught, out var value27))
		{
			StatsPlayersCaught = value27.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelPlayersDirectlyRevived, out var value28))
		{
			StatsLabelPlayersDirectlyRevived = value28.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsPlayersDirectlyRevived, out var value29))
		{
			StatsPlayersDirectlyRevived = value29.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelTotalDamage, out var value30))
		{
			StatsLabelTotalDamage = value30.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsTotalDamage, out var value31))
		{
			StatsTotalDamage = value31.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelHealed, out var value32))
		{
			StatsLabelHealed = value32.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsHealed, out var value33))
		{
			StatsHealed = value33.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.StatsLabelPackagesOpened, out var value34))
		{
			StatsLabelPackagesOpened = value34.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.StatsPackagesOpened, out var value35))
		{
			StatsPackagesOpened = value35.As<StatsConfig>();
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
