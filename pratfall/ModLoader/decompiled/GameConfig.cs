public struct GameConfig
{
	public string GameName { get; } = GodotHelper.ProjectName;

	public bool AllowUserLocalization { get; init; } = false;

	public bool LaunchCrashReporter { get; init; } = false;

	public SteamConfig Steam { get; init; } = default(SteamConfig);

	public GameConfig()
	{
	}

	public override string ToString()
	{
		return "GameConfig - Game Name: " + GameName;
	}
}
