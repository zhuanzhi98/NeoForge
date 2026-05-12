#define DEBUG
using System;
using System.Collections.Generic;
using System.Runtime;

public static class GcManager
{
	private static bool _isScheduled;

	private static JobHandle _collectJob;

	private static Job.JobComplete _waitJobCall;

	private static double _waitTime;

	private static readonly HashSet<object> BlockRequests = new HashSet<object>(8);

	private static GCLatencyMode _lastGcLatencyMode;

	private static int _maxGcSize = 1073741824;

	public static bool WriteToLog { get; set; } = true;

	public static bool IsBlocked { get; private set; }

	public static void StartAutomaticCollection(double waitTime = 60.0)
	{
		if (!_isScheduled)
		{
			_isScheduled = true;
			_waitTime = waitTime;
			_waitJobCall = delegate
			{
				Collect();
				StartWaitJob();
			};
			GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
			StartWaitJob();
		}
	}

	public static void StopAutomaticCollection()
	{
		if (_isScheduled)
		{
			_isScheduled = false;
			Job.Cancel(ref _collectJob);
		}
	}

	[DebugAction("Garbage Collector")]
	public static void Collect()
	{
		if (!IsBlocked)
		{
			GC.Collect();
		}
	}

	public static void RequestCollectBlock(object requester)
	{
		BlockRequests.Add(requester);
		UpdateBlockRequests();
	}

	public static void ReleaseCollectBlock(object requester)
	{
		BlockRequests.Remove(requester);
		UpdateBlockRequests();
	}

	private static void UpdateBlockRequests()
	{
		if (BlockRequests.Count > 0)
		{
			if (IsBlocked)
			{
				return;
			}
			if (GCSettings.LatencyMode != GCLatencyMode.NoGCRegion)
			{
				bool flag = false;
				try
				{
					flag = TryStartNoGcRegion(_maxGcSize);
					_ = WriteToLog;
				}
				catch (Exception)
				{
					if (WriteToLog)
					{
						Log.Error("Failed to call GC.TryStartNoGCRegion", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\helper\\GcManager.cs", 106);
					}
				}
				if (!flag && GCSettings.LatencyMode != GCLatencyMode.SustainedLowLatency)
				{
					_lastGcLatencyMode = GCSettings.LatencyMode;
					GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
				}
			}
			IsBlocked = true;
		}
		else
		{
			if (!IsBlocked)
			{
				return;
			}
			try
			{
				if (GCSettings.LatencyMode == GCLatencyMode.SustainedLowLatency)
				{
					GCSettings.LatencyMode = _lastGcLatencyMode;
				}
				else if (GCSettings.LatencyMode == GCLatencyMode.NoGCRegion)
				{
					GC.EndNoGCRegion();
				}
				else
				{
					_ = WriteToLog;
				}
			}
			catch (Exception)
			{
				if (WriteToLog)
				{
					Log.Error("Failed to call GC.EndNoGCRegion", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\helper\\GcManager.cs", 145);
				}
			}
			_ = WriteToLog;
			IsBlocked = false;
		}
	}

	private static void StartWaitJob()
	{
		_collectJob = WaitJob.Create(_waitJobCall, _waitTime);
	}

	private static bool TryStartNoGcRegion(int value, int tryCount = 0)
	{
		try
		{
			if (GC.TryStartNoGCRegion(value, disallowFullBlockingGC: true))
			{
				_maxGcSize = value;
				return true;
			}
			return false;
		}
		catch (ArgumentException)
		{
			if (tryCount < 5 && value > 1)
			{
				return TryStartNoGcRegion(value / 2, tryCount + 1);
			}
			_ = WriteToLog;
			return false;
		}
		catch (Exception)
		{
			if (WriteToLog)
			{
				Log.Error("Failed to call GC.TryStartNoGCRegion", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\helper\\GcManager.cs", 193);
			}
			return false;
		}
	}
}
