#define DEBUG
using System;
using System.Threading.Tasks;
using Steamworks;
using Steamworks.Data;

public class SteamNetworkLobbyManager : NetworkLobbyManagerBase
{
	private const string RoomCodeKey = "RoomCode";

	private readonly double _lobbyDelay = 1.0;

	private NetworkLobbyVisibility _lobbyVisibility;

	public SteamNetworkLobbyManager()
	{
		base.MaxLobbyMembers = ((Network.Config.MaxLobbyMembers != 0) ? Network.Config.MaxLobbyMembers : 250u);
		SteamFriends.OnGameLobbyJoinRequested += OnGameLobbyJoinRequested;
		SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoined;
		SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMemberDisconnected;
		SteamMatchmaking.OnLobbyMemberKicked += OnLobbyMemberKicked;
		SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeave;
		CheckIfLaunchedFromInvite();
	}

	~SteamNetworkLobbyManager()
	{
		SteamFriends.OnGameLobbyJoinRequested -= OnGameLobbyJoinRequested;
		SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMemberJoined;
		SteamMatchmaking.OnLobbyMemberDisconnected -= OnLobbyMemberDisconnected;
		SteamMatchmaking.OnLobbyMemberKicked -= OnLobbyMemberKicked;
		SteamMatchmaking.OnLobbyMemberLeave -= OnLobbyMemberLeave;
	}

	private void OnGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		foreach (INetworkLobby invite in base.Invites)
		{
			if (invite is SteamNetworkLobby { Lobby: var lobby2 } && (ulong)lobby2.Id == (ulong)lobby.Id)
			{
				return;
			}
		}
		AddAcceptedInviteToQueue(new SteamNetworkLobby
		{
			Lobby = lobby
		});
	}

	private void OnLobbyMemberJoined(Lobby lobby, Friend friend)
	{
		UpdateLobbyMembers();
	}

	private void OnLobbyMemberDisconnected(Lobby lobby, Friend friend)
	{
		UpdateLobbyMembers();
	}

	private void OnLobbyMemberKicked(Lobby lobby, Friend friend0, Friend friend1)
	{
		UpdateLobbyMembers();
	}

	private void OnLobbyMemberLeave(Lobby lobby, Friend friend)
	{
		UpdateLobbyMembers();
	}

	public override bool IsSupportingMultiplayer()
	{
		return true;
	}

	public override bool IsSupportingOverlay()
	{
		if (SteamClient.IsValid)
		{
			return SteamUtils.IsOverlayEnabled;
		}
		return false;
	}

	public override void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.CreatingLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		base.Status = NetworkLobbyManagerStatus.CreatingLobby;
		if (!Network.ConnectionManager.CanHost)
		{
			onComplete?.Invoke(arg1: false, null);
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
		}
		else
		{
			CreateLobbyAsync(createParams, onComplete);
		}
	}

	private async Task CreateLobbyAsync(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			Lobby? lobbyResult = await SteamMatchmaking.CreateLobbyAsync((int)base.MaxLobbyMembers);
			await Task.Delay(TimeSpan.FromSeconds(_lobbyDelay));
			if (lobbyResult.HasValue)
			{
				Lobby value = lobbyResult.Value;
				if (Network.Config.EnableRoomCodes)
				{
					value.SetData("RoomCode", createParams.RoomCode);
				}
				base.IsLobbyOwner = true;
				base.CurrentLobby = new SteamNetworkLobby
				{
					RoomCode = createParams.RoomCode,
					Lobby = value
				};
				UpdateLobbyVisibility(createParams.Visibility);
				Network.PrefabManager.EnsureDataIsLoaded();
				UpdateLobbyMembers();
				onComplete?.Invoke(arg1: true, base.CurrentLobby);
				if (base.IsLobbyOwner)
				{
					Network.ConnectionManager.SetReady();
					Network.UpdateManager.HasReceivedFullState = true;
				}
				base.Status = NetworkLobbyManagerStatus.InLobby;
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreated));
			}
			else
			{
				Network.Instance.Shutdown(NetworkShutdownReason.Error);
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
				onComplete?.Invoke(arg1: false, null);
			}
		}
		catch (Exception ex)
		{
			Log.Error("Lobby creation exception: " + ex.Message, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyManager.cs", 176);
			onComplete?.Invoke(arg1: false, null);
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
		}
	}

	public override void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || base.CurrentLobby != null || !Network.Config.EnableRoomCodes || base.Status == NetworkLobbyManagerStatus.JoiningLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		base.Status = NetworkLobbyManagerStatus.JoiningLobby;
		JoinLobbyAsync(roomCode, onComplete);
	}

	private async Task JoinLobbyAsync(string roomCode, Action<bool, INetworkLobby> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			Lobby[] array = await SteamMatchmaking.LobbyList.WithKeyValue("RoomCode", roomCode).WithSlotsAvailable(1).RequestAsync();
			if (array != null && array.Length != 0)
			{
				SteamNetworkLobby lobby = new SteamNetworkLobby
				{
					RoomCode = roomCode,
					Lobby = array[0]
				};
				base.Status = NetworkLobbyManagerStatus.Ready;
				JoinLobby(lobby, onComplete);
			}
			else
			{
				Log.Error("No lobby found", "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyManager.cs", 225);
				onComplete?.Invoke(arg1: false, null);
				Network.Instance.Shutdown(NetworkShutdownReason.Error);
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyNotFound));
			}
		}
		catch (Exception ex)
		{
			Log.Error("Lobby search failed: " + ex.Message, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyManager.cs", 233);
			onComplete?.Invoke(arg1: false, null);
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyNotFound));
		}
	}

	public override void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.JoiningLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		base.Status = NetworkLobbyManagerStatus.JoiningLobby;
		if (lobby is SteamNetworkLobby steamLobby)
		{
			JoinLobbyAsync(steamLobby, onComplete);
			return;
		}
		Log.Error("Join lobby failed, invalid lobby type", "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyManager.cs", 256);
		onComplete?.Invoke(arg1: false, null);
		Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
	}

	private async Task JoinLobbyAsync(SteamNetworkLobby steamLobby, Action<bool, INetworkLobby> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			Lobby? lobbyResult = await SteamMatchmaking.JoinLobbyAsync(steamLobby.Lobby.Id);
			await Task.Delay(TimeSpan.FromSeconds(_lobbyDelay));
			if (lobbyResult.HasValue)
			{
				Lobby value = lobbyResult.Value;
				base.IsLobbyOwner = false;
				base.CurrentLobby = new SteamNetworkLobby
				{
					RoomCode = value.GetData("RoomCode"),
					Lobby = value
				};
				Network.PrefabManager.EnsureDataIsLoaded();
				UpdateLobbyMembers();
				base.Status = NetworkLobbyManagerStatus.InLobby;
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoined));
			}
			else
			{
				Log.Error("Lobby join failed", "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyManager.cs", 292);
				onComplete?.Invoke(arg1: false, null);
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
			}
		}
		catch (Exception ex)
		{
			Log.Error("Lobby join exception: " + ex.Message, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyManager.cs", 299);
			onComplete?.Invoke(arg1: false, null);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
		}
	}

	public override void LeaveLobby()
	{
		if (base.CurrentLobby == null || base.Status == NetworkLobbyManagerStatus.LeavingLobby || !SteamClient.IsValid)
		{
			base.Status = NetworkLobbyManagerStatus.Ready;
			base.CurrentLobby = null;
			return;
		}
		base.Status = NetworkLobbyManagerStatus.LeavingLobby;
		if (base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
		{
			lobby.Leave();
		}
		base.CurrentLobby = null;
		base.IsLobbyOwner = false;
		Network.ConnectionManager.DisconnectAll();
		base.Status = NetworkLobbyManagerStatus.Ready;
		Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyLeft));
	}

	public override void UpdateLobbyMembers(Action<bool> onComplete = null)
	{
		if (base.CurrentLobby != null)
		{
			CopyLobbyMembers();
			onComplete?.Invoke(obj: true);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public override INetworkLobbyMember GetMemberByUserId(string userId)
	{
		if (ulong.TryParse(userId, out var result))
		{
			return GetMember(result);
		}
		return null;
	}

	public override void OnSetAcceptNewConnections(bool accept)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			if (base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
			{
				lobby.SetJoinable(accept);
			}
		}
		catch
		{
		}
	}

	public override void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null)
	{
		if (SteamClient.IsValid && base.CurrentLobby is SteamNetworkLobby steamNetworkLobby)
		{
			_lobbyVisibility = visibility;
			try
			{
				switch (visibility)
				{
				case NetworkLobbyVisibility.Public:
					steamNetworkLobby.Lobby.SetPublic();
					break;
				case NetworkLobbyVisibility.Private:
					steamNetworkLobby.Lobby.SetPrivate();
					break;
				case NetworkLobbyVisibility.FriendsOnly:
					steamNetworkLobby.Lobby.SetFriendsOnly();
					break;
				}
			}
			catch
			{
			}
			onComplete?.Invoke(obj: true);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public override void SetLobbyData(string key, string value, Action<bool> onComplete = null)
	{
		if (SteamClient.IsValid && base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
		{
			lobby.SetData(key, value);
			onComplete?.Invoke(obj: true);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public override void GetLobbyData(string key, Action<bool, string> onComplete = null)
	{
		if (SteamClient.IsValid && base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
		{
			string data = lobby.GetData(key);
			onComplete?.Invoke(arg1: true, data);
		}
		else
		{
			onComplete?.Invoke(arg1: false, null);
		}
	}

	public override void ShowInviteOverlay()
	{
		if (SteamClient.IsValid && base.CurrentLobby != null && base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
		{
			SteamFriends.OpenGameInviteOverlay(lobby.Id);
		}
	}

	private void CheckIfLaunchedFromInvite()
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i].StartsWith("+connect_lobby") && i < commandLineArgs.Length - 1 && ulong.TryParse(commandLineArgs[i + 1], out var result))
			{
				base.Invites.Enqueue(new SteamNetworkLobby
				{
					Lobby = new Lobby(result)
				});
				break;
			}
		}
	}

	public SteamNetworkLobbyMember GetMember(SteamId userId)
	{
		foreach (INetworkLobbyMember lobbyMember in base.LobbyMembers)
		{
			if (lobbyMember is SteamNetworkLobbyMember steamNetworkLobbyMember && (ulong)steamNetworkLobbyMember.UserId == (ulong)userId)
			{
				return steamNetworkLobbyMember;
			}
		}
		return null;
	}

	private bool IsUserInLobby(SteamId userId)
	{
		if (SteamClient.IsValid && base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
		{
			foreach (Friend member in lobby.Members)
			{
				if ((ulong)member.Id == (ulong)userId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void CopyLobbyMembers()
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		base.LobbyOwner = null;
		if (!(base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby } steamNetworkLobby))
		{
			return;
		}
		foreach (Friend member in lobby.Members)
		{
			SteamNetworkLobbyMember steamNetworkLobbyMember = GetMember(member.Id);
			if (steamNetworkLobbyMember == null)
			{
				steamNetworkLobbyMember = new SteamNetworkLobbyMember
				{
					UserId = member.Id,
					IsServer = ((ulong)steamNetworkLobby.Lobby.Owner.Id == (ulong)member.Id),
					IsLocal = ((ulong)member.Id == (ulong)Steam.UserId)
				};
				base.LobbyMembers.Add(steamNetworkLobbyMember);
				SetupNewMember(steamNetworkLobbyMember);
				if (base.LobbyMembers.Count > base.LobbyMemberPeakCount)
				{
					base.LobbyMemberPeakCount = base.LobbyMembers.Count;
				}
				OnMemberJoined?.Invoke(steamNetworkLobbyMember);
			}
			if (steamNetworkLobbyMember.IsServer)
			{
				base.LobbyOwner = steamNetworkLobbyMember;
			}
		}
		bool flag = false;
		bool flag2 = false;
		for (int num = base.LobbyMembers.Count - 1; num >= 0; num--)
		{
			if (base.LobbyMembers[num] is SteamNetworkLobbyMember steamNetworkLobbyMember2 && !IsUserInLobby(steamNetworkLobbyMember2.UserId))
			{
				if (!base.IsLobbyOwner && steamNetworkLobbyMember2.IsServer)
				{
					flag = true;
				}
				if (steamNetworkLobbyMember2.IsLocal)
				{
					flag2 = true;
					break;
				}
				CleanupNetworkComponentsAfterMemberLeave(steamNetworkLobbyMember2);
				CleanupMember(steamNetworkLobbyMember2);
				base.LobbyMembers.RemoveAt(num);
				OnMemberLeft?.Invoke(steamNetworkLobbyMember2);
			}
		}
		if (flag)
		{
			Network.Instance.Shutdown(NetworkShutdownReason.ServerLeft);
		}
		else if (flag2)
		{
			Network.Instance.Shutdown(NetworkShutdownReason.LocalUserLeftLobby);
		}
	}

	private void SetupNewMember(SteamNetworkLobbyMember member)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		if (member.IsLocal)
		{
			base.LocalLobbyMember = member;
			member.Status = NetworkConnectionStatus.IsLocal;
			if (base.IsLobbyOwner)
			{
				member.Index = CreateMemberIndex(member);
			}
		}
		else if (!base.IsLobbyOwner && (Network.Config.EnableDirectVoiceConnection || member.IsServer))
		{
			Network.ConnectionManager.Connect(member);
		}
	}

	private void CleanupMember(SteamNetworkLobbyMember member)
	{
		if (SteamClient.IsValid)
		{
			if (member.IsLocal)
			{
				base.LocalLobbyMember = null;
			}
			else if (!base.IsLobbyOwner && (Network.Config.EnableDirectVoiceConnection || member.IsServer))
			{
				Network.ConnectionManager.Disconnect(member);
			}
		}
	}
}
