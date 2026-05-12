using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/dialog/ListenInputUIViewController.cs")]
public class ListenInputUIViewController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public new static readonly StringName ViewDidDisappear = "ViewDidDisappear";

		public new static readonly StringName _Input = "_Input";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName OnCancelButtonClicked = "OnCancelButtonClicked";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName TitleLabel = "TitleLabel";

		public static readonly StringName MessageLabel = "MessageLabel";

		public static readonly StringName CancelButton = "CancelButton";

		public static readonly StringName DummyFocusControl = "DummyFocusControl";

		public static readonly StringName _inputType = "_inputType";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static ListenInputUIViewController Instance;

	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public Label MessageLabel;

	[Export(PropertyHint.None, "")]
	public Button CancelButton;

	[Export(PropertyHint.None, "")]
	public Control DummyFocusControl;

	private InputType _inputType;

	private Action<bool, InputEvent> _onComplete;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		InputManager.Instance.RequestShowCursor(this);
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		InputManager.Instance.ReleaseShowCursor(this);
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (_onComplete != null && !inputEvent.IsAction(InputActions.UiListenCancel))
		{
			if (_inputType == InputType.KeyboardAndMouse && inputEvent.IsKeyboardEvent())
			{
				Hide();
				_onComplete(arg1: true, inputEvent);
				_onComplete = null;
				GetViewport().SetInputAsHandled();
			}
			if (_inputType == InputType.Gamepad && inputEvent.IsGamepadEvent() && (!(inputEvent is InputEventJoypadMotion inputEventJoypadMotion) || !(Mathf.Abs(inputEventJoypadMotion.AxisValue) < 0.8f)))
			{
				Hide();
				_onComplete?.Invoke(arg1: true, inputEvent);
				_onComplete = null;
				GetViewport().SetInputAsHandled();
			}
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (InputManager.IsCursorVisible && Input.IsActionJustReleased(InputActions.UiListenCancel))
		{
			OnCancelButtonClicked();
		}
	}

	public void Show(InputType inputType, string title, string description, string cancelText, Action<bool, InputEvent> onComplete)
	{
		base.Show();
		_inputType = inputType;
		TitleLabel.Text = title;
		MessageLabel.Text = description;
		CancelButton.Text = cancelText;
		DummyFocusControl.GrabFocus();
		_onComplete = onComplete;
	}

	public void OnCancelButtonClicked()
	{
		Hide();
		_onComplete?.Invoke(arg1: false, null);
		_onComplete = null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnCancelButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.ViewDidAppear && args.Count == 0)
		{
			ViewDidAppear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ViewDidDisappear && args.Count == 0)
		{
			ViewDidDisappear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCancelButtonClicked && args.Count == 0)
		{
			OnCancelButtonClicked();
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
		if (method == MethodName.ViewDidAppear)
		{
			return true;
		}
		if (method == MethodName.ViewDidDisappear)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.OnCancelButtonClicked)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TitleLabel)
		{
			TitleLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.MessageLabel)
		{
			MessageLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CancelButton)
		{
			CancelButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.DummyFocusControl)
		{
			DummyFocusControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName._inputType)
		{
			_inputType = VariantUtils.ConvertTo<InputType>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.TitleLabel)
		{
			value = VariantUtils.CreateFrom(in TitleLabel);
			return true;
		}
		if (name == PropertyName.MessageLabel)
		{
			value = VariantUtils.CreateFrom(in MessageLabel);
			return true;
		}
		if (name == PropertyName.CancelButton)
		{
			value = VariantUtils.CreateFrom(in CancelButton);
			return true;
		}
		if (name == PropertyName.DummyFocusControl)
		{
			value = VariantUtils.CreateFrom(in DummyFocusControl);
			return true;
		}
		if (name == PropertyName._inputType)
		{
			value = VariantUtils.CreateFrom(in _inputType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.TitleLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MessageLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CancelButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DummyFocusControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._inputType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TitleLabel, Variant.From(in TitleLabel));
		info.AddProperty(PropertyName.MessageLabel, Variant.From(in MessageLabel));
		info.AddProperty(PropertyName.CancelButton, Variant.From(in CancelButton));
		info.AddProperty(PropertyName.DummyFocusControl, Variant.From(in DummyFocusControl));
		info.AddProperty(PropertyName._inputType, Variant.From(in _inputType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TitleLabel, out var value))
		{
			TitleLabel = value.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.MessageLabel, out var value2))
		{
			MessageLabel = value2.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CancelButton, out var value3))
		{
			CancelButton = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.DummyFocusControl, out var value4))
		{
			DummyFocusControl = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._inputType, out var value5))
		{
			_inputType = value5.As<InputType>();
		}
	}
}
