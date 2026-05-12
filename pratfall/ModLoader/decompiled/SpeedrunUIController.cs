using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/SpeedrunUIController.cs")]
public class SpeedrunUIController : Control
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName Show = "Show";

		public static readonly StringName SetTime = "SetTime";

		public static readonly StringName FormatHhMmSsFff = "FormatHhMmSsFff";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName Root = "Root";

		public static readonly StringName Text = "Text";
	}

	public new class SignalName : Control.SignalName
	{
	}

	public static SpeedrunUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control Root;

	[Export(PropertyHint.None, "")]
	public Label Text;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		Show(show: false);
	}

	public void Show(bool show)
	{
		Root.Visible = show;
	}

	public void SetTime(ulong ms)
	{
		Text.Text = FormatHhMmSsFff(ms);
	}

	public static string FormatHhMmSsFff(ulong totalMs)
	{
		int item = (int)(totalMs % 1000);
		ulong num = totalMs / 1000;
		int item2 = (int)(num % 60);
		ulong num2 = num / 60;
		int item3 = (int)(num2 % 60);
		int item4 = (int)(num2 / 60 % 100);
		return string.Create(12, (item4, item3, item2, item), delegate(Span<char> span, (int h, int m, int s, int ms) v)
		{
			span[0] = (char)(48 + v.h / 10);
			span[1] = (char)(48 + v.h % 10);
			span[2] = ':';
			span[3] = (char)(48 + v.m / 10);
			span[4] = (char)(48 + v.m % 10);
			span[5] = ':';
			span[6] = (char)(48 + v.s / 10);
			span[7] = (char)(48 + v.s % 10);
			span[8] = '.';
			span[9] = (char)(48 + v.ms / 100);
			span[10] = (char)(48 + v.ms / 10 % 10);
			span[11] = (char)(48 + v.ms % 10);
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetTime, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "ms", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.FormatHhMmSsFff, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "totalMs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.Show && args.Count == 1)
		{
			Show(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetTime && args.Count == 1)
		{
			SetTime(VariantUtils.ConvertTo<ulong>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.FormatHhMmSsFff && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(FormatHhMmSsFff(VariantUtils.ConvertTo<ulong>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.FormatHhMmSsFff && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(FormatHhMmSsFff(VariantUtils.ConvertTo<ulong>(in args[0])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.SetTime)
		{
			return true;
		}
		if (method == MethodName.FormatHhMmSsFff)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Root)
		{
			Root = VariantUtils.ConvertTo<Control>(in value);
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
		if (name == PropertyName.Root)
		{
			value = VariantUtils.CreateFrom(in Root);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Root, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Text, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Root, Variant.From(in Root));
		info.AddProperty(PropertyName.Text, Variant.From(in Text));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Root, out var value))
		{
			Root = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Text, out var value2))
		{
			Text = value2.As<Label>();
		}
	}
}
