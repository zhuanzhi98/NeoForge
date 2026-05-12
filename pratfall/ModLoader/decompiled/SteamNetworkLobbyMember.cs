using Steamworks;

public class SteamNetworkLobbyMember : INetworkLobbyMember, ISerializationCallbackReceiver
{
	private string _cachedUserId;

	public SteamId UserId { get; set; }

	public SteamConnectionManager Connection { get; set; }

	public NetworkConnectionStatus Status { get; set; }

	public byte Index { get; set; }

	public bool IsServer { get; set; }

	public bool IsLocal { get; set; }

	public double LastReceivedPacketTime { get; set; }

	public double Ping { get; set; }

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(UserId.Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		UserId = reader.ReadUInt64();
	}

	public string GetUserId()
	{
		if (string.IsNullOrEmpty(_cachedUserId))
		{
			_cachedUserId = UserId.ToString();
		}
		return _cachedUserId;
	}

	public NetworkLobbyMemberData GetNetworkLobbyMemberData()
	{
		return new NetworkLobbyMemberData
		{
			UserId = GetUserId(),
			Index = Index
		};
	}

	public override string ToString()
	{
		return $"SteamNetworkLobbyMember: {UserId}";
	}

	public override bool Equals(object obj)
	{
		if (this == obj)
		{
			return true;
		}
		if (obj == null || obj.GetType() != GetType())
		{
			return false;
		}
		SteamNetworkLobbyMember steamNetworkLobbyMember = (SteamNetworkLobbyMember)obj;
		return (ulong)UserId == (ulong)steamNetworkLobbyMember.UserId;
	}

	public override int GetHashCode()
	{
		return UserId.Value.GetHashCode();
	}

	public static bool operator ==(SteamNetworkLobbyMember left, SteamNetworkLobbyMember right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(SteamNetworkLobbyMember left, SteamNetworkLobbyMember right)
	{
		return !object.Equals(left, right);
	}
}
