using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using System.Text.Json;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using ImGuiNET;

[ScriptPath("res://addons/tdd_shared_code/debug/performance/PerformanceMonitorUIController.cs")]
public class PerformanceMonitorUIController : Node
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName Create = "Create";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName Start = "Start";

		public static readonly StringName Stop = "Stop";

		public static readonly StringName SetLimitSamples = "SetLimitSamples";

		public static readonly StringName SetMaxSamples = "SetMaxSamples";

		public static readonly StringName EnableMonitor = "EnableMonitor";

		public static readonly StringName DisableMonitor = "DisableMonitor";

		public static readonly StringName IsMonitored = "IsMonitored";

		public static readonly StringName GetMonitorValue = "GetMonitorValue";

		public static readonly StringName DrawGui = "DrawGui";

		public static readonly StringName WriteToFile = "WriteToFile";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName ShowUi = "ShowUi";

		public static readonly StringName LimitSamples = "LimitSamples";

		public static readonly StringName MaxSamples = "MaxSamples";

		public static readonly StringName IsRunning = "IsRunning";

		public static readonly StringName _isRunning = "_isRunning";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static PerformanceMonitorUIController Instance;

	private bool _isRunning;

	private readonly HashSet<PerformanceMonitorType> _enabledMonitorTypes = new HashSet<PerformanceMonitorType>(16);

	private readonly Dictionary<PerformanceMonitorType, List<double>> _performanceValues = new Dictionary<PerformanceMonitorType, List<double>>();

	private readonly Dictionary<PerformanceMonitorType, float[]> _plotScratch = new Dictionary<PerformanceMonitorType, float[]>();

	private readonly Dictionary<PerformanceMonitorType, PerformanceMonitorBase> _customMonitors = new Dictionary<PerformanceMonitorType, PerformanceMonitorBase>(16);

	public bool ShowUi { get; set; } = true;

	public bool LimitSamples { get; private set; } = true;

	public int MaxSamples { get; private set; } = 600;

	public bool IsRunning => _isRunning;

	public static void Create(Node parent = null)
	{
		if (!Instance.IsValid())
		{
			if (!parent.IsValid())
			{
				parent = Game.RootNode;
			}
			Instance = new PerformanceMonitorUIController();
			Instance.Name = new StringName("PerformanceMonitorUIController");
			parent.AddChild(Instance, forceReadableName: false, InternalMode.Disabled);
			Instance.ProcessMode = ProcessModeEnum.Disabled;
			PerformanceAllocMonitor performanceAllocMonitor = new PerformanceAllocMonitor();
			performanceAllocMonitor.Add();
			Instance._customMonitors[performanceAllocMonitor.MonitorType] = performanceAllocMonitor;
			PerformanceGcTimingMonitor performanceGcTimingMonitor = new PerformanceGcTimingMonitor();
			performanceGcTimingMonitor.Add();
			Instance._customMonitors[performanceGcTimingMonitor.MonitorType] = performanceGcTimingMonitor;
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		foreach (PerformanceMonitorType enabledMonitorType in _enabledMonitorTypes)
		{
			double monitorValue = GetMonitorValue(enabledMonitorType);
			_performanceValues[enabledMonitorType].Add(monitorValue);
		}
		if (ShowUi)
		{
			DrawGui();
		}
	}

	public void Start()
	{
		if (_isRunning)
		{
			return;
		}
		_isRunning = true;
		Instance.ProcessMode = ProcessModeEnum.Always;
		foreach (PerformanceMonitorType key in _performanceValues.Keys)
		{
			_performanceValues[key].Clear();
		}
	}

	public void Stop()
	{
		if (_isRunning)
		{
			_isRunning = false;
			Instance.ProcessMode = ProcessModeEnum.Disabled;
		}
	}

	public void SetLimitSamples(bool value)
	{
		LimitSamples = value;
	}

	public void SetMaxSamples(int value)
	{
		MaxSamples = value;
	}

	public void EnableMonitor(PerformanceMonitorType monitorType)
	{
		if (_enabledMonitorTypes.Add(monitorType) && !_performanceValues.ContainsKey(monitorType))
		{
			_performanceValues[monitorType] = new List<double>();
		}
	}

	public void DisableMonitor(PerformanceMonitorType monitorType)
	{
		if (_enabledMonitorTypes.Remove(monitorType))
		{
			_performanceValues[monitorType].Clear();
		}
	}

	public bool IsMonitored(PerformanceMonitorType monitorType)
	{
		return _enabledMonitorTypes.Contains(monitorType);
	}

	public double GetMonitorValue(PerformanceMonitorType monitorType)
	{
		if ((int)monitorType < 1000)
		{
			return Performance.GetMonitor((Performance.Monitor)monitorType);
		}
		if (_customMonitors.TryGetValue(monitorType, out var value))
		{
			return Performance.GetCustomMonitor(value.MonitorName).AsDouble();
		}
		return 0.0;
	}

	private void DrawGui()
	{
		ImGui.SetNextWindowPos(new System.Numerics.Vector2(0f, 0f), ImGuiCond.Always);
		ImGui.Begin("Performance Monitor", ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.AlwaysAutoResize);
		foreach (PerformanceMonitorType enabledMonitorType in _enabledMonitorTypes)
		{
			if (_performanceValues.TryGetValue(enabledMonitorType, out var value) && value.Count > 1)
			{
				if (value.Count > 0)
				{
					List<double> list = value;
					double value2 = list[list.Count - 1];
					ImGui.Text($"{enabledMonitorType} = {value2:0.###}");
				}
				int count = value.Count;
				int num = (LimitSamples ? Math.Max(0, count - MaxSamples) : 0);
				int num2 = count - num;
				if (!_plotScratch.TryGetValue(enabledMonitorType, out var value3) || value3.Length < num2)
				{
					value3 = new float[Math.Max(MaxSamples, num2)];
					_plotScratch[enabledMonitorType] = value3;
				}
				for (int i = 0; i < num2; i++)
				{
					value3[i] = (float)value[num + i];
				}
				float num3 = value3[0];
				float num4 = value3[0];
				for (int j = 1; j < num2; j++)
				{
					float num5 = value3[j];
					if (num5 < num3)
					{
						num3 = num5;
					}
					if (num5 > num4)
					{
						num4 = num5;
					}
				}
				float num6 = (num4 - num3) * 0.05f;
				if (num6 <= 0f)
				{
					num6 = 0.001f;
				}
				ImGui.PlotLines($"##plot_{enabledMonitorType}", ref value3[0], num2, 0, null, num3 - num6, num4 + num6, new System.Numerics.Vector2(320f, 60f));
			}
			ImGui.Separator();
		}
		ImGui.End();
	}

	public void WriteToFile(string filePath)
	{
		string text = JsonSerializer.Serialize(_performanceValues, PeformanceValuesSourceGenerationContext.Default.DictionaryPerformanceMonitorTypeListDouble);
		using FileAccess fileAccess = FileAccess.Open(filePath, FileAccess.ModeFlags.Write);
		fileAccess?.StoreString(text);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(MethodName.Create, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Start, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Stop, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetLimitSamples, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetMaxSamples, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.EnableMonitor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "monitorType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DisableMonitor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "monitorType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsMonitored, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "monitorType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetMonitorValue, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "monitorType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DrawGui, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.WriteToFile, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "filePath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Create && args.Count == 1)
		{
			Create(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Start && args.Count == 0)
		{
			Start();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Stop && args.Count == 0)
		{
			Stop();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLimitSamples && args.Count == 1)
		{
			SetLimitSamples(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetMaxSamples && args.Count == 1)
		{
			SetMaxSamples(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableMonitor && args.Count == 1)
		{
			EnableMonitor(VariantUtils.ConvertTo<PerformanceMonitorType>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DisableMonitor && args.Count == 1)
		{
			DisableMonitor(VariantUtils.ConvertTo<PerformanceMonitorType>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsMonitored && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsMonitored(VariantUtils.ConvertTo<PerformanceMonitorType>(in args[0])));
			return true;
		}
		if (method == MethodName.GetMonitorValue && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<double>(GetMonitorValue(VariantUtils.ConvertTo<PerformanceMonitorType>(in args[0])));
			return true;
		}
		if (method == MethodName.DrawGui && args.Count == 0)
		{
			DrawGui();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.WriteToFile && args.Count == 1)
		{
			WriteToFile(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Create && args.Count == 1)
		{
			Create(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Create)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.Start)
		{
			return true;
		}
		if (method == MethodName.Stop)
		{
			return true;
		}
		if (method == MethodName.SetLimitSamples)
		{
			return true;
		}
		if (method == MethodName.SetMaxSamples)
		{
			return true;
		}
		if (method == MethodName.EnableMonitor)
		{
			return true;
		}
		if (method == MethodName.DisableMonitor)
		{
			return true;
		}
		if (method == MethodName.IsMonitored)
		{
			return true;
		}
		if (method == MethodName.GetMonitorValue)
		{
			return true;
		}
		if (method == MethodName.DrawGui)
		{
			return true;
		}
		if (method == MethodName.WriteToFile)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ShowUi)
		{
			ShowUi = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LimitSamples)
		{
			LimitSamples = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MaxSamples)
		{
			MaxSamples = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._isRunning)
		{
			_isRunning = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.ShowUi)
		{
			from = ShowUi;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.LimitSamples)
		{
			from = LimitSamples;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.MaxSamples)
		{
			value = VariantUtils.CreateFrom<int>(MaxSamples);
			return true;
		}
		if (name == PropertyName.IsRunning)
		{
			from = IsRunning;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName._isRunning)
		{
			value = VariantUtils.CreateFrom(in _isRunning);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowUi, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LimitSamples, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxSamples, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsRunning, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isRunning, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ShowUi, Variant.From<bool>(ShowUi));
		info.AddProperty(PropertyName.LimitSamples, Variant.From<bool>(LimitSamples));
		info.AddProperty(PropertyName.MaxSamples, Variant.From<int>(MaxSamples));
		info.AddProperty(PropertyName._isRunning, Variant.From(in _isRunning));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ShowUi, out var value))
		{
			ShowUi = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LimitSamples, out var value2))
		{
			LimitSamples = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MaxSamples, out var value3))
		{
			MaxSamples = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName._isRunning, out var value4))
		{
			_isRunning = value4.As<bool>();
		}
	}
}
