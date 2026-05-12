using Steamworks;

public static class BuildHelper
{
	public static bool IsValid()
	{
		try
		{
			return SteamClient.IsValid && (uint)SteamClient.AppId != 480;
		}
		catch
		{
			return false;
		}
	}
}
