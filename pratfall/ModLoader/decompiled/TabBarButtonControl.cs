using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/TabBarButtonControl.cs")]
public class TabBarButtonControl : MarginContainer
{
	public new class MethodName : MarginContainer.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName SetActive = "SetActive";
	}

	public new class PropertyName : MarginContainer.PropertyName
	{
		public static readonly StringName Button = "Button";

		public static readonly StringName SelectedButtonColor = "SelectedButtonColor";

		public static readonly StringName _buttonColor = "_buttonColor";
	}

	public new class SignalName : MarginContainer.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Color SelectedButtonColor = new Color(0.2f, 0.8f, 0.2f);

	public Action OnClick;

	private Color _buttonColor;

	public override void _Ready()
	{
		base._Ready();
		_buttonColor = Button.Modulate;
		Button.Pressed += delegate
		{
			OnClick?.Invoke();
		};
	}

	public void SetActive(bool isActive)
	{
		if (isActive)
		{
			Button.Modulate = SelectedButtonColor;
		}
		else
		{
			Button.Modulate = _buttonColor;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isActive", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.SetActive && args.Count == 1)
		{
			SetActive(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.SetActive)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Button)
		{
			Button = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.SelectedButtonColor)
		{
			SelectedButtonColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName._buttonColor)
		{
			_buttonColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Button)
		{
			value = VariantUtils.CreateFrom(in Button);
			return true;
		}
		if (name == PropertyName.SelectedButtonColor)
		{
			value = VariantUtils.CreateFrom(in SelectedButtonColor);
			return true;
		}
		if (name == PropertyName._buttonColor)
		{
			value = VariantUtils.CreateFrom(in _buttonColor);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Button, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.SelectedButtonColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName._buttonColor, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Button, Variant.From(in Button));
		info.AddProperty(PropertyName.SelectedButtonColor, Variant.From(in SelectedButtonColor));
		info.AddProperty(PropertyName._buttonColor, Variant.From(in _buttonColor));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Button, out var value))
		{
			Button = value.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.SelectedButtonColor, out var value2))
		{
			SelectedButtonColor = value2.As<Color>();
		}
		if (info.TryGetProperty(PropertyName._buttonColor, out var value3))
		{
			_buttonColor = value3.As<Color>();
		}
	}
}
