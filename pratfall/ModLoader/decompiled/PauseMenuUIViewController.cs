using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Steamworks;

[GlobalClass]
[ScriptPath("res://scripts/ui/pause/PauseMenuUIViewController.cs")]
public class PauseMenuUIViewController : UIViewControllerBase, ILifecycleHandler
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName SteamFriendsOnOnGameOverlayActivated = "SteamFriendsOnOnGameOverlayActivated";

		public static readonly StringName OnCurrentControllerConnectionChanged = "OnCurrentControllerConnectionChanged";

		public static readonly StringName OnPlayerJoined = "OnPlayerJoined";

		public static readonly StringName OnPlayerLeft = "OnPlayerLeft";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName Show = "Show";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName EnsureVoiceUiControllersExist = "EnsureVoiceUiControllersExist";

		public static readonly StringName OnGoToParkClicked = "OnGoToParkClicked";

		public static readonly StringName OnContinueButtonClicked = "OnContinueButtonClicked";

		public static readonly StringName OnQuickRestartButtonClicked = "OnQuickRestartButtonClicked";

		public static readonly StringName OnShowInviteOverlayButtonClicked = "OnShowInviteOverlayButtonClicked";

		public static readonly StringName OnOptionsButtonClicked = "OnOptionsButtonClicked";

		public static readonly StringName OnDiscordButtonClicked = "OnDiscordButtonClicked";

		public static readonly StringName OnBackToMainMenuButtonClicked = "OnBackToMainMenuButtonClicked";

		public static readonly StringName OnQuitButtonClicked = "OnQuitButtonClicked";

		public static readonly StringName OnKillSelfButtonClicked = "OnKillSelfButtonClicked";

		public static readonly StringName OnWishlistButtonClicked = "OnWishlistButtonClicked";

		public static readonly StringName OnSteamVoiceSettingsButtonPressed = "OnSteamVoiceSettingsButtonPressed";

		public static readonly StringName IsRespawnButtonDisabled = "IsRespawnButtonDisabled";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName OptionsUiPrefab = "OptionsUiPrefab";

		public static readonly StringName PlayerVoiceUiPrefab = "PlayerVoiceUiPrefab";

		public static readonly StringName PlayerVoiceUiRoot = "PlayerVoiceUiRoot";

		public static readonly StringName ContinueButton = "ContinueButton";

		public static readonly StringName QuickRestartButton = "QuickRestartButton";

		public static readonly StringName InviteButton = "InviteButton";

		public static readonly StringName WishlistButton = "WishlistButton";

		public static readonly StringName KillSelfButton = "KillSelfButton";

		public static readonly StringName GoToParkButton = "GoToParkButton";

		public static readonly StringName MainMenuButton = "MainMenuButton";

		public static readonly StringName QuitGameButton = "QuitGameButton";

		public static readonly StringName VersionLabel = "VersionLabel";

		public static readonly StringName NatLabel = "NatLabel";

		public static readonly StringName _isInputEnabled = "_isInputEnabled";

		public static readonly StringName _optionsViewController = "_optionsViewController";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static PauseMenuUIViewController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene OptionsUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene PlayerVoiceUiPrefab;

	[Export(PropertyHint.None, "")]
	public Node PlayerVoiceUiRoot;

	[Export(PropertyHint.None, "")]
	public Button ContinueButton;

	[Export(PropertyHint.None, "")]
	public Button QuickRestartButton;

	[Export(PropertyHint.None, "")]
	public Button InviteButton;

	[Export(PropertyHint.None, "")]
	public Button WishlistButton;

	[Export(PropertyHint.None, "")]
	public Button KillSelfButton;

	[Export(PropertyHint.None, "")]
	public Button GoToParkButton;

	[Export(PropertyHint.None, "")]
	public Button MainMenuButton;

	[Export(PropertyHint.None, "")]
	public Button QuitGameButton;

	[Export(PropertyHint.None, "")]
	public Label VersionLabel;

	[Export(PropertyHint.None, "")]
	public Label NatLabel;

	public Action OnShow;

	public Action OnHide;

	private readonly List<PlayerVoiceUiController> _voiceUiControllers = new List<PlayerVoiceUiController>(4);

	private bool _isInputEnabled;

	private OptionsUIViewController _optionsViewController;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		SteamFriends.OnGameOverlayActivated += SteamFriendsOnOnGameOverlayActivated;
		InputManager.OnCurrentControllerConnectionChanged = (Action<bool>)Delegate.Combine(InputManager.OnCurrentControllerConnectionChanged, new Action<bool>(OnCurrentControllerConnectionChanged));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Combine(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		PlayerManager.OnPlayerLeft = (Action<Player>)Delegate.Combine(PlayerManager.OnPlayerLeft, new Action<Player>(OnPlayerLeft));
	}

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		if (DialogUIViewController.Instance.IsValid() && DialogUIViewController.Instance.IsVisible())
		{
			DialogUIViewController.Instance.Hide();
		}
		Hide();
	}

	public override void _Ready()
	{
		base._Ready();
		VersionLabel.Text = Game.Version.GetVersion();
		if (WishlistButton.IsValid())
		{
			WishlistButton.QueueFree();
		}
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		_isInputEnabled = true;
		GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
		if (currentMode.IsValid() && WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub)
		{
			QuickRestartButton.Visible = currentMode.ModeType == GameModeType.Speedrun;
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

	public override void _ExitTree()
	{
		base._ExitTree();
		SteamFriends.OnGameOverlayActivated -= SteamFriendsOnOnGameOverlayActivated;
		InputManager.OnCurrentControllerConnectionChanged = (Action<bool>)Delegate.Remove(InputManager.OnCurrentControllerConnectionChanged, new Action<bool>(OnCurrentControllerConnectionChanged));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Remove(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		PlayerManager.OnPlayerLeft = (Action<Player>)Delegate.Remove(PlayerManager.OnPlayerLeft, new Action<Player>(OnPlayerLeft));
	}

	private void SteamFriendsOnOnGameOverlayActivated(bool open)
	{
		if (!InputManager.IsCursorVisible && open)
		{
			Show();
		}
	}

	private void OnCurrentControllerConnectionChanged(bool connected)
	{
		if (!connected)
		{
			Show();
		}
	}

	private void OnPlayerJoined(Player player)
	{
		CreateVoiceUiController(player.LobbyMember);
	}

	private void OnPlayerLeft(Player player)
	{
		DestroyVoiceUiController(player.LobbyMember);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible || !_isInputEnabled || !this.IsValid())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.TogglePauseMenu))
		{
			WaitFrameJob.Create(delegate
			{
				Hide();
			}, 1uL);
		}
		if (Input.IsActionJustPressed(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				OnContinueButtonClicked();
			}, 1uL);
		}
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			InviteButton.SetVisible(Network.LobbyManager != null && Network.LobbyManager.IsSupportingOverlay() && (!WorldEntity.Instance.IsValid() || WorldEntity.Instance.IsHub));
			KillSelfButton.Visible = !IsRespawnButtonDisabled();
			GoToParkButton.Disabled = !LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority();
			GoToParkButton.FocusMode = (Control.FocusModeEnum)(GoToParkButton.Disabled ? 0 : 2);
			if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
			{
				GoToParkButton.Visible = false;
			}
			else
			{
				GoToParkButton.Visible = true;
			}
			EnsureVoiceUiControllersExist();
			ContinueButton.GrabFocus();
			InputManager.Instance.RequestShowCursor(this);
			OnShow?.Invoke();
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			_isInputEnabled = true;
			InputManager.Instance.ReleaseShowCursor(this);
			OnHide?.Invoke();
		}
		base.Hide();
	}

	private void EnsureVoiceUiControllersExist()
	{
		if (Network.LobbyManager == null || !Network.LobbyManager.IsSupportingMultiplayer())
		{
			return;
		}
		CreateVoiceUiController(Network.LobbyManager.LocalLobbyMember);
		foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
		{
			if (lobbyMember != null && !lobbyMember.IsLocal)
			{
				CreateVoiceUiController(lobbyMember);
			}
		}
	}

	private void CreateVoiceUiController(INetworkLobbyMember member)
	{
		if (!Network.Config.EnableVoiceChat || !PlayerVoiceUiRoot.IsValid() || member == null)
		{
			return;
		}
		NetworkVoicePlayerComponent networkVoicePlayerComponent = Network.VoiceManager.GetVoicePlayer(member.Index) as NetworkVoicePlayerComponent;
		if (networkVoicePlayerComponent.IsValid())
		{
			PlayerVoiceUiController playerVoiceUiController = GetVoiceUiController(member);
			if (!playerVoiceUiController.IsValid())
			{
				playerVoiceUiController = PlayerVoiceUiPrefab.Instantiate<PlayerVoiceUiController>(PackedScene.GenEditState.Disabled);
				PlayerVoiceUiRoot.AddChild(playerVoiceUiController, forceReadableName: false, InternalMode.Disabled);
				_voiceUiControllers.Add(playerVoiceUiController);
			}
			playerVoiceUiController.SetVoiceComponent(networkVoicePlayerComponent, member);
		}
	}

	private void DestroyVoiceUiController(INetworkLobbyMember member)
	{
		if (Network.Config.EnableVoiceChat)
		{
			PlayerVoiceUiController voiceUiController = GetVoiceUiController(member);
			if (voiceUiController.IsValid())
			{
				_voiceUiControllers.Remove(voiceUiController);
				voiceUiController.QueueFree();
			}
		}
	}

	private PlayerVoiceUiController GetVoiceUiController(INetworkLobbyMember member)
	{
		if (member == null)
		{
			return null;
		}
		foreach (PlayerVoiceUiController voiceUiController in _voiceUiControllers)
		{
			if (voiceUiController.IsValid() && voiceUiController.PlayerComponent.GetOwnerIndex() == member.Index)
			{
				return voiceUiController;
			}
		}
		return null;
	}

	private void OnGoToParkClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			DialogHelper.ShowBackToParkDialog(delegate
			{
				Hide();
			});
		}
	}

	private void OnContinueButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
		}
	}

	private void OnQuickRestartButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
			GameController.Instance.QuickRestart();
		}
	}

	private void OnShowInviteOverlayButtonClicked()
	{
		Network.LobbyManager?.ShowInviteOverlay();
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

	private void OnDiscordButtonClicked()
	{
		OS.ShellOpen("discord://-/invite/cFMHztJXDJ");
	}

	private void OnBackToMainMenuButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			DialogHelper.ShowBackToMainMenuDialog();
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

	private void OnKillSelfButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
			if (!IsRespawnButtonDisabled())
			{
				Player.LocalPlayer.HitPointsComponent.TakeDamage(250);
			}
		}
	}

	private void OnWishlistButtonClicked()
	{
		if (Steam.OpenSteamWishlistOverlay(4244510u))
		{
			Analytics.Track("OpenSteamWishlistOverlay");
		}
	}

	private void OnSteamVoiceSettingsButtonPressed()
	{
		if (SteamVoiceSettingsHelper.Instance.IsValid())
		{
			SteamVoiceSettingsHelper.Instance.OpenSteamVoiceSettings();
		}
	}

	private static bool IsRespawnButtonDisabled()
	{
		if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub && Player.LocalPlayer.IsValid())
		{
			return Player.LocalPlayer.DeathComponent.IsDead();
		}
		return true;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(28)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SteamFriendsOnOnGameOverlayActivated, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "open", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnCurrentControllerConnectionChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "connected", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnPlayerJoined, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnPlayerLeft, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnsureVoiceUiControllersExist, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGoToParkClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnContinueButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnQuickRestartButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnShowInviteOverlayButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnOptionsButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDiscordButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnBackToMainMenuButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnQuitButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnKillSelfButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnWishlistButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSteamVoiceSettingsButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsRespawnButtonDisabled, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SteamFriendsOnOnGameOverlayActivated && args.Count == 1)
		{
			SteamFriendsOnOnGameOverlayActivated(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCurrentControllerConnectionChanged && args.Count == 1)
		{
			OnCurrentControllerConnectionChanged(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPlayerJoined && args.Count == 1)
		{
			OnPlayerJoined(VariantUtils.ConvertTo<Player>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPlayerLeft && args.Count == 1)
		{
			OnPlayerLeft(VariantUtils.ConvertTo<Player>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.EnsureVoiceUiControllersExist && args.Count == 0)
		{
			EnsureVoiceUiControllersExist();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGoToParkClicked && args.Count == 0)
		{
			OnGoToParkClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnContinueButtonClicked && args.Count == 0)
		{
			OnContinueButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnQuickRestartButtonClicked && args.Count == 0)
		{
			OnQuickRestartButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnShowInviteOverlayButtonClicked && args.Count == 0)
		{
			OnShowInviteOverlayButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnOptionsButtonClicked && args.Count == 0)
		{
			OnOptionsButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDiscordButtonClicked && args.Count == 0)
		{
			OnDiscordButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnBackToMainMenuButtonClicked && args.Count == 0)
		{
			OnBackToMainMenuButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnQuitButtonClicked && args.Count == 0)
		{
			OnQuitButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnKillSelfButtonClicked && args.Count == 0)
		{
			OnKillSelfButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnWishlistButtonClicked && args.Count == 0)
		{
			OnWishlistButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSteamVoiceSettingsButtonPressed && args.Count == 0)
		{
			OnSteamVoiceSettingsButtonPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsRespawnButtonDisabled && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsRespawnButtonDisabled());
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
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.IsRespawnButtonDisabled && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsRespawnButtonDisabled());
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnPostLevelLoad)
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
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.SteamFriendsOnOnGameOverlayActivated)
		{
			return true;
		}
		if (method == MethodName.OnCurrentControllerConnectionChanged)
		{
			return true;
		}
		if (method == MethodName.OnPlayerJoined)
		{
			return true;
		}
		if (method == MethodName.OnPlayerLeft)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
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
		if (method == MethodName.EnsureVoiceUiControllersExist)
		{
			return true;
		}
		if (method == MethodName.OnGoToParkClicked)
		{
			return true;
		}
		if (method == MethodName.OnContinueButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnQuickRestartButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnShowInviteOverlayButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnOptionsButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnDiscordButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnBackToMainMenuButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnQuitButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnKillSelfButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnWishlistButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnSteamVoiceSettingsButtonPressed)
		{
			return true;
		}
		if (method == MethodName.IsRespawnButtonDisabled)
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
		if (name == PropertyName.OptionsUiPrefab)
		{
			OptionsUiPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.PlayerVoiceUiPrefab)
		{
			PlayerVoiceUiPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.PlayerVoiceUiRoot)
		{
			PlayerVoiceUiRoot = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName.ContinueButton)
		{
			ContinueButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.QuickRestartButton)
		{
			QuickRestartButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.InviteButton)
		{
			InviteButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.WishlistButton)
		{
			WishlistButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.KillSelfButton)
		{
			KillSelfButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.GoToParkButton)
		{
			GoToParkButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.MainMenuButton)
		{
			MainMenuButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.QuitGameButton)
		{
			QuitGameButton = VariantUtils.ConvertTo<Button>(in value);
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
		if (name == PropertyName._isInputEnabled)
		{
			_isInputEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._optionsViewController)
		{
			_optionsViewController = VariantUtils.ConvertTo<OptionsUIViewController>(in value);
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
		if (name == PropertyName.PlayerVoiceUiPrefab)
		{
			value = VariantUtils.CreateFrom(in PlayerVoiceUiPrefab);
			return true;
		}
		if (name == PropertyName.PlayerVoiceUiRoot)
		{
			value = VariantUtils.CreateFrom(in PlayerVoiceUiRoot);
			return true;
		}
		if (name == PropertyName.ContinueButton)
		{
			value = VariantUtils.CreateFrom(in ContinueButton);
			return true;
		}
		if (name == PropertyName.QuickRestartButton)
		{
			value = VariantUtils.CreateFrom(in QuickRestartButton);
			return true;
		}
		if (name == PropertyName.InviteButton)
		{
			value = VariantUtils.CreateFrom(in InviteButton);
			return true;
		}
		if (name == PropertyName.WishlistButton)
		{
			value = VariantUtils.CreateFrom(in WishlistButton);
			return true;
		}
		if (name == PropertyName.KillSelfButton)
		{
			value = VariantUtils.CreateFrom(in KillSelfButton);
			return true;
		}
		if (name == PropertyName.GoToParkButton)
		{
			value = VariantUtils.CreateFrom(in GoToParkButton);
			return true;
		}
		if (name == PropertyName.MainMenuButton)
		{
			value = VariantUtils.CreateFrom(in MainMenuButton);
			return true;
		}
		if (name == PropertyName.QuitGameButton)
		{
			value = VariantUtils.CreateFrom(in QuitGameButton);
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
		if (name == PropertyName._isInputEnabled)
		{
			value = VariantUtils.CreateFrom(in _isInputEnabled);
			return true;
		}
		if (name == PropertyName._optionsViewController)
		{
			value = VariantUtils.CreateFrom(in _optionsViewController);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerVoiceUiPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerVoiceUiRoot, PropertyHint.NodeType, "Node", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ContinueButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.QuickRestartButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InviteButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WishlistButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.KillSelfButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GoToParkButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MainMenuButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.QuitGameButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VersionLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NatLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isInputEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._optionsViewController, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OptionsUiPrefab, Variant.From(in OptionsUiPrefab));
		info.AddProperty(PropertyName.PlayerVoiceUiPrefab, Variant.From(in PlayerVoiceUiPrefab));
		info.AddProperty(PropertyName.PlayerVoiceUiRoot, Variant.From(in PlayerVoiceUiRoot));
		info.AddProperty(PropertyName.ContinueButton, Variant.From(in ContinueButton));
		info.AddProperty(PropertyName.QuickRestartButton, Variant.From(in QuickRestartButton));
		info.AddProperty(PropertyName.InviteButton, Variant.From(in InviteButton));
		info.AddProperty(PropertyName.WishlistButton, Variant.From(in WishlistButton));
		info.AddProperty(PropertyName.KillSelfButton, Variant.From(in KillSelfButton));
		info.AddProperty(PropertyName.GoToParkButton, Variant.From(in GoToParkButton));
		info.AddProperty(PropertyName.MainMenuButton, Variant.From(in MainMenuButton));
		info.AddProperty(PropertyName.QuitGameButton, Variant.From(in QuitGameButton));
		info.AddProperty(PropertyName.VersionLabel, Variant.From(in VersionLabel));
		info.AddProperty(PropertyName.NatLabel, Variant.From(in NatLabel));
		info.AddProperty(PropertyName._isInputEnabled, Variant.From(in _isInputEnabled));
		info.AddProperty(PropertyName._optionsViewController, Variant.From(in _optionsViewController));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OptionsUiPrefab, out var value))
		{
			OptionsUiPrefab = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.PlayerVoiceUiPrefab, out var value2))
		{
			PlayerVoiceUiPrefab = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.PlayerVoiceUiRoot, out var value3))
		{
			PlayerVoiceUiRoot = value3.As<Node>();
		}
		if (info.TryGetProperty(PropertyName.ContinueButton, out var value4))
		{
			ContinueButton = value4.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.QuickRestartButton, out var value5))
		{
			QuickRestartButton = value5.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.InviteButton, out var value6))
		{
			InviteButton = value6.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.WishlistButton, out var value7))
		{
			WishlistButton = value7.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.KillSelfButton, out var value8))
		{
			KillSelfButton = value8.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.GoToParkButton, out var value9))
		{
			GoToParkButton = value9.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.MainMenuButton, out var value10))
		{
			MainMenuButton = value10.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.QuitGameButton, out var value11))
		{
			QuitGameButton = value11.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.VersionLabel, out var value12))
		{
			VersionLabel = value12.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.NatLabel, out var value13))
		{
			NatLabel = value13.As<Label>();
		}
		if (info.TryGetProperty(PropertyName._isInputEnabled, out var value14))
		{
			_isInputEnabled = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._optionsViewController, out var value15))
		{
			_optionsViewController = value15.As<OptionsUIViewController>();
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
