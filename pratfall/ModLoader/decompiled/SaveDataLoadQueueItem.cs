using System;
using Godot;

public class SaveDataLoadQueueItem : SaveDataQueueItemBase
{
	public Action<LoadDataResult, byte[], byte[]> OnGameDidLoad;

	public StringName SavegameName;

	public bool LoadMetaData;

	public override void Process()
	{
		if (LoadMetaData)
		{
			Game.Platform.LoadMetaData(SavegameName, delegate(LoadDataResult metaResult, byte[] meta)
			{
				Game.Platform.LoadData(SavegameName, delegate(LoadDataResult result, byte[] data)
				{
					OnGameDidLoad?.Invoke(result, data, meta);
					Complete();
				});
			});
		}
		else
		{
			Game.Platform.LoadData(SavegameName, delegate(LoadDataResult result, byte[] data)
			{
				OnGameDidLoad?.Invoke(result, data, null);
				Complete();
			});
		}
	}
}
