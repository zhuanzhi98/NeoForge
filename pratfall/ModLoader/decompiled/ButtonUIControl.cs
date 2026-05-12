using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/ButtonUIControl.cs")]
public class ButtonUIControl : UIControlBase
{
	public new class MethodName : UIControlBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName ButtonOnMouseEntered = "ButtonOnMouseEntered";

		public static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName OnButtonPressedInternal = "OnButtonPressedInternal";

		public new static readonly StringName SetEnabled = "SetEnabled";
	}

	public new class PropertyName : UIControlBase.PropertyName
	{
		public static readonly StringName Title = "Title";

		public static readonly StringName Button = "Button";

		public static readonly StringName BackgroundRect = "BackgroundRect";

		public static readonly StringName _hadFocusLastFrame = "_hadFocusLastFrame";
	}

	public new class SignalName : UIControlBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	public Action OnButtonPressed;

	private bool _hadFocusLastFrame;

	public override void _EnterTree()
	{
		base._EnterTree();
		Button.MouseEntered += ButtonOnMouseEntered;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Button.MouseEntered -= ButtonOnMouseEntered;
	}

	private void ButtonOnMouseEntered()
	{
		GrabFocus();
	}

	public void OnUIUpdate(double delta)
	{
		if (!base.IsEnabled)
		{
			return;
		}
		bool flag = HasFocus();
		if (flag && Input.IsActionJustPressed(InputActions.UiAccept))
		{
			OnButtonPressedInternal();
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
	}

	private void OnButtonPressedInternal()
	{
		if (base.IsEnabled)
		{
			OnButtonPressed?.Invoke();
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		Button.Disabled = !enabled;
		Button.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ButtonOnMouseEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnButtonPressedInternal, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ButtonOnMouseEntered && args.Count == 0)
		{
			ButtonOnMouseEntered();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonPressedInternal && args.Count == 0)
		{
			OnButtonPressedInternal();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetEnabled && args.Count == 1)
		{
			SetEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.ButtonOnMouseEntered)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.OnButtonPressedInternal)
		{
			return true;
		}
		if (method == MethodName.SetEnabled)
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
		if (name == PropertyName.Button)
		{
			Button = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundRect)
		{
			BackgroundRect = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			_hadFocusLastFrame = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.Button)
		{
			value = VariantUtils.CreateFrom(in Button);
			return true;
		}
		if (name == PropertyName.BackgroundRect)
		{
			value = VariantUtils.CreateFrom(in BackgroundRect);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			value = VariantUtils.CreateFrom(in _hadFocusLastFrame);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Button, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackgroundRect, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hadFocusLastFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Title, Variant.From(in Title));
		info.AddProperty(PropertyName.Button, Variant.From(in Button));
		info.AddProperty(PropertyName.BackgroundRect, Variant.From(in BackgroundRect));
		info.AddProperty(PropertyName._hadFocusLastFrame, Variant.From(in _hadFocusLastFrame));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Title, out var value))
		{
			Title = value.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.Button, out var value2))
		{
			Button = value2.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundRect, out var value3))
		{
			BackgroundRect = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._hadFocusLastFrame, out var value4))
		{
			_hadFocusLastFrame = value4.As<bool>();
		}
	}
}
