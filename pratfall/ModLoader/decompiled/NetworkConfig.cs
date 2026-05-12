public class NetworkConfig
{
	public ulong NetworkIdBlockTimeInMs { get; init; } = 15000uL;

	public double NetworkIdBlockCheckInterval { get; init; } = 5.0;

	public bool UseHashForSceneNetworkId { get; init; } = true;

	public uint MaxLobbyMembers { get; init; }

	public bool EnableRoomCodes { get; init; }

	public bool EnableFrameSessionId { get; init; }

	public bool EnablePrefabPooling { get; init; } = true;

	public ulong MaxNetVarCacheAgeInMs { get; init; } = 10000uL;

	public bool RemoveOutdatedNetVarsFromCache { get; init; } = true;

	public bool TrackBandwidth { get; init; } = true;

	public bool EnableVoiceChat { get; init; } = true;

	public bool EnableDirectVoiceConnection { get; init; }

	public NetworkVoiceSourceType VoiceSourceType { get; init; }
}
