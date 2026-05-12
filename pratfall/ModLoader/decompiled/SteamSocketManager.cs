using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Steamworks;
using Steamworks.Data;

public class SteamSocketManager : SocketManager
{
	public Action<Connection, ConnectionInfo> OnConnectionChange;

	private readonly Dictionary<ulong, Connection> _connections = new Dictionary<ulong, Connection>();

	private SteamNetworkLobbyManager _steamLobbyManager;

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public void Shutdown()
	{
		DisconnectAll();
		Close();
		_connections.Clear();
		_steamLobbyManager = null;
		OnConnectionChange = null;
	}

	public void DisconnectAll(NetworkDisconnectReason reason = NetworkDisconnectReason.Unknown)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		foreach (Connection item in Connected)
		{
			item.Close(linger: false, (int)reason);
		}
		_connections.Clear();
	}

	public void SendData(SteamId userId, ReadOnlyMemory<byte> data, SendType sendType)
	{
		if (SteamClient.IsValid && _connections.TryGetValue(userId.Value, out var value))
		{
			byte[] array = ArrayPool.Rent(data.Length);
			data.Span.CopyTo(array);
			Result result = value.SendMessage(array, 0, data.Length, sendType, 0);
			if (result != Result.OK)
			{
				Log.Always($"Send data failed with result: {result}.\nMessage size: {data.Length} (Connection: {value.Id})", Log.LogLevel.Warning, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamSocketManager.cs", 62);
			}
			ArrayPool.Return(array);
		}
	}

	public override void OnConnectionChanged(Connection connection, ConnectionInfo info)
	{
		base.OnConnectionChanged(connection, info);
		Log.Always($"SteamSocketManager connection changed: {info.Identity.SteamId} ({info.State})", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamSocketManager.cs", 78);
		if (info.State == ConnectionState.ProblemDetectedLocally)
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueDetected));
		}
		else
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueResolved));
		}
		OnConnectionChange?.Invoke(connection, info);
	}

	public override void OnConnecting(Connection connection, ConnectionInfo info)
	{
		base.OnConnecting(connection, info);
		connection.Accept();
	}

	public override void OnConnected(Connection connection, ConnectionInfo info)
	{
		base.OnConnected(connection, info);
		_connections[info.Identity.SteamId.Value] = connection;
	}

	public override void OnDisconnected(Connection connection, ConnectionInfo info)
	{
		base.OnDisconnected(connection, info);
		_connections.Remove(info.Identity.SteamId.Value);
	}

	public override void OnMessage(Connection connection, NetIdentity identity, nint data, int size, long messageNum, long recvTime, int channel)
	{
		base.OnMessage(connection, identity, data, size, messageNum, recvTime, channel);
		byte[] array = ArrayPool.Rent(size);
		Marshal.Copy(data, array, 0, size);
		Network.MessageManager.ReceivedMessage(GetSender(identity), new ReadOnlyMemory<byte>(array, 0, size));
		ArrayPool.Return(array);
	}

	private SteamNetworkLobbyMember GetSender(NetIdentity identity)
	{
		if (_steamLobbyManager == null)
		{
			_steamLobbyManager = (SteamNetworkLobbyManager)Network.LobbyManager;
		}
		return _steamLobbyManager.GetMember(identity.SteamId);
	}
}
