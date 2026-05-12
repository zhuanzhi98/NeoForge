using System;
using System.Collections.Generic;
using Godot;
using Steamworks;

public class SteamGamePlatform : DesktopGamePlatform
{
	private SteamUpdater _updater;

	private SteamAchievementsManager _achievementsManager;

	private Dictionary<uint, bool> _dlcCache;

	public override void Init()
	{
		base.Init();
		_achievementsManager = new SteamAchievementsManager();
		bool blockExceptionHandler = Log.BlockExceptionHandler;
		Log.BlockExceptionHandler = true;
		try
		{
			SteamClient.Init(Game.Config.Steam.AppId, asyncCallbacks: false);
		}
		catch (Exception)
		{
		}
		Log.BlockExceptionHandler = blockExceptionHandler;
		if (!SteamClient.IsValid)
		{
			Game.Quit();
			return;
		}
		Steam.Setup();
		_updater = new SteamUpdater();
		_updater.Name = new StringName("SteamUpdater");
		Game.RootNode.AddChild(_updater, forceReadableName: false, Node.InternalMode.Disabled);
		Log.Always($"Steam initialized for user: {GetUserName()} - AppId: {SteamClient.AppId}", Log.LogLevel.Info, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\platform\\steam\\SteamGamePlatform.cs", 80);
	}

	public override void Shutdown()
	{
		base.Shutdown();
		Steam.Shutdown();
		if (SteamClient.IsValid)
		{
			SteamClient.Shutdown();
		}
		if (_updater.IsValid())
		{
			_updater.QueueFree();
		}
	}

	public override GamePlatformType GetPlatform()
	{
		return GamePlatformType.Steam;
	}

	public override string GetPlatformName()
	{
		return "Steam";
	}

	public override bool IsHandheld()
	{
		return Steam.IsRunningOnSteamDeck();
	}

	public override bool IsSupportingAchievements()
	{
		return true;
	}

	public override void UnlockAchievement(Achievement achievement, Action<bool> onComplete = null)
	{
		bool obj = _achievementsManager.UnlockAchievement(achievement);
		onComplete?.Invoke(obj);
	}

	public override void UpdateAchievementProgress(Achievement achievement, int current, int max, Action<bool> onComplete = null)
	{
		bool obj = _achievementsManager.UpdateAchievementProgress(achievement, current, max);
		onComplete?.Invoke(obj);
	}

	public override void IsAchievementUnlocked(Achievement achievement, Action<bool> onComplete)
	{
		_achievementsManager.IsAchievementUnlocked(achievement, onComplete);
	}

	public override void GetAchievement(Achievement achievement, Action<AchievementStatus> onComplete)
	{
		_achievementsManager.GetAchievement(achievement, onComplete);
	}

	public override void GetAchievements(Action<IReadOnlyList<AchievementStatus>> onComplete)
	{
		_achievementsManager.GetAchievements(onComplete);
	}

	public override void ResetAchievements()
	{
		_achievementsManager.ResetAchievements();
	}

	public override bool IsSupportingRichPresence()
	{
		return true;
	}

	public override void SetRichPresence(string key, string value)
	{
		if (SteamClient.IsValid)
		{
			SteamFriends.SetRichPresence(key, value);
		}
	}

	public override void ClearRichPresence()
	{
		if (SteamClient.IsValid)
		{
			SteamFriends.ClearRichPresence();
		}
	}

	public override string GetUserName()
	{
		if (!SteamClient.IsValid)
		{
			return string.Empty;
		}
		return Steam.UserName;
	}

	public override bool IsDlcAvailable(DlcConfig dlc)
	{
		if (!SteamClient.IsValid)
		{
			return false;
		}
		if (_dlcCache == null)
		{
			_dlcCache = new Dictionary<uint, bool>();
		}
		if (!_dlcCache.TryGetValue(dlc.SteamId, out var value) || !value)
		{
			value = SteamApps.IsDlcInstalled(dlc.SteamId);
			_dlcCache[dlc.SteamId] = value;
		}
		return value;
	}
}
