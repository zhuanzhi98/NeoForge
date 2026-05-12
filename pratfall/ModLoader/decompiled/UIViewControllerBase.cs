using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/base/UIViewControllerBase.cs")]
public abstract class UIViewControllerBase : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName ViewDidAppear = "ViewDidAppear";

		public static readonly StringName ViewDidDisappear = "ViewDidDisappear";

		public static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName OnGuiFocusChanged = "OnGuiFocusChanged";

		public static readonly StringName ShowAsOverlay = "ShowAsOverlay";

		public static readonly StringName GetAnimationType = "GetAnimationType";

		public static readonly StringName ResetFocus = "ResetFocus";

		public static readonly StringName Show = "Show";

		public static readonly StringName Hide = "Hide";

		public static readonly StringName IsVisible = "IsVisible";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName ParentViewController = "ParentViewController";

		public static readonly StringName LastFocusedControl = "LastFocusedControl";

		public static readonly StringName RootLayer = "RootLayer";

		public static readonly StringName RootControl = "RootControl";

		public static readonly StringName DefaultFocusControl = "DefaultFocusControl";

		public static readonly StringName IsVisibleOnReady = "IsVisibleOnReady";

		public static readonly StringName OverrideProcessMode = "OverrideProcessMode";

		public static readonly StringName _defaultProcessMode = "_defaultProcessMode";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public Control RootControl;

	[Export(PropertyHint.None, "")]
	public Control DefaultFocusControl;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool IsVisibleOnReady;

	[Export(PropertyHint.None, "")]
	public bool OverrideProcessMode = true;

	private ProcessModeEnum _defaultProcessMode;

	public UIViewControllerBase ParentViewController { get; set; }

	public Control LastFocusedControl { get; set; }

	public override void _Ready()
	{
		base._Ready();
		if (OverrideProcessMode)
		{
			base.ProcessMode = ProcessModeEnum.Always;
		}
		_defaultProcessMode = base.ProcessMode;
		RootLayer.Visible = false;
		SetProcess(enable: false);
		if (IsVisibleOnReady)
		{
			Show();
		}
	}

	public virtual void ViewDidAppear()
	{
		ResetFocus();
	}

	public virtual void ViewDidDisappear()
	{
	}

	public virtual void OnUIUpdate(double delta)
	{
	}

	public virtual void OnGuiFocusChanged(Control node)
	{
	}

	public virtual bool ShowAsOverlay()
	{
		return false;
	}

	public virtual UIViewControllerAnimationType GetAnimationType()
	{
		return UIViewControllerAnimationType.Fade;
	}

	public void ResetFocus()
	{
		if (LastFocusedControl.IsValid())
		{
			LastFocusedControl.GrabFocus();
		}
		else if (DefaultFocusControl.IsValid())
		{
			DefaultFocusControl.GrabFocus();
		}
	}

	public virtual void Show()
	{
		if (!IsVisible())
		{
			base.ProcessMode = _defaultProcessMode;
			UIViewControllerManager.Instance.ShowViewController(this, GetAnimationType());
		}
	}

	public virtual void Hide()
	{
		if (IsVisible())
		{
			base.ProcessMode = ProcessModeEnum.Disabled;
			UIViewControllerManager.Instance.HideViewController(this, GetAnimationType());
		}
	}

	public bool IsVisible()
	{
		return RootLayer.IsVisible();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnGuiFocusChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName.ShowAsOverlay, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetAnimationType, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ResetFocus, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsVisible, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged && args.Count == 1)
		{
			OnGuiFocusChanged(VariantUtils.ConvertTo<Control>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowAsOverlay && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(ShowAsOverlay());
			return true;
		}
		if (method == MethodName.GetAnimationType && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<UIViewControllerAnimationType>(GetAnimationType());
			return true;
		}
		if (method == MethodName.ResetFocus && args.Count == 0)
		{
			ResetFocus();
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
		if (method == MethodName.IsVisible && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsVisible());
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
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged)
		{
			return true;
		}
		if (method == MethodName.ShowAsOverlay)
		{
			return true;
		}
		if (method == MethodName.GetAnimationType)
		{
			return true;
		}
		if (method == MethodName.ResetFocus)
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
		if (method == MethodName.IsVisible)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ParentViewController)
		{
			ParentViewController = VariantUtils.ConvertTo<UIViewControllerBase>(in value);
			return true;
		}
		if (name == PropertyName.LastFocusedControl)
		{
			LastFocusedControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.RootLayer)
		{
			RootLayer = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == PropertyName.RootControl)
		{
			RootControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.DefaultFocusControl)
		{
			DefaultFocusControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.IsVisibleOnReady)
		{
			IsVisibleOnReady = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OverrideProcessMode)
		{
			OverrideProcessMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._defaultProcessMode)
		{
			_defaultProcessMode = VariantUtils.ConvertTo<ProcessModeEnum>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ParentViewController)
		{
			value = VariantUtils.CreateFrom<UIViewControllerBase>(ParentViewController);
			return true;
		}
		if (name == PropertyName.LastFocusedControl)
		{
			value = VariantUtils.CreateFrom<Control>(LastFocusedControl);
			return true;
		}
		if (name == PropertyName.RootLayer)
		{
			value = VariantUtils.CreateFrom(in RootLayer);
			return true;
		}
		if (name == PropertyName.RootControl)
		{
			value = VariantUtils.CreateFrom(in RootControl);
			return true;
		}
		if (name == PropertyName.DefaultFocusControl)
		{
			value = VariantUtils.CreateFrom(in DefaultFocusControl);
			return true;
		}
		if (name == PropertyName.IsVisibleOnReady)
		{
			value = VariantUtils.CreateFrom(in IsVisibleOnReady);
			return true;
		}
		if (name == PropertyName.OverrideProcessMode)
		{
			value = VariantUtils.CreateFrom(in OverrideProcessMode);
			return true;
		}
		if (name == PropertyName._defaultProcessMode)
		{
			value = VariantUtils.CreateFrom(in _defaultProcessMode);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RootLayer, PropertyHint.NodeType, "CanvasLayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RootControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DefaultFocusControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsVisibleOnReady, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OverrideProcessMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParentViewController, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.LastFocusedControl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._defaultProcessMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ParentViewController, Variant.From<UIViewControllerBase>(ParentViewController));
		info.AddProperty(PropertyName.LastFocusedControl, Variant.From<Control>(LastFocusedControl));
		info.AddProperty(PropertyName.RootLayer, Variant.From(in RootLayer));
		info.AddProperty(PropertyName.RootControl, Variant.From(in RootControl));
		info.AddProperty(PropertyName.DefaultFocusControl, Variant.From(in DefaultFocusControl));
		info.AddProperty(PropertyName.IsVisibleOnReady, Variant.From(in IsVisibleOnReady));
		info.AddProperty(PropertyName.OverrideProcessMode, Variant.From(in OverrideProcessMode));
		info.AddProperty(PropertyName._defaultProcessMode, Variant.From(in _defaultProcessMode));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ParentViewController, out var value))
		{
			ParentViewController = value.As<UIViewControllerBase>();
		}
		if (info.TryGetProperty(PropertyName.LastFocusedControl, out var value2))
		{
			LastFocusedControl = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.RootLayer, out var value3))
		{
			RootLayer = value3.As<CanvasLayer>();
		}
		if (info.TryGetProperty(PropertyName.RootControl, out var value4))
		{
			RootControl = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.DefaultFocusControl, out var value5))
		{
			DefaultFocusControl = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.IsVisibleOnReady, out var value6))
		{
			IsVisibleOnReady = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OverrideProcessMode, out var value7))
		{
			OverrideProcessMode = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._defaultProcessMode, out var value8))
		{
			_defaultProcessMode = value8.As<ProcessModeEnum>();
		}
	}
}
