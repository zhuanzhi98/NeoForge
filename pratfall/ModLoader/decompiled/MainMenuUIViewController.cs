using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/main_menu/MainMenuUIViewController.cs")]
public class MainMenuUIViewController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public static readonly StringName HostButtonOnFocusEntered = "HostButtonOnFocusEntered";

		public static readonly StringName HostButtonOnFocusExited = "HostButtonOnFocusExited";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName OnLocalModeButtonClicked = "OnLocalModeButtonClicked";

		public static readonly StringName OnHostButtonClicked = "OnHostButtonClicked";

		public static readonly StringName OnJoinButtonClicked = "OnJoinButtonClicked";

		public static readonly StringName OnOptionsButtonClicked = "OnOptionsButtonClicked";

		public static readonly StringName OnCreditsButtonClicked = "OnCreditsButtonClicked";

		public static readonly StringName OnQuitButtonClicked = "OnQuitButtonClicked";

		public static readonly StringName OnWishlistButtonClicked = "OnWishlistButtonClicked";

		public static readonly StringName OnFeedbackButtonClicked = "OnFeedbackButtonClicked";

		public static readonly StringName OnDiscordButtonClicked = "OnDiscordButtonClicked";

		public static readonly StringName OnCopyAnalyticsIdButtonClicked = "OnCopyAnalyticsIdButtonClicked";

		public static readonly StringName HostSession = "HostSession";

		public static readonly StringName JoinSession = "JoinSession";

		public static readonly StringName ShowFeedbackPopup = "ShowFeedbackPopup";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName OptionsUiPrefab = "OptionsUiPrefab";

		public static readonly StringName CreditsUiPrefab = "CreditsUiPrefab";

		public static readonly StringName HostButton = "HostButton";

		public static readonly StringName JoinButton = "JoinButton";

		public static readonly StringName RoomNameTextField = "RoomNameTextField";

		public static readonly StringName VersionLabel = "VersionLabel";

		public static readonly StringName NatLabel = "NatLabel";

		public static readonly StringName CopyAnalyticsIdButton = "CopyAnalyticsIdButton";

		public static readonly StringName JoinContainer = "JoinContainer";

		public static readonly StringName FeedbackButton = "FeedbackButton";

		public static readonly StringName WishlistButton = "WishlistButton";

		public static readonly StringName DemoInfoBox = "DemoInfoBox";

		public static readonly StringName LogoTexture = "LogoTexture";

		public static readonly StringName LogoTextures = "LogoTextures";

		public static readonly StringName HostButtonInfoBoxRoot = "HostButtonInfoBoxRoot";

		public static readonly StringName _optionsViewController = "_optionsViewController";

		public static readonly StringName _creditsViewController = "_creditsViewController";

		public static readonly StringName _isInputEnabled = "_isInputEnabled";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	private static int _showCount;

	private static bool _hasShownAnalyticsPopup;

	private static bool _hasRandomizedPlayerColors;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene OptionsUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene CreditsUiPrefab;

	[Export(PropertyHint.None, "")]
	public Button HostButton;

	[Export(PropertyHint.None, "")]
	public Button JoinButton;

	[Export(PropertyHint.None, "")]
	public LineEdit RoomNameTextField;

	[Export(PropertyHint.None, "")]
	public Label VersionLabel;

	[Export(PropertyHint.None, "")]
	public Label NatLabel;

	[Export(PropertyHint.None, "")]
	public Control CopyAnalyticsIdButton;

	[Export(PropertyHint.None, "")]
	public Control JoinContainer;

	[Export(PropertyHint.None, "")]
	public Button FeedbackButton;

	[Export(PropertyHint.None, "")]
	public Button WishlistButton;

	[Export(PropertyHint.None, "")]
	public Control DemoInfoBox;

	[Export(PropertyHint.None, "")]
	public TextureRect LogoTexture;

	[Export(PropertyHint.None, "")]
	public Godot.Collections.Dictionary<string, Texture2D> LogoTextures;

	[Export(PropertyHint.None, "")]
	public Control HostButtonInfoBoxRoot;

	private OptionsUIViewController _optionsViewController;

	private CreditsUIViewController _creditsViewController;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isInputEnabled;

	public override void _EnterTree()
	{
		base._EnterTree();
		HostButton.FocusEntered += HostButtonOnFocusEntered;
		HostButton.FocusExited += HostButtonOnFocusExited;
		InputManager.Instance.RequestShowCursor(this);
		if (MainMenuAmbienceAudio.Instance.IsValid())
		{
			MainMenuAmbienceAudio.Instance.SetPlaying(isPlaying: true);
		}
		if (WishlistButton.IsValid())
		{
			WishlistButton.QueueFree();
		}
	}

	public override void _Ready()
	{
		base._Ready();
		Network.SetupPlatform(GameController.Instance.InitialConnectionManager, GameController.Instance.InitialLobbyManager);
		MusicManager.Instance.FadeToMusic(MusicType.Menu);
		if (GameEntry.IsFirstLaunch)
		{
			if (!_hasShownAnalyticsPopup)
			{
				_hasShownAnalyticsPopup = true;
				GameController.Instance.ShowAnalyticsDialog(delegate(bool response)
				{
					SettingsManager.Current.General.IsAnalyticsEnabled = response;
					SettingsManager.Current.General.Apply();
					SettingsManager.SaveSettings();
					if (response)
					{
						Analytics.Track("Login");
					}
				});
			}
			if (!_hasRandomizedPlayerColors)
			{
				_hasRandomizedPlayerColors = true;
				SavegameManager.CurrentSavegame.PlayerColorIndex = GD.RandRange(0, GameController.Instance.PlayerColorsConfig.Colors.Length - 1);
				SavegameManager.CurrentSavegame.NoseColorIndex = GD.RandRange(0, GameController.Instance.NoseColorsConfig.Colors.Length - 1);
				SavegameManager.Save();
			}
		}
		else if (_showCount == 0)
		{
			Analytics.Track("Login");
		}
		if (_showCount > 0)
		{
			WaitFrameJob.Create(delegate
			{
				GcManager.Collect();
			}, 10uL);
		}
		Game.Platform.SetRichPresence("steam_display", "#Menu");
		if (HostButtonInfoBoxRoot.IsValid())
		{
			HostButtonInfoBoxRoot.Modulate = Colors.Transparent;
		}
		WaitJob.Create(delegate
		{
			UISoundManager.Instance.IsEnabled = true;
		}, 0.20000000298023224);
		if (!Network.Config.EnableRoomCodes)
		{
			JoinContainer.QueueFree();
			JoinContainer = null;
		}
		_showCount++;
		GameController.Instance.CanAcceptNetworkInvites = true;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		HostButton.FocusEntered -= HostButtonOnFocusEntered;
		HostButton.FocusExited -= HostButtonOnFocusExited;
		InputManager.Instance.ReleaseShowCursor(this);
		if (MainMenuAmbienceAudio.Instance.IsValid())
		{
			MainMenuAmbienceAudio.Instance.SetPlaying(isPlaying: false);
		}
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		_isInputEnabled = true;
		Texture2D texture = LogoTextures["en"];
		if (LogoTextures.TryGetValue(SettingsManager.Current.General.Locale, out var value))
		{
			texture = value;
		}
		LogoTexture.Texture = texture;
		CopyAnalyticsIdButton.Visible = Analytics.IsEnabled;
		if (Analytics.IsEnabled)
		{
			VersionLabel.Text = Game.Version.GetVersion() + " | " + Analytics.UserId;
		}
		else
		{
			VersionLabel.Text = Game.Version.GetVersion();
		}
	}

	private void HostButtonOnFocusEntered()
	{
		if (HostButtonInfoBoxRoot.IsValid())
		{
			_tasks.Add(CommonTasks.FadeIn(HostButtonInfoBoxRoot, 0.1));
		}
	}

	private void HostButtonOnFocusExited()
	{
		if (HostButtonInfoBoxRoot.IsValid())
		{
			_tasks.Add(CommonTasks.FadeOut(HostButtonInfoBoxRoot, 0.1));
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (IsVisible() && InputManager.IsCursorVisible && _isInputEnabled && inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			GetViewport().SetInputAsHandled();
			if (RoomNameTextField.IsValid() && RoomNameTextField.HasFocus())
			{
				JoinButton.GrabFocus();
			}
			else
			{
				OnQuitButtonClicked();
			}
		}
	}

	private void OnLocalModeButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Network.SetupPlatform(new OfflineNetworkConnectionManager(), new OfflineNetworkLobbyManager());
			SceneLoadSettings settings = new SceneLoadSettings
			{
				ShowLoadingScreen = true,
				AutoHideLoadingScreen = false
			};
			SceneManager.Instance.LoadScene("res://scenes/game.tscn", settings, delegate(Action callback)
			{
				callback?.Invoke();
			});
		}
	}

	private void OnHostButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Network.SetupPlatform(GameController.Instance.InitialConnectionManager, GameController.Instance.InitialLobbyManager);
			HostSession();
		}
	}

	private void OnJoinButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Network.SetupPlatform(GameController.Instance.InitialConnectionManager, GameController.Instance.InitialLobbyManager);
			JoinSession();
		}
	}

	private void OnOptionsButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			if (OptionsUiPrefab.IsValid())
			{
				_optionsViewController = OptionsUiPrefab.Instantiate<OptionsUIViewController>(PackedScene.GenEditState.Disabled);
				RootLayer.AddChild(_optionsViewController, forceReadableName: false, InternalMode.Disabled);
			}
			_optionsViewController.Show();
		}
	}

	private void OnCreditsButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			if (CreditsUiPrefab.IsValid())
			{
				_creditsViewController = CreditsUiPrefab.Instantiate<CreditsUIViewController>(PackedScene.GenEditState.Disabled);
				RootLayer.AddChild(_creditsViewController, forceReadableName: false, InternalMode.Disabled);
			}
			_creditsViewController.Show();
		}
	}

	private void OnQuitButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			DialogHelper.ShowQuitGameDialog();
		}
	}

	private void OnWishlistButtonClicked()
	{
		if (Steam.OpenSteamWishlistOverlay(4244510u))
		{
			Analytics.Track("OpenSteamWishlistOverlay");
		}
	}

	private void OnFeedbackButtonClicked()
	{
		OS.ShellOpen("https://forms.gle/KjqDJ7zGeMVt1BYM7");
	}

	private void OnDiscordButtonClicked()
	{
		OS.ShellOpen("discord://-/invite/cFMHztJXDJ");
	}

	private void OnCopyAnalyticsIdButtonClicked()
	{
		string userId = Analytics.UserId;
		if (userId.IsNullOrEmpty())
		{
			return;
		}
		try
		{
			DisplayServer.ClipboardSet(userId);
		}
		catch
		{
		}
	}

	private void HostSession()
	{
		string roomCode = null;
		if (Network.Config.EnableRoomCodes)
		{
			roomCode = NetworkHelper.GetRoomCode();
			if (RoomNameTextField.IsValid() && !RoomNameTextField.Text.IsNullOrEmpty())
			{
				roomCode = RoomNameTextField.Text.ToUpper();
			}
		}
		SceneLoadSettings settings = new SceneLoadSettings
		{
			ShowLoadingScreen = true,
			AutoHideLoadingScreen = false
		};
		SceneManager.Instance.LoadScene("res://scenes/game.tscn", settings, delegate
		{
			UIViewControllerManager.Instance.ClearStack();
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.HostGameText, animated: true);
			NetworkLobbyCreateParams createParams = new NetworkLobbyCreateParams
			{
				RoomCode = roomCode,
				Visibility = GeneralSettings.GetLobbyVisibility()
			};
			Network.LobbyManager.CreateLobby(createParams);
		});
	}

	private void JoinSession()
	{
		if (RoomNameTextField.IsValid() && !RoomNameTextField.Text.IsNullOrEmpty())
		{
			SceneLoadSettings settings = new SceneLoadSettings
			{
				ShowLoadingScreen = true,
				AutoHideLoadingScreen = false
			};
			SceneManager.Instance.LoadScene("res://scenes/game.tscn", settings, delegate
			{
				UIViewControllerManager.Instance.ClearStack();
				LoadingScreenManager.Instance.SetLoadingScreenText(Localization.JoinGameText, animated: true);
				string roomCode = RoomNameTextField.Text.ToUpper();
				Network.LobbyManager.JoinLobby(roomCode);
			});
		}
	}

	private void ShowFeedbackPopup()
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.FeedbackDialogTitleText,
			Message = Localization.FeedbackDialogText,
			OkButtonText = Localization.FeedbackDialogOkText,
			CancelButtonText = Localization.DialogDeclineText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool response)
		{
			if (response)
			{
				OnFeedbackButtonClicked();
			}
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(20)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HostButtonOnFocusEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HostButtonOnFocusExited, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnLocalModeButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnHostButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnJoinButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnOptionsButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCreditsButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnQuitButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnWishlistButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnFeedbackButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDiscordButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCopyAnalyticsIdButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HostSession, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.JoinSession, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowFeedbackPopup, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.ViewDidAppear && args.Count == 0)
		{
			ViewDidAppear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HostButtonOnFocusEntered && args.Count == 0)
		{
			HostButtonOnFocusEntered();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HostButtonOnFocusExited && args.Count == 0)
		{
			HostButtonOnFocusExited();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnLocalModeButtonClicked && args.Count == 0)
		{
			OnLocalModeButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnHostButtonClicked && args.Count == 0)
		{
			OnHostButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnJoinButtonClicked && args.Count == 0)
		{
			OnJoinButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnOptionsButtonClicked && args.Count == 0)
		{
			OnOptionsButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCreditsButtonClicked && args.Count == 0)
		{
			OnCreditsButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnQuitButtonClicked && args.Count == 0)
		{
			OnQuitButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnWishlistButtonClicked && args.Count == 0)
		{
			OnWishlistButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnFeedbackButtonClicked && args.Count == 0)
		{
			OnFeedbackButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDiscordButtonClicked && args.Count == 0)
		{
			OnDiscordButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCopyAnalyticsIdButtonClicked && args.Count == 0)
		{
			OnCopyAnalyticsIdButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HostSession && args.Count == 0)
		{
			HostSession();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.JoinSession && args.Count == 0)
		{
			JoinSession();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowFeedbackPopup && args.Count == 0)
		{
			ShowFeedbackPopup();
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
		if (method == MethodName.ViewDidAppear)
		{
			return true;
		}
		if (method == MethodName.HostButtonOnFocusEntered)
		{
			return true;
		}
		if (method == MethodName.HostButtonOnFocusExited)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.OnLocalModeButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnHostButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnJoinButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnOptionsButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnCreditsButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnQuitButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnWishlistButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnFeedbackButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnDiscordButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnCopyAnalyticsIdButtonClicked)
		{
			return true;
		}
		if (method == MethodName.HostSession)
		{
			return true;
		}
		if (method == MethodName.JoinSession)
		{
			return true;
		}
		if (method == MethodName.ShowFeedbackPopup)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.OptionsUiPrefab)
		{
			OptionsUiPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.CreditsUiPrefab)
		{
			CreditsUiPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.HostButton)
		{
			HostButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.JoinButton)
		{
			JoinButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.RoomNameTextField)
		{
			RoomNameTextField = VariantUtils.ConvertTo<LineEdit>(in value);
			return true;
		}
		if (name == PropertyName.VersionLabel)
		{
			VersionLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.NatLabel)
		{
			NatLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CopyAnalyticsIdButton)
		{
			CopyAnalyticsIdButton = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.JoinContainer)
		{
			JoinContainer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.FeedbackButton)
		{
			FeedbackButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.WishlistButton)
		{
			WishlistButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.DemoInfoBox)
		{
			DemoInfoBox = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.LogoTexture)
		{
			LogoTexture = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.LogoTextures)
		{
			LogoTextures = VariantUtils.ConvertToDictionary<string, Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.HostButtonInfoBoxRoot)
		{
			HostButtonInfoBoxRoot = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName._optionsViewController)
		{
			_optionsViewController = VariantUtils.ConvertTo<OptionsUIViewController>(in value);
			return true;
		}
		if (name == PropertyName._creditsViewController)
		{
			_creditsViewController = VariantUtils.ConvertTo<CreditsUIViewController>(in value);
			return true;
		}
		if (name == PropertyName._isInputEnabled)
		{
			_isInputEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.OptionsUiPrefab)
		{
			value = VariantUtils.CreateFrom(in OptionsUiPrefab);
			return true;
		}
		if (name == PropertyName.CreditsUiPrefab)
		{
			value = VariantUtils.CreateFrom(in CreditsUiPrefab);
			return true;
		}
		if (name == PropertyName.HostButton)
		{
			value = VariantUtils.CreateFrom(in HostButton);
			return true;
		}
		if (name == PropertyName.JoinButton)
		{
			value = VariantUtils.CreateFrom(in JoinButton);
			return true;
		}
		if (name == PropertyName.RoomNameTextField)
		{
			value = VariantUtils.CreateFrom(in RoomNameTextField);
			return true;
		}
		if (name == PropertyName.VersionLabel)
		{
			value = VariantUtils.CreateFrom(in VersionLabel);
			return true;
		}
		if (name == PropertyName.NatLabel)
		{
			value = VariantUtils.CreateFrom(in NatLabel);
			return true;
		}
		if (name == PropertyName.CopyAnalyticsIdButton)
		{
			value = VariantUtils.CreateFrom(in CopyAnalyticsIdButton);
			return true;
		}
		if (name == PropertyName.JoinContainer)
		{
			value = VariantUtils.CreateFrom(in JoinContainer);
			return true;
		}
		if (name == PropertyName.FeedbackButton)
		{
			value = VariantUtils.CreateFrom(in FeedbackButton);
			return true;
		}
		if (name == PropertyName.WishlistButton)
		{
			value = VariantUtils.CreateFrom(in WishlistButton);
			return true;
		}
		if (name == PropertyName.DemoInfoBox)
		{
			value = VariantUtils.CreateFrom(in DemoInfoBox);
			return true;
		}
		if (name == PropertyName.LogoTexture)
		{
			value = VariantUtils.CreateFrom(in LogoTexture);
			return true;
		}
		if (name == PropertyName.LogoTextures)
		{
			value = VariantUtils.CreateFromDictionary(LogoTextures);
			return true;
		}
		if (name == PropertyName.HostButtonInfoBoxRoot)
		{
			value = VariantUtils.CreateFrom(in HostButtonInfoBoxRoot);
			return true;
		}
		if (name == PropertyName._optionsViewController)
		{
			value = VariantUtils.CreateFrom(in _optionsViewController);
			return true;
		}
		if (name == PropertyName._creditsViewController)
		{
			value = VariantUtils.CreateFrom(in _creditsViewController);
			return true;
		}
		if (name == PropertyName._isInputEnabled)
		{
			value = VariantUtils.CreateFrom(in _isInputEnabled);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OptionsUiPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CreditsUiPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HostButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.JoinButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RoomNameTextField, PropertyHint.NodeType, "LineEdit", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VersionLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NatLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CopyAnalyticsIdButton, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.JoinContainer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FeedbackButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WishlistButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DemoInfoBox, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LogoTexture, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName.LogoTextures, PropertyHint.TypeString, "4/0:;24/17:Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HostButtonInfoBoxRoot, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._optionsViewController, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._creditsViewController, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isInputEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OptionsUiPrefab, Variant.From(in OptionsUiPrefab));
		info.AddProperty(PropertyName.CreditsUiPrefab, Variant.From(in CreditsUiPrefab));
		info.AddProperty(PropertyName.HostButton, Variant.From(in HostButton));
		info.AddProperty(PropertyName.JoinButton, Variant.From(in JoinButton));
		info.AddProperty(PropertyName.RoomNameTextField, Variant.From(in RoomNameTextField));
		info.AddProperty(PropertyName.VersionLabel, Variant.From(in VersionLabel));
		info.AddProperty(PropertyName.NatLabel, Variant.From(in NatLabel));
		info.AddProperty(PropertyName.CopyAnalyticsIdButton, Variant.From(in CopyAnalyticsIdButton));
		info.AddProperty(PropertyName.JoinContainer, Variant.From(in JoinContainer));
		info.AddProperty(PropertyName.FeedbackButton, Variant.From(in FeedbackButton));
		info.AddProperty(PropertyName.WishlistButton, Variant.From(in WishlistButton));
		info.AddProperty(PropertyName.DemoInfoBox, Variant.From(in DemoInfoBox));
		info.AddProperty(PropertyName.LogoTexture, Variant.From(in LogoTexture));
		info.AddProperty(PropertyName.LogoTextures, Variant.CreateFrom(LogoTextures));
		info.AddProperty(PropertyName.HostButtonInfoBoxRoot, Variant.From(in HostButtonInfoBoxRoot));
		info.AddProperty(PropertyName._optionsViewController, Variant.From(in _optionsViewController));
		info.AddProperty(PropertyName._creditsViewController, Variant.From(in _creditsViewController));
		info.AddProperty(PropertyName._isInputEnabled, Variant.From(in _isInputEnabled));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OptionsUiPrefab, out var value))
		{
			OptionsUiPrefab = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.CreditsUiPrefab, out var value2))
		{
			CreditsUiPrefab = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.HostButton, out var value3))
		{
			HostButton = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.JoinButton, out var value4))
		{
			JoinButton = value4.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.RoomNameTextField, out var value5))
		{
			RoomNameTextField = value5.As<LineEdit>();
		}
		if (info.TryGetProperty(PropertyName.VersionLabel, out var value6))
		{
			VersionLabel = value6.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.NatLabel, out var value7))
		{
			NatLabel = value7.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CopyAnalyticsIdButton, out var value8))
		{
			CopyAnalyticsIdButton = value8.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.JoinContainer, out var value9))
		{
			JoinContainer = value9.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.FeedbackButton, out var value10))
		{
			FeedbackButton = value10.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.WishlistButton, out var value11))
		{
			WishlistButton = value11.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.DemoInfoBox, out var value12))
		{
			DemoInfoBox = value12.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.LogoTexture, out var value13))
		{
			LogoTexture = value13.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.LogoTextures, out var value14))
		{
			LogoTextures = value14.AsGodotDictionary<string, Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.HostButtonInfoBoxRoot, out var value15))
		{
			HostButtonInfoBoxRoot = value15.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._optionsViewController, out var value16))
		{
			_optionsViewController = value16.As<OptionsUIViewController>();
		}
		if (info.TryGetProperty(PropertyName._creditsViewController, out var value17))
		{
			_creditsViewController = value17.As<CreditsUIViewController>();
		}
		if (info.TryGetProperty(PropertyName._isInputEnabled, out var value18))
		{
			_isInputEnabled = value18.As<bool>();
		}
	}
}
