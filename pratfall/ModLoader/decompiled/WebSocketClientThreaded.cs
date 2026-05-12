using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public sealed class WebSocketClientThreaded
{
	private Thread _thread;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly ConcurrentQueue<string> _outgoing = new ConcurrentQueue<string>();

	private readonly ConcurrentQueue<string> _incoming = new ConcurrentQueue<string>();

	public Action<WebSocketClientThreaded> OnConnected;

	public Action<WebSocketClientThreaded, string> OnReceived;

	public bool IsConnected => _thread?.IsAlive ?? false;

	public void Start(string uri)
	{
		_thread = new Thread((ThreadStart)delegate
		{
			RunAsync(uri, _cts.Token).GetAwaiter().GetResult();
		});
		_thread.IsBackground = true;
		_thread.Start();
	}

	public void Stop()
	{
		_cts.Cancel();
		_thread?.Join();
	}

	public void Send(string message)
	{
		_outgoing.Enqueue(message);
	}

	public void Update()
	{
		string result;
		while (_incoming.TryDequeue(out result))
		{
			OnReceived?.Invoke(this, result);
		}
	}

	private async Task RunAsync(string uri, CancellationToken token)
	{
		using ClientWebSocket ws = new ClientWebSocket();
		ws.Options.SetRequestHeader("User-Agent", "CrowdControlNet/1.0 (WebSocket)");
		try
		{
			await ws.ConnectAsync(new Uri(uri), token);
		}
		catch (WebSocketException value)
		{
			Console.WriteLine(value);
			return;
		}
		OnConnected?.Invoke(this);
		Task receiveTask = ReceiveLoop(ws, token);
		while (!token.IsCancellationRequested && ws.State == WebSocketState.Open)
		{
			string result;
			while (_outgoing.TryDequeue(out result))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(result);
				try
				{
					await ws.SendAsync(bytes, WebSocketMessageType.Text, endOfMessage: true, token);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch (WebSocketException)
				{
					break;
				}
			}
			try
			{
				await Task.Delay(1, token);
			}
			catch (Exception)
			{
			}
		}
		try
		{
			await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Shutdown", CancellationToken.None);
		}
		catch (Exception)
		{
		}
		await receiveTask;
	}

	private async Task ReceiveLoop(ClientWebSocket ws, CancellationToken token)
	{
		byte[] buffer = new byte[4096];
		while (!token.IsCancellationRequested && ws.State == WebSocketState.Open)
		{
			WebSocketReceiveResult webSocketReceiveResult;
			try
			{
				webSocketReceiveResult = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), token);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (WebSocketException)
			{
				break;
			}
			if (webSocketReceiveResult.MessageType != WebSocketMessageType.Close)
			{
				string item = Encoding.UTF8.GetString(buffer, 0, webSocketReceiveResult.Count);
				_incoming.Enqueue(item);
				continue;
			}
			break;
		}
	}
}
