public class OfflineNetworkLobbyMember : INetworkLobbyMember, ISerializationCallbackReceiver
{
	public NetworkConnectionStatus Status { get; set; }

	public byte Index { get; set; } = 1;

	public bool IsServer { get; set; } = true;

	public bool IsLocal { get; } = true;

	public bool HasFullStateReceived { get; set; } = true;

	public double LastReceivedPacketTime { get; set; }

	public double Ping { get; set; }

	public void Serialize(ByteBufferWriter writer)
	{
	}

	public void Deserialize(ByteBufferReader reader)
	{
	}

	public string GetUserId()
	{
		return "Offline";
	}

	public NetworkLobbyMemberData GetNetworkLobbyMemberData()
	{
		return new NetworkLobbyMemberData
		{
			UserId = "Offline",
			Index = Index
		};
	}

	public override string ToString()
	{
		return "OfflineNetworkLobbyMember";
	}
}
