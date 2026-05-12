using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/credits/CreditsUIViewController.cs")]
public class CreditsUIViewController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName ViewDidAppear = "ViewDidAppear";

		public new static readonly StringName ViewDidDisappear = "ViewDidDisappear";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnButtonPressed = "OnButtonPressed";

		public static readonly StringName CloseCreditsUI = "CloseCreditsUI";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public static readonly StringName HandleManualScroll = "HandleManualScroll";

		public static readonly StringName ResetScrolling = "ResetScrolling";

		public static readonly StringName UpdateAutoScroll = "UpdateAutoScroll";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName MainScrollContainer = "MainScrollContainer";

		public static readonly StringName ContentRoot = "ContentRoot";

		public static readonly StringName BackButtonPrompt = "BackButtonPrompt";

		public static readonly StringName LogoTexture = "LogoTexture";

		public static readonly StringName LogoTextures = "LogoTextures";

		public static readonly StringName ShowGamepadControl = "ShowGamepadControl";

		public static readonly StringName ShowKeyboardControl = "ShowKeyboardControl";

		public static readonly StringName EnableAutoScroll = "EnableAutoScroll";

		public static readonly StringName ScrollSpeed = "ScrollSpeed";

		public static readonly StringName ManualScrollSpeed = "ManualScrollSpeed";

		public static readonly StringName DelayBeforeStart = "DelayBeforeStart";

		public static readonly StringName DelayAfterEnd = "DelayAfterEnd";

		public static readonly StringName _lastInputSource = "_lastInputSource";

		public static readonly StringName _scrolling = "_scrolling";

		public static readonly StringName _startTime = "_startTime";

		public static readonly StringName _scrollPos = "_scrollPos";

		public static readonly StringName _passedTime = "_passedTime";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public ScrollContainer MainScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control ContentRoot;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl BackButtonPrompt;

	[Export(PropertyHint.None, "")]
	public TextureRect LogoTexture;

	[Export(PropertyHint.None, "")]
	public Godot.Collections.Dictionary<string, Texture2D> LogoTextures;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[ExportGroup("Scroll Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool EnableAutoScroll;

	[Export(PropertyHint.None, "")]
	public float ScrollSpeed = 50f;

	[Export(PropertyHint.None, "")]
	public float ManualScrollSpeed = 700f;

	[Export(PropertyHint.None, "")]
	public float DelayBeforeStart = 3f;

	[Export(PropertyHint.None, "")]
	public float DelayAfterEnd = 3f;

	private InputSource _lastInputSource;

	private bool _scrolling;

	private double _startTime;

	private float _scrollPos;

	private double _passedTime;

	public override void _EnterTree()
	{
		base._EnterTree();
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	public override void _Ready()
	{
		base._Ready();
		ResetScrolling();
		UpdateInputChange();
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		ResetScrolling();
		Texture2D texture = LogoTextures["en"];
		if (LogoTextures.TryGetValue(SettingsManager.Current.General.Locale, out var value))
		{
			texture = value;
		}
		LogoTexture.Texture = texture;
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		ResetScrolling();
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

	private void OnButtonPressed(ButtonPromptControl prompt)
	{
		CloseCreditsUI();
	}

	private void CloseCreditsUI()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				Hide();
			}
		}, 1uL);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (EnableAutoScroll)
		{
			UpdateAutoScroll(delta);
		}
		else
		{
			HandleManualScroll(delta);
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

	private void HandleManualScroll(double delta)
	{
		float num = Input.GetActionStrength(InputActions.UiDown) - Input.GetActionStrength(InputActions.UiUp);
		if (Mathf.Abs(num) > 0.1f)
		{
			_scrolling = true;
			_scrollPos += num * ManualScrollSpeed * (float)delta;
			int num2 = (int)(MainScrollContainer.GetVScrollBar().MaxValue - MainScrollContainer.GetVScrollBar().Page);
			_scrollPos = Mathf.Clamp(_scrollPos, 0f, num2);
			MainScrollContainer.ScrollVertical = (int)_scrollPos;
		}
	}

	private void ResetScrolling()
	{
		MainScrollContainer.ScrollVertical = 0;
		_scrolling = false;
		_startTime = (double)Time.GetTicksMsec() / 1000.0;
		_scrollPos = 0f;
		_passedTime = 0.0;
	}

	private void UpdateAutoScroll(double delta)
	{
		if (!_scrolling)
		{
			if (!((double)Time.GetTicksMsec() / 1000.0 - _startTime > (double)DelayBeforeStart))
			{
				return;
			}
			_scrolling = true;
		}
		_scrollPos += ScrollSpeed * (float)delta;
		MainScrollContainer.ScrollVertical = (int)_scrollPos;
		int num = (int)(MainScrollContainer.GetVScrollBar().MaxValue - MainScrollContainer.GetVScrollBar().Page);
		if (MainScrollContainer.ScrollVertical >= num)
		{
			_passedTime += delta;
			if (_passedTime >= (double)DelayAfterEnd)
			{
				Hide();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(13)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prompt", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false)
			}, null),
			new MethodInfo(MethodName.CloseCreditsUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HandleManualScroll, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetScrolling, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateAutoScroll, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.ViewDidDisappear && args.Count == 0)
		{
			ViewDidDisappear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonPressed && args.Count == 1)
		{
			OnButtonPressed(VariantUtils.ConvertTo<ButtonPromptControl>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CloseCreditsUI && args.Count == 0)
		{
			CloseCreditsUI();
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
		if (method == MethodName.HandleManualScroll && args.Count == 1)
		{
			HandleManualScroll(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetScrolling && args.Count == 0)
		{
			ResetScrolling();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateAutoScroll && args.Count == 1)
		{
			UpdateAutoScroll(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.ViewDidDisappear)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnButtonPressed)
		{
			return true;
		}
		if (method == MethodName.CloseCreditsUI)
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
		if (method == MethodName.HandleManualScroll)
		{
			return true;
		}
		if (method == MethodName.ResetScrolling)
		{
			return true;
		}
		if (method == MethodName.UpdateAutoScroll)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MainScrollContainer)
		{
			MainScrollContainer = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == PropertyName.ContentRoot)
		{
			ContentRoot = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.BackButtonPrompt)
		{
			BackButtonPrompt = VariantUtils.ConvertTo<ButtonPromptControl>(in value);
			return true;
		}
		if (name == PropertyName.LogoTexture)
		{
			LogoTexture = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.LogoTextures)
		{
			LogoTextures = VariantUtils.ConvertToDictionary<string, Texture2D>(in value);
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
		if (name == PropertyName.EnableAutoScroll)
		{
			EnableAutoScroll = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ScrollSpeed)
		{
			ScrollSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ManualScrollSpeed)
		{
			ManualScrollSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DelayBeforeStart)
		{
			DelayBeforeStart = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DelayAfterEnd)
		{
			DelayAfterEnd = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			_lastInputSource = VariantUtils.ConvertTo<InputSource>(in value);
			return true;
		}
		if (name == PropertyName._scrolling)
		{
			_scrolling = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._startTime)
		{
			_startTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._scrollPos)
		{
			_scrollPos = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._passedTime)
		{
			_passedTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MainScrollContainer)
		{
			value = VariantUtils.CreateFrom(in MainScrollContainer);
			return true;
		}
		if (name == PropertyName.ContentRoot)
		{
			value = VariantUtils.CreateFrom(in ContentRoot);
			return true;
		}
		if (name == PropertyName.BackButtonPrompt)
		{
			value = VariantUtils.CreateFrom(in BackButtonPrompt);
			return true;
		}
		if (name == PropertyName.LogoTexture)
		{
			value = VariantUtils.CreateFrom(in LogoTexture);
			return true;
		}
		if (name == PropertyName.LogoTextures)
		{
			value = VariantUtils.CreateFromDictionary(LogoTextures);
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
		if (name == PropertyName.EnableAutoScroll)
		{
			value = VariantUtils.CreateFrom(in EnableAutoScroll);
			return true;
		}
		if (name == PropertyName.ScrollSpeed)
		{
			value = VariantUtils.CreateFrom(in ScrollSpeed);
			return true;
		}
		if (name == PropertyName.ManualScrollSpeed)
		{
			value = VariantUtils.CreateFrom(in ManualScrollSpeed);
			return true;
		}
		if (name == PropertyName.DelayBeforeStart)
		{
			value = VariantUtils.CreateFrom(in DelayBeforeStart);
			return true;
		}
		if (name == PropertyName.DelayAfterEnd)
		{
			value = VariantUtils.CreateFrom(in DelayAfterEnd);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			value = VariantUtils.CreateFrom(in _lastInputSource);
			return true;
		}
		if (name == PropertyName._scrolling)
		{
			value = VariantUtils.CreateFrom(in _scrolling);
			return true;
		}
		if (name == PropertyName._startTime)
		{
			value = VariantUtils.CreateFrom(in _startTime);
			return true;
		}
		if (name == PropertyName._scrollPos)
		{
			value = VariantUtils.CreateFrom(in _scrollPos);
			return true;
		}
		if (name == PropertyName._passedTime)
		{
			value = VariantUtils.CreateFrom(in _passedTime);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.MainScrollContainer, PropertyHint.NodeType, "ScrollContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ContentRoot, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackButtonPrompt, PropertyHint.NodeType, "ButtonPromptControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LogoTexture, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName.LogoTextures, PropertyHint.TypeString, "4/0:;24/17:Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowGamepadControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowKeyboardControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Scroll Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnableAutoScroll, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ScrollSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ManualScrollSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DelayBeforeStart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DelayAfterEnd, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._scrolling, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._startTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._scrollPos, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._passedTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MainScrollContainer, Variant.From(in MainScrollContainer));
		info.AddProperty(PropertyName.ContentRoot, Variant.From(in ContentRoot));
		info.AddProperty(PropertyName.BackButtonPrompt, Variant.From(in BackButtonPrompt));
		info.AddProperty(PropertyName.LogoTexture, Variant.From(in LogoTexture));
		info.AddProperty(PropertyName.LogoTextures, Variant.CreateFrom(LogoTextures));
		info.AddProperty(PropertyName.ShowGamepadControl, Variant.From(in ShowGamepadControl));
		info.AddProperty(PropertyName.ShowKeyboardControl, Variant.From(in ShowKeyboardControl));
		info.AddProperty(PropertyName.EnableAutoScroll, Variant.From(in EnableAutoScroll));
		info.AddProperty(PropertyName.ScrollSpeed, Variant.From(in ScrollSpeed));
		info.AddProperty(PropertyName.ManualScrollSpeed, Variant.From(in ManualScrollSpeed));
		info.AddProperty(PropertyName.DelayBeforeStart, Variant.From(in DelayBeforeStart));
		info.AddProperty(PropertyName.DelayAfterEnd, Variant.From(in DelayAfterEnd));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
		info.AddProperty(PropertyName._scrolling, Variant.From(in _scrolling));
		info.AddProperty(PropertyName._startTime, Variant.From(in _startTime));
		info.AddProperty(PropertyName._scrollPos, Variant.From(in _scrollPos));
		info.AddProperty(PropertyName._passedTime, Variant.From(in _passedTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MainScrollContainer, out var value))
		{
			MainScrollContainer = value.As<ScrollContainer>();
		}
		if (info.TryGetProperty(PropertyName.ContentRoot, out var value2))
		{
			ContentRoot = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.BackButtonPrompt, out var value3))
		{
			BackButtonPrompt = value3.As<ButtonPromptControl>();
		}
		if (info.TryGetProperty(PropertyName.LogoTexture, out var value4))
		{
			LogoTexture = value4.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.LogoTextures, out var value5))
		{
			LogoTextures = value5.AsGodotDictionary<string, Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.ShowGamepadControl, out var value6))
		{
			ShowGamepadControl = value6.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowKeyboardControl, out var value7))
		{
			ShowKeyboardControl = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.EnableAutoScroll, out var value8))
		{
			EnableAutoScroll = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ScrollSpeed, out var value9))
		{
			ScrollSpeed = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ManualScrollSpeed, out var value10))
		{
			ManualScrollSpeed = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DelayBeforeStart, out var value11))
		{
			DelayBeforeStart = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DelayAfterEnd, out var value12))
		{
			DelayAfterEnd = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value13))
		{
			_lastInputSource = value13.As<InputSource>();
		}
		if (info.TryGetProperty(PropertyName._scrolling, out var value14))
		{
			_scrolling = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._startTime, out var value15))
		{
			_startTime = value15.As<double>();
		}
		if (info.TryGetProperty(PropertyName._scrollPos, out var value16))
		{
			_scrollPos = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName._passedTime, out var value17))
		{
			_passedTime = value17.As<double>();
		}
	}
}
