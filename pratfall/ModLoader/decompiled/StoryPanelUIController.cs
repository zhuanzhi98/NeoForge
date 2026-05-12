using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/StoryPanelUIController.cs")]
public class StoryPanelUIController : UIViewControllerBase, ILifecycleHandler
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public static readonly StringName ShowStoryPanels = "ShowStoryPanels";

		public new static readonly StringName Show = "Show";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName ShowPanel = "ShowPanel";

		public static readonly StringName NextPanel = "NextPanel";

		public static readonly StringName PreviousPanel = "PreviousPanel";

		public static readonly StringName Skip = "Skip";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName Panel = "Panel";

		public static readonly StringName RandomRotation = "RandomRotation";

		public static readonly StringName Controls = "Controls";

		public static readonly StringName ShowGamepadControl = "ShowGamepadControl";

		public static readonly StringName ShowKeyboardControl = "ShowKeyboardControl";

		public static readonly StringName _lastInputSource = "_lastInputSource";

		public static readonly StringName _storyPanels = "_storyPanels";

		public static readonly StringName _currentPanel = "_currentPanel";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static StoryPanelUIController Instance;

	[Export(PropertyHint.None, "")]
	public TextureRect Panel;

	[Export(PropertyHint.None, "")]
	public Vector2 RandomRotation = new Vector2(-5f, 5f);

	[Export(PropertyHint.None, "")]
	public Control Controls;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	private InputSource _lastInputSource;

	private Texture2D[] _storyPanels;

	private int _currentPanel;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (IsVisible() && InputManager.IsCursorVisible)
		{
			if (Input.IsActionJustPressed(InputActions.UiLeft))
			{
				PreviousPanel();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			else if (Input.IsActionJustPressed(InputActions.UiRight) || Input.IsActionJustPressed(InputActions.UiAccept))
			{
				NextPanel();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			UpdateInputChange();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (IsVisible() && InputManager.IsCursorVisible && inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				Skip();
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

	public void ShowStoryPanels(Texture2D[] panels, bool showControls = true)
	{
		Controls.Visible = showControls;
		_currentPanel = 0;
		_storyPanels = panels;
		if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.SetVisible(isVisible: false);
		}
		ShowPanel(0);
		Show();
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			InputManager.Instance.RequestShowCursor(this);
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			InputManager.Instance.ReleaseShowCursor(this);
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetVisible(isVisible: true);
			}
			_storyPanels = null;
			Panel.Texture = null;
		}
		base.Hide();
	}

	private void ShowPanel(int index)
	{
		if (Panel.IsValid() && _storyPanels != null)
		{
			if (index >= 0 && index < _storyPanels.Length)
			{
				Panel.Texture = _storyPanels[index];
			}
			Panel.RotationDegrees = (float)GD.RandRange(RandomRotation.X, RandomRotation.Y);
		}
	}

	private void NextPanel()
	{
		if (_storyPanels != null)
		{
			_currentPanel++;
			if (_currentPanel < _storyPanels.Length)
			{
				ShowPanel(_currentPanel);
			}
			else
			{
				Hide();
			}
		}
	}

	private void PreviousPanel()
	{
		if (_currentPanel != 0)
		{
			_currentPanel = Mathf.Max(0, _currentPanel - 1);
			ShowPanel(_currentPanel);
		}
	}

	private void Skip()
	{
		Hide();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowStoryPanels, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Array, "panels", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "showControls", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowPanel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.NextPanel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PreviousPanel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Skip, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.ShowStoryPanels && args.Count == 2)
		{
			ShowStoryPanels(VariantUtils.ConvertToSystemArrayOfGodotObject<Texture2D>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Show && args.Count == 0)
		{
			Show();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Hide && args.Count == 0)
		{
			Hide();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowPanel && args.Count == 1)
		{
			ShowPanel(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.NextPanel && args.Count == 0)
		{
			NextPanel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PreviousPanel && args.Count == 0)
		{
			PreviousPanel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Skip && args.Count == 0)
		{
			Skip();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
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
		if (method == MethodName._Process)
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
		if (method == MethodName.ShowStoryPanels)
		{
			return true;
		}
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.Hide)
		{
			return true;
		}
		if (method == MethodName.ShowPanel)
		{
			return true;
		}
		if (method == MethodName.NextPanel)
		{
			return true;
		}
		if (method == MethodName.PreviousPanel)
		{
			return true;
		}
		if (method == MethodName.Skip)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Panel)
		{
			Panel = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.RandomRotation)
		{
			RandomRotation = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.Controls)
		{
			Controls = VariantUtils.ConvertTo<Control>(in value);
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
		if (name == PropertyName._storyPanels)
		{
			_storyPanels = VariantUtils.ConvertToSystemArrayOfGodotObject<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName._currentPanel)
		{
			_currentPanel = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Panel)
		{
			value = VariantUtils.CreateFrom(in Panel);
			return true;
		}
		if (name == PropertyName.RandomRotation)
		{
			value = VariantUtils.CreateFrom(in RandomRotation);
			return true;
		}
		if (name == PropertyName.Controls)
		{
			value = VariantUtils.CreateFrom(in Controls);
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
		if (name == PropertyName._storyPanels)
		{
			GodotObject[] storyPanels = _storyPanels;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(storyPanels);
			return true;
		}
		if (name == PropertyName._currentPanel)
		{
			value = VariantUtils.CreateFrom(in _currentPanel);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Panel, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.RandomRotation, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Controls, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowGamepadControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShowKeyboardControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, PropertyName._storyPanels, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentPanel, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Panel, Variant.From(in Panel));
		info.AddProperty(PropertyName.RandomRotation, Variant.From(in RandomRotation));
		info.AddProperty(PropertyName.Controls, Variant.From(in Controls));
		info.AddProperty(PropertyName.ShowGamepadControl, Variant.From(in ShowGamepadControl));
		info.AddProperty(PropertyName.ShowKeyboardControl, Variant.From(in ShowKeyboardControl));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
		StringName storyPanels = PropertyName._storyPanels;
		GodotObject[] storyPanels2 = _storyPanels;
		info.AddProperty(storyPanels, Variant.CreateFrom(storyPanels2));
		info.AddProperty(PropertyName._currentPanel, Variant.From(in _currentPanel));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Panel, out var value))
		{
			Panel = value.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotation, out var value2))
		{
			RandomRotation = value2.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.Controls, out var value3))
		{
			Controls = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowGamepadControl, out var value4))
		{
			ShowGamepadControl = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowKeyboardControl, out var value5))
		{
			ShowKeyboardControl = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value6))
		{
			_lastInputSource = value6.As<InputSource>();
		}
		if (info.TryGetProperty(PropertyName._storyPanels, out var value7))
		{
			_storyPanels = value7.AsGodotObjectArray<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName._currentPanel, out var value8))
		{
			_currentPanel = value8.As<int>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
