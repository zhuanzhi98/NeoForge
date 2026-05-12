using System;

public class OfflineNetworkConnectionManager : NetworkConnectionManagerBase
{
	public override NetworkConnectionBackendType BackendType()
	{
		return NetworkConnectionBackendType.Offline;
	}

	public override void Connect(INetworkLobbyMember member, Action<bool, INetworkLobbyMember> onComplete = null)
	{
		onComplete?.Invoke(arg1: true, member);
	}

	public override void Disconnect(INetworkLobbyMember member, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	protected override void InternalSendData(NetworkMessageSendParams sendParams)
	{
	}
}
