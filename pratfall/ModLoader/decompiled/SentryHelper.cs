using Godot;
using Godot.Collections;

public static class SentryHelper
{
	private static readonly StringName SentryEnabledName = new StringName("sentry_enabled");

	private static readonly StringName SentrySetUserIdMethod = new StringName("_set_user_id");

	private static readonly StringName SentrySetContextMethod = new StringName("_set_context");

	private static readonly Variant[] SentrySetContextParams = new Variant[2];

	private static readonly StringName SentryContextName = new StringName("QUAD HEAD");

	private static readonly Dictionary SentryContextContent = new Dictionary();

	private static readonly Variant SentryIsHostKey = new StringName("is_host");

	private static readonly Variant SentryLobbyMembersKey = new StringName("lobby_members");

	private static readonly Variant SentryPlayerIndexKey = new StringName("player_index");

	public static void SetEnabled(bool isEnabled)
	{
		MainLoop mainLoop = Engine.GetMainLoop();
		if (mainLoop.IsValid())
		{
			mainLoop.Set(SentryEnabledName, isEnabled && BuildHelper.IsValid());
		}
	}

	public static void SetUserId(string userId)
	{
		if (!string.IsNullOrEmpty(userId))
		{
			MainLoop mainLoop = Engine.GetMainLoop();
			if (mainLoop.IsValid())
			{
				mainLoop.Set(SentrySetUserIdMethod, userId);
			}
		}
	}

	public static void UpdateContext()
	{
		try
		{
			SentryContextContent.Clear();
			SentryContextContent.Add(SentryIsHostKey, Network.LobbyManager.IsLobbyOwner);
			SentryContextContent.Add(SentryLobbyMembersKey, Network.LobbyManager.LobbyMembers.Count);
			SentryContextContent.Add(SentryPlayerIndexKey, ((int?)Network.LobbyManager.LocalLobbyMember?.Index) ?? (-1));
			SetContext(SentryContextName, SentryContextContent);
		}
		catch
		{
		}
	}

	private static void SetContext(StringName key, Dictionary context)
	{
		MainLoop mainLoop = Engine.GetMainLoop();
		if (mainLoop.IsValid())
		{
			SentrySetContextParams[0] = key;
			SentrySetContextParams[1] = context;
			mainLoop.Call(SentrySetContextMethod, SentrySetContextParams);
		}
	}
}
