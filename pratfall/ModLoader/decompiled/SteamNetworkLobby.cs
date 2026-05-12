using Steamworks.Data;

public class SteamNetworkLobby : INetworkLobby
{
	public string RoomCode { get; set; }

	public Lobby Lobby { get; set; }

	public string GetLobbyOwnerName()
	{
		return Lobby.Owner.Name;
	}

	public override string ToString()
	{
		return $"SteamNetworkLobby: {Lobby.Id} - Room Code: {RoomCode}";
	}
}
