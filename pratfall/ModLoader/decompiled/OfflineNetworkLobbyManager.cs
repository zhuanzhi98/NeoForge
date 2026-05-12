using System;

public class OfflineNetworkLobbyManager : NetworkLobbyManagerBase
{
	private readonly OfflineNetworkLobbyMember _localUser = new OfflineNetworkLobbyMember();

	private readonly INetworkLobby _lobby = new OfflineNetworkLobby();

	public OfflineNetworkLobbyManager()
	{
		base.IsLobbyOwner = true;
		base.LobbyOwner = _localUser;
		base.LocalLobbyMember = _localUser;
		base.LobbyMembers.Add(_localUser);
		base.CurrentLobby = _lobby;
	}

	public override bool IsSupportingMultiplayer()
	{
		return false;
	}

	public override bool IsSupportingOverlay()
	{
		return false;
	}

	public override void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null)
	{
		base.Status = NetworkLobbyManagerStatus.InLobby;
		Network.PrefabManager.EnsureDataIsLoaded();
		onComplete?.Invoke(arg1: true, _lobby);
	}

	public override void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null)
	{
		base.Status = NetworkLobbyManagerStatus.InLobby;
		Network.PrefabManager.EnsureDataIsLoaded();
		onComplete?.Invoke(arg1: true, _lobby);
	}

	public override void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null)
	{
		base.Status = NetworkLobbyManagerStatus.InLobby;
		Network.PrefabManager.EnsureDataIsLoaded();
		onComplete?.Invoke(arg1: true, _lobby);
	}

	public override void LeaveLobby()
	{
		base.Status = NetworkLobbyManagerStatus.Ready;
	}

	public override void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	public override void SetLobbyData(string key, string value, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	public override void GetLobbyData(string key, Action<bool, string> onComplete = null)
	{
		onComplete?.Invoke(arg1: true, null);
	}

	public override void ShowInviteOverlay()
	{
	}

	public override void UpdateLobbyMembers(Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	public override INetworkLobbyMember GetMemberByUserId(string userId)
	{
		return _localUser;
	}
}
