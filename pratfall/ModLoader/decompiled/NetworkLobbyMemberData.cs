public struct NetworkLobbyMemberData : ISerializationCallbackReceiver
{
	public string UserId;

	public byte Index;

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(UserId);
		writer.Write(Index);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		UserId = reader.ReadString();
		Index = reader.ReadByte();
	}

	public override string ToString()
	{
		return $"UserId: {UserId}, Index: {Index}";
	}
}
