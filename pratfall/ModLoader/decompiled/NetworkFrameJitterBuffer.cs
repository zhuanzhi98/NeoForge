using System.Collections.Generic;

public class NetworkFrameJitterBuffer
{
	private readonly Queue<NetworkFrameJitterBufferItem> _frames = new Queue<NetworkFrameJitterBufferItem>();

	private uint _lastFrameCount;

	public bool DropOldFrames { get; init; }

	public int DroppedFramesCount { get; private set; }

	public void AddFrame(NetworkFrameJitterBufferItem frame)
	{
		_frames.Enqueue(frame);
	}

	public void ApplyFrames()
	{
		if (_frames.Count <= 0)
		{
			return;
		}
		do
		{
			NetworkFrameJitterBufferItem frameItem = _frames.Dequeue();
			if (DropOldFrames && frameItem.FrameCount <= _lastFrameCount)
			{
				DroppedFramesCount++;
				Network.UpdateManager.CleanupFrame(frameItem);
			}
			else
			{
				Network.UpdateManager.ApplyFrameData(frameItem);
				_lastFrameCount = frameItem.FrameCount;
			}
		}
		while (_frames.Count >= 2);
	}

	public Queue<NetworkFrameJitterBufferItem> GetFrames()
	{
		return _frames;
	}

	public void Clear()
	{
		DroppedFramesCount = 0;
		foreach (NetworkFrameJitterBufferItem frame in _frames)
		{
			Network.UpdateManager.CleanupFrame(frame);
		}
		_frames.Clear();
		_lastFrameCount = 0u;
	}
}
