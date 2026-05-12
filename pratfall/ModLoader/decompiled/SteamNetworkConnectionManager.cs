#define DEBUG
using System;
using System.Collections.Generic;
using Steamworks;
using Steamworks.Data;

public class SteamNetworkConnectionManager : NetworkConnectionManagerBase
{
	private readonly List<SteamConnectionManager> _connections = new List<SteamConnectionManager>(8);

	private SteamSocketManager _socketManager;

	private readonly List<JobHandle> _activeJobs = new List<JobHandle>();

	public override NetworkConnectionBackendType BackendType()
	{
		return NetworkConnectionBackendType.Steam;
	}

	public SteamNetworkConnectionManager()
	{
		SetupDebugging();
		StartServer();
	}

	~SteamNetworkConnectionManager()
	{
		Cleanup();
		StopServer();
	}

	public override void Cleanup()
	{
		base.Cleanup();
		if (!SteamClient.IsValid)
		{
			return;
		}
		Flush();
		foreach (SteamConnectionManager connection in _connections)
		{
			try
			{
				connection?.Shutdown();
			}
			catch
			{
			}
		}
		_connections.Clear();
		foreach (JobHandle activeJob in _activeJobs)
		{
			JobHandle handle = activeJob;
			Job.Cancel(ref handle);
		}
		_activeJobs.Clear();
	}

	public override void Poll()
	{
		base.Poll();
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			_socketManager?.Receive();
		}
		catch
		{
		}
		for (int num = _connections.Count - 1; num >= 0; num--)
		{
			try
			{
				SteamConnectionManager steamConnectionManager = _connections[num];
				if (steamConnectionManager != null && steamConnectionManager.Connected)
				{
					steamConnectionManager.Receive();
				}
			}
			catch
			{
			}
		}
	}

	public override void Flush()
	{
		base.Flush();
		if (!SteamClient.IsValid)
		{
			return;
		}
		for (int num = _connections.Count - 1; num >= 0; num--)
		{
			try
			{
				SteamConnectionManager steamConnectionManager = _connections[num];
				if (steamConnectionManager != null && steamConnectionManager.Connected)
				{
					steamConnectionManager.Connection.Flush();
				}
			}
			catch
			{
			}
		}
	}

	private void StartServer()
	{
		if (!SteamClient.IsValid || _socketManager != null)
		{
			return;
		}
		try
		{
			_socketManager = SteamNetworkingSockets.CreateRelaySocket<SteamSocketManager>();
			base.CanHost = true;
		}
		catch
		{
			base.CanHost = false;
			Log.Error("Failed to start socket server", "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkConnectionManager.cs", 145);
		}
	}

	private void StopServer()
	{
		if (SteamClient.IsValid && _socketManager != null)
		{
			_socketManager.Shutdown();
			_socketManager = null;
			base.CanHost = false;
		}
	}

	public override void Connect(INetworkLobbyMember member, Action<bool, INetworkLobbyMember> onComplete = null)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		SteamNetworkLobbyMember steamMember = member as SteamNetworkLobbyMember;
		if ((object)steamMember == null || (ulong)steamMember.UserId == (ulong)Steam.UserId || (ulong)steamMember.UserId == 0L)
		{
			return;
		}
		if (steamMember.Connection == null)
		{
			SteamId userId = steamMember.UserId;
			steamMember.Connection = SteamNetworkingSockets.ConnectRelay<SteamConnectionManager>(userId);
			steamMember.Connection.Server = steamMember;
			SteamConnectionManager connection = steamMember.Connection;
			connection.OnConnectionChange = (Action<SteamNetworkLobbyMember, Connection, ConnectionInfo>)Delegate.Combine(connection.OnConnectionChange, (Action<SteamNetworkLobbyMember, Connection, ConnectionInfo>)delegate(SteamNetworkLobbyMember lobbyMember, Connection connection2, ConnectionInfo connectionInfo)
			{
				if (connectionInfo.State == ConnectionState.Connected)
				{
					lobbyMember.Status = NetworkConnectionStatus.Connected;
				}
				else if (connectionInfo.State == ConnectionState.Connecting || connectionInfo.State == ConnectionState.FindingRoute)
				{
					lobbyMember.Status = NetworkConnectionStatus.Connecting;
				}
				else if (connectionInfo.State == ConnectionState.ClosedByPeer || connectionInfo.State == ConnectionState.ProblemDetectedLocally)
				{
					lobbyMember.Status = NetworkConnectionStatus.NotConnected;
				}
			});
			_activeJobs.Add(Job.Create(delegate(JobHandle job, double _)
			{
				if (steamMember.Connection.Connected)
				{
					_activeJobs.Remove(job);
					Job.Complete(ref job);
					_connections.Add(steamMember.Connection);
					onComplete?.Invoke(arg1: true, steamMember);
					if (object.Equals(Network.LobbyManager.LobbyOwner, member))
					{
						Network.HandshakeHandler.RequestHandshake(member, base.ProcessHandshakeResponse);
					}
				}
			}));
		}
		else
		{
			onComplete?.Invoke(arg1: false, steamMember);
		}
	}

	public override void Disconnect(INetworkLobbyMember member, Action<bool> onComplete = null)
	{
		if (!SteamClient.IsValid || !(member is SteamNetworkLobbyMember steamNetworkLobbyMember) || (ulong)steamNetworkLobbyMember.UserId == (ulong)Steam.UserId || (ulong)steamNetworkLobbyMember.UserId == 0L)
		{
			return;
		}
		if (steamNetworkLobbyMember.Connection != null)
		{
			_connections.Remove(steamNetworkLobbyMember.Connection);
			try
			{
				steamNetworkLobbyMember.Connection.Shutdown();
				steamNetworkLobbyMember.Connection = null;
			}
			catch
			{
			}
			onComplete?.Invoke(obj: true);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	protected override void InternalSendData(NetworkMessageSendParams sendParams)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		SendType sendType = GetSendType(sendParams.SendOption);
		if (sendParams.Receiver == null)
		{
			foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
			{
				if ((lobbyMember.Status == NetworkConnectionStatus.Connected || sendParams.AllowSendToNotConnectedConnections) && !lobbyMember.IsLocal && lobbyMember is SteamNetworkLobbyMember steamNetworkLobbyMember)
				{
					try
					{
						if (Network.LobbyManager.IsLobbyOwner)
						{
							_socketManager?.SendData(steamNetworkLobbyMember.UserId, sendParams.Data, sendType);
						}
						else
						{
							steamNetworkLobbyMember.Connection.SendData(sendParams.Data, sendType);
						}
					}
					catch
					{
					}
				}
			}
			return;
		}
		if ((sendParams.Receiver.Status != NetworkConnectionStatus.Connected && !sendParams.AllowSendToNotConnectedConnections) || sendParams.Receiver.IsLocal || !(sendParams.Receiver is SteamNetworkLobbyMember steamNetworkLobbyMember2))
		{
			return;
		}
		try
		{
			if (Network.LobbyManager.IsLobbyOwner)
			{
				_socketManager?.SendData(steamNetworkLobbyMember2.UserId, sendParams.Data, sendType);
			}
			else
			{
				steamNetworkLobbyMember2.Connection.SendData(sendParams.Data, sendType);
			}
		}
		catch
		{
		}
	}

	private static void SetupDebugging()
	{
		if (Network.DebugLevel > 0 && Network.DebugLevel <= 8)
		{
			SteamNetworkingUtils.DebugLevel = (NetDebugOutput)Network.DebugLevel;
			Log.Always($"Set Steam Networking debug level: {SteamNetworkingUtils.DebugLevel}", Log.LogLevel.Info, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkConnectionManager.cs", 339);
			SteamNetworkingUtils.OnDebugOutput += delegate(NetDebugOutput nType, string str)
			{
				Log.Always($"{nType}: {str}", GetLogLevel(nType), "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkConnectionManager.cs", 344);
			};
		}
	}

	private static Log.LogLevel GetLogLevel(NetDebugOutput output)
	{
		switch (output)
		{
		case NetDebugOutput.Bug:
		case NetDebugOutput.Error:
			return Log.LogLevel.Error;
		case NetDebugOutput.Important:
		case NetDebugOutput.Warning:
			return Log.LogLevel.Warning;
		default:
			return Log.LogLevel.Info;
		}
	}

	private static SendType GetSendType(NetworkMessageSendOption sendOption)
	{
		if (sendOption != NetworkMessageSendOption.Reliable)
		{
			return SendType.Unreliable;
		}
		return SendType.Reliable;
	}

	public static NetworkConnectionStatus ConvertConnectionStateToStatus(ConnectionState state)
	{
		return state switch
		{
			ConnectionState.Connected => NetworkConnectionStatus.Connected, 
			ConnectionState.Connecting => NetworkConnectionStatus.Connecting, 
			_ => NetworkConnectionStatus.NotConnected, 
		};
	}
}
