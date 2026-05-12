using System;
using System.Runtime.InteropServices;
using Steamworks;
using Steamworks.Data;

public class SteamConnectionManager : ConnectionManager
{
	public Action<SteamNetworkLobbyMember, Connection, ConnectionInfo> OnConnectionChange;

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public NetworkConnectionStatus ConnectionStatus { get; private set; }

	public SteamNetworkLobbyMember Server { get; set; }

	public void Shutdown()
	{
		Close();
		ConnectionStatus = NetworkConnectionStatus.NotConnected;
		Server = null;
		OnConnectionChange = null;
	}

	public void SendData(ReadOnlyMemory<byte> data, SendType sendType)
	{
		if (SteamClient.IsValid)
		{
			byte[] array = ArrayPool.Rent(data.Length);
			data.Span.CopyTo(array);
			Result result = Connection.SendMessage(array, 0, data.Length, sendType, 0);
			if (result != Result.OK)
			{
				Log.Always($"Send data failed with result: {result}.\nMessage size: {data.Length} (Connection: {Connection.Id})", Log.LogLevel.Warning, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamConnectionManager.cs", 42);
			}
			ArrayPool.Return(array);
		}
	}

	public override void OnConnectionChanged(ConnectionInfo info)
	{
		base.OnConnectionChanged(info);
		Log.Always($"SteamConnectionManager connection changed: {info.Identity.SteamId} ({info.State})", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamConnectionManager.cs", 58);
		if (info.State == ConnectionState.ProblemDetectedLocally)
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueDetected));
		}
		else
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueResolved));
		}
		OnConnectionChange?.Invoke(Server, Connection, info);
	}

	public override void OnConnecting(ConnectionInfo info)
	{
		base.OnConnecting(info);
		ConnectionStatus = NetworkConnectionStatus.Connecting;
	}

	public override void OnConnected(ConnectionInfo info)
	{
		base.OnConnected(info);
		ConnectionStatus = NetworkConnectionStatus.Connected;
	}

	public override void OnDisconnected(ConnectionInfo info)
	{
		base.OnDisconnected(info);
		ConnectionStatus = NetworkConnectionStatus.NotConnected;
	}

	public override void OnMessage(nint data, int size, long messageNum, long recvTime, int channel)
	{
		base.OnMessage(data, size, messageNum, recvTime, channel);
		byte[] array = ArrayPool.Rent(size);
		Marshal.Copy(data, array, 0, size);
		Network.MessageManager.ReceivedMessage(Server, new ReadOnlyMemory<byte>(array, 0, size));
		ArrayPool.Return(array);
	}
}
