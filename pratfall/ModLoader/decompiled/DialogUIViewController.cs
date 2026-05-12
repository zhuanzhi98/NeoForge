using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/dialog/DialogUIViewController.cs")]
public class DialogUIViewController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public new static readonly StringName ViewDidDisappear = "ViewDidDisappear";

		public new static readonly StringName _Input = "_Input";

		public new static readonly StringName ShowAsOverlay = "ShowAsOverlay";

		public static readonly StringName OnOkButtonClicked = "OnOkButtonClicked";

		public static readonly StringName OnCancelButtonClicked = "OnCancelButtonClicked";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName TitleLabel = "TitleLabel";

		public static readonly StringName MessageLabel = "MessageLabel";

		public static readonly StringName OkButton = "OkButton";

		public static readonly StringName CancelButton = "CancelButton";

		public static readonly StringName Texture = "Texture";

		public static readonly StringName TextureContainer = "TextureContainer";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static DialogUIViewController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public Label MessageLabel;

	[Export(PropertyHint.None, "")]
	public Button OkButton;

	[Export(PropertyHint.None, "")]
	public Button CancelButton;

	[Export(PropertyHint.None, "")]
	public TextureRect Texture;

	[Export(PropertyHint.None, "")]
	public Control TextureContainer;

	private DialogUIShowOptions _options;

	private Action<bool> _onComplete;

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
		if (IsVisible() && inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				Hide();
			}, 1uL);
		}
	}

	public override bool ShowAsOverlay()
	{
		return false;
	}

	public void Show(DialogUIShowOptions options, Action<bool> onComplete)
	{
		_options = options;
		base.Show();
		TitleLabel.Text = options.Title;
		MessageLabel.Text = options.Message;
		MessageLabel.Visible = !string.IsNullOrEmpty(options.Message);
		if (options.ShowTexture)
		{
			TextureContainer.Visible = true;
			Texture.Texture = options.Texture;
		}
		else
		{
			TextureContainer.Visible = false;
		}
		if (options.OkButtonText != null)
		{
			OkButton.Text = options.OkButtonText;
		}
		else
		{
			OkButton.Text = Localization.DialogOkText;
		}
		if (options.CancelButtonText != null)
		{
			CancelButton.Text = options.CancelButtonText;
		}
		else
		{
			CancelButton.Text = Localization.DialogCancelText;
		}
		CancelButton.Visible = !options.HideCancelButton;
		if (CancelButton.IsVisible())
		{
			CancelButton.GrabFocus();
		}
		else
		{
			OkButton.GrabFocus();
		}
		_onComplete = onComplete;
	}

	public void OnOkButtonClicked()
	{
		if (!_options.StayOpenOnOk)
		{
			Hide();
		}
		_onComplete?.Invoke(obj: true);
		_onComplete = null;
	}

	public void OnCancelButtonClicked()
	{
		Hide();
		_onComplete?.Invoke(obj: false);
		_onComplete = null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.ShowAsOverlay, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnOkButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.ShowAsOverlay && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(ShowAsOverlay());
			return true;
		}
		if (method == MethodName.OnOkButtonClicked && args.Count == 0)
		{
			OnOkButtonClicked();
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
		if (method == MethodName.ShowAsOverlay)
		{
			return true;
		}
		if (method == MethodName.OnOkButtonClicked)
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
		if (name == PropertyName.OkButton)
		{
			OkButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.CancelButton)
		{
			CancelButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.Texture)
		{
			Texture = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.TextureContainer)
		{
			TextureContainer = VariantUtils.ConvertTo<Control>(in value);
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
		if (name == PropertyName.OkButton)
		{
			value = VariantUtils.CreateFrom(in OkButton);
			return true;
		}
		if (name == PropertyName.CancelButton)
		{
			value = VariantUtils.CreateFrom(in CancelButton);
			return true;
		}
		if (name == PropertyName.Texture)
		{
			value = VariantUtils.CreateFrom(in Texture);
			return true;
		}
		if (name == PropertyName.TextureContainer)
		{
			value = VariantUtils.CreateFrom(in TextureContainer);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.TitleLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MessageLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OkButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CancelButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Texture, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TextureContainer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TitleLabel, Variant.From(in TitleLabel));
		info.AddProperty(PropertyName.MessageLabel, Variant.From(in MessageLabel));
		info.AddProperty(PropertyName.OkButton, Variant.From(in OkButton));
		info.AddProperty(PropertyName.CancelButton, Variant.From(in CancelButton));
		info.AddProperty(PropertyName.Texture, Variant.From(in Texture));
		info.AddProperty(PropertyName.TextureContainer, Variant.From(in TextureContainer));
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
		if (info.TryGetProperty(PropertyName.OkButton, out var value3))
		{
			OkButton = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.CancelButton, out var value4))
		{
			CancelButton = value4.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.Texture, out var value5))
		{
			Texture = value5.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.TextureContainer, out var value6))
		{
			TextureContainer = value6.As<Control>();
		}
	}
}
