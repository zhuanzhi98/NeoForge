using System;
using System.Collections.Generic;
using Godot;
using MemoryPack;

public class VirtualFileSystem
{
	private readonly StringName _fileName;

	private VirtualFileSystemData _data;

	[MemoryPackIgnore]
	private bool _isSaving;

	[MemoryPackIgnore]
	private bool _isLoading;

	public bool IsReady { get; private set; }

	public VirtualFileSystem()
		: this(new StringName("VirtualFileSystem"))
	{
	}

	public VirtualFileSystem(StringName fileName)
	{
		_fileName = fileName;
		_data = new VirtualFileSystemData();
		LoadFromDisk(delegate
		{
			IsReady = true;
		});
	}

	public void SaveFile(string path, byte[] data)
	{
		_data.Data[path] = data;
		WriteFilesToDisk();
	}

	public byte[] LoadFile(string path)
	{
		return _data.Data.GetValueOrDefault(path);
	}

	public void DeleteFile(string path)
	{
		if (Exists(path))
		{
			_data.Data.Remove(path);
			WriteFilesToDisk();
		}
	}

	public bool Exists(string path)
	{
		return _data.Data.ContainsKey(path);
	}

	private void LoadFromDisk(Action onComplete = null)
	{
		if (_isLoading)
		{
			return;
		}
		_isLoading = true;
		SaveDataQueue.Add(new SaveDataLoadQueueItem
		{
			SavegameName = _fileName,
			LoadMetaData = false,
			OnGameDidLoad = delegate(LoadDataResult result, byte[] data, byte[] meta)
			{
				if (result == LoadDataResult.Success && data != null && data.Length != 0)
				{
					_data = MemoryPackSerializer.Deserialize<VirtualFileSystemData>(data);
				}
				_isLoading = false;
				onComplete?.Invoke();
			}
		});
	}

	private void WriteFilesToDisk(Action onComplete = null)
	{
		if (!_isSaving)
		{
			_isSaving = true;
			byte[] data = MemoryPackSerializer.Serialize(in _data);
			SaveDataQueue.Add(new SaveDataSaveQueueItem
			{
				SavegameName = _fileName,
				Data = data,
				OnGameDidSave = delegate
				{
					_isSaving = false;
					onComplete?.Invoke();
				}
			});
		}
	}
}
