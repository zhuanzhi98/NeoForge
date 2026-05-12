using System;
using System.Collections.Generic;
using Godot;

public abstract class GamePlatformBase
{
	public delegate void DataSaved(SaveDataResult result);

	public delegate void DataLoaded(LoadDataResult result, byte[] data);

	public delegate void DataDeleted(DeleteDataResult result);

	public delegate void DataFound(GetDataResult result, List<StringName> saveDataNames);

	public virtual void Init()
	{
		SaveDataManager.CreateDataPath();
	}

	public virtual void Shutdown()
	{
	}

	public virtual void PreSetup(Action onComplete)
	{
		onComplete?.Invoke();
	}

	public virtual void Setup(Action onComplete)
	{
		onComplete?.Invoke();
	}

	public abstract GamePlatformType GetPlatform();

	public abstract string GetPlatformName();

	public virtual bool IsHandheld()
	{
		return false;
	}

	public virtual void SaveData(byte[] data, byte[] meta, StringName name, DataSaved onComplete)
	{
		SaveDataManager.SaveData(data, meta, name, onComplete);
	}

	public virtual void LoadData(StringName name, DataLoaded onComplete)
	{
		SaveDataManager.LoadData(name, onComplete);
	}

	public virtual void LoadMetaData(StringName name, DataLoaded onComplete)
	{
		SaveDataManager.LoadMetaData(name, onComplete);
	}

	public virtual void DeleteData(StringName name, DataDeleted onComplete)
	{
		SaveDataManager.DeleteData(name, onComplete);
	}

	public virtual void GetSavedData(List<StringName> names, DataFound onComplete)
	{
		SaveDataManager.GetSavedData(names, onComplete);
	}

	public virtual string GetSavedDataPath()
	{
		return "user://save_data";
	}

	public virtual string GetUserDataPath()
	{
		return "user://user_data";
	}

	public virtual bool IsSupportingDirectFileAccess()
	{
		return false;
	}

	public virtual bool IsSupportingAchievements()
	{
		return false;
	}

	public virtual void UnlockAchievement(Achievement achievement, Action<bool> onComplete = null)
	{
	}

	public virtual void UpdateAchievementProgress(Achievement achievement, int current, int max, Action<bool> onComplete = null)
	{
	}

	public virtual void GetAchievement(Achievement achievement, Action<AchievementStatus> onComplete)
	{
		onComplete?.Invoke(default(AchievementStatus));
	}

	public virtual void GetAchievements(Action<IReadOnlyList<AchievementStatus>> onComplete)
	{
		onComplete?.Invoke(null);
	}

	public virtual void IsAchievementUnlocked(Achievement achievement, Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: false);
	}

	public virtual void ResetAchievements()
	{
	}

	public virtual bool IsSupportingRichPresence()
	{
		return false;
	}

	public virtual void SetRichPresence(string key, string value)
	{
	}

	public virtual void ClearRichPresence()
	{
	}

	public virtual string GetUserName()
	{
		return string.Empty;
	}

	public virtual bool IsDlcAvailable(DlcConfig dlc)
	{
		return false;
	}
}
