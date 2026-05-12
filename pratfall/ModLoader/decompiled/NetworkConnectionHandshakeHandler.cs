#define DEBUG
using System.Collections.Generic;
using Godot;

public class NetworkConnectionHandshakeHandler
{
	public delegate void HandshakeRequestCallback(INetworkLobbyMember receiver, NetworkHandshakeResponseType status, HandshakeResponseNetworkMessage message);

	private readonly Dictionary<uint, NetworkConnectionHandshakeRequest> _handshakeRequests = new Dictionary<uint, NetworkConnectionHandshakeRequest>();

	public void Cleanup()
	{
		_handshakeRequests.Clear();
	}

	public void RequestHandshake(INetworkLobbyMember receiver, HandshakeRequestCallback onComplete)
	{
		NetworkConnectionHandshakeRequest networkConnectionHandshakeRequest = CreateRequest(receiver, onComplete);
		HandshakeRequestNetworkMessage message = new HandshakeRequestNetworkMessage
		{
			RequestId = networkConnectionHandshakeRequest.Id,
			VersionNumber = Game.Version.GetVersionNumber()
		};
		Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Reliable, receiver);
	}

	public void AnswerHandshake(uint requestId, INetworkLobbyMember sender, NetworkHandshakeResponseType responseType)
	{
		if (responseType == NetworkHandshakeResponseType.Approved)
		{
			sender.Index = Network.LobbyManager.CreateMemberIndex(sender);
		}
		HandshakeResponseNetworkMessage message = new HandshakeResponseNetworkMessage
		{
			RequestId = requestId,
			ResponseType = responseType,
			SenderIndex = Network.LobbyManager.LocalLobbyMember.Index,
			AssignedIndex = sender.Index,
			NetworkTime = Network.UpdateManager.NetworkTime
		};
		message.Members.Clear();
		foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
		{
			NetworkLobbyMemberData networkLobbyMemberData = lobbyMember.GetNetworkLobbyMemberData();
			message.Members.Add(networkLobbyMemberData);
		}
		Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Reliable, sender);
		if (responseType == NetworkHandshakeResponseType.Approved)
		{
			MemberJoinedNetworkMessage message2 = new MemberJoinedNetworkMessage
			{
				MemberData = sender.GetNetworkLobbyMemberData()
			};
			Network.MessageManager.SendMessageToMember(message2);
		}
	}

	public void ProcessHandshakeRequestNetworkMessage(HandshakeRequestNetworkMessage message, INetworkLobbyMember sender)
	{
		sender.Status = NetworkConnectionStatus.Connected;
		NetworkHandshakeResponseType responseType = NetworkHandshakeResponseType.Approved;
		if (message.VersionNumber != Game.Version.GetVersionNumber())
		{
			responseType = NetworkHandshakeResponseType.RejectedInvalidVersion;
		}
		if (!Network.AcceptNewConnections)
		{
			responseType = NetworkHandshakeResponseType.RejectedJoinNotAllowed;
		}
		AnswerHandshake(message.RequestId, sender, responseType);
	}

	public void ProcessHandshakeResponseNetworkMessage(HandshakeResponseNetworkMessage message, INetworkLobbyMember sender)
	{
		NetworkConnectionHandshakeRequest request = GetRequest(message.RequestId);
		if (request.IsValid())
		{
			foreach (NetworkLobbyMemberData member in message.Members)
			{
				INetworkLobbyMember memberByUserId = Network.LobbyManager.GetMemberByUserId(member.UserId);
				if (memberByUserId != null)
				{
					memberByUserId.Index = member.Index;
				}
			}
			Network.LobbyManager.UpdateMemberIndexes();
			message.Members.Clear();
			CompleteRequest(request.Id);
			request.OnComplete(request.Receiver, message.ResponseType, message);
		}
		else
		{
			Log.Error($"Handshake request is invalid:\n{message.GetDebugString()} sender: {sender}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionHandshakeHandler.cs", 137);
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
		}
	}

	private NetworkConnectionHandshakeRequest CreateRequest(INetworkLobbyMember receiver, HandshakeRequestCallback onComplete)
	{
		NetworkConnectionHandshakeRequest networkConnectionHandshakeRequest = new NetworkConnectionHandshakeRequest
		{
			Id = GD.Randi(),
			Receiver = receiver,
			OnComplete = onComplete
		};
		_handshakeRequests.Add(networkConnectionHandshakeRequest.Id, networkConnectionHandshakeRequest);
		return networkConnectionHandshakeRequest;
	}

	private NetworkConnectionHandshakeRequest GetRequest(uint requestId)
	{
		_handshakeRequests.TryGetValue(requestId, out var value);
		return value;
	}

	private void CompleteRequest(uint requestId)
	{
		_handshakeRequests.Remove(requestId);
	}
}
