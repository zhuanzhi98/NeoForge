#define DEBUG
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Godot;

public static class Profiler
{
	public static bool OnlyTrackMainThread = true;

	public static long MinTicks = 500L;

	private const int InitialQueueCapacity = 1048576;

	private static bool _isSetup;

	private static bool _isActive;

	private static int _frameCount = -1;

	private static long _allocatedBytes;

	private static int _mainThreadId;

	private static Dictionary<int, string> _methodIds;

	private static readonly HashSet<int> IgnoredIds = new HashSet<int>();

	private static readonly Dictionary<int, ProfilerSample> MergedFrameData = new Dictionary<int, ProfilerSample>();

	[ThreadStatic]
	private static Stack<ProfilerSampleData> _stack;

	private static readonly ConcurrentDictionary<int, WeakReference<Stack<ProfilerSampleData>>> AllStacks = new ConcurrentDictionary<int, WeakReference<Stack<ProfilerSampleData>>>();

	[ThreadStatic]
	private static Stack<ProfilerSampleData> _allSamples;

	private static readonly ConcurrentDictionary<int, WeakReference<Stack<ProfilerSampleData>>> AllSamples = new ConcurrentDictionary<int, WeakReference<Stack<ProfilerSampleData>>>();

	public static Dictionary<int, List<ProfilerSample>> Data { get; } = new Dictionary<int, List<ProfilerSample>>();

	public static void Setup()
	{
		if (_isSetup)
		{
			return;
		}
		_isSetup = true;
		_mainThreadId = System.Environment.CurrentManagedThreadId;
		ProfilerFrameMarker profilerFrameMarker = new ProfilerFrameMarker();
		profilerFrameMarker.Name = new StringName("ProfilerFrameMarker");
		Game.RootNode.AddChild(profilerFrameMarker, forceReadableName: false, Node.InternalMode.Disabled);
		string name = Assembly.GetExecutingAssembly().GetName().Name;
		string text = Path.Combine(Path.GetTempPath(), name + "-quad-head-profiler-methods.txt");
		if (File.Exists(text))
		{
			string[] array = File.ReadAllLines(text);
			_methodIds = new Dictionary<int, string>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				_methodIds[i] = array[i];
			}
		}
		else
		{
			_methodIds = new Dictionary<int, string>();
			Log.Error("Method list not found at path:\n" + text, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\profiler\\Profiler.cs", 74);
		}
		string path = Path.Combine(Path.GetTempPath(), name + "-quad-head-profiler-ignore-list.txt");
		if (!File.Exists(path))
		{
			return;
		}
		string[] array2 = File.ReadAllLines(path);
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j] == "True")
			{
				IgnoredIds.Add(j);
			}
		}
	}

	public static void Start()
	{
		if (!_isActive)
		{
			Reset();
			_isActive = true;
		}
	}

	public static void Stop()
	{
		if (_isActive)
		{
			_isActive = false;
			ProcessSampleData();
		}
	}

	public static bool IsActive()
	{
		return _isActive;
	}

	public static long GetTotalAllocatedBytes()
	{
		return _allocatedBytes;
	}

	public static ProfilerSample GetSamplesForFrame(int currentFrame)
	{
		if (currentFrame < 0 || currentFrame >= _frameCount)
		{
			return null;
		}
		if (!MergedFrameData.TryGetValue(currentFrame, out var value) && Data.TryGetValue(currentFrame, out var value2))
		{
			value = ProfilerSample.MergeCallstacks(value2);
			MergedFrameData[currentFrame] = value;
		}
		return value;
	}

	public static void StartFrame()
	{
		if (_isActive)
		{
			_frameCount++;
			Data[_frameCount] = new List<ProfilerSample>();
		}
	}

	public static void BeginSample(int methodId)
	{
		if (_isActive)
		{
			if (_stack == null)
			{
				_stack = GetStack();
			}
			Stack<ProfilerSampleData> stack = _stack;
			ushort depth = (ushort)stack.Count;
			ProfilerSampleData item = new ProfilerSampleData
			{
				FrameCount = _frameCount,
				MethodId = methodId,
				Depth = depth
			};
			item.Start();
			stack.Push(item);
		}
	}

	public static void EndSample()
	{
		if (!_isActive)
		{
			return;
		}
		Stack<ProfilerSampleData> stack = _stack;
		if (stack == null || stack.Count == 0)
		{
			return;
		}
		ProfilerSampleData item = stack.Pop();
		item.Complete();
		if (item.Depth <= 0 || item.Time >= MinTicks)
		{
			if (_allSamples == null)
			{
				_allSamples = GetAllSamplesStack();
			}
			_allSamples.Push(item);
		}
	}

	private static void Reset()
	{
		_frameCount = -1;
		_allocatedBytes = 0L;
		Data.Clear();
		MergedFrameData.Clear();
		ClearAllStacks();
		GC.Collect();
	}

	private static Stack<ProfilerSampleData> GetStack()
	{
		Stack<ProfilerSampleData> stack = _stack;
		if (stack != null)
		{
			return stack;
		}
		stack = (_stack = new Stack<ProfilerSampleData>(1024));
		AllStacks[Thread.CurrentThread.ManagedThreadId] = new WeakReference<Stack<ProfilerSampleData>>(stack);
		return stack;
	}

	private static void ClearAllStacks()
	{
		foreach (KeyValuePair<int, WeakReference<Stack<ProfilerSampleData>>> allStack in AllStacks)
		{
			if (allStack.Value.TryGetTarget(out var target))
			{
				target.Clear();
			}
			else
			{
				AllStacks.TryRemove(allStack.Key, out var _);
			}
		}
	}

	private static Stack<ProfilerSampleData> GetAllSamplesStack()
	{
		Stack<ProfilerSampleData> allSamples = _allSamples;
		if (allSamples != null)
		{
			return allSamples;
		}
		allSamples = (_allSamples = new Stack<ProfilerSampleData>(1048576));
		AllSamples[System.Environment.CurrentManagedThreadId] = new WeakReference<Stack<ProfilerSampleData>>(allSamples);
		return allSamples;
	}

	private static void ProcessSampleData()
	{
		Dictionary<int, ProfilerSample> dictionary = new Dictionary<int, ProfilerSample>(64);
		foreach (KeyValuePair<int, WeakReference<Stack<ProfilerSampleData>>> allSample in AllSamples)
		{
			bool flag = allSample.Key == _mainThreadId;
			if (OnlyTrackMainThread && !flag)
			{
				if (allSample.Value != null && allSample.Value.TryGetTarget(out var target))
				{
					target.Clear();
				}
				continue;
			}
			WeakReference<Stack<ProfilerSampleData>> value = allSample.Value;
			if (value == null || !value.TryGetTarget(out var target2))
			{
				continue;
			}
			while (target2.Count > 0)
			{
				ProfilerSampleData profilerSampleData = target2.Pop();
				ProfilerSample profilerSample = new ProfilerSample
				{
					Name = _methodIds[profilerSampleData.MethodId],
					IsMainThread = flag
				};
				profilerSample.SetTotalDuration(profilerSampleData.Time);
				profilerSample.SetTotalMemory(profilerSampleData.Memory);
				bool flag2 = IgnoredIds.Contains(profilerSampleData.MethodId);
				if (profilerSampleData.Depth == 0)
				{
					dictionary.Clear();
					dictionary[profilerSampleData.Depth] = profilerSample;
					if (Data.TryGetValue(profilerSampleData.FrameCount, out var value2) && !flag2)
					{
						value2.Add(profilerSample);
					}
				}
				else
				{
					dictionary[profilerSampleData.Depth] = profilerSample;
					if (dictionary.TryGetValue(profilerSampleData.Depth - 1, out var value3) && !flag2)
					{
						value3.AddSample(profilerSample);
					}
				}
			}
		}
	}
}
