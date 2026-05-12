using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/options/OptionsContentUIViewBase.cs")]
public abstract class OptionsContentUIViewBase : Control
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnViewDidAppear = "OnViewDidAppear";

		public static readonly StringName OnViewDidDisappear = "OnViewDidDisappear";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName OnOnLocalChanged = "OnOnLocalChanged";

		public static readonly StringName OnGuiFocusChanged = "OnGuiFocusChanged";

		public static readonly StringName StartFadeIn = "StartFadeIn";

		public static readonly StringName CancelAllFadeJobs = "CancelAllFadeJobs";

		public static readonly StringName OnResetCategory = "OnResetCategory";

		public static readonly StringName UpdateText = "UpdateText";

		public static readonly StringName UpdateChildrenControls = "UpdateChildrenControls";

		public static readonly StringName SetAllChildrenControlAlpha = "SetAllChildrenControlAlpha";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName LastFocusedControl = "LastFocusedControl";

		public static readonly StringName OptionsViewController = "OptionsViewController";

		public static readonly StringName DefaultFocusControl = "DefaultFocusControl";

		public static readonly StringName FadeInDuration = "FadeInDuration";

		public static readonly StringName FadeDelay = "FadeDelay";

		public static readonly StringName FadeDelayPerRow = "FadeDelayPerRow";
	}

	public new class SignalName : Control.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Control DefaultFocusControl;

	[ExportGroup("Fade Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeInDuration = 0.35;

	[Export(PropertyHint.None, "")]
	public double FadeDelay = 0.05;

	[Export(PropertyHint.None, "")]
	public double FadeDelayPerRow = 0.08;

	protected List<UIControlBase> Controls;

	private List<JobHandle> _fadeJobs;

	public Control LastFocusedControl { get; set; }

	public OptionsUIViewController OptionsViewController { get; set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		LocalizationManager.OnLocalChanged += OnOnLocalChanged;
	}

	public override void _Ready()
	{
		base._Ready();
		base.ProcessMode = ProcessModeEnum.Always;
		UpdateChildrenControls();
		SetAllChildrenControlAlpha(0f);
		UpdateText();
	}

	public virtual void OnViewDidAppear()
	{
		if (LastFocusedControl.IsValid() && LastFocusedControl.Visible)
		{
			LastFocusedControl.GrabFocus();
		}
		else if (DefaultFocusControl.IsValid() && DefaultFocusControl.Visible)
		{
			DefaultFocusControl.GrabFocus();
		}
		SetAllChildrenControlAlpha(0f);
		StartFadeIn();
	}

	public virtual void OnViewDidDisappear()
	{
		CancelAllFadeJobs();
		SetAllChildrenControlAlpha(0f);
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		LocalizationManager.OnLocalChanged -= OnOnLocalChanged;
	}

	public virtual void OnUIUpdate(double delta)
	{
	}

	private void OnOnLocalChanged(string locale)
	{
		UpdateText();
	}

	public virtual void OnGuiFocusChanged(Control node)
	{
	}

	private void StartFadeIn()
	{
		for (int i = 0; i < Controls.Count; i++)
		{
			UIControlBase target = Controls[i];
			if (!target.IsValid())
			{
				continue;
			}
			double num = FadeDelay + FadeDelayPerRow * (double)i;
			double passedTime = 0.0 - num;
			JobHandle item = Job.Create(delegate(JobHandle job, double delta)
			{
				passedTime += delta;
				double num2 = Mathf.Clamp(passedTime / FadeInDuration, 0.0, 1.0);
				if (target.IsValid())
				{
					target.SetAlpha((float)num2);
				}
				if (passedTime >= FadeInDuration)
				{
					_fadeJobs.Remove(job);
					Job.Cancel(ref job);
				}
			});
			_fadeJobs.Add(item);
		}
	}

	private void CancelAllFadeJobs()
	{
		foreach (JobHandle fadeJob in _fadeJobs)
		{
			JobHandle handle = fadeJob;
			Job.Cancel(ref handle);
		}
		_fadeJobs.Clear();
	}

	public virtual void OnResetCategory()
	{
	}

	protected virtual void UpdateText()
	{
	}

	protected virtual void UpdateChildrenControls()
	{
		Array<Node> children = GetChildren();
		if (Controls == null)
		{
			Controls = new List<UIControlBase>(children.Count);
			_fadeJobs = new List<JobHandle>(children.Count);
		}
		else
		{
			Controls.Clear();
			Controls.Capacity = children.Count;
			CancelAllFadeJobs();
			_fadeJobs.Capacity = children.Count;
		}
		foreach (Node item2 in children)
		{
			if (item2 is UIControlBase item)
			{
				Controls.Add(item);
			}
		}
	}

	private void SetAllChildrenControlAlpha(float alpha)
	{
		foreach (UIControlBase control in Controls)
		{
			control.SetAlpha(alpha);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(14)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnOnLocalChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "locale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnGuiFocusChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName.StartFadeIn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CancelAllFadeJobs, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnResetCategory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateChildrenControls, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetAllChildrenControlAlpha, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnViewDidAppear && args.Count == 0)
		{
			OnViewDidAppear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnViewDidDisappear && args.Count == 0)
		{
			OnViewDidDisappear();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnOnLocalChanged && args.Count == 1)
		{
			OnOnLocalChanged(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged && args.Count == 1)
		{
			OnGuiFocusChanged(VariantUtils.ConvertTo<Control>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartFadeIn && args.Count == 0)
		{
			StartFadeIn();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CancelAllFadeJobs && args.Count == 0)
		{
			CancelAllFadeJobs();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnResetCategory && args.Count == 0)
		{
			OnResetCategory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateText && args.Count == 0)
		{
			UpdateText();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateChildrenControls && args.Count == 0)
		{
			UpdateChildrenControls();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetAllChildrenControlAlpha && args.Count == 1)
		{
			SetAllChildrenControlAlpha(VariantUtils.ConvertTo<float>(in args[0]));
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
		if (method == MethodName.OnViewDidAppear)
		{
			return true;
		}
		if (method == MethodName.OnViewDidDisappear)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.OnOnLocalChanged)
		{
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged)
		{
			return true;
		}
		if (method == MethodName.StartFadeIn)
		{
			return true;
		}
		if (method == MethodName.CancelAllFadeJobs)
		{
			return true;
		}
		if (method == MethodName.OnResetCategory)
		{
			return true;
		}
		if (method == MethodName.UpdateText)
		{
			return true;
		}
		if (method == MethodName.UpdateChildrenControls)
		{
			return true;
		}
		if (method == MethodName.SetAllChildrenControlAlpha)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.LastFocusedControl)
		{
			LastFocusedControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.OptionsViewController)
		{
			OptionsViewController = VariantUtils.ConvertTo<OptionsUIViewController>(in value);
			return true;
		}
		if (name == PropertyName.DefaultFocusControl)
		{
			DefaultFocusControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.FadeInDuration)
		{
			FadeInDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.FadeDelay)
		{
			FadeDelay = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.FadeDelayPerRow)
		{
			FadeDelayPerRow = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LastFocusedControl)
		{
			value = VariantUtils.CreateFrom<Control>(LastFocusedControl);
			return true;
		}
		if (name == PropertyName.OptionsViewController)
		{
			value = VariantUtils.CreateFrom<OptionsUIViewController>(OptionsViewController);
			return true;
		}
		if (name == PropertyName.DefaultFocusControl)
		{
			value = VariantUtils.CreateFrom(in DefaultFocusControl);
			return true;
		}
		if (name == PropertyName.FadeInDuration)
		{
			value = VariantUtils.CreateFrom(in FadeInDuration);
			return true;
		}
		if (name == PropertyName.FadeDelay)
		{
			value = VariantUtils.CreateFrom(in FadeDelay);
			return true;
		}
		if (name == PropertyName.FadeDelayPerRow)
		{
			value = VariantUtils.CreateFrom(in FadeDelayPerRow);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.DefaultFocusControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Fade Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeInDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeDelayPerRow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LastFocusedControl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.OptionsViewController, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LastFocusedControl, Variant.From<Control>(LastFocusedControl));
		info.AddProperty(PropertyName.OptionsViewController, Variant.From<OptionsUIViewController>(OptionsViewController));
		info.AddProperty(PropertyName.DefaultFocusControl, Variant.From(in DefaultFocusControl));
		info.AddProperty(PropertyName.FadeInDuration, Variant.From(in FadeInDuration));
		info.AddProperty(PropertyName.FadeDelay, Variant.From(in FadeDelay));
		info.AddProperty(PropertyName.FadeDelayPerRow, Variant.From(in FadeDelayPerRow));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LastFocusedControl, out var value))
		{
			LastFocusedControl = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.OptionsViewController, out var value2))
		{
			OptionsViewController = value2.As<OptionsUIViewController>();
		}
		if (info.TryGetProperty(PropertyName.DefaultFocusControl, out var value3))
		{
			DefaultFocusControl = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.FadeInDuration, out var value4))
		{
			FadeInDuration = value4.As<double>();
		}
		if (info.TryGetProperty(PropertyName.FadeDelay, out var value5))
		{
			FadeDelay = value5.As<double>();
		}
		if (info.TryGetProperty(PropertyName.FadeDelayPerRow, out var value6))
		{
			FadeDelayPerRow = value6.As<double>();
		}
	}
}
