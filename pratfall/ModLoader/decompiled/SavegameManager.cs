using System;
using System.Text;
using System.Text.Json;
using Godot;
using MemoryPack;

public static class SavegameManager
{
	public delegate void SaveDataCallback();

	private static MetaSavegame _metaSavegame;

	private static StringName _savegameName;

	private static bool _useBinarySerialization;

	private static bool _isSaving;

	private static ulong _lastSaveTime;

	public static Savegame CurrentSavegame { get; private set; }

	public static event SaveDataCallback OnGameWillSave;

	public static event SaveDataCallback OnGameDidSave;

	public static void Setup(StringName savegameName, bool useBinarySerialization, Action<LoadDataResult, Savegame> onGameDidLoad = null)
	{
		_metaSavegame = new MetaSavegame
		{
			GameVersion = Game.Version.GetVersionNumber()
		};
		_useBinarySerialization = useBinarySerialization;
		_savegameName = savegameName;
		Load(onGameDidLoad);
	}

	public static void Load(Action<LoadDataResult, Savegame> onGameDidLoad = null)
	{
		SaveDataQueue.Add(new SaveDataLoadQueueItem
		{
			SavegameName = _savegameName,
			LoadMetaData = false,
			OnGameDidLoad = delegate(LoadDataResult result, byte[] data, byte[] _)
			{
				try
				{
					if (result == LoadDataResult.Success && data != null && data.Length != 0)
					{
						if (_useBinarySerialization)
						{
							CurrentSavegame = MemoryPackSerializer.Deserialize<Savegame>(data);
						}
						else
						{
							CurrentSavegame = JsonSerializer.Deserialize(Encoding.UTF8.GetString(data), SavegameSourceGenerationContext.Default.Savegame);
						}
					}
				}
				catch
				{
				}
				if (CurrentSavegame == null)
				{
					CurrentSavegame = new Savegame();
				}
				CurrentSavegame.ValidateSavegame();
				UpdateLastSaveTime();
				onGameDidLoad?.Invoke(result, CurrentSavegame);
			}
		});
	}

	public static void Save(double waitTime = 1.0, Action<SaveDataResult> onGameDidSave = null)
	{
		if (_isSaving || CurrentSavegame == null)
		{
			return;
		}
		_isSaving = true;
		SavegameManager.OnGameWillSave?.Invoke();
		ulong ticksMsec = Time.GetTicksMsec();
		CurrentSavegame.Playtime += ticksMsec - _lastSaveTime;
		UpdateLastSaveTime();
		WaitJob.Create(delegate
		{
			_isSaving = false;
			byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_metaSavegame, MetaSavegameSourceGenerationContext.Default.MetaSavegame));
			byte[] data;
			if (_useBinarySerialization)
			{
				data = MemoryPackSerializer.Serialize<Savegame>(CurrentSavegame);
			}
			else
			{
				string s = JsonSerializer.Serialize(CurrentSavegame, SavegameSourceGenerationContext.Default.Savegame);
				data = Encoding.UTF8.GetBytes(s);
			}
			SaveDataQueue.Add(new SaveDataSaveQueueItem
			{
				SavegameName = _savegameName,
				Data = data,
				Meta = bytes,
				OnGameDidSave = delegate(SaveDataResult result)
				{
					SavegameManager.OnGameDidSave?.Invoke();
					onGameDidSave?.Invoke(result);
				}
			});
		}, waitTime);
	}

	public static void Delete(Action<DeleteDataResult> onGameDidDelete = null)
	{
		if (CurrentSavegame != null)
		{
			SaveDataQueue.Add(new SaveDataDeleteQueueItem
			{
				SavegameName = _savegameName,
				OnGameDidDelete = delegate(DeleteDataResult result)
				{
					onGameDidDelete?.Invoke(result);
				}
			});
		}
	}

	private static void UpdateLastSaveTime()
	{
		_lastSaveTime = Time.GetTicksMsec();
	}
}
