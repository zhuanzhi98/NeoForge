using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/DeferredManager.cs")]
public class DeferredManager : Node
{
	private struct ScheduledDestroyTarget
	{
		public double Time;

		public Node Target;
	}

	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName ScheduleDestroy = "ScheduleDestroy";

		public static readonly StringName Invoke = "Invoke";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName _methodName = "_methodName";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static DeferredManager Instance;

	private readonly StringName _methodName = new StringName("Invoke");

	private readonly List<ScheduledDestroyTarget> _timedDestroy = new List<ScheduledDestroyTarget>(16);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		for (int num = _timedDestroy.Count - 1; num >= 0; num--)
		{
			ScheduledDestroyTarget value = _timedDestroy[num];
			value.Time -= delta;
			if (value.Time <= 0.0)
			{
				if (value.Target.IsValid())
				{
					value.Target.QueueFree();
				}
				_timedDestroy.RemoveAt(num);
			}
			else
			{
				_timedDestroy[num] = value;
			}
		}
	}

	public void ScheduleDestroy(double time, Node target)
	{
		_timedDestroy.Add(new ScheduledDestroyTarget
		{
			Time = time,
			Target = target
		});
	}

	public void Schedule(Action action)
	{
		CallDeferred(_methodName, Callable.From(action));
	}

	private void Invoke(Callable action)
	{
		action.Call();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ScheduleDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "target", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.Invoke, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Callable, "action", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ScheduleDestroy && args.Count == 2)
		{
			ScheduleDestroy(VariantUtils.ConvertTo<double>(in args[0]), VariantUtils.ConvertTo<Node>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Invoke && args.Count == 1)
		{
			Invoke(VariantUtils.ConvertTo<Callable>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.ScheduleDestroy)
		{
			return true;
		}
		if (method == MethodName.Invoke)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._methodName)
		{
			value = VariantUtils.CreateFrom(in _methodName);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.StringName, PropertyName._methodName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
