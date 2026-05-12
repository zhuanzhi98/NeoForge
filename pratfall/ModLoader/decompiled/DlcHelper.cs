public static class DlcHelper
{
	public static readonly DlcConfig SupporterPackDlcConfig = new DlcConfig
	{
		SteamId = 4327880u
	};

	public static bool IsSupporterPackInstalled()
	{
		return Game.Platform.IsDlcAvailable(SupporterPackDlcConfig);
	}
}
