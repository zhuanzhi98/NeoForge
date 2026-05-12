using System.Diagnostics;

public static class PerformanceHelper
{
	public static long GetMemoryUsage()
	{
		using Process process = Process.GetCurrentProcess();
		process.Refresh();
		return process.WorkingSet64;
	}
}
