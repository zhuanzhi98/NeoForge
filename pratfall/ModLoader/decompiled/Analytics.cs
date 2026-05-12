using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Godot;

public static class Analytics
{
	private static AnalyticsConfig _config;

	private static AnalyticsHeartbeat _heartbeat;

	private static AnalyticsSaveData _userData;

	private static Guid _sessionId;

	private static string _currentRegion;

	private static int _trackedEvents;

	private static readonly ConcurrentQueue<AnalyticsEvent> EventQueue = new ConcurrentQueue<AnalyticsEvent>();

	private static CancellationTokenSource _flushToken;

	private static readonly List<AnalyticsEvent> AnalyticsEvents = new List<AnalyticsEvent>(32);

	private static readonly SemaphoreSlim FlushLock = new SemaphoreSlim(1, 1);

	private static CancellationTokenSource _heartbeatCts;

	private static readonly System.Net.Http.HttpClient HttpClient = new System.Net.Http.HttpClient();

	private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		DefaultIgnoreCondition = JsonIgnoreCondition.Never
	};

	public static bool IsEnabled { get; private set; }

	public static string UserId => _userData?.UserId;

	public static int SentEventsCount => _trackedEvents;

	public static int EventsInQueue => EventQueue.Count + AnalyticsEvents.Count;

	public static void Setup(AnalyticsConfig config)
	{
		_config = config;
		HttpClient.DefaultRequestHeaders.Add("X-API-Key", config.ApiKey);
	}

	public static void SetEnabled(bool enabled)
	{
		IsEnabled = enabled && BuildHelper.IsValid();
		if (IsEnabled)
		{
			Initialize();
			StartFlushLoop();
			StartHeartbeat();
			LoadEventsFromFile();
		}
		else
		{
			StopFlushLoop();
			StopHeartbeat();
		}
	}

	private static void Initialize()
	{
		if (_userData == null)
		{
			_userData = LoadSaveData();
			_heartbeat = new AnalyticsHeartbeat
			{
				UserId = _userData?.UserId,
				ProjectName = Game.Config.GameName,
				Region = GetRegion()
			};
			Log.Always("Analytics initialized for user: " + _userData?.UserId, Log.LogLevel.Info, "[color=cyan]Analytics[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\analytics\\Analytics.cs", 84);
		}
	}

	public static async Task Shutdown()
	{
		if (!IsEnabled)
		{
			return;
		}
		StopFlushLoop();
		StopHeartbeat();
		await FlushEventsAsync();
		await FlushLock.WaitAsync();
		try
		{
			WriteEventsToFile();
		}
		finally
		{
			FlushLock.Release();
		}
	}

	public static void Track(string eventType, bool forceFlush = false)
	{
		if (IsEnabled)
		{
			AnalyticsEvent analyticsEvent = new AnalyticsEvent();
			analyticsEvent.EventType = eventType;
			analyticsEvent.SessionId = _sessionId.ToString();
			analyticsEvent.Timestamp = DateTime.UtcNow;
			AnalyticsEvent item = analyticsEvent;
			EventQueue.Enqueue(item);
			if (forceFlush)
			{
				FlushAsync();
			}
		}
	}

	public static void Track<T>(string eventType, T data, bool forceFlush = false) where T : struct
	{
		if (IsEnabled)
		{
			AnalyticsEvent analyticsEvent = new AnalyticsEvent();
			analyticsEvent.EventType = eventType;
			analyticsEvent.SessionId = _sessionId.ToString();
			analyticsEvent.Data = data;
			analyticsEvent.Timestamp = DateTime.UtcNow;
			AnalyticsEvent item = analyticsEvent;
			EventQueue.Enqueue(item);
			if (forceFlush)
			{
				FlushAsync();
			}
		}
	}

	public static void SetSessionId(Guid sessionId)
	{
		_sessionId = sessionId;
	}

	public static async Task FlushAsync()
	{
		await FlushEventsAsync();
	}

	private static void StartFlushLoop()
	{
		_flushToken?.Cancel();
		_flushToken = new CancellationTokenSource();
		Task.Run(() => FlushQueue(_flushToken.Token));
	}

	private static void StopFlushLoop()
	{
		_flushToken?.Cancel();
	}

	private static async Task FlushQueue(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				await Task.Delay(_config.FlushIntervalMs, token);
				await FlushEventsAsync();
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
	}

	private static async Task FlushEventsAsync()
	{
		if (EventQueue.IsEmpty && AnalyticsEvents.Count == 0)
		{
			return;
		}
		await FlushLock.WaitAsync();
		try
		{
			AnalyticsEvent result;
			while (EventQueue.TryDequeue(out result))
			{
				AnalyticsEvents.Add(result);
			}
			if (AnalyticsEvents.Count == 0)
			{
				return;
			}
			if (AnalyticsEvents.Count > _config.MaxEventsKeptInQueue)
			{
				int count = AnalyticsEvents.Count - _config.MaxEventsKeptInQueue;
				AnalyticsEvents.RemoveRange(0, count);
			}
			using HttpResponseMessage httpResponseMessage = await HttpClient.PostAsJsonAsync(_config.AnalyticsUrl, AnalyticsEvents, JsonSerializerOptions);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				_trackedEvents += AnalyticsEvents.Count;
				AnalyticsEvents.Clear();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			FlushLock.Release();
		}
	}

	private static void WriteEventsToFile()
	{
		if (AnalyticsEvents.Count == 0 || !_config.WriteUnsentEventsToFile)
		{
			return;
		}
		using FileAccess fileAccess = FileAccess.Open(_config.EventsQueueDataPath, FileAccess.ModeFlags.Write);
		fileAccess?.StoreString(JsonSerializer.Serialize(AnalyticsEvents, JsonSerializerOptions));
	}

	private static void LoadEventsFromFile()
	{
		if (!_config.WriteUnsentEventsToFile)
		{
			return;
		}
		string eventsQueueDataPath = _config.EventsQueueDataPath;
		if (!FileAccess.FileExists(eventsQueueDataPath))
		{
			return;
		}
		using FileAccess fileAccess = FileAccess.Open(eventsQueueDataPath, FileAccess.ModeFlags.Read);
		if (fileAccess == null)
		{
			return;
		}
		string asText = fileAccess.GetAsText();
		if (!string.IsNullOrEmpty(asText))
		{
			List<AnalyticsEvent> list = JsonSerializer.Deserialize<List<AnalyticsEvent>>(asText, JsonSerializerOptions);
			if (list != null && list.Count > 0)
			{
				AnalyticsEvents.AddRange(list);
			}
		}
		fileAccess.Close();
		DirAccess.RemoveAbsolute(eventsQueueDataPath);
	}

	private static void StartHeartbeat()
	{
		StopHeartbeat();
		if (_config.UseHeartbeat)
		{
			_heartbeatCts = new CancellationTokenSource();
			RunHeartbeatLoop(_heartbeatCts.Token);
		}
	}

	private static void StopHeartbeat()
	{
		_heartbeatCts?.Cancel();
		_heartbeatCts?.Dispose();
		_heartbeatCts = null;
	}

	private static async Task RunHeartbeatLoop(CancellationToken token)
	{
		await SendHeartbeatAsync();
		using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromSeconds(_config.HeartbeatInterval));
		int num;
		_ = num - 1;
		_ = 1;
		try
		{
			while (await timer.WaitForNextTickAsync(token))
			{
				await SendHeartbeatAsync();
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private static async Task SendHeartbeatAsync()
	{
		try
		{
			_heartbeat.Region = GetRegion();
			await HttpClient.PostAsJsonAsync(_config.HeartbeatUrl, _heartbeat, JsonSerializerOptions);
		}
		catch
		{
		}
	}

	private static AnalyticsSaveData LoadSaveData()
	{
		string saveDataPath = _config.SaveDataPath;
		if (FileAccess.FileExists(saveDataPath))
		{
			using FileAccess fileAccess = FileAccess.Open(saveDataPath, FileAccess.ModeFlags.Read);
			if (fileAccess != null)
			{
				string asText = fileAccess.GetAsText();
				if (!string.IsNullOrEmpty(asText))
				{
					return JsonSerializer.Deserialize<AnalyticsSaveData>(asText, JsonSerializerOptions);
				}
			}
		}
		AnalyticsSaveData analyticsSaveData = new AnalyticsSaveData
		{
			UserId = Guid.NewGuid().ToString()
		};
		using FileAccess fileAccess2 = FileAccess.Open(saveDataPath, FileAccess.ModeFlags.Write);
		fileAccess2?.StoreString(JsonSerializer.Serialize(analyticsSaveData, JsonSerializerOptions));
		return analyticsSaveData;
	}

	private static string GetRegion()
	{
		if (string.IsNullOrEmpty(_currentRegion))
		{
			_currentRegion = RegionInfo.CurrentRegion.TwoLetterISORegionName;
		}
		return _currentRegion;
	}
}
