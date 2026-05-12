using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/BudgetWorker.cs")]
public class BudgetWorker : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName GetActionCount = "GetActionCount";

		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdateInThread = "OnUpdateInThread";

		public static readonly StringName GetTargetFPS = "GetTargetFPS";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CurrentTargetDeltaTime = "CurrentTargetDeltaTime";

		public static readonly StringName HighPrioBudgetInFrameTimeScale = "HighPrioBudgetInFrameTimeScale";

		public static readonly StringName NormalPrioBudgetInFrameTimeScale = "NormalPrioBudgetInFrameTimeScale";

		public static readonly StringName _currentTargetDeltaTime = "_currentTargetDeltaTime";

		public static readonly StringName _targetDeltaTimeTimer = "_targetDeltaTimeTimer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static BudgetWorker Instance;

	[Export(PropertyHint.None, "")]
	public float HighPrioBudgetInFrameTimeScale = 0.2f;

	[Export(PropertyHint.None, "")]
	public float NormalPrioBudgetInFrameTimeScale = 0.2f;

	private ConcurrentQueue<Action> _highPrioActions = new ConcurrentQueue<Action>();

	private ConcurrentQueue<Action> _normalPrioActions = new ConcurrentQueue<Action>();

	private BlockingCollection<Action> _threadActions = new BlockingCollection<Action>(new ConcurrentQueue<Action>());

	private Thread _thread;

	private double _currentTargetDeltaTime;

	private double _targetDeltaTimeTimer;

	public double CurrentTargetDeltaTime => _currentTargetDeltaTime;

	public int GetActionCount()
	{
		return _normalPrioActions.Count;
	}

	public void OnReady()
	{
		Instance = this;
		_thread = new Thread(OnUpdateInThread);
		_thread.Priority = ThreadPriority.Lowest;
		_thread.IsBackground = true;
		_thread.Start();
	}

	public void OnDestroy()
	{
		_threadActions.CompleteAdding();
		_thread.Join();
	}

	private void OnUpdateInThread()
	{
		try
		{
			foreach (Action item in _threadActions.GetConsumingEnumerable())
			{
				item();
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (OperationCanceledException)
		{
		}
	}

	public void EnqueueInThread(Action action)
	{
		_threadActions.Add(action);
	}

	public void Enqueue(Action action, bool isHighPrio = false)
	{
		if (isHighPrio)
		{
			_highPrioActions.Enqueue(action);
		}
		else
		{
			_normalPrioActions.Enqueue(action);
		}
	}

	public static double GetTargetFPS()
	{
		if (DisplayServer.WindowGetVsyncMode() != DisplayServer.VSyncMode.Disabled)
		{
			return DisplayServer.ScreenGetRefreshRate();
		}
		int maxFps = Engine.MaxFps;
		if (maxFps > 0)
		{
			return maxFps;
		}
		return 60.0;
	}

	public void OnUpdate(double delta)
	{
		_targetDeltaTimeTimer += delta;
		if (_targetDeltaTimeTimer > 1.0)
		{
			_targetDeltaTimeTimer -= 1.0;
			_currentTargetDeltaTime = 1.0 / GetTargetFPS();
			_currentTargetDeltaTime = Math.Min(_currentTargetDeltaTime, 0.05000000074505806);
		}
		ulong ticksMsec = Time.GetTicksMsec();
		double num = (double)HighPrioBudgetInFrameTimeScale * CurrentTargetDeltaTime * 1000.0;
		double num2 = (double)NormalPrioBudgetInFrameTimeScale * CurrentTargetDeltaTime * 1000.0;
		bool flag = false;
		if (!_highPrioActions.IsEmpty || !_normalPrioActions.IsEmpty)
		{
			flag = true;
			WorldEntity.LogOperation("[BudgetWorker] START");
		}
		Action result;
		while ((double)(Time.GetTicksMsec() - ticksMsec) < num && _highPrioActions.TryDequeue(out result))
		{
			result();
		}
		Action result2;
		while ((double)(Time.GetTicksMsec() - ticksMsec) < num2 && _normalPrioActions.TryDequeue(out result2))
		{
			result2();
		}
		if (flag)
		{
			WorldEntity.LogOperation("[BudgetWorker] END");
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.GetActionCount, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdateInThread, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetTargetFPS, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetActionCount && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetActionCount());
			return true;
		}
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdateInThread && args.Count == 0)
		{
			OnUpdateInThread();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetTargetFPS && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<double>(GetTargetFPS());
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetTargetFPS && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<double>(GetTargetFPS());
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetActionCount)
		{
			return true;
		}
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdateInThread)
		{
			return true;
		}
		if (method == MethodName.GetTargetFPS)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.HighPrioBudgetInFrameTimeScale)
		{
			HighPrioBudgetInFrameTimeScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NormalPrioBudgetInFrameTimeScale)
		{
			NormalPrioBudgetInFrameTimeScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentTargetDeltaTime)
		{
			_currentTargetDeltaTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._targetDeltaTimeTimer)
		{
			_targetDeltaTimeTimer = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentTargetDeltaTime)
		{
			value = VariantUtils.CreateFrom<double>(CurrentTargetDeltaTime);
			return true;
		}
		if (name == PropertyName.HighPrioBudgetInFrameTimeScale)
		{
			value = VariantUtils.CreateFrom(in HighPrioBudgetInFrameTimeScale);
			return true;
		}
		if (name == PropertyName.NormalPrioBudgetInFrameTimeScale)
		{
			value = VariantUtils.CreateFrom(in NormalPrioBudgetInFrameTimeScale);
			return true;
		}
		if (name == PropertyName._currentTargetDeltaTime)
		{
			value = VariantUtils.CreateFrom(in _currentTargetDeltaTime);
			return true;
		}
		if (name == PropertyName._targetDeltaTimeTimer)
		{
			value = VariantUtils.CreateFrom(in _targetDeltaTimeTimer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.HighPrioBudgetInFrameTimeScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NormalPrioBudgetInFrameTimeScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentTargetDeltaTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTargetDeltaTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._targetDeltaTimeTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HighPrioBudgetInFrameTimeScale, Variant.From(in HighPrioBudgetInFrameTimeScale));
		info.AddProperty(PropertyName.NormalPrioBudgetInFrameTimeScale, Variant.From(in NormalPrioBudgetInFrameTimeScale));
		info.AddProperty(PropertyName._currentTargetDeltaTime, Variant.From(in _currentTargetDeltaTime));
		info.AddProperty(PropertyName._targetDeltaTimeTimer, Variant.From(in _targetDeltaTimeTimer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HighPrioBudgetInFrameTimeScale, out var value))
		{
			HighPrioBudgetInFrameTimeScale = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NormalPrioBudgetInFrameTimeScale, out var value2))
		{
			NormalPrioBudgetInFrameTimeScale = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentTargetDeltaTime, out var value3))
		{
			_currentTargetDeltaTime = value3.As<double>();
		}
		if (info.TryGetProperty(PropertyName._targetDeltaTimeTimer, out var value4))
		{
			_targetDeltaTimeTimer = value4.As<double>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
