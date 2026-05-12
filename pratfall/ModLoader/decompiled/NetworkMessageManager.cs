#define DEBUG
using System;

public class NetworkMessageManager
{
	private readonly ByteBufferWriter _writer = new ByteBufferWriter(10240);

	private readonly ByteBufferReader _reader = new ByteBufferReader(10240);

	public void SendMessageToMemberIndex<T>(T message, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, byte memberIndex = byte.MaxValue) where T : struct, INetworkMessage
	{
		if (CanSendMessage())
		{
			if (memberIndex == byte.MaxValue)
			{
				SendMessageToMember(message, sendOption);
				return;
			}
			INetworkLobbyMember memberByIndex = Network.LobbyManager.GetMemberByIndex(memberIndex);
			SendMessageToMember(message, sendOption, memberByIndex);
		}
	}

	public void SendMessageToMember<T>(T message, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, INetworkLobbyMember receiver = null) where T : struct, INetworkMessage
	{
		if (CanSendMessage())
		{
			_writer.SeekZero();
			NetworkMessageId messageId = message.GetMessageId();
			NetworkMessageHeader header = new NetworkMessageHeader
			{
				MessageId = messageId,
				ReceiverIndex = GetMessageReceiverIndex(receiver),
				SenderIndex = Network.LobbyManager.LocalLobbyMember.Index,
				SendOption = sendOption
			};
			header.Serialize(_writer);
			message.Serialize(_writer);
			ReadOnlyMemory<byte> data = _writer.Buffer.ToMemory();
			if (!Network.LobbyManager.IsLobbyOwner && !message.SendDirectlyToClient())
			{
				receiver = Network.LobbyManager.LobbyOwner;
			}
			Network.ConnectionManager.SendData(new NetworkMessageSendParams
			{
				Data = data,
				SendOption = sendOption,
				Receiver = receiver,
				AllowSendToNotConnectedConnections = message.AllowSendToNotConnectedConnections()
			});
			TrackOutgoingMessage(message, header, data.Length);
		}
	}

	public void ReceivedMessage(INetworkLobbyMember sender, ReadOnlyMemory<byte> data)
	{
		if (sender == null)
		{
			return;
		}
		sender.LastReceivedPacketTime = Network.UpdateManager.NetworkTime;
		_reader.CopyFrom(data);
		NetworkMessageHeader header = default(NetworkMessageHeader);
		header.Deserialize(_reader);
		if (Network.LobbyManager.IsLobbyOwner)
		{
			if (header.ReceiverIndex == byte.MaxValue)
			{
				foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
				{
					if (!lobbyMember.IsLocal && lobbyMember.Status == NetworkConnectionStatus.Connected && !object.Equals(lobbyMember, sender))
					{
						Network.ConnectionManager.SendData(new NetworkMessageSendParams
						{
							Data = data,
							SendOption = header.SendOption,
							Receiver = lobbyMember
						});
					}
				}
			}
			else if (header.ReceiverIndex != Network.LobbyManager.LocalLobbyMember.Index && header.ReceiverIndex != 0)
			{
				INetworkLobbyMember memberByIndex = Network.LobbyManager.GetMemberByIndex(header.ReceiverIndex);
				Network.ConnectionManager.SendData(new NetworkMessageSendParams
				{
					Data = data,
					SendOption = header.SendOption,
					Receiver = memberByIndex
				});
				return;
			}
		}
		else if (header.SenderIndex != byte.MaxValue)
		{
			sender = Network.LobbyManager.GetMemberByIndex(header.SenderIndex);
		}
		NetworkMessageId messageId = header.MessageId;
		switch (messageId)
		{
		case NetworkMessageId.FullFrame:
		case NetworkMessageId.ReliableFrame:
		case NetworkMessageId.UnreliableFrame:
		{
			FrameNetworkMessage message11 = new FrameNetworkMessage
			{
				MessageId = messageId
			};
			message11.Deserialize(_reader);
			Network.UpdateManager.ProcessNetworkFrameMessage(message11, sender);
			TrackIncomingMessage(message11, header, data.Length);
			break;
		}
		case NetworkMessageId.FullFrameCompressed:
		case NetworkMessageId.ReliableFrameCompressed:
		case NetworkMessageId.UnreliableFrameCompressed:
		{
			FrameCompressedNetworkMessage message10 = new FrameCompressedNetworkMessage
			{
				MessageId = messageId
			};
			message10.Deserialize(_reader);
			Network.UpdateManager.ProcessNetworkFrameMessage(message10, sender);
			TrackIncomingMessage(message10, header, data.Length);
			break;
		}
		case NetworkMessageId.HandshakeRequest:
		{
			HandshakeRequestNetworkMessage message9 = default(HandshakeRequestNetworkMessage);
			message9.Deserialize(_reader);
			Network.HandshakeHandler.ProcessHandshakeRequestNetworkMessage(message9, sender);
			TrackIncomingMessage(message9, header, data.Length);
			break;
		}
		case NetworkMessageId.HandshakeResponse:
		{
			HandshakeResponseNetworkMessage message8 = default(HandshakeResponseNetworkMessage);
			message8.Deserialize(_reader);
			Network.HandshakeHandler.ProcessHandshakeResponseNetworkMessage(message8, sender);
			TrackIncomingMessage(message8, header, data.Length);
			break;
		}
		case NetworkMessageId.Ping:
		{
			PingNetworkMessage message7 = default(PingNetworkMessage);
			message7.Deserialize(_reader);
			Network.ConnectionManager.ProcessPingMessage(message7, sender);
			TrackIncomingMessage(message7, header, data.Length);
			break;
		}
		case NetworkMessageId.MemberJoined:
		{
			MemberJoinedNetworkMessage message6 = default(MemberJoinedNetworkMessage);
			message6.Deserialize(_reader);
			Network.LobbyManager.ProcessMemberJoinedMessage(message6);
			TrackIncomingMessage(message6, header, data.Length);
			break;
		}
		case NetworkMessageId.KickMember:
		{
			KickMemberNetworkMessage message5 = default(KickMemberNetworkMessage);
			message5.Deserialize(_reader);
			Network.ConnectionManager.ProcessKickMemberMessage(message5);
			TrackIncomingMessage(message5, header, data.Length);
			break;
		}
		case NetworkMessageId.ChangeAuthority:
		{
			ChangeAuthorityNetworkMessage message4 = default(ChangeAuthorityNetworkMessage);
			message4.Deserialize(_reader);
			Network.ComponentManager.ProcessChangeAuthorityMessage(message4, sender);
			TrackIncomingMessage(message4, header, data.Length);
			break;
		}
		case NetworkMessageId.ChangeAuthorityResponse:
		{
			ChangeAuthorityResponseNetworkMessage message3 = default(ChangeAuthorityResponseNetworkMessage);
			message3.Deserialize(_reader);
			Network.ComponentManager.ProcessChangeAuthorityResponseMessage(message3, sender);
			TrackIncomingMessage(message3, header, data.Length);
			break;
		}
		case NetworkMessageId.RequestFullFrame:
		{
			RequestFullFrameNetworkMessage message2 = default(RequestFullFrameNetworkMessage);
			message2.Deserialize(_reader);
			Network.UpdateManager.ProcessFullFrameRequestMessage(message2, sender);
			TrackIncomingMessage(message2, header, data.Length);
			break;
		}
		case NetworkMessageId.VoiceData:
		{
			VoiceDataNetworkMessage message = default(VoiceDataNetworkMessage);
			message.Deserialize(_reader);
			Network.VoiceManager.ProcessVoiceDataMessage(message);
			TrackIncomingMessage(message, header, data.Length);
			break;
		}
		default:
			Log.Error($"Received invalid message:\nId: {messageId}, data size: {data.Length} from {sender}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\messaging\\NetworkMessageManager.cs", 236);
			break;
		}
	}

	private static bool CanSendMessage()
	{
		if (!Network.IsReady || Network.IsShuttingDown || Network.LobbyManager == null || Network.LobbyManager.LocalLobbyMember == null)
		{
			return false;
		}
		return true;
	}

	private static byte GetMessageReceiverIndex(INetworkLobbyMember receiver)
	{
		return receiver?.Index ?? byte.MaxValue;
	}

	private static void TrackOutgoingMessage<T>(T message, NetworkMessageHeader header, int dataSize) where T : struct, INetworkMessage
	{
		Network.StatsManager.TrackOutboundPacket(message.GetMessageId(), dataSize, header.SendOption, message.GetTrafficType());
	}

	private static void TrackIncomingMessage<T>(T message, NetworkMessageHeader header, int dataSize) where T : struct, INetworkMessage
	{
		Network.StatsManager.TrackInboundPacket(message.GetMessageId(), dataSize, message.GetTrafficType());
	}
}
