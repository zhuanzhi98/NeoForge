using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/SliderUIControl.cs")]
public class SliderUIControl : UIControlBase
{
	public new class MethodName : UIControlBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public static readonly StringName SetValues = "SetValues";

		public static readonly StringName SetCurrentValue = "SetCurrentValue";

		public static readonly StringName SetDefaultValue = "SetDefaultValue";

		public new static readonly StringName ApplyDefaultValue = "ApplyDefaultValue";

		public static readonly StringName UpdateChangedRect = "UpdateChangedRect";

		public static readonly StringName OnValueEditLostFocus = "OnValueEditLostFocus";

		public static readonly StringName OnSliderValueChanged = "OnSliderValueChanged";

		public static readonly StringName OnSliderDragEnded = "OnSliderDragEnded";

		public static readonly StringName OnValueEditEnded = "OnValueEditEnded";

		public new static readonly StringName SetEnabled = "SetEnabled";

		public static readonly StringName SanitizeFloatInput = "SanitizeFloatInput";
	}

	public new class PropertyName : UIControlBase.PropertyName
	{
		public static readonly StringName CurrentValue = "CurrentValue";

		public static readonly StringName Title = "Title";

		public static readonly StringName Value = "Value";

		public static readonly StringName Slider = "Slider";

		public static readonly StringName BackgroundRect = "BackgroundRect";

		public static readonly StringName ChangedControl = "ChangedControl";

		public static readonly StringName ShowGamepadControl = "ShowGamepadControl";

		public static readonly StringName ShowKeyboardControl = "ShowKeyboardControl";

		public static readonly StringName ShowDecimals = "ShowDecimals";

		public static readonly StringName ApplyChangedValueImmediately = "ApplyChangedValueImmediately";

		public static readonly StringName OverrideSliderWidth = "OverrideSliderWidth";

		public static readonly StringName MinSliderWidth = "MinSliderWidth";

		public static readonly StringName MinValue = "MinValue";

		public static readonly StringName MaxValue = "MaxValue";

		public static readonly StringName Step = "Step";

		public static readonly StringName _currentValue = "_currentValue";

		public static readonly StringName _defaultValue = "_defaultValue";

		public static readonly StringName _hadFocusLastFrame = "_hadFocusLastFrame";

		public static readonly StringName _format = "_format";

		public static readonly StringName _suffix = "_suffix";

		public static readonly StringName _sliderFocusMode = "_sliderFocusMode";

		public static readonly StringName _valueFocusMode = "_valueFocusMode";

		public static readonly StringName _lastInputSource = "_lastInputSource";
	}

	public new class SignalName : UIControlBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public LineEdit Value;

	[Export(PropertyHint.None, "")]
	public Slider Slider;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangedControl;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[Export(PropertyHint.None, "")]
	public bool ShowDecimals = true;

	[Export(PropertyHint.None, "")]
	public bool ApplyChangedValueImmediately = true;

	[ExportGroup("Layout Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool OverrideSliderWidth;

	[Export(PropertyHint.None, "")]
	public float MinSliderWidth = 500f;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float MinValue;

	[Export(PropertyHint.None, "")]
	public float MaxValue = 1f;

	[Export(PropertyHint.None, "")]
	public float Step = 0.1f;

	public Action<float> OnValueChanged;

	private float _currentValue;

	private float _defaultValue;

	private bool _hadFocusLastFrame;

	private string _format = "F0";

	private string _suffix;

	private FocusModeEnum _sliderFocusMode;

	private FocusModeEnum _valueFocusMode;

	private InputSource _lastInputSource;

	public float CurrentValue => _currentValue;

	public override void _Ready()
	{
		base._Ready();
		_sliderFocusMode = Slider.FocusMode;
		_valueFocusMode = Value.FocusMode;
		Slider.MouseEntered += base.GrabFocus;
		Value.MouseEntered += base.GrabFocus;
		if (OverrideSliderWidth)
		{
			Vector2 customMinimumSize = Slider.CustomMinimumSize;
			customMinimumSize.X = MinSliderWidth;
			Slider.CustomMinimumSize = customMinimumSize;
		}
		Slider.Step = Step;
		Slider.MinValue = MinValue;
		Slider.MaxValue = MaxValue;
		UpdateInputChange();
	}

	public void OnUIUpdate(double delta)
	{
		if (!base.IsEnabled)
		{
			return;
		}
		bool flag = HasFocus();
		if (flag)
		{
			if (Input.IsActionJustPressed(InputActions.UiLeft))
			{
				Slider.SetValue(_currentValue - Step);
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			else if (Input.IsActionJustPressed(InputActions.UiRight))
			{
				Slider.SetValue(_currentValue + Step);
				UISoundManager.Instance.Play(UISoundType.Click);
			}
		}
		if (flag != _hadFocusLastFrame)
		{
			if (flag)
			{
				BackgroundRect.Visible = true;
			}
			else
			{
				BackgroundRect.Visible = false;
			}
		}
		_hadFocusLastFrame = flag;
		UpdateInputChange();
	}

	public void UpdateInputChange()
	{
		InputSource lastInputSource = InputManager.LastInputSource;
		if (lastInputSource != _lastInputSource)
		{
			if (InputManager.IsInputSourceGamepad(lastInputSource))
			{
				ShowKeyboardControl.Visible = false;
				ShowGamepadControl.Visible = true;
			}
			if (InputManager.IsInputSourceKeyboardOrMouse(lastInputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
		}
	}

	public void SetValues(float min, float max, float step, string format = "F1", string suffix = null)
	{
		MinValue = min;
		MaxValue = max;
		Step = step;
		_format = format;
		_suffix = suffix;
		Slider.MinValue = MinValue;
		Slider.MaxValue = MaxValue;
		Slider.Step = Step;
	}

	public void SetCurrentValue(float val, bool sendNotification = true)
	{
		_currentValue = Mathf.Clamp(val, MinValue, MaxValue);
		string text = _currentValue.ToString(ShowDecimals ? _format : "F0");
		if (!string.IsNullOrEmpty(_suffix))
		{
			text += _suffix;
		}
		Value.Text = text;
		UpdateChangedRect();
		Slider.SetValueNoSignal(_currentValue);
		if (sendNotification)
		{
			OnValueChanged?.Invoke(_currentValue);
		}
	}

	public void SetDefaultValue(float defaultValue)
	{
		_defaultValue = defaultValue;
		UpdateChangedRect();
	}

	public override void ApplyDefaultValue()
	{
		SetCurrentValue(_defaultValue);
	}

	private void UpdateChangedRect()
	{
		ChangedControl.Visible = Math.Abs(_currentValue - _defaultValue) > 1E-06f;
	}

	public void OnValueEditLostFocus()
	{
		SetCurrentValue(_currentValue, sendNotification: false);
	}

	public void OnSliderValueChanged(float val)
	{
		SetCurrentValue(val, ApplyChangedValueImmediately);
		UISoundManager.Instance.Play(UISoundType.Click);
	}

	public void OnSliderDragEnded(bool valueChanged)
	{
		if (valueChanged)
		{
			SetCurrentValue(_currentValue);
		}
	}

	public void OnValueEditEnded(string newText)
	{
		string text = SanitizeFloatInput(newText);
		Value.Text = text;
		if (float.TryParse(text, out var result))
		{
			float val = Mathf.Clamp(result, MinValue, MaxValue);
			SetCurrentValue(val);
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		Slider.Editable = enabled;
		Slider.FocusMode = (enabled ? _sliderFocusMode : FocusModeEnum.None);
		Value.Editable = enabled;
		Value.FocusMode = (enabled ? _valueFocusMode : FocusModeEnum.None);
	}

	private string SanitizeFloatInput(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		string text = string.Empty;
		bool flag = false;
		foreach (char c in input)
		{
			if ((c == '.' || c == ',') && !flag)
			{
				text += c;
				flag = true;
			}
			else if (char.IsDigit(c))
			{
				text += c;
			}
		}
		return text;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(14)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetValues, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "min", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "max", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "step", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "format", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "suffix", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetCurrentValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "val", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sendNotification", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "defaultValue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateChangedRect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnValueEditLostFocus, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSliderValueChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "val", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnSliderDragEnded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "valueChanged", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnValueEditEnded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "newText", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SanitizeFloatInput, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "input", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInputChange && args.Count == 0)
		{
			UpdateInputChange();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetValues && args.Count == 5)
		{
			SetValues(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<string>(in args[3]), VariantUtils.ConvertTo<string>(in args[4]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCurrentValue && args.Count == 2)
		{
			SetCurrentValue(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetDefaultValue && args.Count == 1)
		{
			SetDefaultValue(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyDefaultValue && args.Count == 0)
		{
			ApplyDefaultValue();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateChangedRect && args.Count == 0)
		{
			UpdateChangedRect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnValueEditLostFocus && args.Count == 0)
		{
			OnValueEditLostFocus();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSliderValueChanged && args.Count == 1)
		{
			OnSliderValueChanged(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSliderDragEnded && args.Count == 1)
		{
			OnSliderDragEnded(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnValueEditEnded && args.Count == 1)
		{
			OnValueEditEnded(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetEnabled && args.Count == 1)
		{
			SetEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SanitizeFloatInput && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(SanitizeFloatInput(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.UpdateInputChange)
		{
			return true;
		}
		if (method == MethodName.SetValues)
		{
			return true;
		}
		if (method == MethodName.SetCurrentValue)
		{
			return true;
		}
		if (method == MethodName.SetDefaultValue)
		{
			return true;
		}
		if (method == MethodName.ApplyDefaultValue)
		{
			return true;
		}
		if (method == MethodName.UpdateChangedRect)
		{
			return true;
		}
		if (method == MethodName.OnValueEditLostFocus)
		{
			return true;
		}
		if (method == MethodName.OnSliderValueChanged)
		{
			return true;
		}
		if (method == MethodName.OnSliderDragEnded)
		{
			return true;
		}
		if (method == MethodName.OnValueEditEnded)
		{
			return true;
		}
		if (method == MethodName.SetEnabled)
		{
			return true;
		}
		if (method == MethodName.SanitizeFloatInput)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Title)
		{
			Title = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.Value)
		{
			Value = VariantUtils.ConvertTo<LineEdit>(in value);
			return true;
		}
		if (name == PropertyName.Slider)
		{
			Slider = VariantUtils.ConvertTo<Slider>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundRect)
		{
			BackgroundRect = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ChangedControl)
		{
			ChangedControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ShowGamepadControl)
		{
			ShowGamepadControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ShowKeyboardControl)
		{
			ShowKeyboardControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ShowDecimals)
		{
			ShowDecimals = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ApplyChangedValueImmediately)
		{
			ApplyChangedValueImmediately = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OverrideSliderWidth)
		{
			OverrideSliderWidth = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MinSliderWidth)
		{
			MinSliderWidth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinValue)
		{
			MinValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxValue)
		{
			MaxValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Step)
		{
			Step = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentValue)
		{
			_currentValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._defaultValue)
		{
			_defaultValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			_hadFocusLastFrame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._format)
		{
			_format = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._suffix)
		{
			_suffix = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._sliderFocusMode)
		{
			_sliderFocusMode = VariantUtils.ConvertTo<FocusModeEnum>(in value);
			return true;
		}
		if (name == PropertyName._valueFocusMode)
		{
			_valueFocusMode = VariantUtils.ConvertTo<FocusModeEnum>(in value);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			_lastInputSource = VariantUtils.ConvertTo<InputSource>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentValue)
		{
			value = VariantUtils.CreateFrom<float>(CurrentValue);
			return true;
		}
		if (name == PropertyName.Title)
		{
			value = VariantUtils.CreateFrom(in Title);
			return true;
		}
		if (name == PropertyName.Value)
		{
			value = VariantUtils.CreateFrom(in Value);
			return true;
		}
		if (name == PropertyName.Slider)
		{
			value = VariantUtils.CreateFrom(in Slider);
			return true;
		}
		if (name == PropertyName.BackgroundRect)
		{
			value = VariantUtils.CreateFrom(in BackgroundRect);
			return true;
		}
		if (name == PropertyName.ChangedControl)
		{
			value = VariantUtils.CreateFrom(in ChangedControl);
			return true;
		}
		if (name == PropertyName.ShowGamepadControl)
		{
			value = VariantUtils.CreateFrom(in ShowGamepadControl);
			return true;
		}
		if (name == PropertyName.ShowKeyboardControl)
		{
			value = VariantUtils.CreateFrom(in ShowKeyboardControl);
			return true;
		}
		if (name == PropertyName.ShowDecimals)
		{
			value = VariantUtils.CreateFrom(in ShowDecimals);
			return true;
		}
		if (name == PropertyName.ApplyChangedValueImmediately)
		{
			value = VariantUtils.CreateFrom(in ApplyChangedValueImmediately);
			return true;
		}
		if (name == PropertyName.OverrideSliderWidth)
		{
			value = VariantUtils.CreateFrom(in OverrideSliderWidth);
			return true;
		}
		if (name == PropertyName.MinSliderWidth)
		{
			value = VariantUtils.CreateFrom(in MinSliderWidth);
			return true;
		}
		if (name == PropertyName.MinValue)
		{
			value = VariantUtils.CreateFrom(in MinValue);
			return true;
		}
		if (name == PropertyName.MaxValue)
		{
			value = VariantUtils.CreateFrom(in MaxValue);
			return true;
		}
		if (name == PropertyName.Step)
		{
			value = VariantUtils.CreateFrom(in Step);
			return true;
		}
		if (name == PropertyName._currentValue)
		{
			value = VariantUtils.CreateFrom(in _currentValue);
			return true;
		}
		if (name == PropertyName._defaultValue)
		{
			value = VariantUtils.CreateFrom(in _defaultValue);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			value = VariantUtils.CreateFrom(in _hadFocusLastFrame);
			return true;
		}
		if (name == PropertyName._format)
		{
			value = VariantUtils.CreateFrom(in _format);
			return true;
		}
		if (name == PropertyName._suffix)
		{
			value = VariantUtils.CreateFrom(in _suffix);
			return true;
		}
		if (name == PropertyName._sliderFocusMode)
		{
			value = VariantUtils.CreateFrom(in _sliderFocusMode);
			return true;
		}
		if (name == PropertyName._valueFocusMode)
		{
			value = VariantUtils.CreateFrom(in _valueFocusMode);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			value = VariantUtils.CreateFrom(in _lastInputSource);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Title, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Value, PropertyHint.NodeType, "LineEdit", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Slider, PropertyHint.NodeType, "Slider", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackgroundRect, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangedControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowGamepadControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowKeyboardControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowDecimals, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ApplyChangedValueImmediately, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Layout Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OverrideSliderWidth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinSliderWidth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Step, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._defaultValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hadFocusLastFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._format, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._suffix, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._sliderFocusMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._valueFocusMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Title, Variant.From(in Title));
		info.AddProperty(PropertyName.Value, Variant.From(in Value));
		info.AddProperty(PropertyName.Slider, Variant.From(in Slider));
		info.AddProperty(PropertyName.BackgroundRect, Variant.From(in BackgroundRect));
		info.AddProperty(PropertyName.ChangedControl, Variant.From(in ChangedControl));
		info.AddProperty(PropertyName.ShowGamepadControl, Variant.From(in ShowGamepadControl));
		info.AddProperty(PropertyName.ShowKeyboardControl, Variant.From(in ShowKeyboardControl));
		info.AddProperty(PropertyName.ShowDecimals, Variant.From(in ShowDecimals));
		info.AddProperty(PropertyName.ApplyChangedValueImmediately, Variant.From(in ApplyChangedValueImmediately));
		info.AddProperty(PropertyName.OverrideSliderWidth, Variant.From(in OverrideSliderWidth));
		info.AddProperty(PropertyName.MinSliderWidth, Variant.From(in MinSliderWidth));
		info.AddProperty(PropertyName.MinValue, Variant.From(in MinValue));
		info.AddProperty(PropertyName.MaxValue, Variant.From(in MaxValue));
		info.AddProperty(PropertyName.Step, Variant.From(in Step));
		info.AddProperty(PropertyName._currentValue, Variant.From(in _currentValue));
		info.AddProperty(PropertyName._defaultValue, Variant.From(in _defaultValue));
		info.AddProperty(PropertyName._hadFocusLastFrame, Variant.From(in _hadFocusLastFrame));
		info.AddProperty(PropertyName._format, Variant.From(in _format));
		info.AddProperty(PropertyName._suffix, Variant.From(in _suffix));
		info.AddProperty(PropertyName._sliderFocusMode, Variant.From(in _sliderFocusMode));
		info.AddProperty(PropertyName._valueFocusMode, Variant.From(in _valueFocusMode));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Title, out var value))
		{
			Title = value.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.Value, out var value2))
		{
			Value = value2.As<LineEdit>();
		}
		if (info.TryGetProperty(PropertyName.Slider, out var value3))
		{
			Slider = value3.As<Slider>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundRect, out var value4))
		{
			BackgroundRect = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ChangedControl, out var value5))
		{
			ChangedControl = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowGamepadControl, out var value6))
		{
			ShowGamepadControl = value6.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowKeyboardControl, out var value7))
		{
			ShowKeyboardControl = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowDecimals, out var value8))
		{
			ShowDecimals = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ApplyChangedValueImmediately, out var value9))
		{
			ApplyChangedValueImmediately = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OverrideSliderWidth, out var value10))
		{
			OverrideSliderWidth = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MinSliderWidth, out var value11))
		{
			MinSliderWidth = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinValue, out var value12))
		{
			MinValue = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxValue, out var value13))
		{
			MaxValue = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Step, out var value14))
		{
			Step = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentValue, out var value15))
		{
			_currentValue = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName._defaultValue, out var value16))
		{
			_defaultValue = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName._hadFocusLastFrame, out var value17))
		{
			_hadFocusLastFrame = value17.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._format, out var value18))
		{
			_format = value18.As<string>();
		}
		if (info.TryGetProperty(PropertyName._suffix, out var value19))
		{
			_suffix = value19.As<string>();
		}
		if (info.TryGetProperty(PropertyName._sliderFocusMode, out var value20))
		{
			_sliderFocusMode = value20.As<FocusModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._valueFocusMode, out var value21))
		{
			_valueFocusMode = value21.As<FocusModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value22))
		{
			_lastInputSource = value22.As<InputSource>();
		}
	}
}
