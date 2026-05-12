#define DEBUG
using System;

public abstract class NetworkConnectionManagerBase
{
	private double _passedPingTime;

	private int _handshakeResponseTryCount;

	private JobHandle _approveJobHandle;

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public bool IsReady { get; private set; }

	public bool CanHost { get; protected set; } = true;

	public int ValidConnectionCount => Network.LobbyManager.LobbyMembers.Count - 1;

	public abstract NetworkConnectionBackendType BackendType();

	public abstract void Connect(INetworkLobbyMember member, Action<bool, INetworkLobbyMember> onComplete = null);

	public abstract void Disconnect(INetworkLobbyMember member, Action<bool> onComplete = null);

	protected abstract void InternalSendData(NetworkMessageSendParams sendParams);

	public virtual void Poll()
	{
	}

	public virtual void Flush()
	{
	}

	public virtual void DisconnectAll()
	{
		for (int num = Network.LobbyManager.LobbyMembers.Count - 1; num >= 0; num--)
		{
			Disconnect(Network.LobbyManager.LobbyMembers[num]);
		}
	}

	public virtual void Cleanup()
	{
		IsReady = false;
		_passedPingTime = 0.0;
		_handshakeResponseTryCount = 0;
		Job.Cancel(ref _approveJobHandle);
		DisconnectAll();
	}

	public void SetReady()
	{
		if (!IsReady)
		{
			IsReady = true;
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.Ready));
		}
	}

	public void SendData(NetworkMessageSendParams sendParams)
	{
		InternalSendData(sendParams);
	}

	protected void ProcessHandshakeResponse(INetworkLobbyMember receiver, NetworkHandshakeResponseType status, HandshakeResponseNetworkMessage response)
	{
		bool flag = CanApproveHandshakeResponse();
		if (status == NetworkHandshakeResponseType.Approved && !flag && _handshakeResponseTryCount < 3)
		{
			_handshakeResponseTryCount++;
			_approveJobHandle = WaitJob.Create(delegate
			{
				ProcessHandshakeResponse(receiver, status, response);
			}, 1.0);
		}
		else if (status == NetworkHandshakeResponseType.Approved && flag)
		{
			_handshakeResponseTryCount = 0;
			receiver.Status = NetworkConnectionStatus.Connected;
			if (!Network.LobbyManager.IsLobbyOwner)
			{
				receiver.Index = response.SenderIndex;
			}
			if (receiver.IsServer)
			{
				Network.LobbyManager.LocalLobbyMember.Index = response.AssignedIndex;
				Network.LobbyManager.UpdateMemberIndexes();
				Network.UpdateManager.SetNetworkTime(response.NetworkTime);
				Network.ConnectionManager.SetReady();
			}
			NetworkFrameUpdateParams updateParams = new NetworkFrameUpdateParams
			{
				SendOption = NetworkMessageSendOption.Reliable,
				SendFullState = true
			};
			Network.UpdateManager.CreateAndSendNetworkFrame(updateParams);
			RequestFullFrameNetworkMessage message = new RequestFullFrameNetworkMessage
			{
				SenderIndex = Network.LobbyManager.LocalLobbyMember.Index
			};
			Network.MessageManager.SendMessageToMember(message);
		}
		else
		{
			receiver.Status = NetworkConnectionStatus.NotConnected;
			NetworkSignalType type = NetworkSignalType.ConnectionFailed;
			if (response.ResponseType == NetworkHandshakeResponseType.RejectedInvalidVersion)
			{
				type = NetworkSignalType.ConnectionRejectedInvalidVersion;
			}
			else if (response.ResponseType == NetworkHandshakeResponseType.RejectedJoinNotAllowed)
			{
				type = NetworkSignalType.ConnectionRejectedJoinNotAllowed;
			}
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
			Network.SignalBus.Publish(NetworkSignal.Create(type));
		}
	}

	private bool CanApproveHandshakeResponse()
	{
		if (Network.LobbyManager.LocalLobbyMember == null)
		{
			Log.Error("Cannot approve handshake response, local lobby member is null", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionManagerBase.cs", 213);
			return false;
		}
		return true;
	}

	public void PingAllPlayer(double delta)
	{
		if (!Network.IsReady || Network.IsShuttingDown || Network.LobbyManager.LocalLobbyMember == null)
		{
			return;
		}
		_passedPingTime += delta;
		if (_passedPingTime < 5.0)
		{
			return;
		}
		PingNetworkMessage message = new PingNetworkMessage
		{
			SenderIndex = Network.LobbyManager.LocalLobbyMember.Index,
			Time = Network.UpdateManager.NetworkTime
		};
		if (Network.LobbyManager.IsLobbyOwner)
		{
			foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
			{
				if (!lobbyMember.IsLocal && lobbyMember.Status == NetworkConnectionStatus.Connected)
				{
					message.TargetIndex = lobbyMember.Index;
					Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Reliable, lobbyMember);
				}
			}
		}
		else
		{
			INetworkLobbyMember lobbyOwner = Network.LobbyManager.LobbyOwner;
			message.TargetIndex = lobbyOwner.Index;
			Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Reliable, lobbyOwner);
		}
		_passedPingTime = 0.0;
	}

	public void ProcessPingMessage(PingNetworkMessage message, INetworkLobbyMember sender)
	{
		if (Network.LobbyManager.LocalLobbyMember != null)
		{
			if (message.SenderIndex == Network.LobbyManager.LocalLobbyMember.Index)
			{
				sender.Ping = (Network.UpdateManager.NetworkTime - message.Time) * 1000.0;
			}
			else
			{
				Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Reliable, sender);
			}
		}
	}

	public void ProcessKickMemberMessage(KickMemberNetworkMessage message)
	{
		Network.Instance.Shutdown(NetworkShutdownReason.Kicked);
	}

	public void KickPlayer(INetworkLobbyMember member, NetworkMemberKickReason reason = NetworkMemberKickReason.Unknown)
	{
		KickMemberNetworkMessage message = new KickMemberNetworkMessage
		{
			Reason = reason
		};
		Network.MessageManager.SendMessageToMemberIndex(message, NetworkMessageSendOption.Reliable, member.Index);
	}
}
