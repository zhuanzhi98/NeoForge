#define DEBUG
using System;
using System.Collections.Generic;

public abstract class NetworkLobbyManagerBase
{
	public static readonly Comparer<INetworkLobbyMember> LobbyMemberIndexDescComparer = Comparer<INetworkLobbyMember>.Create((INetworkLobbyMember a, INetworkLobbyMember b) => a.Index.CompareTo(b.Index));

	public Action<INetworkLobbyMember> OnMemberJoined;

	public Action<INetworkLobbyMember> OnMemberLeft;

	public NetworkLobbyManagerStatus Status { get; protected set; }

	public bool IsLobbyOwner { get; protected set; }

	public INetworkLobbyMember LobbyOwner { get; protected set; }

	public INetworkLobbyMember LocalLobbyMember { get; protected set; }

	public List<INetworkLobbyMember> LobbyMembers { get; } = new List<INetworkLobbyMember>(8);

	public int LobbyMemberPeakCount { get; protected set; }

	public INetworkLobby CurrentLobby { get; protected set; }

	public bool IsInLobby => CurrentLobby != null;

	public bool IsSingleplayerLobby
	{
		get
		{
			if (IsSupportingMultiplayer())
			{
				return LobbyMembers.Count <= 1;
			}
			return true;
		}
	}

	public Queue<INetworkLobby> Invites { get; } = new Queue<INetworkLobby>();

	public uint MaxLobbyMembers { get; protected set; }

	public abstract bool IsSupportingMultiplayer();

	public abstract bool IsSupportingOverlay();

	public abstract void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null);

	public abstract void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null);

	public abstract void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null);

	public abstract void LeaveLobby();

	public abstract void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null);

	public abstract void SetLobbyData(string key, string value, Action<bool> onComplete = null);

	public abstract void GetLobbyData(string key, Action<bool, string> onComplete = null);

	public abstract void ShowInviteOverlay();

	public abstract void UpdateLobbyMembers(Action<bool> onComplete = null);

	public abstract INetworkLobbyMember GetMemberByUserId(string userId);

	public virtual void Update()
	{
	}

	public virtual void Cleanup()
	{
		LeaveLobby();
		IsLobbyOwner = false;
		LobbyOwner = null;
		LocalLobbyMember = null;
		LobbyMembers.Clear();
		CurrentLobby = null;
		LobbyMemberPeakCount = 0;
	}

	public virtual void OnSetAcceptNewConnections(bool accept)
	{
	}

	public byte CreateMemberIndex(INetworkLobbyMember member)
	{
		for (byte b = 1; b < byte.MaxValue; b++)
		{
			if (GetMemberByIndex(b) == null)
			{
				member.Index = b;
				return b;
			}
		}
		Log.Error("No available member index found!", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\lobby\\NetworkLobbyManagerBase.cs", 88);
		return byte.MaxValue;
	}

	public void UpdateMemberIndexes()
	{
		LobbyMembers.Sort(LobbyMemberIndexDescComparer);
	}

	public INetworkLobbyMember GetMemberByIndex(byte index)
	{
		foreach (INetworkLobbyMember lobbyMember in LobbyMembers)
		{
			if (lobbyMember.Index == index)
			{
				return lobbyMember;
			}
		}
		return null;
	}

	public void ProcessMemberJoinedMessage(MemberJoinedNetworkMessage message)
	{
		INetworkLobbyMember memberByUserId = GetMemberByUserId(message.MemberData.UserId);
		if (memberByUserId != null && !object.Equals(memberByUserId, LocalLobbyMember))
		{
			memberByUserId.Index = message.MemberData.Index;
			UpdateMemberIndexes();
		}
	}

	protected void CleanupNetworkComponentsAfterMemberLeave(INetworkLobbyMember member)
	{
		Network.ComponentManager.MigrateNetworkComponentsOfMember(member);
		Network.UpdateManager.ClearJitterBuffer(member.Index);
	}

	public void AddAcceptedInviteToQueue(INetworkLobby lobby)
	{
		Invites.Enqueue(lobby);
		Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinRequested));
	}

	public bool CanCreateOrJoinLobby()
	{
		if (Status != NetworkLobbyManagerStatus.JoiningLobby && Status != NetworkLobbyManagerStatus.CreatingLobby)
		{
			return Status != NetworkLobbyManagerStatus.LeavingLobby;
		}
		return false;
	}
}
