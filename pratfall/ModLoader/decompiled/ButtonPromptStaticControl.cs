using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/ButtonPromptStaticControl.cs")]
public class ButtonPromptStaticControl : Control
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnLastInputSourceChanged = "OnLastInputSourceChanged";

		public static readonly StringName OnSettingsChanged = "OnSettingsChanged";

		public static readonly StringName UpdateWithActionName = "UpdateWithActionName";

		public static readonly StringName UpdateUI = "UpdateUI";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName ActionName = "ActionName";

		public static readonly StringName InputType = "InputType";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName IconBackground = "IconBackground";

		public static readonly StringName Text = "Text";
	}

	public new class SignalName : Control.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public StringName ActionName;

	[Export(PropertyHint.None, "")]
	public InputType InputType;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Panel IconBackground;

	[Export(PropertyHint.None, "")]
	public Label Text;

	public override void _EnterTree()
	{
		base._EnterTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
		UpdateUI();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
	}

	private void OnLastInputSourceChanged(InputSource inputSource)
	{
		UpdateUI();
	}

	private void OnSettingsChanged()
	{
		UpdateUI();
	}

	public void UpdateWithActionName(StringName actionName)
	{
		ActionName = actionName;
		UpdateUI();
	}

	private void UpdateUI()
	{
		base.Visible = false;
		Array<InputEvent> array = InputMap.ActionGetEvents(ActionName);
		InputSource inputSource = ((InputType == InputType.KeyboardAndMouse) ? InputSource.Keyboard : InputManager.LastInputSource);
		if (InputType == InputType.Gamepad && !InputManager.IsInputSourceGamepad(inputSource))
		{
			inputSource = InputManager.FallbackGamepadInputSource;
		}
		InputSourceButtonMapping inputSourceButtonMapping = InputButtonMappingManager.Instance.InputSourceButtonMappings[inputSource];
		foreach (InputEvent item in array)
		{
			InputSourceButtonMappingEntry forInputEvent = inputSourceButtonMapping.GetForInputEvent(item);
			if (forInputEvent != null)
			{
				base.Visible = true;
				Icon.Visible = forInputEvent.Icon != null;
				Icon.Texture = forInputEvent.Icon;
				Text.Text = ((forInputEvent.Icon == null) ? item.AsText() : string.Empty);
				Text.Visible = forInputEvent.Icon == null;
				return;
			}
		}
		if (InputType != InputType.KeyboardAndMouse)
		{
			return;
		}
		foreach (InputEvent item2 in array)
		{
			if (item2 is InputEventKey inputEventKey)
			{
				base.Visible = true;
				Icon.Visible = false;
				Text.Text = OS.GetKeycodeString((inputEventKey.KeyLabel != Key.None) ? inputEventKey.KeyLabel : ((inputEventKey.PhysicalKeycode != Key.None) ? inputEventKey.PhysicalKeycode : inputEventKey.Keycode));
				Text.Visible = true;
				break;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnLastInputSourceChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "inputSource", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnSettingsChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateWithActionName, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.StringName, "actionName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnLastInputSourceChanged && args.Count == 1)
		{
			OnLastInputSourceChanged(VariantUtils.ConvertTo<InputSource>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSettingsChanged && args.Count == 0)
		{
			OnSettingsChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateWithActionName && args.Count == 1)
		{
			UpdateWithActionName(VariantUtils.ConvertTo<StringName>(in args[0]));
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
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnLastInputSourceChanged)
		{
			return true;
		}
		if (method == MethodName.OnSettingsChanged)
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
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ActionName)
		{
			ActionName = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.InputType)
		{
			InputType = VariantUtils.ConvertTo<InputType>(in value);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.IconBackground)
		{
			IconBackground = VariantUtils.ConvertTo<Panel>(in value);
			return true;
		}
		if (name == PropertyName.Text)
		{
			Text = VariantUtils.ConvertTo<Label>(in value);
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
		if (name == PropertyName.InputType)
		{
			value = VariantUtils.CreateFrom(in InputType);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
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
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.StringName, PropertyName.ActionName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.InputType, PropertyHint.Enum, "KeyboardAndMouse,Gamepad", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IconBackground, PropertyHint.NodeType, "Panel", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Text, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ActionName, Variant.From(in ActionName));
		info.AddProperty(PropertyName.InputType, Variant.From(in InputType));
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.IconBackground, Variant.From(in IconBackground));
		info.AddProperty(PropertyName.Text, Variant.From(in Text));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ActionName, out var value))
		{
			ActionName = value.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.InputType, out var value2))
		{
			InputType = value2.As<InputType>();
		}
		if (info.TryGetProperty(PropertyName.Icon, out var value3))
		{
			Icon = value3.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.IconBackground, out var value4))
		{
			IconBackground = value4.As<Panel>();
		}
		if (info.TryGetProperty(PropertyName.Text, out var value5))
		{
			Text = value5.As<Label>();
		}
	}
}
