using System;
using Godot;

public class SaveDataDeleteQueueItem : SaveDataQueueItemBase
{
	public Action<DeleteDataResult> OnGameDidDelete;

	public StringName SavegameName;

	public override void Process()
	{
		Game.Platform.DeleteData(SavegameName, delegate(DeleteDataResult result)
		{
			OnGameDidDelete?.Invoke(result);
			Complete();
		});
	}
}
