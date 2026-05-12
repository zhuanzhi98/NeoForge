using System;
using System.Threading.Tasks;
using Steamworks;
using Steamworks.Data;

public static class SteamLeaderboardHelper
{
	private static readonly SteamId[] Ids = new SteamId[1];

	public static void CreateLeaderboard(string name, Action<bool, Leaderboard> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, default(Leaderboard));
		}
		else
		{
			CreateLeaderboardAsync(name, onComplete);
		}
	}

	private static async Task CreateLeaderboardAsync(string name, Action<bool, Leaderboard> onComplete)
	{
		Leaderboard? leaderboard = await SteamUserStats.FindOrCreateLeaderboardAsync(name, LeaderboardSort.Ascending, LeaderboardDisplay.TimeMilliSeconds);
		if (leaderboard.HasValue)
		{
			onComplete?.Invoke(arg1: true, leaderboard.Value);
		}
		else
		{
			onComplete?.Invoke(arg1: false, default(Leaderboard));
		}
	}

	public static void GetLeaderboard(string name, Action<bool, Leaderboard> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, default(Leaderboard));
		}
		else
		{
			GetLeaderboardAsync(name, onComplete);
		}
	}

	private static async Task GetLeaderboardAsync(string name, Action<bool, Leaderboard> onComplete)
	{
		Leaderboard? leaderboard = await SteamUserStats.FindLeaderboardAsync(name);
		if (leaderboard.HasValue)
		{
			onComplete?.Invoke(arg1: true, leaderboard.Value);
		}
		else
		{
			onComplete?.Invoke(arg1: false, default(Leaderboard));
		}
	}

	public static void GetCurrentRank(Leaderboard leaderboard, Action<bool, int, int> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, -1, -1);
		}
		else
		{
			GetCurrentRankAsync(leaderboard, onComplete);
		}
	}

	private static async Task GetCurrentRankAsync(Leaderboard leaderboard, Action<bool, int, int> onComplete)
	{
		Ids[0] = Steam.UserId;
		LeaderboardEntry[] array = await leaderboard.GetScoresForUsersAsync(Ids);
		if (array == null || array.Length == 0)
		{
			onComplete?.Invoke(arg1: false, -1, -1);
		}
		else
		{
			onComplete?.Invoke(arg1: true, array[0].GlobalRank, array[0].Score);
		}
	}

	public static void SubmitScore(Leaderboard leaderboard, int score, Action<bool, LeaderboardUpdate> onComplete, int[] details = null)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, default(LeaderboardUpdate));
		}
		else
		{
			SubmitScoreAsync(leaderboard, score, onComplete, details);
		}
	}

	private static async Task SubmitScoreAsync(Leaderboard leaderboard, int score, Action<bool, LeaderboardUpdate> onComplete, int[] details = null)
	{
		LeaderboardUpdate? leaderboardUpdate = await leaderboard.SubmitScoreAsync(score, details);
		if (leaderboardUpdate.HasValue)
		{
			onComplete?.Invoke(arg1: true, leaderboardUpdate.Value);
		}
		else
		{
			onComplete?.Invoke(arg1: false, default(LeaderboardUpdate));
		}
	}
}
