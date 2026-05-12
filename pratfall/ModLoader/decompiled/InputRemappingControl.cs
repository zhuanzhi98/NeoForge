using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/InputRemappingControl.cs")]
public class InputRemappingControl : UIControlBase
{
	public new class MethodName : UIControlBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName ShowListenUI = "ShowListenUI";

		public static readonly StringName Focus = "Focus";

		public new static readonly StringName ApplyDefaultValue = "ApplyDefaultValue";

		public static readonly StringName UpdateUI = "UpdateUI";
	}

	public new class PropertyName : UIControlBase.PropertyName
	{
		public static readonly StringName ActionTitle = "ActionTitle";

		public static readonly StringName ButtonKeyboard = "ButtonKeyboard";

		public static readonly StringName ButtonResetKeyboard = "ButtonResetKeyboard";

		public static readonly StringName ButtonGamepad = "ButtonGamepad";

		public static readonly StringName ButtonResetGamepad = "ButtonResetGamepad";

		public static readonly StringName RestoreButton = "RestoreButton";

		public static readonly StringName ChangedRect = "ChangedRect";

		public static readonly StringName ButtonPromptKeyboard = "ButtonPromptKeyboard";

		public static readonly StringName ButtonPromptGamepad = "ButtonPromptGamepad";

		public static readonly StringName DisplayName = "DisplayName";

		public static readonly StringName ActionName = "ActionName";
	}

	public new class SignalName : UIControlBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Label ActionTitle;

	[Export(PropertyHint.None, "")]
	public Button ButtonKeyboard;

	[Export(PropertyHint.None, "")]
	public Button ButtonResetKeyboard;

	[Export(PropertyHint.None, "")]
	public Button ButtonGamepad;

	[Export(PropertyHint.None, "")]
	public Button ButtonResetGamepad;

	[Export(PropertyHint.None, "")]
	public Button RestoreButton;

	[Export(PropertyHint.None, "")]
	public Control ChangedRect;

	[Export(PropertyHint.None, "")]
	public ButtonPromptStaticControl ButtonPromptKeyboard;

	[Export(PropertyHint.None, "")]
	public ButtonPromptStaticControl ButtonPromptGamepad;

	public string DisplayName;

	public StringName ActionName;

	public override void _Ready()
	{
		base._Ready();
		ButtonResetKeyboard.Pressed += delegate
		{
			SettingsManager.Current.Input.SetRemapping(ActionName, InputType.KeyboardAndMouse, null);
			UpdateUI();
		};
		ButtonResetGamepad.Pressed += delegate
		{
			SettingsManager.Current.Input.SetRemapping(ActionName, InputType.Gamepad, null);
			UpdateUI();
		};
		RestoreButton.Pressed += delegate
		{
			ApplyDefaultValue();
			ButtonKeyboard.GrabFocus();
		};
		ButtonKeyboard.Pressed += delegate
		{
			ShowListenUI(InputType.KeyboardAndMouse);
		};
		ButtonGamepad.Pressed += delegate
		{
			ShowListenUI(InputType.Gamepad);
		};
		UpdateUI();
	}

	private void ShowListenUI(InputType inputType)
	{
		ListenInputUIViewController.Instance.Show(inputType, Localization.InputRemappingDialogTitleText, (inputType == InputType.KeyboardAndMouse) ? Localization.InputRemappingDialogKeyboardText : Localization.InputRemappingDialogGamepadText, Localization.DialogCancelText, delegate(bool success, InputEvent inputEvent)
		{
			if (success)
			{
				List<string> actionsWithEvent = InputSettingsHelper.GetActionsWithEvent(inputEvent, inputType);
				if (actionsWithEvent.Count > 0)
				{
					for (int i = 0; i < actionsWithEvent.Count; i++)
					{
						actionsWithEvent[i] = InputActions.GetInputActionName(actionsWithEvent[i]);
					}
					string message = Localization.InputRemappingDialogDuplicatesText + string.Join(", ", actionsWithEvent);
					DialogUIViewController.Instance.Show(new DialogUIShowOptions
					{
						Title = Localization.InputRemappingDialogDuplicatesTitleText,
						Message = message,
						CancelButtonText = Localization.DialogCancelText,
						HideCancelButton = false,
						OkButtonText = Localization.DialogConfirmText
					}, delegate(bool b)
					{
						if (b)
						{
							SettingsManager.Current.Input.SetRemapping(ActionName, inputType, inputEvent);
							UpdateUI();
						}
					});
				}
				else
				{
					SettingsManager.Current.Input.SetRemapping(ActionName, inputType, inputEvent);
					UpdateUI();
				}
			}
		});
	}

	public void Focus()
	{
		ButtonKeyboard.GrabFocus();
	}

	public override void ApplyDefaultValue()
	{
		SettingsManager.Current.Input.ResetRemapping(ActionName, InputType.KeyboardAndMouse);
		SettingsManager.Current.Input.ResetRemapping(ActionName, InputType.Gamepad);
		UpdateUI();
	}

	private void UpdateUI()
	{
		ActionTitle.Text = DisplayName;
		InputEvent iEvent;
		bool isCustom;
		bool currentEventFor = InputSettingsHelper.GetCurrentEventFor(ActionName, InputType.KeyboardAndMouse, out iEvent, out isCustom);
		InputEvent iEvent2;
		bool isCustom2;
		bool currentEventFor2 = InputSettingsHelper.GetCurrentEventFor(ActionName, InputType.Gamepad, out iEvent2, out isCustom2);
		ButtonPromptKeyboard.UpdateWithActionName(ActionName);
		ButtonPromptGamepad.UpdateWithActionName(ActionName);
		ButtonResetKeyboard.Disabled = !currentEventFor;
		ButtonResetGamepad.Disabled = !currentEventFor2;
		RestoreButton.Disabled = !isCustom && !isCustom2;
		ChangedRect.Visible = isCustom || isCustom2;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowListenUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "inputType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Focus, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.ShowListenUI && args.Count == 1)
		{
			ShowListenUI(VariantUtils.ConvertTo<InputType>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Focus && args.Count == 0)
		{
			Focus();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyDefaultValue && args.Count == 0)
		{
			ApplyDefaultValue();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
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
		if (method == MethodName.ShowListenUI)
		{
			return true;
		}
		if (method == MethodName.Focus)
		{
			return true;
		}
		if (method == MethodName.ApplyDefaultValue)
		{
			return true;
		}
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ActionTitle)
		{
			ActionTitle = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.ButtonKeyboard)
		{
			ButtonKeyboard = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ButtonResetKeyboard)
		{
			ButtonResetKeyboard = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ButtonGamepad)
		{
			ButtonGamepad = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ButtonResetGamepad)
		{
			ButtonResetGamepad = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.RestoreButton)
		{
			RestoreButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ChangedRect)
		{
			ChangedRect = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ButtonPromptKeyboard)
		{
			ButtonPromptKeyboard = VariantUtils.ConvertTo<ButtonPromptStaticControl>(in value);
			return true;
		}
		if (name == PropertyName.ButtonPromptGamepad)
		{
			ButtonPromptGamepad = VariantUtils.ConvertTo<ButtonPromptStaticControl>(in value);
			return true;
		}
		if (name == PropertyName.DisplayName)
		{
			DisplayName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.ActionName)
		{
			ActionName = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ActionTitle)
		{
			value = VariantUtils.CreateFrom(in ActionTitle);
			return true;
		}
		if (name == PropertyName.ButtonKeyboard)
		{
			value = VariantUtils.CreateFrom(in ButtonKeyboard);
			return true;
		}
		if (name == PropertyName.ButtonResetKeyboard)
		{
			value = VariantUtils.CreateFrom(in ButtonResetKeyboard);
			return true;
		}
		if (name == PropertyName.ButtonGamepad)
		{
			value = VariantUtils.CreateFrom(in ButtonGamepad);
			return true;
		}
		if (name == PropertyName.ButtonResetGamepad)
		{
			value = VariantUtils.CreateFrom(in ButtonResetGamepad);
			return true;
		}
		if (name == PropertyName.RestoreButton)
		{
			value = VariantUtils.CreateFrom(in RestoreButton);
			return true;
		}
		if (name == PropertyName.ChangedRect)
		{
			value = VariantUtils.CreateFrom(in ChangedRect);
			return true;
		}
		if (name == PropertyName.ButtonPromptKeyboard)
		{
			value = VariantUtils.CreateFrom(in ButtonPromptKeyboard);
			return true;
		}
		if (name == PropertyName.ButtonPromptGamepad)
		{
			value = VariantUtils.CreateFrom(in ButtonPromptGamepad);
			return true;
		}
		if (name == PropertyName.DisplayName)
		{
			value = VariantUtils.CreateFrom(in DisplayName);
			return true;
		}
		if (name == PropertyName.ActionName)
		{
			value = VariantUtils.CreateFrom(in ActionName);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ActionTitle, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonKeyboard, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonResetKeyboard, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonGamepad, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonResetGamepad, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RestoreButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangedRect, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonPromptKeyboard, PropertyHint.NodeType, "ButtonPromptStaticControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonPromptGamepad, PropertyHint.NodeType, "ButtonPromptStaticControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.DisplayName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName.ActionName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ActionTitle, Variant.From(in ActionTitle));
		info.AddProperty(PropertyName.ButtonKeyboard, Variant.From(in ButtonKeyboard));
		info.AddProperty(PropertyName.ButtonResetKeyboard, Variant.From(in ButtonResetKeyboard));
		info.AddProperty(PropertyName.ButtonGamepad, Variant.From(in ButtonGamepad));
		info.AddProperty(PropertyName.ButtonResetGamepad, Variant.From(in ButtonResetGamepad));
		info.AddProperty(PropertyName.RestoreButton, Variant.From(in RestoreButton));
		info.AddProperty(PropertyName.ChangedRect, Variant.From(in ChangedRect));
		info.AddProperty(PropertyName.ButtonPromptKeyboard, Variant.From(in ButtonPromptKeyboard));
		info.AddProperty(PropertyName.ButtonPromptGamepad, Variant.From(in ButtonPromptGamepad));
		info.AddProperty(PropertyName.DisplayName, Variant.From(in DisplayName));
		info.AddProperty(PropertyName.ActionName, Variant.From(in ActionName));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ActionTitle, out var value))
		{
			ActionTitle = value.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.ButtonKeyboard, out var value2))
		{
			ButtonKeyboard = value2.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ButtonResetKeyboard, out var value3))
		{
			ButtonResetKeyboard = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ButtonGamepad, out var value4))
		{
			ButtonGamepad = value4.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ButtonResetGamepad, out var value5))
		{
			ButtonResetGamepad = value5.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.RestoreButton, out var value6))
		{
			RestoreButton = value6.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ChangedRect, out var value7))
		{
			ChangedRect = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ButtonPromptKeyboard, out var value8))
		{
			ButtonPromptKeyboard = value8.As<ButtonPromptStaticControl>();
		}
		if (info.TryGetProperty(PropertyName.ButtonPromptGamepad, out var value9))
		{
			ButtonPromptGamepad = value9.As<ButtonPromptStaticControl>();
		}
		if (info.TryGetProperty(PropertyName.DisplayName, out var value10))
		{
			DisplayName = value10.As<string>();
		}
		if (info.TryGetProperty(PropertyName.ActionName, out var value11))
		{
			ActionName = value11.As<StringName>();
		}
	}
}
