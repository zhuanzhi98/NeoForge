using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/job_system/JobManager.cs")]
public class JobManager : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnReady = "OnReady";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName ClearQueue = "ClearQueue";

		public static readonly StringName GetLastJobId = "GetLastJobId";

		public static readonly StringName GetQueueCount = "GetQueueCount";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName _lastJobId = "_lastJobId";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static JobManager Instance;

	private readonly List<Job> _jobQueue = new List<Job>(64);

	private uint _lastJobId;

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnReady()
	{
		base.ProcessPriority = 10000;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public void OnUpdate(double delta)
	{
		for (int i = 0; i < _jobQueue.Count; i++)
		{
			Job job = _jobQueue[i];
			if (job != null && job.IsInQueue)
			{
				if (job.JobUpdateCallback != null)
				{
					try
					{
						object target = job.JobUpdateCallback.Target;
						if (target is GodotObject godotObject)
						{
							if (godotObject.IsValid())
							{
								job.JobUpdateCallback(job.Handle, delta);
							}
						}
						else if (target != null)
						{
							job.JobUpdateCallback(job.Handle, delta);
						}
					}
					catch
					{
					}
				}
				else
				{
					CancelJob(job);
				}
			}
			else
			{
				_jobQueue.RemoveAt(i);
				i--;
			}
		}
	}

	public JobHandle AddJob(Job job)
	{
		_lastJobId++;
		job.Handle = new JobHandle(_lastJobId);
		job.IsInQueue = true;
		_jobQueue.Add(job);
		return job.Handle;
	}

	public void CancelJob(ref JobHandle handle)
	{
		if (handle.IsValid())
		{
			Job job = GetJob(handle);
			CancelJob(job);
			handle = JobHandle.Invalid;
		}
	}

	public void CompleteJob(ref JobHandle handle)
	{
		if (handle.IsValid())
		{
			Job job = GetJob(handle);
			CompleteJob(job);
			handle = JobHandle.Invalid;
		}
	}

	public void CancelJob(Job job)
	{
		if (job == null || !job.IsInQueue)
		{
			return;
		}
		if (job.JobCancelCallback != null)
		{
			try
			{
				object target = job.JobCancelCallback.Target;
				if (target is GodotObject godotObject)
				{
					if (godotObject.IsValid())
					{
						job.JobCancelCallback(job.Handle);
					}
				}
				else if (target != null)
				{
					job.JobCancelCallback(job.Handle);
				}
			}
			catch
			{
			}
		}
		job.Handle = JobHandle.Invalid;
		job.IsInQueue = false;
		job.OnRemovedFromQueue();
	}

	public void CompleteJob(Job job)
	{
		if (job == null || !job.IsInQueue)
		{
			return;
		}
		if (job.JobCompleteCallback != null)
		{
			try
			{
				object target = job.JobCompleteCallback.Target;
				if (target is GodotObject godotObject)
				{
					if (godotObject.IsValid())
					{
						job.JobCompleteCallback(job.Handle);
					}
				}
				else if (target != null)
				{
					job.JobCompleteCallback(job.Handle);
				}
			}
			catch
			{
			}
		}
		job.Handle = JobHandle.Invalid;
		job.IsInQueue = false;
		job.OnRemovedFromQueue();
	}

	public void ClearQueue()
	{
		for (int num = _jobQueue.Count - 1; num >= 0; num--)
		{
			Job.Cancel(ref _jobQueue[num].Handle);
		}
		_jobQueue.Clear();
	}

	public bool IsInQueue(JobHandle handle)
	{
		if (!handle.IsValid())
		{
			return false;
		}
		foreach (Job item in _jobQueue)
		{
			if (item.Handle.Id == handle.Id)
			{
				return true;
			}
		}
		return false;
	}

	private Job GetJob(JobHandle handle)
	{
		if (!handle.IsValid())
		{
			return null;
		}
		foreach (Job item in _jobQueue)
		{
			if (item.Handle.Id == handle.Id)
			{
				return item;
			}
		}
		return null;
	}

	public uint GetLastJobId()
	{
		return _lastJobId;
	}

	public ReadOnlyCollection<Job> GetQueue()
	{
		return _jobQueue.AsReadOnly();
	}

	public int GetQueueCount()
	{
		return _jobQueue.Count;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearQueue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetLastJobId, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetQueueCount, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEnterTree && args.Count == 0)
		{
			OnEnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearQueue && args.Count == 0)
		{
			ClearQueue();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetLastJobId && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<uint>(GetLastJobId());
			return true;
		}
		if (method == MethodName.GetQueueCount && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetQueueCount());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnEnterTree)
		{
			return true;
		}
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.ClearQueue)
		{
			return true;
		}
		if (method == MethodName.GetLastJobId)
		{
			return true;
		}
		if (method == MethodName.GetQueueCount)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._lastJobId)
		{
			_lastJobId = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._lastJobId)
		{
			value = VariantUtils.CreateFrom(in _lastJobId);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName._lastJobId, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._lastJobId, Variant.From(in _lastJobId));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._lastJobId, out var value))
		{
			_lastJobId = value.As<uint>();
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
