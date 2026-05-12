using System;
using System.Collections.Generic;
using System.Diagnostics;

public class FrameBudgetTaskRunner
{
	private readonly Queue<Action> _tasks = new Queue<Action>();

	private readonly Stopwatch _stopwatch = new Stopwatch();

	private JobHandle _updateJob;

	private readonly Job.JobUpdate _update;

	public static FrameBudgetTaskRunner AssetLoader { get; } = new FrameBudgetTaskRunner(12.0);

	public double TimeBudgetMs { get; set; }

	public FrameBudgetTaskRunner(double timeBudgetMs = 2.0)
	{
		TimeBudgetMs = timeBudgetMs;
		_update = UpdateQueue;
	}

	public void Add(Action task)
	{
		_tasks.Enqueue(task);
		StartUpdateJob();
	}

	public void Clear()
	{
		_tasks.Clear();
		EndUpdateJob();
	}

	public int GetTaskCount()
	{
		return _tasks.Count;
	}

	private void UpdateQueue(JobHandle job, double delta)
	{
		if (_tasks.Count == 0)
		{
			EndUpdateJob();
			return;
		}
		_stopwatch.Restart();
		int count = _tasks.Count;
		for (int i = 0; i < count; i++)
		{
			if (_stopwatch.Elapsed.TotalMilliseconds >= TimeBudgetMs)
			{
				break;
			}
			Action action = _tasks.Dequeue();
			try
			{
				action();
			}
			catch
			{
			}
		}
	}

	private void StartUpdateJob()
	{
		if (!_updateJob.IsValid())
		{
			_updateJob = Job.Create(_update);
		}
	}

	private void EndUpdateJob()
	{
		if (_updateJob.IsValid())
		{
			Job.Complete(ref _updateJob);
		}
	}
}
