using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/debug/performance/monitors/PerformanceMonitorBase.cs")]
public abstract class PerformanceMonitorBase : RefCounted
{
	public new class MethodName : RefCounted.MethodName
	{
		public static readonly StringName UpdateMonitor = "UpdateMonitor";

		public static readonly StringName Add = "Add";

		public static readonly StringName Remove = "Remove";
	}

	public new class PropertyName : RefCounted.PropertyName
	{
		public static readonly StringName MonitorType = "MonitorType";

		public static readonly StringName MonitorName = "MonitorName";

		public static readonly StringName _monitorName = "_monitorName";

		public static readonly StringName _isAdded = "_isAdded";
	}

	public new class SignalName : RefCounted.SignalName
	{
	}

	private static readonly StringName UpdateName = new StringName("UpdateMonitor");

	private StringName _monitorName;

	private bool _isAdded;

	public abstract PerformanceMonitorType MonitorType { get; }

	public abstract StringName MonitorName { get; }

	protected abstract double UpdateMonitor();

	public void Add()
	{
		if (!_isAdded)
		{
			_isAdded = true;
			if (_monitorName == null)
			{
				_monitorName = MonitorName;
			}
			Performance.AddCustomMonitor(_monitorName, new Callable(this, UpdateName), null, Performance.MonitorType.Quantity);
		}
	}

	public void Remove()
	{
		if (_isAdded)
		{
			_isAdded = false;
			Performance.RemoveCustomMonitor(_monitorName);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.UpdateMonitor, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Add, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Remove, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.Add && args.Count == 0)
		{
			Add();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Remove && args.Count == 0)
		{
			Remove();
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
		if (method == MethodName.Add)
		{
			return true;
		}
		if (method == MethodName.Remove)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._monitorName)
		{
			_monitorName = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName._isAdded)
		{
			_isAdded = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName._monitorName)
		{
			value = VariantUtils.CreateFrom(in _monitorName);
			return true;
		}
		if (name == PropertyName._isAdded)
		{
			value = VariantUtils.CreateFrom(in _isAdded);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.StringName, PropertyName._monitorName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isAdded, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.MonitorType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName.MonitorName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._monitorName, Variant.From(in _monitorName));
		info.AddProperty(PropertyName._isAdded, Variant.From(in _isAdded));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._monitorName, out var value))
		{
			_monitorName = value.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName._isAdded, out var value2))
		{
			_isAdded = value2.As<bool>();
		}
	}
}
