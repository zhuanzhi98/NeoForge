using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/debug/performance/monitors/PerformanceGcTimingMonitor.cs")]
public class PerformanceGcTimingMonitor : PerformanceMonitorBase
{
	public new class MethodName : PerformanceMonitorBase.MethodName
	{
		public new static readonly StringName UpdateMonitor = "UpdateMonitor";

		public static readonly StringName SetupListener = "SetupListener";
	}

	public new class PropertyName : PerformanceMonitorBase.PropertyName
	{
		public new static readonly StringName MonitorType = "MonitorType";

		public new static readonly StringName MonitorName = "MonitorName";

		public static readonly StringName _cgTime = "_cgTime";
	}

	public new class SignalName : PerformanceMonitorBase.SignalName
	{
	}

	private static readonly StringName CachedMonitorName = new StringName("QuadHead/GcTiming");

	private GcTimingListener _gcListener;

	private double _cgTime;

	public override PerformanceMonitorType MonitorType => PerformanceMonitorType.QuadHeadGcTiming;

	public override StringName MonitorName => CachedMonitorName;

	protected override double UpdateMonitor()
	{
		SetupListener();
		double cgTime = _cgTime;
		_cgTime = 0.0;
		return cgTime;
	}

	private void SetupListener()
	{
		if (_gcListener == null)
		{
			_gcListener = new GcTimingListener();
			_gcListener.OnGcTiming += delegate(GcTimingListener.GcTiming t)
			{
				_cgTime += t.DurationSeconds * 1000000.0;
			};
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.UpdateMonitor, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupListener, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.UpdateMonitor && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<double>(UpdateMonitor());
			return true;
		}
		if (method == MethodName.SetupListener && args.Count == 0)
		{
			SetupListener();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.UpdateMonitor)
		{
			return true;
		}
		if (method == MethodName.SetupListener)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._cgTime)
		{
			_cgTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MonitorType)
		{
			value = VariantUtils.CreateFrom<PerformanceMonitorType>(MonitorType);
			return true;
		}
		if (name == PropertyName.MonitorName)
		{
			value = VariantUtils.CreateFrom<StringName>(MonitorName);
			return true;
		}
		if (name == PropertyName._cgTime)
		{
			value = VariantUtils.CreateFrom(in _cgTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName._cgTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.MonitorType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName.MonitorName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._cgTime, Variant.From(in _cgTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._cgTime, out var value))
		{
			_cgTime = value.As<double>();
		}
	}
}
