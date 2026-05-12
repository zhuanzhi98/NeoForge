using System;
using System.Collections.Generic;

public class TaskQueue
{
	private static ObjectPool<TaskGroup> _taskPool;

	public double DeltaTimeMultiplier = 1.0;

	private readonly TaskQueueUpdateMode _updateMode;

	private JobHandle _updateJob;

	private readonly Job.JobUpdate _update;

	private readonly Queue<TaskGroup> _taskGroups = new Queue<TaskGroup>();

	public int Count => _taskGroups.Count;

	public TaskQueue(TaskQueueUpdateMode updateMode = TaskQueueUpdateMode.Job)
	{
		_updateMode = updateMode;
		if (_updateMode == TaskQueueUpdateMode.Job)
		{
			_update = delegate(JobHandle _, double delta)
			{
				UpdateQueue(delta);
			};
		}
		if (_taskPool == null)
		{
			_taskPool = new ObjectPool<TaskGroup>(16);
		}
	}

	public void Add(Func<double, bool> task)
	{
		TaskGroup taskGroup = GetTaskGroup(isParallel: false);
		taskGroup.Tasks.Add(task);
		_taskGroups.Enqueue(taskGroup);
		StartUpdateJob();
	}

	public void Add(Func<double, bool> task0, Func<double, bool> task1)
	{
		TaskGroup taskGroup = GetTaskGroup(isParallel: true);
		taskGroup.Tasks.Add(task0);
		taskGroup.Tasks.Add(task1);
		_taskGroups.Enqueue(taskGroup);
		StartUpdateJob();
	}

	public void Add(Func<double, bool> task0, Func<double, bool> task1, Func<double, bool> task2)
	{
		TaskGroup taskGroup = GetTaskGroup(isParallel: true);
		taskGroup.Tasks.Add(task0);
		taskGroup.Tasks.Add(task1);
		taskGroup.Tasks.Add(task2);
		_taskGroups.Enqueue(taskGroup);
		StartUpdateJob();
	}

	public void AddTaskGroup(TaskGroup group)
	{
		_taskGroups.Enqueue(group);
		StartUpdateJob();
	}

	public void Clear()
	{
		_taskGroups.Clear();
		EndUpdateJob();
	}

	private TaskGroup GetTaskGroup(bool isParallel)
	{
		TaskGroup taskGroup = _taskPool.Get();
		taskGroup.IsParallel = isParallel;
		return taskGroup;
	}

	public void UpdateQueue(double delta)
	{
		if (_taskGroups.Count == 0)
		{
			EndUpdateJob();
			return;
		}
		delta *= DeltaTimeMultiplier;
		TaskGroup taskGroup = _taskGroups.Peek();
		if (taskGroup.IsParallel)
		{
			for (int num = taskGroup.Tasks.Count - 1; num >= 0; num--)
			{
				if (taskGroup.Tasks[num](delta))
				{
					taskGroup.Tasks.RemoveAt(num);
				}
			}
			if (taskGroup.Tasks.Count == 0)
			{
				_taskGroups.Dequeue();
				_taskPool.Return(taskGroup);
			}
		}
		else if (taskGroup.Tasks[0](delta))
		{
			_taskGroups.Dequeue();
			_taskPool.Return(taskGroup);
		}
	}

	private void StartUpdateJob()
	{
		if (_updateMode == TaskQueueUpdateMode.Job && !_updateJob.IsValid())
		{
			_updateJob = Job.Create(_update);
		}
	}

	private void EndUpdateJob()
	{
		if (_updateMode == TaskQueueUpdateMode.Job && _updateJob.IsValid())
		{
			while (_taskGroups.Count > 0)
			{
				TaskGroup obj = _taskGroups.Dequeue();
				_taskPool.Return(obj);
			}
			Job.Complete(ref _updateJob);
		}
	}

	public static ObjectPool<TaskGroup> GetTaskGroupPool()
	{
		return _taskPool;
	}
}
