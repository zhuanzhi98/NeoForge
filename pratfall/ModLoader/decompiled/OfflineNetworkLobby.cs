public class OfflineNetworkLobby : INetworkLobby
{
	public string RoomCode { get; set; } = string.Empty;

	public string GetLobbyOwnerName()
	{
		return string.Empty;
	}
}
