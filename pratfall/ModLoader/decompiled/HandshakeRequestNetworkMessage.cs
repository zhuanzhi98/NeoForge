public struct HandshakeRequestNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public uint RequestId;

	public uint VersionNumber;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.HandshakeRequest;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.GameData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return true;
	}

	public bool SendDirectlyToClient()
	{
		return false;
	}

	public string GetDebugString()
	{
		return $"RequestId: {RequestId}, VersionNumber: {VersionNumber}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WritePackedUInt32(RequestId);
		writer.WritePackedUInt32(VersionNumber);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		RequestId = reader.ReadPackedUInt32();
		VersionNumber = reader.ReadPackedUInt32();
	}
}
