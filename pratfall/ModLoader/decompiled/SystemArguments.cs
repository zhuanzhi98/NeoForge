using System;
using System.Collections;

public static class SystemArguments
{
	public static string GetArgFor(string argument, string defaultValue = null)
	{
		IEnumerator enumerator = Environment.GetCommandLineArgs().GetEnumerator();
		string result = defaultValue;
		while (enumerator.MoveNext())
		{
			if (enumerator.Current as string == argument)
			{
				enumerator.MoveNext();
				result = enumerator.Current as string;
			}
		}
		return result;
	}

	public static bool HasFlag(string flag)
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i] == flag)
			{
				return true;
			}
		}
		return false;
	}
}
