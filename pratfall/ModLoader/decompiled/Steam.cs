using System;
using System.Threading.Tasks;
using Godot;
using Steamworks;
using Steamworks.Data;

public static class Steam
{
	private static bool _hasCheckedSteamFlag;

	private static bool _hasSteamArg;

	private static SteamId? _userId;

	private static string _userName;

	private static bool _hasCheckedSteamDeck;

	private static bool _isRunningOnSteamDeck;

	public static bool HasSteamCommandLineArg
	{
		get
		{
			if (_hasCheckedSteamFlag)
			{
				return _hasSteamArg;
			}
			string[] commandLineArgs = System.Environment.GetCommandLineArgs();
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				if (commandLineArgs[i].Contains("--steam"))
				{
					_hasCheckedSteamFlag = true;
					_hasSteamArg = true;
					return true;
				}
			}
			_hasCheckedSteamFlag = true;
			_hasSteamArg = false;
			return false;
		}
	}

	public static SteamId UserId
	{
		get
		{
			if (!_userId.HasValue && SteamClient.IsValid)
			{
				_userId = SteamClient.SteamId;
			}
			return _userId ?? ((SteamId)0uL);
		}
	}

	public static string UserName
	{
		get
		{
			if (string.IsNullOrEmpty(_userName) && SteamClient.IsValid)
			{
				_userName = SteamClient.Name;
			}
			return _userName;
		}
	}

	public static bool IsOverlayOpen { get; private set; }

	public static void Setup()
	{
		SteamFriends.OnGameOverlayActivated += SteamFriendsOnOnGameOverlayActivated;
	}

	public static void Shutdown()
	{
		SteamFriends.OnGameOverlayActivated -= SteamFriendsOnOnGameOverlayActivated;
	}

	private static void SteamFriendsOnOnGameOverlayActivated(bool open)
	{
		IsOverlayOpen = open;
	}

	public static string GetSteamGameLanguage()
	{
		if (!SteamClient.IsValid)
		{
			return null;
		}
		return SteamApps.GameLanguage;
	}

	public static string GetSteamUiLanguage()
	{
		if (!SteamClient.IsValid)
		{
			return null;
		}
		return SteamUtils.SteamUILanguage;
	}

	public static bool IsRunningOnSteamDeck()
	{
		try
		{
			if (!SteamClient.IsValid)
			{
				return false;
			}
			if (!_hasCheckedSteamDeck)
			{
				_isRunningOnSteamDeck = SteamUtils.IsRunningOnSteamDeck;
				_hasCheckedSteamDeck = true;
			}
			return _isRunningOnSteamDeck;
		}
		catch
		{
			return false;
		}
	}

	public static bool OpenSteamWishlistOverlay(uint appId)
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenStoreOverlay(new AppId
		{
			Value = appId
		});
		return true;
	}

	public static bool OpenSteamSettingsOverlay()
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenOverlay("settings");
		return true;
	}

	public static bool OpenSteamWebOverlay(string url)
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenWebOverlay(url);
		return true;
	}

	public static Screenshot? UploadScreenshot(string path, int width = 1920, int height = 1080)
	{
		if (!SteamClient.IsValid)
		{
			return null;
		}
		return SteamScreenshots.AddScreenshot(ProjectSettings.GlobalizePath(path), null, width, height);
	}

	public static void GetUserAvatar(SteamId userId, Action<Godot.Image> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(null);
		}
		else
		{
			GetUserAvatarAsync(userId, onComplete);
		}
	}

	private static async Task GetUserAvatarAsync(SteamId userId, Action<Godot.Image> onComplete)
	{
		Steamworks.Data.Image? image = await SteamFriends.GetLargeAvatarAsync(userId);
		if (!image.HasValue)
		{
			onComplete?.Invoke(null);
			return;
		}
		uint width = image.Value.Width;
		int height = (int)image.Value.Height;
		Godot.Image obj = Godot.Image.CreateFromData((int)width, height, useMipmaps: false, Godot.Image.Format.Rgba8, image.Value.Data);
		onComplete?.Invoke(obj);
	}

	public static void StartTimelineGamePhase()
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.StartGamePhase();
		}
	}

	public static void EndTimelineGamePhase()
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.EndGamePhase();
		}
	}

	public static void AddTimelineEvent(string title, string description, string icon, uint priority = 0u, float startOffsetSeconds = 0f)
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.AddInstantaneousTimelineEvent(title, description, icon, priority, startOffsetSeconds, TimelineEventClipPriority.Standard);
		}
	}

	public static void SetTimelineTooltip(string description, float startOffsetSeconds = 0f)
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.SetTimelineTooltip(description, startOffsetSeconds);
		}
	}

	public static void ClearTimelineTooltip(float timeOffsetSeconds = 0f)
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.ClearTimelineTooltip(timeOffsetSeconds);
		}
	}
}
