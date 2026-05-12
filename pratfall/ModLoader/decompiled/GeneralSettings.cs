using System.Globalization;
using System.Text.Json.Serialization;
using Godot;

public class GeneralSettings
{
	private static readonly GeneralSettings _defaults = new GeneralSettings();

	[JsonIgnore]
	public GeneralSettings Defaults => _defaults;

	public LobbyVisibilityMode LobbyVisibility { get; set; } = LobbyVisibilityMode.Friends;

	public string Locale { get; set; } = LocalizationManager.GetComputerLanguage();

	public bool UseMetricUnits { get; set; } = RegionInfo.CurrentRegion.IsMetric;

	public float CameraFov { get; set; } = 80f;

	public float ScreenshakeIntensity { get; set; } = 1f;

	public NameTagSize NameTagSize { get; set; } = NameTagSize.Medium;

	public ButtonPromptStyle ButtonPromptStyle { get; set; }

	public bool IsAnalyticsEnabled { get; set; }

	public void Apply(bool isInitialApply = false)
	{
		ApplyLanguage();
		ApplyDataCollection();
		ApplyLobbyVisibility();
		ApplyButtonPromptStyle();
	}

	public void ApplyDataCollection()
	{
		Analytics.SetEnabled(IsAnalyticsEnabled);
		if (IsAnalyticsEnabled)
		{
			SentryHelper.SetUserId(Analytics.UserId);
		}
		SentryHelper.SetEnabled(IsAnalyticsEnabled);
	}

	public void ApplyLanguage()
	{
		if (!LocalizationManager.Instance.IsLocaleAvailable(Locale))
		{
			Locale = "en";
		}
		TranslationServer.SetLocale(Locale);
	}

	public void ApplyLobbyVisibility()
	{
		if (Network.LobbyManager != null)
		{
			Network.LobbyManager.UpdateLobbyVisibility(GetLobbyVisibility());
		}
	}

	public void ApplyButtonPromptStyle()
	{
		switch (ButtonPromptStyle)
		{
		case ButtonPromptStyle.Auto:
			InputManager.OverrideInputSource = InputSource.None;
			break;
		case ButtonPromptStyle.Style1:
			InputManager.OverrideInputSource = InputSource.Xbox;
			break;
		case ButtonPromptStyle.Style2:
			InputManager.OverrideInputSource = InputSource.DualSense;
			break;
		case ButtonPromptStyle.Style3:
			InputManager.OverrideInputSource = InputSource.DualShock;
			break;
		case ButtonPromptStyle.Style4:
			InputManager.OverrideInputSource = InputSource.Switch;
			break;
		case ButtonPromptStyle.Style5:
			InputManager.OverrideInputSource = InputSource.SteamDeck;
			break;
		case ButtonPromptStyle.KeyboardAndMouse:
			InputManager.OverrideInputSource = InputSource.Keyboard;
			break;
		}
	}

	public static NetworkLobbyVisibility GetLobbyVisibility()
	{
		return SettingsManager.Current.General.LobbyVisibility switch
		{
			LobbyVisibilityMode.InviteOnly => NetworkLobbyVisibility.Private, 
			LobbyVisibilityMode.Friends => NetworkLobbyVisibility.FriendsOnly, 
			LobbyVisibilityMode.Public => NetworkLobbyVisibility.Public, 
			_ => NetworkLobbyVisibility.Private, 
		};
	}
}
