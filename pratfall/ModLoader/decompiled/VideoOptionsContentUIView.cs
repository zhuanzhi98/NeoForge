using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/options/VideoOptionsContentUIView.cs")]
public class VideoOptionsContentUIView : OptionsContentUIViewBase
{
	public new class MethodName : OptionsContentUIViewBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName OnViewDidAppear = "OnViewDidAppear";

		public new static readonly StringName OnViewDidDisappear = "OnViewDidDisappear";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName UpdateText = "UpdateText";

		public static readonly StringName UpdateResolutionLabel = "UpdateResolutionLabel";

		public new static readonly StringName GetIndex = "GetIndex";

		public static readonly StringName GetValueFromIndex = "GetValueFromIndex";
	}

	public new class PropertyName : OptionsContentUIViewBase.PropertyName
	{
		public static readonly StringName WindowModeCarousel = "WindowModeCarousel";

		public static readonly StringName VSyncCarousel = "VSyncCarousel";

		public static readonly StringName MaxFpsSlider = "MaxFpsSlider";

		public static readonly StringName ResolutionScaleSlider = "ResolutionScaleSlider";

		public static readonly StringName UIScaleCarousel = "UIScaleCarousel";

		public static readonly StringName BrightnessSlider = "BrightnessSlider";

		public static readonly StringName AntialiasingCarousel = "AntialiasingCarousel";

		public static readonly StringName FoliageDensityCarousel = "FoliageDensityCarousel";

		public static readonly StringName ResolutionLabel = "ResolutionLabel";

		public static readonly StringName HideBackground = "HideBackground";

		public static readonly StringName BackgroundFadeDuration = "BackgroundFadeDuration";

		public static readonly StringName BackgroundAlpha = "BackgroundAlpha";
	}

	public new class SignalName : OptionsContentUIViewBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CarouselUIControl WindowModeCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl VSyncCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl MaxFpsSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl ResolutionScaleSlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl UIScaleCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl BrightnessSlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AntialiasingCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl FoliageDensityCarousel;

	[Export(PropertyHint.None, "")]
	public Label ResolutionLabel;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool HideBackground;

	[Export(PropertyHint.None, "")]
	public double BackgroundFadeDuration = 0.2;

	[Export(PropertyHint.None, "")]
	public double BackgroundAlpha = 0.4;

	private readonly TaskQueue _tasks = new TaskQueue();

	public override void _Ready()
	{
		base._Ready();
		WindowModeCarousel.SetCurrentValue((int)SettingsManager.Current.Video.WindowMode);
		WindowModeCarousel.SetDefaultValue((int)SettingsManager.Current.Video.Defaults.WindowMode);
		CarouselUIControl windowModeCarousel = WindowModeCarousel;
		windowModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(windowModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.WindowMode = (WindowMode)index;
			SettingsManager.Current.Video.ApplyWindowMode();
			SettingsManager.SaveSettings();
		});
		VSyncCarousel.SetCurrentValue(SettingsManager.Current.Video.VSync ? 1 : 0);
		VSyncCarousel.SetDefaultValue(SettingsManager.Current.Video.Defaults.VSync ? 1 : 0);
		CarouselUIControl vSyncCarousel = VSyncCarousel;
		vSyncCarousel.OnValueChanged = (Action<int>)Delegate.Combine(vSyncCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.VSync = index == 1;
			SettingsManager.Current.Video.ApplyVSync();
			SettingsManager.SaveSettings();
			MaxFpsSlider.SetEnabled(!SettingsManager.Current.Video.VSync);
		});
		MaxFpsSlider.ApplyChangedValueImmediately = false;
		MaxFpsSlider.SetEnabled(!SettingsManager.Current.Video.VSync);
		MaxFpsSlider.SetValues(30f, 600f, 1f, "F0");
		MaxFpsSlider.SetCurrentValue(SettingsManager.Current.Video.MaxFps);
		MaxFpsSlider.SetDefaultValue(SettingsManager.Current.Video.Defaults.MaxFps);
		SliderUIControl maxFpsSlider = MaxFpsSlider;
		maxFpsSlider.OnValueChanged = (Action<float>)Delegate.Combine(maxFpsSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Video.MaxFps = Mathf.RoundToInt(value);
			SettingsManager.Current.Video.ApplyVSync();
			SettingsManager.SaveSettings();
		});
		ResolutionScaleSlider.SetValues(30f, 200f, 1f, "F0", "%");
		ResolutionScaleSlider.SetCurrentValue(SettingsManager.Current.Video.ResolutionScaleFactor * 100f);
		ResolutionScaleSlider.SetDefaultValue(SettingsManager.Current.Video.Defaults.ResolutionScaleFactor * 100f);
		SliderUIControl resolutionScaleSlider = ResolutionScaleSlider;
		resolutionScaleSlider.OnValueChanged = (Action<float>)Delegate.Combine(resolutionScaleSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Video.ResolutionScaleFactor = value * 0.01f;
			SettingsManager.Current.Video.ApplyResolutionScaleFactor();
			SettingsManager.SaveSettings();
			UpdateResolutionLabel();
		});
		UIScaleCarousel.SetValues(new Array<string> { "50%", "60%", "70%", "80%", "90%", "100%", "110%", "120%", "130%" });
		UIScaleCarousel.SetCurrentValue(GetIndex(SettingsManager.Current.Video.UIScale, 0.1f, 0.5f, 1.3f));
		UIScaleCarousel.SetDefaultValue(GetIndex(SettingsManager.Current.Video.Defaults.UIScale, 0.1f, 0.5f, 1.3f));
		CarouselUIControl uIScaleCarousel = UIScaleCarousel;
		uIScaleCarousel.OnValueChanged = (Action<int>)Delegate.Combine(uIScaleCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.UIScale = GetValueFromIndex(index, 0.1f, 0, 8, 0.5f);
			SettingsManager.Current.Video.ApplyUIScale();
			SettingsManager.SaveSettings();
		});
		BrightnessSlider.SetValues(50f, 150f, 1f, "F0", "%");
		BrightnessSlider.SetCurrentValue(SettingsManager.Current.Video.Brightness * 100f);
		BrightnessSlider.SetDefaultValue(SettingsManager.Current.Video.Defaults.Brightness * 100f);
		SliderUIControl brightnessSlider = BrightnessSlider;
		brightnessSlider.OnValueChanged = (Action<float>)Delegate.Combine(brightnessSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Video.Brightness = value * 0.01f;
			SettingsManager.Current.Video.ApplyBrightness();
			SettingsManager.SaveSettings();
		});
		AntialiasingCarousel.SetCurrentValue((int)SettingsManager.Current.Video.Antialiasing);
		AntialiasingCarousel.SetDefaultValue((int)SettingsManager.Current.Video.Defaults.Antialiasing);
		CarouselUIControl antialiasingCarousel = AntialiasingCarousel;
		antialiasingCarousel.OnValueChanged = (Action<int>)Delegate.Combine(antialiasingCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.Antialiasing = (Antialiasing)index;
			SettingsManager.Current.Video.ApplyAntialiasing();
			SettingsManager.SaveSettings();
		});
		FoliageDensityCarousel.SetCurrentValue((int)SettingsManager.Current.Video.FoliageDensity);
		FoliageDensityCarousel.SetDefaultValue((int)SettingsManager.Current.Video.Defaults.FoliageDensity);
		CarouselUIControl foliageDensityCarousel = FoliageDensityCarousel;
		foliageDensityCarousel.OnValueChanged = (Action<int>)Delegate.Combine(foliageDensityCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.FoliageDensity = (FoliageDensity)index;
			SettingsManager.SaveSettings();
		});
	}

	public override void OnViewDidAppear()
	{
		base.OnViewDidAppear();
		if (HideBackground && base.OptionsViewController.IsValid())
		{
			_tasks.Add(CommonTasks.FadeOut(base.OptionsViewController.Background, BackgroundFadeDuration, BackgroundAlpha));
		}
		UpdateResolutionLabel();
	}

	public override void OnViewDidDisappear()
	{
		base.OnViewDidDisappear();
		if (HideBackground && base.OptionsViewController.IsValid())
		{
			_tasks.Add(CommonTasks.FadeIn(base.OptionsViewController.Background, BackgroundFadeDuration, BackgroundAlpha));
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		_tasks.Clear();
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		WindowModeCarousel.OnUIUpdate(delta);
		VSyncCarousel.OnUIUpdate(delta);
		MaxFpsSlider.OnUIUpdate(delta);
		ResolutionScaleSlider.OnUIUpdate(delta);
		UIScaleCarousel.OnUIUpdate(delta);
		BrightnessSlider.OnUIUpdate(delta);
		AntialiasingCarousel.OnUIUpdate(delta);
		FoliageDensityCarousel.OnUIUpdate(delta);
	}

	protected override void UpdateText()
	{
		WindowModeCarousel.Title.Text = Localization.WindowModeText;
		WindowModeCarousel.SetValues(new Array<string>
		{
			Localization.FullscreenText,
			Localization.BorderlessText,
			Localization.WindowText
		});
		VSyncCarousel.Title.Text = Localization.VSyncText;
		VSyncCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		MaxFpsSlider.Title.Text = Localization.MaxFpsText;
		ResolutionScaleSlider.Title.Text = Localization.ResolutionScaleText;
		UIScaleCarousel.Title.Text = Localization.UiScaleText;
		BrightnessSlider.Title.Text = Localization.BrightnessText;
		AntialiasingCarousel.Title.Text = Localization.AntialiasingText;
		AntialiasingCarousel.SetValues(new Array<string>
		{
			Localization.NoneText,
			"FXAA",
			"TAA",
			"MSAA 2X",
			"MSAA 4X",
			"MSAA 8X",
			"SNAA"
		});
		FoliageDensityCarousel.Title.Text = Localization.FoliageDensityText;
		FoliageDensityCarousel.SetValues(new Array<string>
		{
			Localization.FoliageDensityLow,
			Localization.FoliageDensityMedium,
			Localization.FoliageDensityHigh
		});
	}

	private void UpdateResolutionLabel()
	{
		if (ResolutionLabel.IsValid())
		{
			Vector2I renderResolution = SettingsManager.Current.Video.GetRenderResolution();
			ResolutionLabel.Text = $"{renderResolution.X} x {renderResolution.Y}";
		}
	}

	private int GetIndex(float value, float steps = 0.1f, float min = 0.1f, float max = 2f)
	{
		value = Math.Clamp(value, min, max);
		return (int)Math.Round((value - min) / steps);
	}

	private static float GetValueFromIndex(int index, float steps = 0.1f, int min = 0, int max = 19, float valueMin = 0.1f)
	{
		index = Math.Clamp(index, min, max);
		return (float)index * steps + valueMin;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnViewDidDisappear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateResolutionLabel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetIndex, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "steps", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "min", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "max", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetValueFromIndex, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "steps", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "min", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "max", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "valueMin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.UpdateText && args.Count == 0)
		{
			UpdateText();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateResolutionLabel && args.Count == 0)
		{
			UpdateResolutionLabel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetIndex && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<int>(GetIndex(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3])));
			return true;
		}
		if (method == MethodName.GetValueFromIndex && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<float>(GetValueFromIndex(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<int>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]), VariantUtils.ConvertTo<float>(in args[4])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetValueFromIndex && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<float>(GetValueFromIndex(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<int>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]), VariantUtils.ConvertTo<float>(in args[4])));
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
		if (method == MethodName.UpdateText)
		{
			return true;
		}
		if (method == MethodName.UpdateResolutionLabel)
		{
			return true;
		}
		if (method == MethodName.GetIndex)
		{
			return true;
		}
		if (method == MethodName.GetValueFromIndex)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.WindowModeCarousel)
		{
			WindowModeCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.VSyncCarousel)
		{
			VSyncCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.MaxFpsSlider)
		{
			MaxFpsSlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ResolutionScaleSlider)
		{
			ResolutionScaleSlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.UIScaleCarousel)
		{
			UIScaleCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.BrightnessSlider)
		{
			BrightnessSlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.AntialiasingCarousel)
		{
			AntialiasingCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.FoliageDensityCarousel)
		{
			FoliageDensityCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ResolutionLabel)
		{
			ResolutionLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.HideBackground)
		{
			HideBackground = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundFadeDuration)
		{
			BackgroundFadeDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundAlpha)
		{
			BackgroundAlpha = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.WindowModeCarousel)
		{
			value = VariantUtils.CreateFrom(in WindowModeCarousel);
			return true;
		}
		if (name == PropertyName.VSyncCarousel)
		{
			value = VariantUtils.CreateFrom(in VSyncCarousel);
			return true;
		}
		if (name == PropertyName.MaxFpsSlider)
		{
			value = VariantUtils.CreateFrom(in MaxFpsSlider);
			return true;
		}
		if (name == PropertyName.ResolutionScaleSlider)
		{
			value = VariantUtils.CreateFrom(in ResolutionScaleSlider);
			return true;
		}
		if (name == PropertyName.UIScaleCarousel)
		{
			value = VariantUtils.CreateFrom(in UIScaleCarousel);
			return true;
		}
		if (name == PropertyName.BrightnessSlider)
		{
			value = VariantUtils.CreateFrom(in BrightnessSlider);
			return true;
		}
		if (name == PropertyName.AntialiasingCarousel)
		{
			value = VariantUtils.CreateFrom(in AntialiasingCarousel);
			return true;
		}
		if (name == PropertyName.FoliageDensityCarousel)
		{
			value = VariantUtils.CreateFrom(in FoliageDensityCarousel);
			return true;
		}
		if (name == PropertyName.ResolutionLabel)
		{
			value = VariantUtils.CreateFrom(in ResolutionLabel);
			return true;
		}
		if (name == PropertyName.HideBackground)
		{
			value = VariantUtils.CreateFrom(in HideBackground);
			return true;
		}
		if (name == PropertyName.BackgroundFadeDuration)
		{
			value = VariantUtils.CreateFrom(in BackgroundFadeDuration);
			return true;
		}
		if (name == PropertyName.BackgroundAlpha)
		{
			value = VariantUtils.CreateFrom(in BackgroundAlpha);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.WindowModeCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VSyncCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaxFpsSlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResolutionScaleSlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.UIScaleCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BrightnessSlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AntialiasingCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FoliageDensityCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResolutionLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HideBackground, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BackgroundFadeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BackgroundAlpha, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.WindowModeCarousel, Variant.From(in WindowModeCarousel));
		info.AddProperty(PropertyName.VSyncCarousel, Variant.From(in VSyncCarousel));
		info.AddProperty(PropertyName.MaxFpsSlider, Variant.From(in MaxFpsSlider));
		info.AddProperty(PropertyName.ResolutionScaleSlider, Variant.From(in ResolutionScaleSlider));
		info.AddProperty(PropertyName.UIScaleCarousel, Variant.From(in UIScaleCarousel));
		info.AddProperty(PropertyName.BrightnessSlider, Variant.From(in BrightnessSlider));
		info.AddProperty(PropertyName.AntialiasingCarousel, Variant.From(in AntialiasingCarousel));
		info.AddProperty(PropertyName.FoliageDensityCarousel, Variant.From(in FoliageDensityCarousel));
		info.AddProperty(PropertyName.ResolutionLabel, Variant.From(in ResolutionLabel));
		info.AddProperty(PropertyName.HideBackground, Variant.From(in HideBackground));
		info.AddProperty(PropertyName.BackgroundFadeDuration, Variant.From(in BackgroundFadeDuration));
		info.AddProperty(PropertyName.BackgroundAlpha, Variant.From(in BackgroundAlpha));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.WindowModeCarousel, out var value))
		{
			WindowModeCarousel = value.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.VSyncCarousel, out var value2))
		{
			VSyncCarousel = value2.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.MaxFpsSlider, out var value3))
		{
			MaxFpsSlider = value3.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ResolutionScaleSlider, out var value4))
		{
			ResolutionScaleSlider = value4.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.UIScaleCarousel, out var value5))
		{
			UIScaleCarousel = value5.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.BrightnessSlider, out var value6))
		{
			BrightnessSlider = value6.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.AntialiasingCarousel, out var value7))
		{
			AntialiasingCarousel = value7.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.FoliageDensityCarousel, out var value8))
		{
			FoliageDensityCarousel = value8.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ResolutionLabel, out var value9))
		{
			ResolutionLabel = value9.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.HideBackground, out var value10))
		{
			HideBackground = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundFadeDuration, out var value11))
		{
			BackgroundFadeDuration = value11.As<double>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundAlpha, out var value12))
		{
			BackgroundAlpha = value12.As<double>();
		}
	}
}
