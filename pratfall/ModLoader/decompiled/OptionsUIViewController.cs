using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/options/OptionsUIViewController.cs")]
public class OptionsUIViewController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnResetCategoryButtonPressed = "OnResetCategoryButtonPressed";

		public static readonly StringName OnButtonPressed = "OnButtonPressed";

		public static readonly StringName CloseOptionsUI = "CloseOptionsUI";

		public new static readonly StringName OnGuiFocusChanged = "OnGuiFocusChanged";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public static readonly StringName SetTabActive = "SetTabActive";

		public static readonly StringName GetActiveTabView = "GetActiveTabView";

		public static readonly StringName ShowResetAllDialog = "ShowResetAllDialog";

		public static readonly StringName ApplySettings = "ApplySettings";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName Background = "Background";

		public static readonly StringName TabBar = "TabBar";

		public static readonly StringName TabBarItems = "TabBarItems";

		public static readonly StringName ResetCategoryButtonPrompt = "ResetCategoryButtonPrompt";

		public static readonly StringName BackButtonPrompt = "BackButtonPrompt";

		public static readonly StringName ShowGamepadControl = "ShowGamepadControl";

		public static readonly StringName ShowKeyboardControl = "ShowKeyboardControl";

		public static readonly StringName _lastInputSource = "_lastInputSource";

		public static readonly StringName _currentTabIndex = "_currentTabIndex";

		public static readonly StringName _currentControl = "_currentControl";

		public static readonly StringName _currentNode = "_currentNode";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public ColorRect Background;

	[Export(PropertyHint.None, "")]
	public TabBar TabBar;

	[Export(PropertyHint.None, "")]
	public OptionsContentUIViewBase[] TabBarItems;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl ResetCategoryButtonPrompt;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl BackButtonPrompt;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	private InputSource _lastInputSource;

	private int _currentTabIndex;

	private UIControlBase _currentControl;

	private Control _currentNode;

	public override void _EnterTree()
	{
		base._EnterTree();
		if (ResetCategoryButtonPrompt.IsValid())
		{
			ButtonPromptControl resetCategoryButtonPrompt = ResetCategoryButtonPrompt;
			resetCategoryButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(resetCategoryButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnResetCategoryButtonPressed));
		}
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	public override void _Ready()
	{
		base._Ready();
		OptionsContentUIViewBase[] tabBarItems = TabBarItems;
		foreach (OptionsContentUIViewBase obj in tabBarItems)
		{
			obj.Visible = false;
			obj.OptionsViewController = this;
		}
		UpdateInputChange();
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		TabBar.SetCurrentTab(_currentTabIndex);
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Remove(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	private void OnResetCategoryButtonPressed(ButtonPromptControl prompt)
	{
		ShowResetAllDialog();
	}

	private void OnButtonPressed(ButtonPromptControl prompt)
	{
		CloseOptionsUI();
	}

	public void CloseOptionsUI()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				Hide();
			}
		}, 1uL);
	}

	public override void OnGuiFocusChanged(Control node)
	{
		base.OnGuiFocusChanged(node);
		if (node is UIControlBase currentControl)
		{
			_currentControl = currentControl;
			OptionsContentUIViewBase activeTabView = GetActiveTabView();
			if (activeTabView.IsValid())
			{
				activeTabView.LastFocusedControl = node;
				activeTabView.OnGuiFocusChanged(node);
			}
		}
		else
		{
			_currentControl = null;
		}
		_currentNode = node;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible)
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.UiTabNext))
		{
			int currentTabIndex = _currentTabIndex;
			currentTabIndex = (currentTabIndex + 1) % TabBar.TabCount;
			TabBar.SetCurrentTab(currentTabIndex);
			SetTabActive(currentTabIndex);
		}
		if (Input.IsActionJustPressed(InputActions.UiTabPrev))
		{
			int currentTabIndex2 = _currentTabIndex;
			currentTabIndex2 = (currentTabIndex2 - 1 + TabBar.TabCount) % TabBar.TabCount;
			TabBar.SetCurrentTab(currentTabIndex2);
			SetTabActive(currentTabIndex2);
		}
		if (Input.IsActionJustPressed(InputActions.UiResetOption))
		{
			if (_currentControl.IsValid())
			{
				_currentControl.ApplyDefaultValue();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			else if (_currentNode.IsValid() && _currentNode is InputRemappingButton inputRemappingButton)
			{
				inputRemappingButton.ApplyDefaultValue();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
		}
		if (Input.IsActionJustPressed(InputActions.UiResetCategoryOption))
		{
			ShowResetAllDialog();
		}
		OptionsContentUIViewBase activeTabView = GetActiveTabView();
		if (activeTabView.IsValid())
		{
			activeTabView.OnUIUpdate(delta);
		}
		UpdateInputChange();
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (IsVisible() && InputManager.IsCursorVisible && inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				Hide();
			}, 1uL);
		}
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

	public void SetTabActive(int index)
	{
		OptionsContentUIViewBase activeTabView = GetActiveTabView();
		if (activeTabView.IsValid() && activeTabView.IsVisible())
		{
			activeTabView.Visible = false;
			activeTabView.OnViewDidDisappear();
		}
		_currentTabIndex = index;
		activeTabView = GetActiveTabView();
		if (activeTabView.IsValid())
		{
			activeTabView.Visible = true;
			activeTabView.OnViewDidAppear();
		}
	}

	private OptionsContentUIViewBase GetActiveTabView()
	{
		return TabBarItems[_currentTabIndex];
	}

	private void ShowResetAllDialog()
	{
		OptionsContentUIViewBase tabView = GetActiveTabView();
		if (!tabView.IsValid())
		{
			return;
		}
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.DialogResetSettingsCategoryTitleText,
			Message = Localization.DialogResetSettingsCategoryText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				tabView.FindChildrenRecursive(delegate(UIControlBase control)
				{
					if (control.IsValid())
					{
						control.ApplyDefaultValue();
					}
				});
				tabView.OnResetCategory();
				UISoundManager.Instance.Play(UISoundType.Click);
				SettingsManager.SaveSettings();
			}
		});
	}

	private void ApplySettings()
	{
		SettingsManager.SaveSettings();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(15)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnResetCategoryButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prompt", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prompt", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false)
			}, null),
			new MethodInfo(MethodName.CloseOptionsUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGuiFocusChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetTabActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetActiveTabView, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowResetAllDialog, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplySettings, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.ViewDidAppear && args.Count == 0)
		{
			ViewDidAppear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnResetCategoryButtonPressed && args.Count == 1)
		{
			OnResetCategoryButtonPressed(VariantUtils.ConvertTo<ButtonPromptControl>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonPressed && args.Count == 1)
		{
			OnButtonPressed(VariantUtils.ConvertTo<ButtonPromptControl>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CloseOptionsUI && args.Count == 0)
		{
			CloseOptionsUI();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged && args.Count == 1)
		{
			OnGuiFocusChanged(VariantUtils.ConvertTo<Control>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInputChange && args.Count == 0)
		{
			UpdateInputChange();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetTabActive && args.Count == 1)
		{
			SetTabActive(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetActiveTabView && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<OptionsContentUIViewBase>(GetActiveTabView());
			return true;
		}
		if (method == MethodName.ShowResetAllDialog && args.Count == 0)
		{
			ShowResetAllDialog();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplySettings && args.Count == 0)
		{
			ApplySettings();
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
		if (method == MethodName.ViewDidAppear)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnResetCategoryButtonPressed)
		{
			return true;
		}
		if (method == MethodName.OnButtonPressed)
		{
			return true;
		}
		if (method == MethodName.CloseOptionsUI)
		{
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.UpdateInputChange)
		{
			return true;
		}
		if (method == MethodName.SetTabActive)
		{
			return true;
		}
		if (method == MethodName.GetActiveTabView)
		{
			return true;
		}
		if (method == MethodName.ShowResetAllDialog)
		{
			return true;
		}
		if (method == MethodName.ApplySettings)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Background)
		{
			Background = VariantUtils.ConvertTo<ColorRect>(in value);
			return true;
		}
		if (name == PropertyName.TabBar)
		{
			TabBar = VariantUtils.ConvertTo<TabBar>(in value);
			return true;
		}
		if (name == PropertyName.TabBarItems)
		{
			TabBarItems = VariantUtils.ConvertToSystemArrayOfGodotObject<OptionsContentUIViewBase>(in value);
			return true;
		}
		if (name == PropertyName.ResetCategoryButtonPrompt)
		{
			ResetCategoryButtonPrompt = VariantUtils.ConvertTo<ButtonPromptControl>(in value);
			return true;
		}
		if (name == PropertyName.BackButtonPrompt)
		{
			BackButtonPrompt = VariantUtils.ConvertTo<ButtonPromptControl>(in value);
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
		if (name == PropertyName._lastInputSource)
		{
			_lastInputSource = VariantUtils.ConvertTo<InputSource>(in value);
			return true;
		}
		if (name == PropertyName._currentTabIndex)
		{
			_currentTabIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._currentControl)
		{
			_currentControl = VariantUtils.ConvertTo<UIControlBase>(in value);
			return true;
		}
		if (name == PropertyName._currentNode)
		{
			_currentNode = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Background)
		{
			value = VariantUtils.CreateFrom(in Background);
			return true;
		}
		if (name == PropertyName.TabBar)
		{
			value = VariantUtils.CreateFrom(in TabBar);
			return true;
		}
		if (name == PropertyName.TabBarItems)
		{
			GodotObject[] tabBarItems = TabBarItems;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(tabBarItems);
			return true;
		}
		if (name == PropertyName.ResetCategoryButtonPrompt)
		{
			value = VariantUtils.CreateFrom(in ResetCategoryButtonPrompt);
			return true;
		}
		if (name == PropertyName.BackButtonPrompt)
		{
			value = VariantUtils.CreateFrom(in BackButtonPrompt);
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
		if (name == PropertyName._lastInputSource)
		{
			value = VariantUtils.CreateFrom(in _lastInputSource);
			return true;
		}
		if (name == PropertyName._currentTabIndex)
		{
			value = VariantUtils.CreateFrom(in _currentTabIndex);
			return true;
		}
		if (name == PropertyName._currentControl)
		{
			value = VariantUtils.CreateFrom(in _currentControl);
			return true;
		}
		if (name == PropertyName._currentNode)
		{
			value = VariantUtils.CreateFrom(in _currentNode);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Background, PropertyHint.NodeType, "ColorRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TabBar, PropertyHint.NodeType, "TabBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.TabBarItems, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResetCategoryButtonPrompt, PropertyHint.NodeType, "ButtonPromptControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackButtonPrompt, PropertyHint.NodeType, "ButtonPromptControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowGamepadControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowKeyboardControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentTabIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentControl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Background, Variant.From(in Background));
		info.AddProperty(PropertyName.TabBar, Variant.From(in TabBar));
		StringName tabBarItems = PropertyName.TabBarItems;
		GodotObject[] tabBarItems2 = TabBarItems;
		info.AddProperty(tabBarItems, Variant.CreateFrom(tabBarItems2));
		info.AddProperty(PropertyName.ResetCategoryButtonPrompt, Variant.From(in ResetCategoryButtonPrompt));
		info.AddProperty(PropertyName.BackButtonPrompt, Variant.From(in BackButtonPrompt));
		info.AddProperty(PropertyName.ShowGamepadControl, Variant.From(in ShowGamepadControl));
		info.AddProperty(PropertyName.ShowKeyboardControl, Variant.From(in ShowKeyboardControl));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
		info.AddProperty(PropertyName._currentTabIndex, Variant.From(in _currentTabIndex));
		info.AddProperty(PropertyName._currentControl, Variant.From(in _currentControl));
		info.AddProperty(PropertyName._currentNode, Variant.From(in _currentNode));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Background, out var value))
		{
			Background = value.As<ColorRect>();
		}
		if (info.TryGetProperty(PropertyName.TabBar, out var value2))
		{
			TabBar = value2.As<TabBar>();
		}
		if (info.TryGetProperty(PropertyName.TabBarItems, out var value3))
		{
			TabBarItems = value3.AsGodotObjectArray<OptionsContentUIViewBase>();
		}
		if (info.TryGetProperty(PropertyName.ResetCategoryButtonPrompt, out var value4))
		{
			ResetCategoryButtonPrompt = value4.As<ButtonPromptControl>();
		}
		if (info.TryGetProperty(PropertyName.BackButtonPrompt, out var value5))
		{
			BackButtonPrompt = value5.As<ButtonPromptControl>();
		}
		if (info.TryGetProperty(PropertyName.ShowGamepadControl, out var value6))
		{
			ShowGamepadControl = value6.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowKeyboardControl, out var value7))
		{
			ShowKeyboardControl = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value8))
		{
			_lastInputSource = value8.As<InputSource>();
		}
		if (info.TryGetProperty(PropertyName._currentTabIndex, out var value9))
		{
			_currentTabIndex = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName._currentControl, out var value10))
		{
			_currentControl = value10.As<UIControlBase>();
		}
		if (info.TryGetProperty(PropertyName._currentNode, out var value11))
		{
			_currentNode = value11.As<Control>();
		}
	}
}
