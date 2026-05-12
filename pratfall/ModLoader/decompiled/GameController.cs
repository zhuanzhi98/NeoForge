using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/game/GameController.cs")]
public class GameController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName SetupNetworkBackend = "SetupNetworkBackend";

		public static readonly StringName CheckInvites = "CheckInvites";

		public static readonly StringName LoadEmptyScene = "LoadEmptyScene";

		public static readonly StringName LoadGameplayLevel = "LoadGameplayLevel";

		public static readonly StringName QuickRestart = "QuickRestart";

		public static readonly StringName UnlockAchievementsFromSavegame = "UnlockAchievementsFromSavegame";

		public static readonly StringName DestroyWatermark = "DestroyWatermark";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CanAcceptNetworkInvites = "CanAcceptNetworkInvites";

		public static readonly StringName WatermarkUI = "WatermarkUI";

		public static readonly StringName PlayerColorsConfig = "PlayerColorsConfig";

		public static readonly StringName NoseColorsConfig = "NoseColorsConfig";

		public static readonly StringName ShirtColorsConfig = "ShirtColorsConfig";

		public static readonly StringName FoodDropPool = "FoodDropPool";

		public static readonly StringName SceneGrenade = "SceneGrenade";

		public static readonly StringName SceneDiggingMine = "SceneDiggingMine";

		public static readonly StringName ScenePackage = "ScenePackage";

		public static readonly StringName ScenePackageRare = "ScenePackageRare";

		public static readonly StringName SceneBatKick = "SceneBatKick";

		public static readonly StringName SceneBatExplode = "SceneBatExplode";

		public static readonly StringName SceneBatEat = "SceneBatEat";

		public static readonly StringName DemoUIControllerPath = "DemoUIControllerPath";

		public static readonly StringName EosProductId = "EosProductId";

		public static readonly StringName EosSandboxId = "EosSandboxId";

		public static readonly StringName EosDeploymentId = "EosDeploymentId";

		public static readonly StringName EosClientId = "EosClientId";

		public static readonly StringName EosClientSecret = "EosClientSecret";

		public static readonly StringName _isJoiningLobbyInvite = "_isJoiningLobbyInvite";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static GameController Instance;

	private static int _mainThreadId;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Node WatermarkUI;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig PlayerColorsConfig;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig NoseColorsConfig;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig ShirtColorsConfig;

	[Export(PropertyHint.None, "")]
	public RandomWeightedDropPool FoodDropPool;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneGrenade;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneDiggingMine;

	[Export(PropertyHint.None, "")]
	public PackedScene ScenePackage;

	[Export(PropertyHint.None, "")]
	public PackedScene ScenePackageRare;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneBatKick;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneBatExplode;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneBatEat;

	[Export(PropertyHint.FilePath, "")]
	public string DemoUIControllerPath;

	[ExportGroup("EOS Settings", "")]
	[Export(PropertyHint.None, "")]
	public string EosProductId;

	[Export(PropertyHint.None, "")]
	public string EosSandboxId;

	[Export(PropertyHint.None, "")]
	public string EosDeploymentId;

	[Export(PropertyHint.None, "")]
	public string EosClientId;

	[Export(PropertyHint.None, "")]
	public string EosClientSecret;

	private JobHandle _joinLobbyJob;

	private bool _isJoiningLobbyInvite;

	public bool CanAcceptNetworkInvites { get; set; }

	public NetworkLobbyManagerBase InitialLobbyManager { get; private set; }

	public NetworkConnectionManagerBase InitialConnectionManager { get; private set; }

	public Guid SessionId_Game { get; private set; }

	public Guid SessionId_Gameplay { get; private set; }

	public Guid SessionId_Run { get; private set; }

	public static bool IsMainThread => System.Environment.CurrentManagedThreadId == _mainThreadId;

	public override void _EnterTree()
	{
		base._EnterTree();
		SetGameSessionId(Guid.NewGuid());
		DestroyWatermark();
	}

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		_mainThreadId = System.Environment.CurrentManagedThreadId;
		SetupNetworkBackend();
		UnlockAchievementsFromSavegame();
		Network.SignalBus.Subscribe<NetworkSignal>(HandleNetworkSignal);
		Network.EventManager.OnNetworkEventReceived += OnNetworkEventReceived;
		if (TestRunner.Instance.IsValid() && TestRunner.Instance.HasTest())
		{
			TestRunner.Instance.StartTest();
		}
		else if (GamePlatformInit.IsRunningInEditor() || SystemArguments.HasFlag("--skip-intro"))
		{
			Job.Create(delegate(JobHandle job, double _)
			{
				Job.Complete(ref job);
				SceneManager.Instance.LoadScene("res://scenes/main_menu.tscn", SceneLoadSettings.Instant);
			});
		}
		else
		{
			SceneManager.Instance.LoadScene("res://scenes/intro.tscn", SceneLoadSettings.Instant);
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 147)
		{
			GameModeManager.Instance.OnGameModeEnd(success: false);
			LoadGameplayLevel(clearInventory: true);
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Job.Cancel(ref _joinLobbyJob);
	}

	private void SetupNetworkBackend()
	{
		if (Steam.HasSteamCommandLineArg)
		{
			InitialLobbyManager = new SteamNetworkLobbyManager();
			InitialConnectionManager = new SteamNetworkConnectionManager();
		}
		if (InitialConnectionManager == null || InitialLobbyManager == null)
		{
			InitialConnectionManager = new OfflineNetworkConnectionManager();
			InitialLobbyManager = new OfflineNetworkLobbyManager();
		}
		Network.SetupPlatform(InitialConnectionManager, InitialLobbyManager);
	}

	private void HandleNetworkSignal(NetworkSignal signal)
	{
		Log.Always($"Received network signal: {signal.Type}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 165);
		switch (signal.Type)
		{
		case NetworkSignalType.Ready:
			SceneManager.Instance.ActivateLoadedScene();
			SentryHelper.UpdateContext();
			break;
		case NetworkSignalType.ShutdownComplete:
		{
			NetworkShutdownReason networkShutdownReason = (NetworkShutdownReason)signal.Payload;
			Log.Always($"Network shutdown complete: {networkShutdownReason}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 176);
			switch (networkShutdownReason)
			{
			case NetworkShutdownReason.JoiningOtherLobby:
				LoadEmptyScene();
				break;
			case NetworkShutdownReason.LocalUserLeftLobby:
				LoadMainMenuScene(delegate
				{
					ShowNetworkErrorDialog(Localization.LocalUserLeftLobbyErrorMessageText);
				});
				break;
			default:
				LoadMainMenuScene();
				break;
			}
			break;
		}
		case NetworkSignalType.LobbyJoinRequested:
			if (CanAcceptNetworkInvites && Network.LobbyManager.Invites.Count > 0)
			{
				JoinLobby(Network.LobbyManager.Invites.Dequeue());
			}
			break;
		case NetworkSignalType.LobbyCreateFailed:
			ShowNetworkErrorDialog(Localization.NetworkLobbyCreateFailedText);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionFailed:
			ShowNetworkErrorDialog(Localization.NetworkConnectionFailed);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionRejectedInvalidVersion:
			ShowNetworkErrorDialog(Localization.NetworkConnectionFailedInvalidVersion);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionRejectedJoinNotAllowed:
			ShowNetworkErrorDialog(Localization.NetworkConnectionFailedJoinNotAllowed);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.LobbyNotFound:
			ShowNetworkErrorDialog(Localization.NetworkLobbyNotFound);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.LobbyJoinFailed:
			ShowNetworkErrorDialog(Localization.NetworkLobbyJoinFailedText);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionIssueDetected:
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetNetworkConnectionProblemIndicatorVisible(visible: true);
			}
			break;
		case NetworkSignalType.ConnectionIssueResolved:
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetNetworkConnectionProblemIndicatorVisible(visible: false);
			}
			break;
		case NetworkSignalType.Connected:
		case NetworkSignalType.Disconnected:
		case NetworkSignalType.HostLeft:
		case NetworkSignalType.LobbyCreated:
		case NetworkSignalType.LobbyJoined:
		case NetworkSignalType.LobbyLeft:
			break;
		}
	}

	public void CheckInvites()
	{
		if (Network.LobbyManager.Invites.Count != 0)
		{
			INetworkLobby lobby = Network.LobbyManager.Invites.Dequeue();
			JoinLobby(lobby);
		}
	}

	private void JoinLobby(INetworkLobby lobby)
	{
		if (_isJoiningLobbyInvite || !Network.LobbyManager.CanCreateOrJoinLobby())
		{
			return;
		}
		_isJoiningLobbyInvite = true;
		Network.Instance.Shutdown(NetworkShutdownReason.JoiningOtherLobby);
		_joinLobbyJob = WaitJob.Create(delegate
		{
			SceneLoadSettings settings = new SceneLoadSettings
			{
				ShowLoadingScreen = true,
				AutoHideLoadingScreen = false
			};
			SceneManager.Instance.LoadScene("res://scenes/game.tscn", settings, delegate
			{
				_isJoiningLobbyInvite = false;
				UIViewControllerManager.Instance.ClearStack();
				LoadingScreenManager.Instance.SetLoadingScreenText(Localization.JoinGameText, animated: true);
				Network.LobbyManager.JoinLobby(lobby);
			});
		}, 1.0);
	}

	private void LoadMainMenuScene(Action onComplete = null)
	{
		SceneManager.Instance.CancelSceneLoad();
		if (SceneManager.Instance.IsSceneLoaded("res://scenes/main_menu.tscn"))
		{
			LoadingScreenManager.Instance.HideLoadingScreen(animated: true);
			onComplete?.Invoke();
			return;
		}
		SceneManager.Instance.LoadScene("res://scenes/main_menu.tscn", SceneLoadSettings.Default, null, delegate
		{
			onComplete?.Invoke();
		});
		LoadingScreenManager.Instance.SetLoadingScreenText(Localization.LoadMainMenuText);
	}

	private void LoadEmptyScene()
	{
		SceneManager.Instance.CancelSceneLoad();
		SceneManager.Instance.LoadScene("res://scenes/empty.tscn", SceneLoadSettings.Instant);
	}

	public void ShowNetworkErrorDialog(string message, Action<bool> onComplete = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.NetworkErrorTitleText,
			Message = message,
			OkButtonText = Localization.DialogOkText,
			HideCancelButton = true
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	public void ShowAnalyticsDialog(Action<bool> onComplete = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.AnalyticsTitleText,
			Message = Localization.AnalyticsDialogText,
			OkButtonText = Localization.DialogAcceptText,
			CancelButtonText = Localization.DialogDeclineText
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	public void SetGameSessionId(Guid id)
	{
		SessionId_Game = id;
		Analytics.SetSessionId(id);
	}

	public void SetGameplaySessionId(Guid id)
	{
		SessionId_Gameplay = id;
		if (id != Guid.Empty)
		{
			Game.Platform.SetRichPresence("steam_player_group", id.ToString());
		}
		else
		{
			Game.Platform.SetRichPresence("steam_player_group", null);
		}
	}

	public void SetRunSessionId(Guid id)
	{
		SessionId_Run = id;
	}

	public void LoadGameplayLevel(bool clearInventory = false)
	{
		LoadingScreenManager.Instance.ShowLoadingScreen(animated: true, delegate
		{
			if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				LevelManager.Instance.RequestLevelLoad(1);
			}
		});
		GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
		if (currentMode != null && currentMode.ModeType == GameModeType.Speedrun)
		{
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.LevelLoadingSpeedrunText);
		}
		else
		{
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.LevelLoadingText);
		}
		if (StoryPanelUIController.Instance.IsValid())
		{
			StoryPanelUIController.Instance.Hide();
		}
		if (CharacterEditorUIController.Instance.IsValid())
		{
			CharacterEditorUIController.Instance.Hide();
		}
		if (GameCustomizerUIController.Instance.IsValid())
		{
			GameCustomizerUIController.Instance.Hide();
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(!clearInventory));
	}

	public void QuickRestart()
	{
		GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(value: true));
		GameModeManager.Instance.OnGameModeEnd(success: false);
		Network.EventManager.SendEvent(147, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdQuickRestart");
		LoadGameplayLevel(clearInventory: true);
	}

	private void UnlockAchievementsFromSavegame()
	{
		if (SavegameManager.CurrentSavegame == null)
		{
			return;
		}
		List<string> unlockedStatConfigs = SavegameManager.CurrentSavegame.UnlockedStatConfigs;
		if (unlockedStatConfigs.IsNullOrEmpty())
		{
			return;
		}
		foreach (string item in unlockedStatConfigs)
		{
			StatsConfig persistentId = PersistentIds.GetPersistentId<StatsConfig>(item);
			if (persistentId.IsValid() && persistentId.Achievement.IsValid())
			{
				Game.Platform.UnlockAchievement(persistentId.Achievement);
			}
		}
	}

	public void DestroyWatermark()
	{
		if (WatermarkUI.IsValid())
		{
			WatermarkUI.QueueFree();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupNetworkBackend, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CheckInvites, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoadEmptyScene, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoadGameplayLevel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "clearInventory", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.QuickRestart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UnlockAchievementsFromSavegame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DestroyWatermark, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupNetworkBackend && args.Count == 0)
		{
			SetupNetworkBackend();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckInvites && args.Count == 0)
		{
			CheckInvites();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadEmptyScene && args.Count == 0)
		{
			LoadEmptyScene();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadGameplayLevel && args.Count == 1)
		{
			LoadGameplayLevel(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.QuickRestart && args.Count == 0)
		{
			QuickRestart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnlockAchievementsFromSavegame && args.Count == 0)
		{
			UnlockAchievementsFromSavegame();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DestroyWatermark && args.Count == 0)
		{
			DestroyWatermark();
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
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.SetupNetworkBackend)
		{
			return true;
		}
		if (method == MethodName.CheckInvites)
		{
			return true;
		}
		if (method == MethodName.LoadEmptyScene)
		{
			return true;
		}
		if (method == MethodName.LoadGameplayLevel)
		{
			return true;
		}
		if (method == MethodName.QuickRestart)
		{
			return true;
		}
		if (method == MethodName.UnlockAchievementsFromSavegame)
		{
			return true;
		}
		if (method == MethodName.DestroyWatermark)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.CanAcceptNetworkInvites)
		{
			CanAcceptNetworkInvites = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.WatermarkUI)
		{
			WatermarkUI = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName.PlayerColorsConfig)
		{
			PlayerColorsConfig = VariantUtils.ConvertTo<PlayerColorsConfig>(in value);
			return true;
		}
		if (name == PropertyName.NoseColorsConfig)
		{
			NoseColorsConfig = VariantUtils.ConvertTo<PlayerColorsConfig>(in value);
			return true;
		}
		if (name == PropertyName.ShirtColorsConfig)
		{
			ShirtColorsConfig = VariantUtils.ConvertTo<PlayerColorsConfig>(in value);
			return true;
		}
		if (name == PropertyName.FoodDropPool)
		{
			FoodDropPool = VariantUtils.ConvertTo<RandomWeightedDropPool>(in value);
			return true;
		}
		if (name == PropertyName.SceneGrenade)
		{
			SceneGrenade = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SceneDiggingMine)
		{
			SceneDiggingMine = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.ScenePackage)
		{
			ScenePackage = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.ScenePackageRare)
		{
			ScenePackageRare = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SceneBatKick)
		{
			SceneBatKick = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SceneBatExplode)
		{
			SceneBatExplode = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SceneBatEat)
		{
			SceneBatEat = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DemoUIControllerPath)
		{
			DemoUIControllerPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.EosProductId)
		{
			EosProductId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.EosSandboxId)
		{
			EosSandboxId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.EosDeploymentId)
		{
			EosDeploymentId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.EosClientId)
		{
			EosClientId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.EosClientSecret)
		{
			EosClientSecret = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._isJoiningLobbyInvite)
		{
			_isJoiningLobbyInvite = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CanAcceptNetworkInvites)
		{
			value = VariantUtils.CreateFrom<bool>(CanAcceptNetworkInvites);
			return true;
		}
		if (name == PropertyName.WatermarkUI)
		{
			value = VariantUtils.CreateFrom(in WatermarkUI);
			return true;
		}
		if (name == PropertyName.PlayerColorsConfig)
		{
			value = VariantUtils.CreateFrom(in PlayerColorsConfig);
			return true;
		}
		if (name == PropertyName.NoseColorsConfig)
		{
			value = VariantUtils.CreateFrom(in NoseColorsConfig);
			return true;
		}
		if (name == PropertyName.ShirtColorsConfig)
		{
			value = VariantUtils.CreateFrom(in ShirtColorsConfig);
			return true;
		}
		if (name == PropertyName.FoodDropPool)
		{
			value = VariantUtils.CreateFrom(in FoodDropPool);
			return true;
		}
		if (name == PropertyName.SceneGrenade)
		{
			value = VariantUtils.CreateFrom(in SceneGrenade);
			return true;
		}
		if (name == PropertyName.SceneDiggingMine)
		{
			value = VariantUtils.CreateFrom(in SceneDiggingMine);
			return true;
		}
		if (name == PropertyName.ScenePackage)
		{
			value = VariantUtils.CreateFrom(in ScenePackage);
			return true;
		}
		if (name == PropertyName.ScenePackageRare)
		{
			value = VariantUtils.CreateFrom(in ScenePackageRare);
			return true;
		}
		if (name == PropertyName.SceneBatKick)
		{
			value = VariantUtils.CreateFrom(in SceneBatKick);
			return true;
		}
		if (name == PropertyName.SceneBatExplode)
		{
			value = VariantUtils.CreateFrom(in SceneBatExplode);
			return true;
		}
		if (name == PropertyName.SceneBatEat)
		{
			value = VariantUtils.CreateFrom(in SceneBatEat);
			return true;
		}
		if (name == PropertyName.DemoUIControllerPath)
		{
			value = VariantUtils.CreateFrom(in DemoUIControllerPath);
			return true;
		}
		if (name == PropertyName.EosProductId)
		{
			value = VariantUtils.CreateFrom(in EosProductId);
			return true;
		}
		if (name == PropertyName.EosSandboxId)
		{
			value = VariantUtils.CreateFrom(in EosSandboxId);
			return true;
		}
		if (name == PropertyName.EosDeploymentId)
		{
			value = VariantUtils.CreateFrom(in EosDeploymentId);
			return true;
		}
		if (name == PropertyName.EosClientId)
		{
			value = VariantUtils.CreateFrom(in EosClientId);
			return true;
		}
		if (name == PropertyName.EosClientSecret)
		{
			value = VariantUtils.CreateFrom(in EosClientSecret);
			return true;
		}
		if (name == PropertyName._isJoiningLobbyInvite)
		{
			value = VariantUtils.CreateFrom(in _isJoiningLobbyInvite);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.WatermarkUI, PropertyHint.NodeType, "Node", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerColorsConfig, PropertyHint.ResourceType, "PlayerColorsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoseColorsConfig, PropertyHint.ResourceType, "PlayerColorsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShirtColorsConfig, PropertyHint.ResourceType, "PlayerColorsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FoodDropPool, PropertyHint.ResourceType, "RandomWeightedDropPool", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SceneGrenade, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SceneDiggingMine, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScenePackage, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScenePackageRare, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SceneBatKick, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SceneBatExplode, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SceneBatEat, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.DemoUIControllerPath, PropertyHint.FilePath, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "EOS Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.EosProductId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.EosSandboxId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.EosDeploymentId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.EosClientId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.EosClientSecret, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanAcceptNetworkInvites, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isJoiningLobbyInvite, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CanAcceptNetworkInvites, Variant.From<bool>(CanAcceptNetworkInvites));
		info.AddProperty(PropertyName.WatermarkUI, Variant.From(in WatermarkUI));
		info.AddProperty(PropertyName.PlayerColorsConfig, Variant.From(in PlayerColorsConfig));
		info.AddProperty(PropertyName.NoseColorsConfig, Variant.From(in NoseColorsConfig));
		info.AddProperty(PropertyName.ShirtColorsConfig, Variant.From(in ShirtColorsConfig));
		info.AddProperty(PropertyName.FoodDropPool, Variant.From(in FoodDropPool));
		info.AddProperty(PropertyName.SceneGrenade, Variant.From(in SceneGrenade));
		info.AddProperty(PropertyName.SceneDiggingMine, Variant.From(in SceneDiggingMine));
		info.AddProperty(PropertyName.ScenePackage, Variant.From(in ScenePackage));
		info.AddProperty(PropertyName.ScenePackageRare, Variant.From(in ScenePackageRare));
		info.AddProperty(PropertyName.SceneBatKick, Variant.From(in SceneBatKick));
		info.AddProperty(PropertyName.SceneBatExplode, Variant.From(in SceneBatExplode));
		info.AddProperty(PropertyName.SceneBatEat, Variant.From(in SceneBatEat));
		info.AddProperty(PropertyName.DemoUIControllerPath, Variant.From(in DemoUIControllerPath));
		info.AddProperty(PropertyName.EosProductId, Variant.From(in EosProductId));
		info.AddProperty(PropertyName.EosSandboxId, Variant.From(in EosSandboxId));
		info.AddProperty(PropertyName.EosDeploymentId, Variant.From(in EosDeploymentId));
		info.AddProperty(PropertyName.EosClientId, Variant.From(in EosClientId));
		info.AddProperty(PropertyName.EosClientSecret, Variant.From(in EosClientSecret));
		info.AddProperty(PropertyName._isJoiningLobbyInvite, Variant.From(in _isJoiningLobbyInvite));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CanAcceptNetworkInvites, out var value))
		{
			CanAcceptNetworkInvites = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.WatermarkUI, out var value2))
		{
			WatermarkUI = value2.As<Node>();
		}
		if (info.TryGetProperty(PropertyName.PlayerColorsConfig, out var value3))
		{
			PlayerColorsConfig = value3.As<PlayerColorsConfig>();
		}
		if (info.TryGetProperty(PropertyName.NoseColorsConfig, out var value4))
		{
			NoseColorsConfig = value4.As<PlayerColorsConfig>();
		}
		if (info.TryGetProperty(PropertyName.ShirtColorsConfig, out var value5))
		{
			ShirtColorsConfig = value5.As<PlayerColorsConfig>();
		}
		if (info.TryGetProperty(PropertyName.FoodDropPool, out var value6))
		{
			FoodDropPool = value6.As<RandomWeightedDropPool>();
		}
		if (info.TryGetProperty(PropertyName.SceneGrenade, out var value7))
		{
			SceneGrenade = value7.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SceneDiggingMine, out var value8))
		{
			SceneDiggingMine = value8.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.ScenePackage, out var value9))
		{
			ScenePackage = value9.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.ScenePackageRare, out var value10))
		{
			ScenePackageRare = value10.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SceneBatKick, out var value11))
		{
			SceneBatKick = value11.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SceneBatExplode, out var value12))
		{
			SceneBatExplode = value12.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SceneBatEat, out var value13))
		{
			SceneBatEat = value13.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DemoUIControllerPath, out var value14))
		{
			DemoUIControllerPath = value14.As<string>();
		}
		if (info.TryGetProperty(PropertyName.EosProductId, out var value15))
		{
			EosProductId = value15.As<string>();
		}
		if (info.TryGetProperty(PropertyName.EosSandboxId, out var value16))
		{
			EosSandboxId = value16.As<string>();
		}
		if (info.TryGetProperty(PropertyName.EosDeploymentId, out var value17))
		{
			EosDeploymentId = value17.As<string>();
		}
		if (info.TryGetProperty(PropertyName.EosClientId, out var value18))
		{
			EosClientId = value18.As<string>();
		}
		if (info.TryGetProperty(PropertyName.EosClientSecret, out var value19))
		{
			EosClientSecret = value19.As<string>();
		}
		if (info.TryGetProperty(PropertyName._isJoiningLobbyInvite, out var value20))
		{
			_isJoiningLobbyInvite = value20.As<bool>();
		}
	}
}
