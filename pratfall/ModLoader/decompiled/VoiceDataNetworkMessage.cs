using System;

public struct VoiceDataNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public byte SpeakerIndex;

	public NetworkVoiceSourceType VoiceSourceType;

	public ReadOnlyMemory<byte> Data;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.VoiceData;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.VoiceData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return Network.Config.EnableDirectVoiceConnection;
	}

	public bool SendDirectlyToClient()
	{
		return Network.Config.EnableDirectVoiceConnection;
	}

	public string GetDebugString()
	{
		return $"SpeakerIndex: {SpeakerIndex}, VoiceSourceType: {VoiceSourceType}, Data: {Data.Length} bytes";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(SpeakerIndex);
		writer.Write((byte)VoiceSourceType);
		writer.WriteBytesAndSize(Data);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		SpeakerIndex = reader.ReadByte();
		VoiceSourceType = (NetworkVoiceSourceType)reader.ReadByte();
		Data = reader.ReadBytesAndSize();
	}
}
