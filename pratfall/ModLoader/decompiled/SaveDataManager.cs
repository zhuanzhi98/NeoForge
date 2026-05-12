using System;
using System.Collections.Generic;
using System.IO;
using Godot;

public static class SaveDataManager
{
	public const string SaveDataPath = "user://save_data";

	public const string UserDataPath = "user://user_data";

	private const string SaveDataExtension = ".sav";

	private const string MetaDataExtension = ".meta.sav";

	public static void CreateDataPath()
	{
		if (!DirAccess.DirExistsAbsolute("user://save_data"))
		{
			DirAccess.MakeDirAbsolute("user://save_data");
		}
		if (!DirAccess.DirExistsAbsolute("user://user_data"))
		{
			DirAccess.MakeDirAbsolute("user://user_data");
		}
	}

	public static void SaveData(byte[] data, byte[] meta, StringName name, GamePlatformBase.DataSaved onComplete)
	{
		try
		{
			if (data != null)
			{
				using Godot.FileAccess fileAccess = Godot.FileAccess.Open(GetDataPath(name), Godot.FileAccess.ModeFlags.Write);
				fileAccess?.StoreBuffer(data);
			}
			if (meta != null)
			{
				using Godot.FileAccess fileAccess2 = Godot.FileAccess.Open(GetMetaDataPath(name), Godot.FileAccess.ModeFlags.Write);
				fileAccess2?.StoreBuffer(meta);
			}
			onComplete?.Invoke(SaveDataResult.Success);
		}
		catch (Exception)
		{
			onComplete?.Invoke(SaveDataResult.GenericError);
		}
	}

	public static void LoadData(StringName name, GamePlatformBase.DataLoaded onComplete)
	{
		try
		{
			string dataPath = GetDataPath(name);
			if (Godot.FileAccess.FileExists(dataPath))
			{
				using Godot.FileAccess fileAccess = Godot.FileAccess.Open(dataPath, Godot.FileAccess.ModeFlags.Read);
				if (fileAccess.IsValid())
				{
					ulong length = fileAccess.GetLength();
					byte[] buffer = fileAccess.GetBuffer((long)length);
					onComplete?.Invoke(LoadDataResult.Success, buffer);
					return;
				}
			}
			onComplete?.Invoke(LoadDataResult.DataDoesNotExist, null);
		}
		catch (Exception)
		{
			onComplete?.Invoke(LoadDataResult.GenericError, null);
		}
	}

	public static void LoadMetaData(StringName name, GamePlatformBase.DataLoaded onComplete)
	{
		try
		{
			string metaDataPath = GetMetaDataPath(name);
			if (Godot.FileAccess.FileExists(metaDataPath))
			{
				using Godot.FileAccess fileAccess = Godot.FileAccess.Open(metaDataPath, Godot.FileAccess.ModeFlags.Read);
				if (fileAccess.IsValid())
				{
					ulong length = fileAccess.GetLength();
					byte[] buffer = fileAccess.GetBuffer((long)length);
					onComplete?.Invoke(LoadDataResult.Success, buffer);
					return;
				}
			}
			onComplete?.Invoke(LoadDataResult.DataDoesNotExist, null);
		}
		catch (Exception)
		{
			onComplete?.Invoke(LoadDataResult.GenericError, null);
		}
	}

	public static void DeleteData(StringName name, GamePlatformBase.DataDeleted onComplete)
	{
		try
		{
			string dataPath = GetDataPath(name);
			if (Godot.FileAccess.FileExists(dataPath) && DirAccess.RemoveAbsolute(dataPath) != Error.Ok)
			{
				onComplete?.Invoke(DeleteDataResult.Success);
				return;
			}
			dataPath = GetMetaDataPath(name);
			if (Godot.FileAccess.FileExists(dataPath) && DirAccess.RemoveAbsolute(dataPath) != Error.Ok)
			{
				onComplete?.Invoke(DeleteDataResult.Success);
			}
			else
			{
				onComplete?.Invoke(DeleteDataResult.Success);
			}
		}
		catch (Exception)
		{
			onComplete?.Invoke(DeleteDataResult.GenericError);
		}
	}

	public static void GetSavedData(List<StringName> names, GamePlatformBase.DataFound onComplete)
	{
		names.Clear();
		try
		{
			using DirAccess dirAccess = DirAccess.Open("user://save_data");
			dirAccess.ListDirBegin();
			try
			{
				string next = dirAccess.GetNext();
				while (!string.IsNullOrEmpty(next))
				{
					if (!dirAccess.CurrentIsDir() && next.EndsWith(".sav") && !next.EndsWith(".meta.sav"))
					{
						names.Add(new StringName(Path.GetFileNameWithoutExtension(next)));
						next = dirAccess.GetNext();
					}
				}
			}
			catch (Exception)
			{
			}
			dirAccess.ListDirEnd();
			onComplete?.Invoke(GetDataResult.Success, names);
		}
		catch (Exception)
		{
			onComplete?.Invoke(GetDataResult.GenericError, names);
		}
	}

	private static string GetDataPath(StringName name)
	{
		return $"{"user://save_data"}/{name}.{".sav"}";
	}

	private static string GetMetaDataPath(StringName name)
	{
		return $"{"user://save_data"}/{name}.{".meta.sav"}";
	}
}
