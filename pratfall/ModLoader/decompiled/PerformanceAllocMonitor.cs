using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/debug/performance/monitors/PerformanceAllocMonitor.cs")]
public class PerformanceAllocMonitor : PerformanceMonitorBase
{
	public new class MethodName : PerformanceMonitorBase.MethodName
	{
		public new static readonly StringName UpdateMonitor = "UpdateMonitor";
	}

	public new class PropertyName : PerformanceMonitorBase.PropertyName
	{
		public new static readonly StringName MonitorType = "MonitorType";

		public new static readonly StringName MonitorName = "MonitorName";
	}

	public new class SignalName : PerformanceMonitorBase.SignalName
	{
	}

	private static readonly StringName CachedMonitorName = new StringName("QuadHead/TotalAllocatedBytes");

	public override PerformanceMonitorType MonitorType => PerformanceMonitorType.QuadHeadTotalAllocatedBytes;

	public override StringName MonitorName => CachedMonitorName;

	protected override double UpdateMonitor()
	{
		return GC.GetTotalAllocatedBytes();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.UpdateMonitor, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.UpdateMonitor)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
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
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.MonitorType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName.MonitorName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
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
