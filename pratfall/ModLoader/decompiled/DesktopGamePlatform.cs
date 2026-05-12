using System;

public class DesktopGamePlatform : GamePlatformBase
{
	public override GamePlatformType GetPlatform()
	{
		return GamePlatformType.Desktop;
	}

	public override string GetPlatformName()
	{
		return "Desktop";
	}

	public override bool IsSupportingDirectFileAccess()
	{
		return true;
	}

	public override string GetUserName()
	{
		return Environment.UserName;
	}
}
