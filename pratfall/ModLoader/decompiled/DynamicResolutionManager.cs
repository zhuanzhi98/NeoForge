using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/performance/DynamicResolutionManager.cs")]
public class DynamicResolutionManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName GetCurrentScale = "GetCurrentScale";

		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName Enable = "Enable";

		public static readonly StringName Disable = "Disable";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName TargetFrameMs = "TargetFrameMs";

		public static readonly StringName MinScale = "MinScale";

		public static readonly StringName MaxScale = "MaxScale";

		public static readonly StringName Response = "Response";

		public static readonly StringName MaxDelta = "MaxDelta";

		public static readonly StringName Smoothing = "Smoothing";

		public static readonly StringName UpdateInterval = "UpdateInterval";

		public static readonly StringName HysteresisMs = "HysteresisMs";

		public static readonly StringName ScalingMode = "ScalingMode";

		public static readonly StringName _isEnabled = "_isEnabled";

		public static readonly StringName _smoothedGpuTime = "_smoothedGpuTime";

		public static readonly StringName _currentScale = "_currentScale";

		public static readonly StringName _timer = "_timer";

		public static readonly StringName _defaultScale = "_defaultScale";

		public static readonly StringName _defaultScalingMode = "_defaultScalingMode";

		public static readonly StringName _viewportRid = "_viewportRid";

		public static readonly StringName _viewport = "_viewport";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static DynamicResolutionManager Instance;

	[Export(PropertyHint.None, "")]
	public double TargetFrameMs = 16.6;

	[Export(PropertyHint.None, "")]
	public double MinScale = 0.65;

	[Export(PropertyHint.None, "")]
	public double MaxScale = 1.0;

	[Export(PropertyHint.None, "")]
	public double Response = 0.04;

	[Export(PropertyHint.None, "")]
	public double MaxDelta = 0.02;

	[Export(PropertyHint.None, "")]
	public double Smoothing = 0.2;

	[Export(PropertyHint.None, "")]
	public double UpdateInterval = 0.2;

	[Export(PropertyHint.None, "")]
	public double HysteresisMs = 1.0;

	[Export(PropertyHint.None, "")]
	public Viewport.Scaling3DModeEnum ScalingMode = Viewport.Scaling3DModeEnum.Fsr;

	private bool _isEnabled;

	private double _smoothedGpuTime;

	private double _currentScale;

	private double _timer;

	private float _defaultScale;

	private Viewport.Scaling3DModeEnum _defaultScalingMode;

	private Rid _viewportRid;

	private Viewport _viewport;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
		SetProcessMode(ProcessModeEnum.Always);
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_timer += delta;
		if (!(_timer < UpdateInterval))
		{
			_timer = 0.0;
			double to = RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewportRid);
			_smoothedGpuTime = Mathf.Lerp(_smoothedGpuTime, to, Smoothing);
			double num = _smoothedGpuTime - TargetFrameMs;
			if (Mathf.Abs(num) > HysteresisMs)
			{
				double num2 = Mathf.Clamp(_currentScale - num * Response - _currentScale, 0.0 - MaxDelta, MaxDelta);
				_currentScale += num2;
				_currentScale = Mathf.Clamp(_currentScale, MinScale, MaxScale);
				_viewport.Scaling3DScale = (float)_currentScale;
				_viewport.Scaling3DMode = ((_currentScale < 1.0) ? ScalingMode : _defaultScalingMode);
			}
		}
	}

	public double GetCurrentScale()
	{
		return _currentScale;
	}

	public bool IsEnabled()
	{
		return _isEnabled;
	}

	public bool Enable(Viewport viewport = null)
	{
		if (_isEnabled)
		{
			return false;
		}
		_viewport = (viewport.IsValid() ? viewport : GetViewport());
		if (!_viewport.IsValid())
		{
			return false;
		}
		_isEnabled = true;
		_viewportRid = _viewport.GetViewportRid();
		_defaultScale = _viewport.Scaling3DScale;
		_defaultScalingMode = _viewport.Scaling3DMode;
		_currentScale = _defaultScale;
		_smoothedGpuTime = TargetFrameMs;
		_timer = 0.0;
		RenderingServer.ViewportSetMeasureRenderTime(_viewportRid, enable: true);
		SetProcess(enable: true);
		return true;
	}

	public bool Disable()
	{
		if (!_isEnabled)
		{
			return false;
		}
		RenderingServer.ViewportSetMeasureRenderTime(_viewportRid, enable: false);
		_isEnabled = false;
		_smoothedGpuTime = TargetFrameMs;
		_timer = 0.0;
		_currentScale = _defaultScale;
		if (_viewport.IsValid())
		{
			_viewport.Scaling3DScale = _defaultScale;
			_viewport.Scaling3DMode = _defaultScalingMode;
			_viewport = null;
		}
		_viewportRid = default(Rid);
		SetProcess(enable: false);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetCurrentScale, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsEnabled, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Enable, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "viewport", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Viewport"), exported: false)
			}, null),
			new MethodInfo(MethodName.Disable, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetCurrentScale && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<double>(GetCurrentScale());
			return true;
		}
		if (method == MethodName.IsEnabled && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsEnabled());
			return true;
		}
		if (method == MethodName.Enable && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(Enable(VariantUtils.ConvertTo<Viewport>(in args[0])));
			return true;
		}
		if (method == MethodName.Disable && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(Disable());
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.GetCurrentScale)
		{
			return true;
		}
		if (method == MethodName.IsEnabled)
		{
			return true;
		}
		if (method == MethodName.Enable)
		{
			return true;
		}
		if (method == MethodName.Disable)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TargetFrameMs)
		{
			TargetFrameMs = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.MinScale)
		{
			MinScale = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.MaxScale)
		{
			MaxScale = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.Response)
		{
			Response = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.MaxDelta)
		{
			MaxDelta = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.Smoothing)
		{
			Smoothing = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.UpdateInterval)
		{
			UpdateInterval = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.HysteresisMs)
		{
			HysteresisMs = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.ScalingMode)
		{
			ScalingMode = VariantUtils.ConvertTo<Viewport.Scaling3DModeEnum>(in value);
			return true;
		}
		if (name == PropertyName._isEnabled)
		{
			_isEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._smoothedGpuTime)
		{
			_smoothedGpuTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._currentScale)
		{
			_currentScale = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._timer)
		{
			_timer = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._defaultScale)
		{
			_defaultScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._defaultScalingMode)
		{
			_defaultScalingMode = VariantUtils.ConvertTo<Viewport.Scaling3DModeEnum>(in value);
			return true;
		}
		if (name == PropertyName._viewportRid)
		{
			_viewportRid = VariantUtils.ConvertTo<Rid>(in value);
			return true;
		}
		if (name == PropertyName._viewport)
		{
			_viewport = VariantUtils.ConvertTo<Viewport>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.TargetFrameMs)
		{
			value = VariantUtils.CreateFrom(in TargetFrameMs);
			return true;
		}
		if (name == PropertyName.MinScale)
		{
			value = VariantUtils.CreateFrom(in MinScale);
			return true;
		}
		if (name == PropertyName.MaxScale)
		{
			value = VariantUtils.CreateFrom(in MaxScale);
			return true;
		}
		if (name == PropertyName.Response)
		{
			value = VariantUtils.CreateFrom(in Response);
			return true;
		}
		if (name == PropertyName.MaxDelta)
		{
			value = VariantUtils.CreateFrom(in MaxDelta);
			return true;
		}
		if (name == PropertyName.Smoothing)
		{
			value = VariantUtils.CreateFrom(in Smoothing);
			return true;
		}
		if (name == PropertyName.UpdateInterval)
		{
			value = VariantUtils.CreateFrom(in UpdateInterval);
			return true;
		}
		if (name == PropertyName.HysteresisMs)
		{
			value = VariantUtils.CreateFrom(in HysteresisMs);
			return true;
		}
		if (name == PropertyName.ScalingMode)
		{
			value = VariantUtils.CreateFrom(in ScalingMode);
			return true;
		}
		if (name == PropertyName._isEnabled)
		{
			value = VariantUtils.CreateFrom(in _isEnabled);
			return true;
		}
		if (name == PropertyName._smoothedGpuTime)
		{
			value = VariantUtils.CreateFrom(in _smoothedGpuTime);
			return true;
		}
		if (name == PropertyName._currentScale)
		{
			value = VariantUtils.CreateFrom(in _currentScale);
			return true;
		}
		if (name == PropertyName._timer)
		{
			value = VariantUtils.CreateFrom(in _timer);
			return true;
		}
		if (name == PropertyName._defaultScale)
		{
			value = VariantUtils.CreateFrom(in _defaultScale);
			return true;
		}
		if (name == PropertyName._defaultScalingMode)
		{
			value = VariantUtils.CreateFrom(in _defaultScalingMode);
			return true;
		}
		if (name == PropertyName._viewportRid)
		{
			value = VariantUtils.CreateFrom(in _viewportRid);
			return true;
		}
		if (name == PropertyName._viewport)
		{
			value = VariantUtils.CreateFrom(in _viewport);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.TargetFrameMs, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Response, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDelta, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Smoothing, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.UpdateInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HysteresisMs, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.ScalingMode, PropertyHint.Enum, "Bilinear,Fsr,Fsr2,MetalfxSpatial,MetalfxTemporal,Max", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._smoothedGpuTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentScale, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._defaultScale, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._defaultScalingMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rid, PropertyName._viewportRid, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._viewport, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TargetFrameMs, Variant.From(in TargetFrameMs));
		info.AddProperty(PropertyName.MinScale, Variant.From(in MinScale));
		info.AddProperty(PropertyName.MaxScale, Variant.From(in MaxScale));
		info.AddProperty(PropertyName.Response, Variant.From(in Response));
		info.AddProperty(PropertyName.MaxDelta, Variant.From(in MaxDelta));
		info.AddProperty(PropertyName.Smoothing, Variant.From(in Smoothing));
		info.AddProperty(PropertyName.UpdateInterval, Variant.From(in UpdateInterval));
		info.AddProperty(PropertyName.HysteresisMs, Variant.From(in HysteresisMs));
		info.AddProperty(PropertyName.ScalingMode, Variant.From(in ScalingMode));
		info.AddProperty(PropertyName._isEnabled, Variant.From(in _isEnabled));
		info.AddProperty(PropertyName._smoothedGpuTime, Variant.From(in _smoothedGpuTime));
		info.AddProperty(PropertyName._currentScale, Variant.From(in _currentScale));
		info.AddProperty(PropertyName._timer, Variant.From(in _timer));
		info.AddProperty(PropertyName._defaultScale, Variant.From(in _defaultScale));
		info.AddProperty(PropertyName._defaultScalingMode, Variant.From(in _defaultScalingMode));
		info.AddProperty(PropertyName._viewportRid, Variant.From(in _viewportRid));
		info.AddProperty(PropertyName._viewport, Variant.From(in _viewport));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TargetFrameMs, out var value))
		{
			TargetFrameMs = value.As<double>();
		}
		if (info.TryGetProperty(PropertyName.MinScale, out var value2))
		{
			MinScale = value2.As<double>();
		}
		if (info.TryGetProperty(PropertyName.MaxScale, out var value3))
		{
			MaxScale = value3.As<double>();
		}
		if (info.TryGetProperty(PropertyName.Response, out var value4))
		{
			Response = value4.As<double>();
		}
		if (info.TryGetProperty(PropertyName.MaxDelta, out var value5))
		{
			MaxDelta = value5.As<double>();
		}
		if (info.TryGetProperty(PropertyName.Smoothing, out var value6))
		{
			Smoothing = value6.As<double>();
		}
		if (info.TryGetProperty(PropertyName.UpdateInterval, out var value7))
		{
			UpdateInterval = value7.As<double>();
		}
		if (info.TryGetProperty(PropertyName.HysteresisMs, out var value8))
		{
			HysteresisMs = value8.As<double>();
		}
		if (info.TryGetProperty(PropertyName.ScalingMode, out var value9))
		{
			ScalingMode = value9.As<Viewport.Scaling3DModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._isEnabled, out var value10))
		{
			_isEnabled = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._smoothedGpuTime, out var value11))
		{
			_smoothedGpuTime = value11.As<double>();
		}
		if (info.TryGetProperty(PropertyName._currentScale, out var value12))
		{
			_currentScale = value12.As<double>();
		}
		if (info.TryGetProperty(PropertyName._timer, out var value13))
		{
			_timer = value13.As<double>();
		}
		if (info.TryGetProperty(PropertyName._defaultScale, out var value14))
		{
			_defaultScale = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName._defaultScalingMode, out var value15))
		{
			_defaultScalingMode = value15.As<Viewport.Scaling3DModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._viewportRid, out var value16))
		{
			_viewportRid = value16.As<Rid>();
		}
		if (info.TryGetProperty(PropertyName._viewport, out var value17))
		{
			_viewport = value17.As<Viewport>();
		}
	}
}
