using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;
using Steamworks;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/ValueInputUIControl.cs")]
public class ValueInputUIControl : UIControlBase
{
	public new class MethodName : UIControlBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName LineEditOnTextChanged = "LineEditOnTextChanged";

		public static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public static readonly StringName SteamUtilsOnOnGamepadTextInputDismissed = "SteamUtilsOnOnGamepadTextInputDismissed";

		public new static readonly StringName SetEnabled = "SetEnabled";

		public new static readonly StringName ApplyDefaultValue = "ApplyDefaultValue";

		public static readonly StringName UpdateChangedRect = "UpdateChangedRect";
	}

	public new class PropertyName : UIControlBase.PropertyName
	{
		public static readonly StringName Title = "Title";

		public static readonly StringName Value = "Value";

		public static readonly StringName ButtonLeft = "ButtonLeft";

		public static readonly StringName ButtonRight = "ButtonRight";

		public static readonly StringName BackgroundRect = "BackgroundRect";

		public static readonly StringName ChangeControl = "ChangeControl";

		public static readonly StringName ResetButton = "ResetButton";

		public static readonly StringName ShowGamepadControl = "ShowGamepadControl";

		public static readonly StringName ShowKeyboardControl = "ShowKeyboardControl";

		public static readonly StringName LineEdit = "LineEdit";

		public static readonly StringName Values = "Values";

		public static readonly StringName ShowChangedRect = "ShowChangedRect";

		public static readonly StringName _hadFocusLastFrame = "_hadFocusLastFrame";

		public static readonly StringName _lastText = "_lastText";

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
	public LineEdit LineEdit;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool ShowChangedRect = true;

	public Action<string> OnTextChanged;

	private bool _hadFocusLastFrame;

	private string _lastText;

	private InputSource _lastInputSource;

	public override void _Ready()
	{
		base._Ready();
		UpdateInputChange();
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		LineEdit.TextChanged += LineEditOnTextChanged;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		LineEdit.TextChanged -= LineEditOnTextChanged;
	}

	private void LineEditOnTextChanged(string newText)
	{
		OnTextChanged?.Invoke(newText);
	}

	public void OnUIUpdate(double delta)
	{
		if (_lastText != LineEdit.Text)
		{
			_lastText = LineEdit.Text;
			UpdateChangedRect();
		}
		if (!base.IsEnabled)
		{
			return;
		}
		if (HasFocus() && Input.IsActionJustPressed(InputActions.UiAccept) && Steam.IsRunningOnSteamDeck())
		{
			SteamUtils.OnGamepadTextInputDismissed += SteamUtilsOnOnGamepadTextInputDismissed;
			SteamUtils.ShowGamepadTextInput(GamepadTextInputMode.Normal, GamepadTextInputLineMode.SingleLine, Localization.CustomModeSeed, 125, LineEdit.Text);
		}
		bool flag = HasFocus();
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

	private void SteamUtilsOnOnGamepadTextInputDismissed(bool obj)
	{
		SteamUtils.OnGamepadTextInputDismissed -= SteamUtilsOnOnGamepadTextInputDismissed;
		if (this.IsValid())
		{
			LineEdit.SetText(SteamUtils.GetEnteredGamepadText());
			OnTextChanged?.Invoke(LineEdit.Text);
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ResetButton.Disabled = !enabled;
		ResetButton.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
		LineEdit.SetEditable(enabled);
	}

	public override void ApplyDefaultValue()
	{
		LineEdit.Text = "";
		OnTextChanged?.Invoke("");
	}

	private void UpdateChangedRect()
	{
		ChangeControl.Visible = ShowChangedRect && LineEdit.Text != "";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LineEditOnTextChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "newText", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SteamUtilsOnOnGamepadTextInputDismissed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LineEditOnTextChanged && args.Count == 1)
		{
			LineEditOnTextChanged(VariantUtils.ConvertTo<string>(in args[0]));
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
		if (method == MethodName.SteamUtilsOnOnGamepadTextInputDismissed && args.Count == 1)
		{
			SteamUtilsOnOnGamepadTextInputDismissed(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetEnabled && args.Count == 1)
		{
			SetEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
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
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.LineEditOnTextChanged)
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
		if (method == MethodName.SteamUtilsOnOnGamepadTextInputDismissed)
		{
			return true;
		}
		if (method == MethodName.SetEnabled)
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
		if (name == PropertyName.LineEdit)
		{
			LineEdit = VariantUtils.ConvertTo<LineEdit>(in value);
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
		if (name == PropertyName._hadFocusLastFrame)
		{
			_hadFocusLastFrame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastText)
		{
			_lastText = VariantUtils.ConvertTo<string>(in value);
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
		if (name == PropertyName.LineEdit)
		{
			value = VariantUtils.CreateFrom(in LineEdit);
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
		if (name == PropertyName._hadFocusLastFrame)
		{
			value = VariantUtils.CreateFrom(in _hadFocusLastFrame);
			return true;
		}
		if (name == PropertyName._lastText)
		{
			value = VariantUtils.CreateFrom(in _lastText);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.LineEdit, PropertyHint.NodeType, "LineEdit", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Values, PropertyHint.TypeString, "4/0:", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowChangedRect, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hadFocusLastFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._lastText, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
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
		info.AddProperty(PropertyName.LineEdit, Variant.From(in LineEdit));
		info.AddProperty(PropertyName.Values, Variant.CreateFrom(Values));
		info.AddProperty(PropertyName.ShowChangedRect, Variant.From(in ShowChangedRect));
		info.AddProperty(PropertyName._hadFocusLastFrame, Variant.From(in _hadFocusLastFrame));
		info.AddProperty(PropertyName._lastText, Variant.From(in _lastText));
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
		if (info.TryGetProperty(PropertyName.LineEdit, out var value10))
		{
			LineEdit = value10.As<LineEdit>();
		}
		if (info.TryGetProperty(PropertyName.Values, out var value11))
		{
			Values = value11.AsGodotArray<string>();
		}
		if (info.TryGetProperty(PropertyName.ShowChangedRect, out var value12))
		{
			ShowChangedRect = value12.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._hadFocusLastFrame, out var value13))
		{
			_hadFocusLastFrame = value13.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastText, out var value14))
		{
			_lastText = value14.As<string>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value15))
		{
			_lastInputSource = value15.As<InputSource>();
		}
	}
}
