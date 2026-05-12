using Godot;

public static class GamePlatformInit
{
	public delegate GamePlatformBase CustomPlatformInitCallback();

	public static CustomPlatformInitCallback OnPlatformInit;

	public static GamePlatformBase Init()
	{
		if (OnPlatformInit != null)
		{
			GamePlatformBase gamePlatformBase = OnPlatformInit();
			if (gamePlatformBase != null)
			{
				return gamePlatformBase;
			}
		}
		return new SteamGamePlatform();
	}

	public static bool IsRunningInEditor()
	{
		return OS.HasFeature("editor");
	}
}
