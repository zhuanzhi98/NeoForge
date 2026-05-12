public struct NetworkConnectionHandshakeRequest
{
	public uint Id;

	public INetworkLobbyMember Receiver;

	public NetworkConnectionHandshakeHandler.HandshakeRequestCallback OnComplete;

	public bool IsValid()
	{
		if (Id != 0)
		{
			return OnComplete != null;
		}
		return false;
	}

	public override string ToString()
	{
		return $"Id: {Id}";
	}
}
