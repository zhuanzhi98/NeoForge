using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class ProfilerSample
{
	public string Name;

	public bool IsMainThread;

	private List<ProfilerSample> _subSamples;

	private int _callCount = 1;

	private TimeSpan _totalDuration;

	private TimeSpan _selfDuration;

	private long _totalMemory;

	private long _selfMemory;

	private long _timeStart;

	private string _cachedCallCount;

	private string _cachedIsMainThread;

	private string _cachedTotalDuration;

	private string _cachedSelfDuration;

	private string _cachedTotalMemory;

	private string _cachedSelfMemory;

	public List<ProfilerSample> SubSamples => _subSamples;

	public TimeSpan TotalDuration => _totalDuration;

	public long TotalMemory => _totalMemory;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void AddSample(ProfilerSample sample)
	{
		if (_subSamples == null)
		{
			_subSamples = new List<ProfilerSample>();
		}
		_subSamples.Add(sample);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Start()
	{
		_timeStart = Stopwatch.GetTimestamp();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Complete()
	{
		long timestamp = Stopwatch.GetTimestamp();
		_totalDuration = new TimeSpan(timestamp - _timeStart);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetTotalDuration(long ticks)
	{
		_totalDuration = TimeSpan.FromTicks(ticks);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetTotalMemory(long value)
	{
		_totalMemory = value;
	}

	private void CalculateSelfValues()
	{
		if (_subSamples != null)
		{
			_selfDuration = new TimeSpan(_totalDuration.Ticks - GetSubSampleTicks());
		}
		else
		{
			_selfDuration = _totalDuration;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private long GetSubSampleTicks()
	{
		long num = 0L;
		foreach (ProfilerSample subSample in _subSamples)
		{
			num += subSample._totalDuration.Ticks;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private long GetSubSampleMemory()
	{
		long num = 0L;
		foreach (ProfilerSample subSample in _subSamples)
		{
			num += subSample._totalMemory;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetCallCountString()
	{
		if (_cachedCallCount == null)
		{
			_cachedCallCount = _callCount.ToString();
		}
		return _cachedCallCount;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetIsMainThreadString()
	{
		if (_cachedIsMainThread == null)
		{
			_cachedIsMainThread = IsMainThread.ToString();
		}
		return _cachedIsMainThread;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetTotalDurationString()
	{
		if (_cachedTotalDuration == null)
		{
			_cachedTotalDuration = _totalDuration.TotalMilliseconds.ToString("F2");
		}
		return _cachedTotalDuration;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetSelfDurationString()
	{
		if (_cachedSelfDuration == null)
		{
			CalculateSelfValues();
			_cachedSelfDuration = _selfDuration.TotalMilliseconds.ToString("F2");
		}
		return _cachedSelfDuration;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetTotalMemoryString()
	{
		if (_cachedTotalMemory == null)
		{
			_cachedTotalMemory = _totalMemory.ToString();
		}
		return _cachedTotalMemory;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetSelfMemoryString()
	{
		if (_cachedSelfMemory == null)
		{
			CalculateSelfValues();
			_cachedSelfMemory = _selfMemory.ToString();
		}
		return _cachedSelfMemory;
	}

	public static ProfilerSample MergeCallstacks(IEnumerable<ProfilerSample> callstacks)
	{
		ProfilerSample profilerSample = new ProfilerSample
		{
			Name = "Root"
		};
		foreach (ProfilerSample callstack in callstacks)
		{
			AddOrMerge(profilerSample, callstack);
		}
		return profilerSample;
	}

	private static void AddOrMerge(ProfilerSample parent, ProfilerSample child)
	{
		if (parent._subSamples == null)
		{
			parent._subSamples = new List<ProfilerSample>();
		}
		ProfilerSample sample = GetSample(parent, child.Name);
		if (sample != null)
		{
			sample._callCount += child._callCount;
			sample._totalDuration += child._totalDuration;
			sample._selfDuration += child._selfDuration;
			sample._totalMemory += child._totalMemory;
			sample._selfMemory += child._selfMemory;
			sample._cachedSelfDuration = null;
			sample._cachedSelfMemory = null;
			if (child._subSamples == null)
			{
				return;
			}
			{
				foreach (ProfilerSample subSample in child._subSamples)
				{
					AddOrMerge(sample, subSample);
				}
				return;
			}
		}
		ProfilerSample profilerSample = new ProfilerSample
		{
			Name = child.Name,
			IsMainThread = child.IsMainThread,
			_callCount = child._callCount,
			_totalDuration = child._totalDuration,
			_selfDuration = child._selfDuration,
			_totalMemory = child._totalMemory,
			_selfMemory = child._selfMemory,
			_subSamples = new List<ProfilerSample>()
		};
		if (child._subSamples != null)
		{
			foreach (ProfilerSample subSample2 in child._subSamples)
			{
				AddOrMerge(profilerSample, subSample2);
			}
		}
		parent._subSamples.Add(profilerSample);
	}

	private static ProfilerSample GetSample(ProfilerSample parent, string name)
	{
		foreach (ProfilerSample subSample in parent._subSamples)
		{
			if (subSample.Name == name)
			{
				return subSample;
			}
		}
		return null;
	}
}
