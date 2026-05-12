public class NetworkStatsManager
{
	public uint TotalOutboundPackets { get; private set; }

	public uint TotalOutboundBytes { get; private set; }

	public RingBuffer<NetworkMessageSizeStat> OutboundPacketStats { get; } = new RingBuffer<NetworkMessageSizeStat>(120);

	public uint TotalInboundPackets { get; private set; }

	public uint TotalInboundBytes { get; private set; }

	public RingBuffer<NetworkMessageSizeStat> InboundPacketStats { get; } = new RingBuffer<NetworkMessageSizeStat>(120);

	public uint TotalRecordedVoiceData { get; private set; }

	public void TrackOutboundPacket(NetworkMessageId messageId, int packetSize, NetworkMessageSendOption sendOption, NetworkTrafficType trafficType)
	{
		if (Network.Config.TrackBandwidth)
		{
			OutboundPacketStats.Add(new NetworkMessageSizeStat
			{
				TrafficType = trafficType,
				Timestamp = Network.UpdateManager.NetworkTime,
				MessageId = messageId,
				PacketSize = packetSize,
				SendOption = sendOption
			});
			TotalOutboundPackets++;
			TotalOutboundBytes += (uint)packetSize;
		}
	}

	public void TrackInboundPacket(NetworkMessageId messageId, int packetSize, NetworkTrafficType trafficType)
	{
		if (Network.Config.TrackBandwidth)
		{
			InboundPacketStats.Add(new NetworkMessageSizeStat
			{
				TrafficType = trafficType,
				Timestamp = Network.UpdateManager.NetworkTime,
				MessageId = messageId,
				PacketSize = packetSize
			});
			TotalInboundPackets++;
			TotalInboundBytes += (uint)packetSize;
		}
	}

	public long GetOutboundBandwidth(NetworkTrafficType trafficType, double ageThreshold = 1.0)
	{
		long num = 0L;
		foreach (NetworkMessageSizeStat outboundPacketStat in OutboundPacketStats)
		{
			if ((trafficType == NetworkTrafficType.Everything || outboundPacketStat.TrafficType == trafficType) && !(Network.UpdateManager.NetworkTime - outboundPacketStat.Timestamp > ageThreshold))
			{
				num += outboundPacketStat.PacketSize;
			}
		}
		return num;
	}

	public long GetInboundBandwidth(NetworkTrafficType trafficType, double ageThreshold = 1.0)
	{
		long num = 0L;
		foreach (NetworkMessageSizeStat inboundPacketStat in InboundPacketStats)
		{
			if ((trafficType == NetworkTrafficType.Everything || inboundPacketStat.TrafficType == trafficType) && !(Network.UpdateManager.NetworkTime - inboundPacketStat.Timestamp > ageThreshold))
			{
				num += inboundPacketStat.PacketSize;
			}
		}
		return num;
	}

	public void TrackRecordedVoiceData(uint size)
	{
		TotalRecordedVoiceData += size;
	}

	public void Cleanup()
	{
		OutboundPacketStats.Clear();
		InboundPacketStats.Clear();
		TotalOutboundPackets = 0u;
		TotalInboundPackets = 0u;
		TotalOutboundBytes = 0u;
		TotalInboundBytes = 0u;
		TotalRecordedVoiceData = 0u;
	}
}
