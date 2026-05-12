using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/CarouselSegmentUIControl.cs")]
public class CarouselSegmentUIControl : UIControlBase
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

		public static readonly StringName OnButtonLeftPressed = "OnButtonLeftPressed";

		public static readonly StringName OnButtonRightPressed = "OnButtonRightPressed";

		public new static readonly StringName SetEnabled = "SetEnabled";

		public static readonly StringName UpdateChangedRect = "UpdateChangedRect";
	}

	public new class PropertyName : UIControlBase.PropertyName
	{
		public static readonly StringName CurrentIndex = "CurrentIndex";

		public static readonly StringName Title = "Title";

		public static readonly StringName Value = "Value";

		public static readonly StringName ButtonLeft = "ButtonLeft";

		public static readonly StringName ButtonRight = "ButtonRight";

		public static readonly StringName BackgroundRect = "BackgroundRect";

		public static readonly StringName ChangeControl = "ChangeControl";

		public static readonly StringName ResetButton = "ResetButton";

		public static readonly StringName ShowGamepadControl = "ShowGamepadControl";

		public static readonly StringName ShowKeyboardControl = "ShowKeyboardControl";

		public static readonly StringName ActiveSegmentColor = "ActiveSegmentColor";

		public static readonly StringName InactiveSegmentColor = "InactiveSegmentColor";

		public static readonly StringName SegmentParent = "SegmentParent";

		public static readonly StringName IconTitle = "IconTitle";

		public static readonly StringName IconValue = "IconValue";

		public static readonly StringName Values = "Values";

		public static readonly StringName ShowChangedRect = "ShowChangedRect";

		public static readonly StringName _segments = "_segments";

		public static readonly StringName _currentIndex = "_currentIndex";

		public static readonly StringName _defaultValue = "_defaultValue";

		public static readonly StringName _hadFocusLastFrame = "_hadFocusLastFrame";

		public static readonly StringName _buttonLeftFocusMode = "_buttonLeftFocusMode";

		public static readonly StringName _buttonRightFocusMode = "_buttonRightFocusMode";

		public static readonly StringName _lastInputSource = "_lastInputSource";
	}

	public new class SignalName : UIControlBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Label Value;

	[Export(PropertyHint.None, "")]
	public Button ButtonLeft;

	[Export(PropertyHint.None, "")]
	public Button ButtonRight;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangeControl;

	[Export(PropertyHint.None, "")]
	public Button ResetButton;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[Export(PropertyHint.None, "")]
	public Color ActiveSegmentColor;

	[Export(PropertyHint.None, "")]
	public Color InactiveSegmentColor;

	[Export(PropertyHint.None, "")]
	public Control SegmentParent;

	[Export(PropertyHint.None, "")]
	public TextureRect IconTitle;

	[Export(PropertyHint.None, "")]
	public TextureRect IconValue;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool ShowChangedRect = true;

	public Action<int> OnValueChanged;

	private Array<ColorRect> _segments = new Array<ColorRect>();

	private int _currentIndex;

	private int _defaultValue;

	private bool _hadFocusLastFrame;

	private FocusModeEnum _buttonLeftFocusMode;

	private FocusModeEnum _buttonRightFocusMode;

	private InputSource _lastInputSource;

	public int CurrentIndex => _currentIndex;

	public override void _Ready()
	{
		base._Ready();
		_buttonLeftFocusMode = ButtonLeft.FocusMode;
		_buttonRightFocusMode = ButtonRight.FocusMode;
		ButtonLeft.MouseEntered += base.GrabFocus;
		ButtonRight.MouseEntered += base.GrabFocus;
		Value.MouseEntered += base.GrabFocus;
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
				OnButtonLeftPressed();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			if (Input.IsActionJustPressed(InputActions.UiRight))
			{
				OnButtonRightPressed();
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

	public void SetValues(Array<string> values)
	{
		Values = values;
		foreach (string value in Values)
		{
			_ = value;
			ColorRect colorRect = new ColorRect();
			colorRect.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			colorRect.SizeFlagsVertical = SizeFlags.ExpandFill;
			SegmentParent.AddChild(colorRect, forceReadableName: false, InternalMode.Disabled);
			_segments.Add(colorRect);
		}
		SetCurrentValue(_currentIndex, sendNotification: false);
	}

	public void SetCurrentValue(int index, bool sendNotification = true)
	{
		if (Values == null)
		{
			return;
		}
		_currentIndex = index;
		if (_currentIndex < 0)
		{
			_currentIndex = Values.Count - 1;
		}
		else if (_currentIndex >= Values.Count)
		{
			_currentIndex = 0;
		}
		foreach (ColorRect segment in _segments)
		{
			segment.Color = InactiveSegmentColor;
		}
		_segments[_currentIndex].Color = ActiveSegmentColor;
		Value.Text = Values[_currentIndex];
		UpdateChangedRect();
		if (sendNotification)
		{
			OnValueChanged?.Invoke(_currentIndex);
		}
	}

	public void SetDefaultValue(int defaultValue)
	{
		_defaultValue = defaultValue;
		UpdateChangedRect();
	}

	public override void ApplyDefaultValue()
	{
		SetCurrentValue(_defaultValue);
	}

	public void OnButtonLeftPressed()
	{
		SetCurrentValue(_currentIndex - 1);
	}

	public void OnButtonRightPressed()
	{
		SetCurrentValue(_currentIndex + 1);
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ResetButton.Disabled = !enabled;
		ResetButton.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
		ButtonLeft.Disabled = !enabled;
		ButtonLeft.FocusMode = (enabled ? _buttonLeftFocusMode : FocusModeEnum.None);
		ButtonRight.Disabled = !enabled;
		ButtonRight.FocusMode = (enabled ? _buttonRightFocusMode : FocusModeEnum.None);
	}

	private void UpdateChangedRect()
	{
		ChangeControl.Visible = ShowChangedRect && _currentIndex != _defaultValue;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetValues, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Array, "values", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetCurrentValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sendNotification", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "defaultValue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnButtonLeftPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnButtonRightPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateChangedRect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.SetValues && args.Count == 1)
		{
			SetValues(VariantUtils.ConvertToArray<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCurrentValue && args.Count == 2)
		{
			SetCurrentValue(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetDefaultValue && args.Count == 1)
		{
			SetDefaultValue(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyDefaultValue && args.Count == 0)
		{
			ApplyDefaultValue();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonLeftPressed && args.Count == 0)
		{
			OnButtonLeftPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonRightPressed && args.Count == 0)
		{
			OnButtonRightPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetEnabled && args.Count == 1)
		{
			SetEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateChangedRect && args.Count == 0)
		{
			UpdateChangedRect();
			ret = default(godot_variant);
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
		if (method == MethodName.OnButtonLeftPressed)
		{
			return true;
		}
		if (method == MethodName.OnButtonRightPressed)
		{
			return true;
		}
		if (method == MethodName.SetEnabled)
		{
			return true;
		}
		if (method == MethodName.UpdateChangedRect)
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
			Value = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.ButtonLeft)
		{
			ButtonLeft = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ButtonRight)
		{
			ButtonRight = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundRect)
		{
			BackgroundRect = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ChangeControl)
		{
			ChangeControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ResetButton)
		{
			ResetButton = VariantUtils.ConvertTo<Button>(in value);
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
		if (name == PropertyName.ActiveSegmentColor)
		{
			ActiveSegmentColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.InactiveSegmentColor)
		{
			InactiveSegmentColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.SegmentParent)
		{
			SegmentParent = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.IconTitle)
		{
			IconTitle = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.IconValue)
		{
			IconValue = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.Values)
		{
			Values = VariantUtils.ConvertToArray<string>(in value);
			return true;
		}
		if (name == PropertyName.ShowChangedRect)
		{
			ShowChangedRect = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._segments)
		{
			_segments = VariantUtils.ConvertToArray<ColorRect>(in value);
			return true;
		}
		if (name == PropertyName._currentIndex)
		{
			_currentIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._defaultValue)
		{
			_defaultValue = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			_hadFocusLastFrame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._buttonLeftFocusMode)
		{
			_buttonLeftFocusMode = VariantUtils.ConvertTo<FocusModeEnum>(in value);
			return true;
		}
		if (name == PropertyName._buttonRightFocusMode)
		{
			_buttonRightFocusMode = VariantUtils.ConvertTo<FocusModeEnum>(in value);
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
		if (name == PropertyName.CurrentIndex)
		{
			value = VariantUtils.CreateFrom<int>(CurrentIndex);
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
		if (name == PropertyName.ButtonLeft)
		{
			value = VariantUtils.CreateFrom(in ButtonLeft);
			return true;
		}
		if (name == PropertyName.ButtonRight)
		{
			value = VariantUtils.CreateFrom(in ButtonRight);
			return true;
		}
		if (name == PropertyName.BackgroundRect)
		{
			value = VariantUtils.CreateFrom(in BackgroundRect);
			return true;
		}
		if (name == PropertyName.ChangeControl)
		{
			value = VariantUtils.CreateFrom(in ChangeControl);
			return true;
		}
		if (name == PropertyName.ResetButton)
		{
			value = VariantUtils.CreateFrom(in ResetButton);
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
		if (name == PropertyName.ActiveSegmentColor)
		{
			value = VariantUtils.CreateFrom(in ActiveSegmentColor);
			return true;
		}
		if (name == PropertyName.InactiveSegmentColor)
		{
			value = VariantUtils.CreateFrom(in InactiveSegmentColor);
			return true;
		}
		if (name == PropertyName.SegmentParent)
		{
			value = VariantUtils.CreateFrom(in SegmentParent);
			return true;
		}
		if (name == PropertyName.IconTitle)
		{
			value = VariantUtils.CreateFrom(in IconTitle);
			return true;
		}
		if (name == PropertyName.IconValue)
		{
			value = VariantUtils.CreateFrom(in IconValue);
			return true;
		}
		if (name == PropertyName.Values)
		{
			value = VariantUtils.CreateFromArray(Values);
			return true;
		}
		if (name == PropertyName.ShowChangedRect)
		{
			value = VariantUtils.CreateFrom(in ShowChangedRect);
			return true;
		}
		if (name == PropertyName._segments)
		{
			value = VariantUtils.CreateFromArray(_segments);
			return true;
		}
		if (name == PropertyName._currentIndex)
		{
			value = VariantUtils.CreateFrom(in _currentIndex);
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
		if (name == PropertyName._buttonLeftFocusMode)
		{
			value = VariantUtils.CreateFrom(in _buttonLeftFocusMode);
			return true;
		}
		if (name == PropertyName._buttonRightFocusMode)
		{
			value = VariantUtils.CreateFrom(in _buttonRightFocusMode);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Value, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonLeft, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonRight, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackgroundRect, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangeControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResetButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowGamepadControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowKeyboardControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.ActiveSegmentColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.InactiveSegmentColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentParent, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IconTitle, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IconValue, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Values, PropertyHint.TypeString, "4/0:", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowChangedRect, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CurrentIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, PropertyName._segments, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._defaultValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hadFocusLastFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._buttonLeftFocusMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._buttonRightFocusMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Title, Variant.From(in Title));
		info.AddProperty(PropertyName.Value, Variant.From(in Value));
		info.AddProperty(PropertyName.ButtonLeft, Variant.From(in ButtonLeft));
		info.AddProperty(PropertyName.ButtonRight, Variant.From(in ButtonRight));
		info.AddProperty(PropertyName.BackgroundRect, Variant.From(in BackgroundRect));
		info.AddProperty(PropertyName.ChangeControl, Variant.From(in ChangeControl));
		info.AddProperty(PropertyName.ResetButton, Variant.From(in ResetButton));
		info.AddProperty(PropertyName.ShowGamepadControl, Variant.From(in ShowGamepadControl));
		info.AddProperty(PropertyName.ShowKeyboardControl, Variant.From(in ShowKeyboardControl));
		info.AddProperty(PropertyName.ActiveSegmentColor, Variant.From(in ActiveSegmentColor));
		info.AddProperty(PropertyName.InactiveSegmentColor, Variant.From(in InactiveSegmentColor));
		info.AddProperty(PropertyName.SegmentParent, Variant.From(in SegmentParent));
		info.AddProperty(PropertyName.IconTitle, Variant.From(in IconTitle));
		info.AddProperty(PropertyName.IconValue, Variant.From(in IconValue));
		info.AddProperty(PropertyName.Values, Variant.CreateFrom(Values));
		info.AddProperty(PropertyName.ShowChangedRect, Variant.From(in ShowChangedRect));
		info.AddProperty(PropertyName._segments, Variant.CreateFrom(_segments));
		info.AddProperty(PropertyName._currentIndex, Variant.From(in _currentIndex));
		info.AddProperty(PropertyName._defaultValue, Variant.From(in _defaultValue));
		info.AddProperty(PropertyName._hadFocusLastFrame, Variant.From(in _hadFocusLastFrame));
		info.AddProperty(PropertyName._buttonLeftFocusMode, Variant.From(in _buttonLeftFocusMode));
		info.AddProperty(PropertyName._buttonRightFocusMode, Variant.From(in _buttonRightFocusMode));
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
			Value = value2.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.ButtonLeft, out var value3))
		{
			ButtonLeft = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ButtonRight, out var value4))
		{
			ButtonRight = value4.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundRect, out var value5))
		{
			BackgroundRect = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ChangeControl, out var value6))
		{
			ChangeControl = value6.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ResetButton, out var value7))
		{
			ResetButton = value7.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ShowGamepadControl, out var value8))
		{
			ShowGamepadControl = value8.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowKeyboardControl, out var value9))
		{
			ShowKeyboardControl = value9.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ActiveSegmentColor, out var value10))
		{
			ActiveSegmentColor = value10.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.InactiveSegmentColor, out var value11))
		{
			InactiveSegmentColor = value11.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.SegmentParent, out var value12))
		{
			SegmentParent = value12.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.IconTitle, out var value13))
		{
			IconTitle = value13.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.IconValue, out var value14))
		{
			IconValue = value14.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.Values, out var value15))
		{
			Values = value15.AsGodotArray<string>();
		}
		if (info.TryGetProperty(PropertyName.ShowChangedRect, out var value16))
		{
			ShowChangedRect = value16.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._segments, out var value17))
		{
			_segments = value17.AsGodotArray<ColorRect>();
		}
		if (info.TryGetProperty(PropertyName._currentIndex, out var value18))
		{
			_currentIndex = value18.As<int>();
		}
		if (info.TryGetProperty(PropertyName._defaultValue, out var value19))
		{
			_defaultValue = value19.As<int>();
		}
		if (info.TryGetProperty(PropertyName._hadFocusLastFrame, out var value20))
		{
			_hadFocusLastFrame = value20.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._buttonLeftFocusMode, out var value21))
		{
			_buttonLeftFocusMode = value21.As<FocusModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._buttonRightFocusMode, out var value22))
		{
			_buttonRightFocusMode = value22.As<FocusModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value23))
		{
			_lastInputSource = value23.As<InputSource>();
		}
	}
}
