using System;
using System.Text.Json;
using Godot;

public static class SettingsManager
{
	public static Action OnSettingsSaved;

	private const int CurrentVersion = 1;

	private const string SettingsFilePath = "user://save_data/settings.json";

	public static SettingsFile Current;

	public static Window RootWindow;

	private static bool _isSaving;

	public static bool IsReady { get; private set; }

	public static void Setup(Window rootWindow)
	{
		IsReady = true;
		RootWindow = rootWindow;
	}

	public static void Shutdown()
	{
		IsReady = false;
	}

	public static void LoadSettings(bool applySettings = true, Action<SettingsFile, SettingsFileType> onComplete = null)
	{
		bool isInitialApply = Current == null;
		SettingsFileType arg = SettingsFileType.LoadedSettings;
		if (FileAccess.FileExists("user://save_data/settings.json"))
		{
			try
			{
				using FileAccess fileAccess = FileAccess.Open("user://save_data/settings.json", FileAccess.ModeFlags.Read);
				if (fileAccess != null)
				{
					Current = JsonSerializer.Deserialize(fileAccess.GetAsText(), SettingsFileSourceGenerationContext.Default.SettingsFile);
				}
			}
			catch (Exception)
			{
				Current = new SettingsFile();
				SaveSettings();
				arg = SettingsFileType.CreatedSettings;
			}
		}
		if (Current == null)
		{
			Current = new SettingsFile();
			SaveSettings();
			arg = SettingsFileType.CreatedSettings;
		}
		if (applySettings)
		{
			Current.Apply(isInitialApply);
		}
		onComplete?.Invoke(Current, arg);
	}

	public static void SaveSettings(float saveWaitTime = 3f)
	{
		if (Current == null)
		{
			Current = new SettingsFile();
		}
		if (_isSaving)
		{
			return;
		}
		_isSaving = true;
		WaitJob.Create(delegate
		{
			_isSaving = false;
			Current.Metadata = new SettingsFile.MetadataSettings
			{
				Version = 1,
				GameVersion = Game.Version.GetVersionNumber()
			};
			try
			{
				string text = JsonSerializer.Serialize(Current, SettingsFileSourceGenerationContext.Default.SettingsFile);
				using FileAccess fileAccess = FileAccess.Open("user://save_data/settings.json", FileAccess.ModeFlags.Write);
				fileAccess?.StoreString(text);
			}
			catch (Exception)
			{
			}
			OnSettingsSaved?.Invoke();
		}, saveWaitTime);
	}
}
