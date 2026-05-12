using System;
using System.Diagnostics;
using System.IO;

public static class FileHelper
{
	public static bool OpenDirectoryInFileExplorer(string path)
	{
		if (!Game.Platform.IsSupportingDirectFileAccess() || Game.Platform.IsHandheld())
		{
			return false;
		}
		try
		{
			if (path.IsNotNullOrEmpty() && Directory.Exists(path))
			{
				Process.Start("explorer.exe", path);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
