using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/ButtonPromptControl.cs")]
public class ButtonPromptControl : MarginContainer
{
	public new class MethodName : MarginContainer.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnSettingsChanged = "OnSettingsChanged";

		public static readonly StringName OnLastInputSourceChanged = "OnLastInputSourceChanged";

		public static readonly StringName OnOnLocalChanged = "OnOnLocalChanged";

		public static readonly StringName UpdateWithActionName = "UpdateWithActionName";

		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName UpdateContent = "UpdateContent";

		public static readonly StringName OnButtonClicked = "OnButtonClicked";
	}

	public new class PropertyName : MarginContainer.PropertyName
	{
		public static readonly StringName ActionName = "ActionName";

		public static readonly StringName Description = "Description";

		public static readonly StringName LocalizedDescription = "LocalizedDescription";

		public static readonly StringName ShowOnKeyboard = "ShowOnKeyboard";

		public static readonly StringName ShowOnGamepad = "ShowOnGamepad";

		public static readonly StringName ShowBackgroundForIcon = "ShowBackgroundForIcon";

		public static readonly StringName IsClickable = "IsClickable";

		public static readonly StringName DontShowIfActionIsMapped = "DontShowIfActionIsMapped";

		public static readonly StringName PromptControl = "PromptControl";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName Background = "Background";

		public static readonly StringName IconBackground = "IconBackground";

		public static readonly StringName Text = "Text";

		public static readonly StringName TextHolder = "TextHolder";

		public static readonly StringName ActionText = "ActionText";

		public static readonly StringName Button = "Button";

		public static readonly StringName Spacers = "Spacers";

		public static readonly StringName _lastInputSource = "_lastInputSource";
	}

	public new class SignalName : MarginContainer.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string ActionName;

	[Export(PropertyHint.None, "")]
	public string Description = "";

	[Export(PropertyHint.None, "")]
	public LocalizedString LocalizedDescription;

	[Export(PropertyHint.None, "")]
	public bool ShowOnKeyboard = true;

	[Export(PropertyHint.None, "")]
	public bool ShowOnGamepad = true;

	[Export(PropertyHint.None, "")]
	public bool ShowBackgroundForIcon;

	[Export(PropertyHint.None, "")]
	public bool IsClickable;

	[Export(PropertyHint.None, "")]
	public StringName DontShowIfActionIsMapped = new StringName("");

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Control PromptControl;

	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public PanelContainer Background;

	[Export(PropertyHint.None, "")]
	public Control IconBackground;

	[Export(PropertyHint.None, "")]
	public Label Text;

	[Export(PropertyHint.None, "")]
	public Control TextHolder;

	[Export(PropertyHint.None, "")]
	public Label ActionText;

	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Control[] Spacers;

	public Action<ButtonPromptControl> OnButtonPressed;

	private InputSource _lastInputSource;

	public override void _EnterTree()
	{
		base._EnterTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
		LocalizationManager.OnLocalChanged += OnOnLocalChanged;
	}

	public override void _Ready()
	{
		base._Ready();
		UpdateUI(force: true);
		if (Button.IsValid())
		{
			Button.Visible = IsClickable;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
		LocalizationManager.OnLocalChanged -= OnOnLocalChanged;
	}

	private void OnSettingsChanged()
	{
		UpdateUI(force: true);
	}

	private void OnLastInputSourceChanged(InputSource obj)
	{
		UpdateUI();
	}

	private void OnOnLocalChanged(string locale)
	{
		UpdateUI(force: true);
	}

	public void UpdateWithActionName(string actionName, string description)
	{
		ActionName = actionName;
		Description = description;
		UpdateUI(force: true);
	}

	private void UpdateUI(bool force = false)
	{
		UpdateContent(force);
	}

	private void UpdateContent(bool force = false)
	{
		InputSource lastInputSource = InputManager.LastInputSource;
		if (lastInputSource == _lastInputSource && !force)
		{
			return;
		}
		bool num = _lastInputSource == InputSource.Keyboard || _lastInputSource == InputSource.Mouse;
		bool flag = lastInputSource == InputSource.Keyboard || lastInputSource == InputSource.Mouse;
		if (num == flag && !force)
		{
			return;
		}
		_lastInputSource = lastInputSource;
		if (LocalizedDescription.IsValid())
		{
			Description = LocalizedDescription.GetLocalizedValue();
		}
		if (!InputButtonMappingManager.Instance.InputSourceButtonMappings.TryGetValue(lastInputSource, out var value))
		{
			return;
		}
		bool visible = Description.IsNotNullOrEmpty();
		PromptControl.Visible = false;
		ActionText.Visible = visible;
		ActionText.Text = Description;
		Control[] spacers = Spacers;
		for (int i = 0; i < spacers.Length; i++)
		{
			spacers[i].Visible = visible;
		}
		Background.Visible = visible;
		if ((InputManager.IsInputSourceGamepad(lastInputSource) && !ShowOnGamepad) || (InputManager.IsInputSourceKeyboardOrMouse(lastInputSource) && !ShowOnKeyboard) || string.IsNullOrEmpty(ActionName))
		{
			return;
		}
		Array<InputEvent> array = InputMap.ActionGetEvents(new StringName(ActionName));
		if (DontShowIfActionIsMapped != null && !DontShowIfActionIsMapped.IsEmpty)
		{
			Array<InputEvent> array2 = InputMap.ActionGetEvents(DontShowIfActionIsMapped);
			foreach (InputEvent item in array2)
			{
				if (value.GetForInputEvent(item) != null)
				{
					return;
				}
			}
			if (lastInputSource == InputSource.Keyboard || lastInputSource == InputSource.Mouse)
			{
				foreach (InputEvent item2 in array2)
				{
					if (item2 is InputEventKey)
					{
						return;
					}
				}
			}
		}
		foreach (InputEvent item3 in array)
		{
			InputSourceButtonMappingEntry forInputEvent = value.GetForInputEvent(item3);
			if (forInputEvent != null)
			{
				PromptControl.Visible = true;
				IconBackground.Visible = forInputEvent.Icon == null;
				IconBackground.SelfModulate = Colors.White;
				if (forInputEvent.Icon != null && ShowBackgroundForIcon)
				{
					IconBackground.Visible = true;
					IconBackground.SelfModulate = Colors.Gray;
				}
				Icon.Visible = forInputEvent.Icon != null;
				Icon.Texture = forInputEvent.Icon;
				Text.Text = ((forInputEvent.Icon == null) ? item3.AsText() : string.Empty);
				TextHolder.Visible = forInputEvent.Icon == null;
				return;
			}
		}
		if (lastInputSource != InputSource.Keyboard && lastInputSource != InputSource.Mouse)
		{
			return;
		}
		foreach (InputEvent item4 in array)
		{
			if (item4 is InputEventKey inputEventKey)
			{
				PromptControl.Visible = true;
				Key key = ((inputEventKey.KeyLabel != Key.None) ? inputEventKey.KeyLabel : ((inputEventKey.PhysicalKeycode != Key.None) ? inputEventKey.PhysicalKeycode : inputEventKey.Keycode));
				IconBackground.Visible = true;
				IconBackground.SelfModulate = Colors.White;
				Icon.Visible = false;
				Text.Text = ((key == Key.Escape) ? "ESC" : OS.GetKeycodeString(key));
				TextHolder.Visible = true;
				break;
			}
		}
	}

	private void OnButtonClicked()
	{
		OnButtonPressed?.Invoke(this);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSettingsChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnLastInputSourceChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnOnLocalChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "locale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateWithActionName, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "actionName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "description", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateContent, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSettingsChanged && args.Count == 0)
		{
			OnSettingsChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnLastInputSourceChanged && args.Count == 1)
		{
			OnLastInputSourceChanged(VariantUtils.ConvertTo<InputSource>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnOnLocalChanged && args.Count == 1)
		{
			OnOnLocalChanged(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateWithActionName && args.Count == 2)
		{
			UpdateWithActionName(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateUI && args.Count == 1)
		{
			UpdateUI(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateContent && args.Count == 1)
		{
			UpdateContent(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonClicked && args.Count == 0)
		{
			OnButtonClicked();
			ret = default(godot_variant);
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
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnSettingsChanged)
		{
			return true;
		}
		if (method == MethodName.OnLastInputSourceChanged)
		{
			return true;
		}
		if (method == MethodName.OnOnLocalChanged)
		{
			return true;
		}
		if (method == MethodName.UpdateWithActionName)
		{
			return true;
		}
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		if (method == MethodName.UpdateContent)
		{
			return true;
		}
		if (method == MethodName.OnButtonClicked)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ActionName)
		{
			ActionName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Description)
		{
			Description = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.LocalizedDescription)
		{
			LocalizedDescription = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.ShowOnKeyboard)
		{
			ShowOnKeyboard = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowOnGamepad)
		{
			ShowOnGamepad = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowBackgroundForIcon)
		{
			ShowBackgroundForIcon = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsClickable)
		{
			IsClickable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DontShowIfActionIsMapped)
		{
			DontShowIfActionIsMapped = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.PromptControl)
		{
			PromptControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.Background)
		{
			Background = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == PropertyName.IconBackground)
		{
			IconBackground = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Text)
		{
			Text = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.TextHolder)
		{
			TextHolder = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ActionText)
		{
			ActionText = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.Button)
		{
			Button = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.Spacers)
		{
			Spacers = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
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
		if (name == PropertyName.ActionName)
		{
			value = VariantUtils.CreateFrom(in ActionName);
			return true;
		}
		if (name == PropertyName.Description)
		{
			value = VariantUtils.CreateFrom(in Description);
			return true;
		}
		if (name == PropertyName.LocalizedDescription)
		{
			value = VariantUtils.CreateFrom(in LocalizedDescription);
			return true;
		}
		if (name == PropertyName.ShowOnKeyboard)
		{
			value = VariantUtils.CreateFrom(in ShowOnKeyboard);
			return true;
		}
		if (name == PropertyName.ShowOnGamepad)
		{
			value = VariantUtils.CreateFrom(in ShowOnGamepad);
			return true;
		}
		if (name == PropertyName.ShowBackgroundForIcon)
		{
			value = VariantUtils.CreateFrom(in ShowBackgroundForIcon);
			return true;
		}
		if (name == PropertyName.IsClickable)
		{
			value = VariantUtils.CreateFrom(in IsClickable);
			return true;
		}
		if (name == PropertyName.DontShowIfActionIsMapped)
		{
			value = VariantUtils.CreateFrom(in DontShowIfActionIsMapped);
			return true;
		}
		if (name == PropertyName.PromptControl)
		{
			value = VariantUtils.CreateFrom(in PromptControl);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
			return true;
		}
		if (name == PropertyName.Background)
		{
			value = VariantUtils.CreateFrom(in Background);
			return true;
		}
		if (name == PropertyName.IconBackground)
		{
			value = VariantUtils.CreateFrom(in IconBackground);
			return true;
		}
		if (name == PropertyName.Text)
		{
			value = VariantUtils.CreateFrom(in Text);
			return true;
		}
		if (name == PropertyName.TextHolder)
		{
			value = VariantUtils.CreateFrom(in TextHolder);
			return true;
		}
		if (name == PropertyName.ActionText)
		{
			value = VariantUtils.CreateFrom(in ActionText);
			return true;
		}
		if (name == PropertyName.Button)
		{
			value = VariantUtils.CreateFrom(in Button);
			return true;
		}
		if (name == PropertyName.Spacers)
		{
			GodotObject[] spacers = Spacers;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(spacers);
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
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.ActionName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Description, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LocalizedDescription, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowOnKeyboard, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowOnGamepad, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowBackgroundForIcon, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsClickable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.StringName, PropertyName.DontShowIfActionIsMapped, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PromptControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Background, PropertyHint.NodeType, "PanelContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IconBackground, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Text, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TextHolder, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ActionText, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Button, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Spacers, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ActionName, Variant.From(in ActionName));
		info.AddProperty(PropertyName.Description, Variant.From(in Description));
		info.AddProperty(PropertyName.LocalizedDescription, Variant.From(in LocalizedDescription));
		info.AddProperty(PropertyName.ShowOnKeyboard, Variant.From(in ShowOnKeyboard));
		info.AddProperty(PropertyName.ShowOnGamepad, Variant.From(in ShowOnGamepad));
		info.AddProperty(PropertyName.ShowBackgroundForIcon, Variant.From(in ShowBackgroundForIcon));
		info.AddProperty(PropertyName.IsClickable, Variant.From(in IsClickable));
		info.AddProperty(PropertyName.DontShowIfActionIsMapped, Variant.From(in DontShowIfActionIsMapped));
		info.AddProperty(PropertyName.PromptControl, Variant.From(in PromptControl));
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.Background, Variant.From(in Background));
		info.AddProperty(PropertyName.IconBackground, Variant.From(in IconBackground));
		info.AddProperty(PropertyName.Text, Variant.From(in Text));
		info.AddProperty(PropertyName.TextHolder, Variant.From(in TextHolder));
		info.AddProperty(PropertyName.ActionText, Variant.From(in ActionText));
		info.AddProperty(PropertyName.Button, Variant.From(in Button));
		StringName spacers = PropertyName.Spacers;
		GodotObject[] spacers2 = Spacers;
		info.AddProperty(spacers, Variant.CreateFrom(spacers2));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ActionName, out var value))
		{
			ActionName = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Description, out var value2))
		{
			Description = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName.LocalizedDescription, out var value3))
		{
			LocalizedDescription = value3.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.ShowOnKeyboard, out var value4))
		{
			ShowOnKeyboard = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowOnGamepad, out var value5))
		{
			ShowOnGamepad = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowBackgroundForIcon, out var value6))
		{
			ShowBackgroundForIcon = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsClickable, out var value7))
		{
			IsClickable = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DontShowIfActionIsMapped, out var value8))
		{
			DontShowIfActionIsMapped = value8.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.PromptControl, out var value9))
		{
			PromptControl = value9.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Icon, out var value10))
		{
			Icon = value10.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.Background, out var value11))
		{
			Background = value11.As<PanelContainer>();
		}
		if (info.TryGetProperty(PropertyName.IconBackground, out var value12))
		{
			IconBackground = value12.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Text, out var value13))
		{
			Text = value13.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.TextHolder, out var value14))
		{
			TextHolder = value14.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ActionText, out var value15))
		{
			ActionText = value15.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.Button, out var value16))
		{
			Button = value16.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.Spacers, out var value17))
		{
			Spacers = value17.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value18))
		{
			_lastInputSource = value18.As<InputSource>();
		}
	}
}
