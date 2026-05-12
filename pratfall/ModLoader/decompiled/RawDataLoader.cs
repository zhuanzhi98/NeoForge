using System.Diagnostics;
using System.IO;

public static class RawDataLoader
{
	public static string LoadTextFileFromAppDirectory(string path)
	{
		if (!Game.Platform.IsSupportingDirectFileAccess())
		{
			return null;
		}
		string path2 = Path.Combine(Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName), "data", path);
		if (!File.Exists(path2))
		{
			return null;
		}
		return File.ReadAllText(path2);
	}

	public static string LoadTextFileFromUserDataDirectory(string path)
	{
		if (!Game.Platform.IsSupportingDirectFileAccess())
		{
			return null;
		}
		string path2 = Path.Combine(Game.Platform.GetUserDataPath(), path);
		if (!File.Exists(path2))
		{
			return null;
		}
		return File.ReadAllText(path2);
	}
}
