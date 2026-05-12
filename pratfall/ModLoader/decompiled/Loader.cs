using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Godot;
using Godot.Collections;

public class Loader
{
	public static readonly Loader Instance = new Loader();

	private JobHandle _updateJob;

	private readonly Job.JobUpdate _update;

	private readonly List<LoaderTask> _tasks = new List<LoaderTask>(16);

	private readonly Godot.Collections.Array _progressArray = new Godot.Collections.Array { 0f };

	public int TaskCount => _tasks.Count;

	public Loader()
	{
		_update = Update;
	}

	public void Load<T>(string resourcePath, Action<T> onComplete, Action<string, float> onProgress = null, bool useSubthreads = false, ResourceLoader.CacheMode cacheMode = ResourceLoader.CacheMode.Reuse, string typeHint = "") where T : Resource
	{
		_tasks.Add(new LoaderTask<T>
		{
			ResourcePath = resourcePath,
			CompleteCallback = onComplete,
			ProgressCallback = onProgress,
			UseSubthreads = useSubthreads,
			CacheMode = cacheMode,
			TypeHint = typeHint
		});
		ResourceLoader.LoadThreadedRequest(resourcePath, typeHint, useSubthreads, cacheMode);
		StartUpdateJob();
	}

	public void ForceLoad(string resourcePath)
	{
		for (int num = _tasks.Count - 1; num >= 0; num--)
		{
			LoaderTask loaderTask = _tasks[num];
			if (loaderTask.ResourcePath == resourcePath)
			{
				CompleteTask(loaderTask);
				_tasks.RemoveAt(num);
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
			_tasks.Clear();
			Job.Complete(ref _updateJob);
		}
	}

	private void Update(JobHandle job, double delta)
	{
		if (_tasks.Count == 0)
		{
			EndUpdateJob();
			return;
		}
		for (int num = _tasks.Count - 1; num >= 0; num--)
		{
			LoaderTask loaderTask = _tasks[num];
			ResourceLoader.ThreadLoadStatus threadLoadStatus = ResourceLoader.LoadThreadedGetStatus(loaderTask.ResourcePath, _progressArray);
			if ((ulong)threadLoadStatus <= 3uL)
			{
				switch ((int)threadLoadStatus)
				{
				case 1:
					if (loaderTask.ProgressCallback != null)
					{
						UpdateProgress(loaderTask);
					}
					break;
				case 3:
					CompleteTask(loaderTask);
					_tasks.RemoveAt(num);
					break;
				case 0:
				case 2:
					CancelTask(loaderTask);
					_tasks.RemoveAt(num);
					break;
				}
			}
		}
	}

	private void UpdateProgress(LoaderTask task)
	{
		float num = _progressArray[0].AsSingle();
		if (!Mathf.IsEqualApprox(num, task.Progress))
		{
			task.Progress = num;
			task.ProgressCallback(task.ResourcePath, num);
		}
	}

	private void CompleteTask(LoaderTask task)
	{
		Resource result = ResourceLoader.LoadThreadedGet(task.ResourcePath);
		task.InvokeCompleteCallback(result);
	}

	private void CancelTask(LoaderTask task)
	{
		task.InvokeCompleteCallback(null);
	}

	public ReadOnlyCollection<LoaderTask> GetTasks()
	{
		return _tasks.AsReadOnly();
	}
}
