using System;
using System.Threading.Tasks;
using Godot;

public static class Game
{
	public static Action<bool> OnPause;

	public static Action OnQuit;

	public static Node RootNode { get; private set; }

	public static bool IsReady { get; private set; }

	public static bool IsShuttingDown { get; private set; }

	public static GameConfig Config { get; private set; }

	public static GamePlatformBase Platform { get; private set; }

	public static GameVersion Version { get; private set; }

	public static void Start(Node rootNode, GameConfig gameConfig, Action onComplete = null)
	{
		if (IsReady)
		{
			return;
		}
		RootNode = rootNode;
		IsReady = true;
		Config = gameConfig;
		Version = new GameVersion();
		SetupSystems();
		PreSetup(delegate
		{
			Setup(delegate
			{
				LocalizationManager.Instance.LoadUserLocalizations();
				Log.Always($"Setup completed: {Config.GameName} ({Version.GetVersion()}) - {Version.BuildNumber} build at {Version.BuildDate}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 46);
				Log.Always($"Current Time: {DateTime.Now:G}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 49);
				Log.Always($"Current Time UTC: {DateTime.UtcNow:G}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 50);
				onComplete?.Invoke();
			});
		});
	}

	public static void Pause(bool paused)
	{
		if (RootNode.IsValid())
		{
			OnPause?.Invoke(paused);
			RootNode.GetTree().Paused = paused;
		}
	}

	public static async void Quit(int exitCode = 0, float delay = 0.5f)
	{
		try
		{
			Log.Always("Game is shutting down...", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 68);
			IsShuttingDown = true;
			OnQuit?.Invoke();
			Task task = Analytics.Shutdown();
			Task task2 = Task.Delay(3000);
			await Task.WhenAny(task, task2);
			WaitJob.Create(delegate
			{
				Platform.Shutdown();
				if (RootNode.IsValid())
				{
					Log.Always("Game shutdown completed", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 88);
					RootNode.GetTree().Quit(exitCode);
				}
			}, delay);
		}
		catch
		{
		}
	}

	private static void SetupSystems()
	{
		Log.Setup();
		GameNotificationHandler gameNotificationHandler = new GameNotificationHandler();
		gameNotificationHandler.Name = new StringName("GameNotificationHandler");
		RootNode.AddChild(gameNotificationHandler, forceReadableName: false, Node.InternalMode.Disabled);
		LocalizationManager localizationManager = new LocalizationManager();
		localizationManager.Name = new StringName("LocalizationManager");
		RootNode.AddChild(localizationManager, forceReadableName: false, Node.InternalMode.Disabled);
		LifecycleManager lifecycleManager = new LifecycleManager();
		lifecycleManager.Name = new StringName("LifecycleManager");
		RootNode.AddChild(lifecycleManager, forceReadableName: false, Node.InternalMode.Disabled);
		JobManager jobManager = new JobManager();
		jobManager.Name = new StringName("JobManager");
		RootNode.AddChild(jobManager, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static void PreSetup(Action onComplete)
	{
		Platform = GamePlatformInit.Init();
		Platform.Init();
		onComplete?.Invoke();
	}

	private static void Setup(Action onComplete)
	{
		Platform.Setup(onComplete);
	}
}
