using System;
using Godot;

public class SaveDataSaveQueueItem : SaveDataQueueItemBase
{
	public Action<SaveDataResult> OnGameDidSave;

	public StringName SavegameName;

	public byte[] Data;

	public byte[] Meta;

	public override void Process()
	{
		Game.Platform.SaveData(Data, Meta, SavegameName, delegate(SaveDataResult result)
		{
			OnGameDidSave?.Invoke(result);
			Complete();
		});
	}
}
