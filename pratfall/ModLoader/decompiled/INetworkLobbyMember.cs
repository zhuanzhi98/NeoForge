public interface INetworkLobbyMember : ISerializationCallbackReceiver
{
	NetworkConnectionStatus Status { get; set; }

	byte Index { get; set; }

	bool IsServer { get; set; }

	bool IsLocal { get; }

	double LastReceivedPacketTime { get; set; }

	double Ping { get; set; }

	string GetUserId();

	NetworkLobbyMemberData GetNetworkLobbyMemberData();

	double GetTimeSinceLastReceivedPacket()
	{
		if (IsLocal)
		{
			return 0.0;
		}
		return Network.UpdateManager.NetworkTime - LastReceivedPacketTime;
	}

	string GetDebugString()
	{
		if (!IsLocal)
		{
			if (Status != NetworkConnectionStatus.Connected)
			{
				return $"Id: {GetUserId()}, Status: {Status}, Index: {Index}, IsServer: {IsServer}";
			}
			return $"Id: {GetUserId()}, Status: {Status}, Index: {Index}, IsServer: {IsServer}, LastReceivedPacketTime: {LastReceivedPacketTime:F2}, Ping: {Ping:F0} ms";
		}
		return $"Id: {GetUserId()}, Status: {Status}, Index: {Index}, IsServer: {IsServer}";
	}
}
