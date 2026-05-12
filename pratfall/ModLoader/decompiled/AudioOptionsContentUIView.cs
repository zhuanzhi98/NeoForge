using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/options/AudioOptionsContentUIView.cs")]
public class AudioOptionsContentUIView : OptionsContentUIViewBase
{
	public new class MethodName : OptionsContentUIViewBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName OnViewDidAppear = "OnViewDidAppear";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName UpdateText = "UpdateText";

		public static readonly StringName OnSteamVoiceSettingsButtonPressed = "OnSteamVoiceSettingsButtonPressed";
	}

	public new class PropertyName : OptionsContentUIViewBase.PropertyName
	{
		public static readonly StringName MasterVolumeCarousel = "MasterVolumeCarousel";

		public static readonly StringName MusicVolumeCarousel = "MusicVolumeCarousel";

		public static readonly StringName EnvironmentVolumeCarousel = "EnvironmentVolumeCarousel";

		public static readonly StringName VoiceVolumeCarousel = "VoiceVolumeCarousel";

		public static readonly StringName EffectsVolumeCarousel = "EffectsVolumeCarousel";

		public static readonly StringName UiVolumeCarousel = "UiVolumeCarousel";

		public static readonly StringName VoiceModifierCarousel = "VoiceModifierCarousel";

		public static readonly StringName SteamVoiceButton = "SteamVoiceButton";
	}

	public new class SignalName : OptionsContentUIViewBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public SliderUIControl MasterVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl MusicVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl EnvironmentVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl VoiceVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl EffectsVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl UiVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl VoiceModifierCarousel;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl SteamVoiceButton;

	public override void _Ready()
	{
		base._Ready();
		MasterVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		MasterVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MasterVolumeLinear);
		MasterVolumeCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.MasterVolumeLinear);
		SliderUIControl masterVolumeCarousel = MasterVolumeCarousel;
		masterVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(masterVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.MasterVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		MusicVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		MusicVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MusicVolumeLinear);
		MusicVolumeCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.MusicVolumeLinear);
		SliderUIControl musicVolumeCarousel = MusicVolumeCarousel;
		musicVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(musicVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.MusicVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		EnvironmentVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		EnvironmentVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EnvironmentVolumeLinear);
		EnvironmentVolumeCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.EnvironmentVolumeLinear);
		SliderUIControl environmentVolumeCarousel = EnvironmentVolumeCarousel;
		environmentVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(environmentVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.EnvironmentVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		VoiceVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		VoiceVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.VoiceVolumeLinear);
		VoiceVolumeCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.VoiceVolumeLinear);
		SliderUIControl voiceVolumeCarousel = VoiceVolumeCarousel;
		voiceVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(voiceVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.VoiceVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		EffectsVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		EffectsVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EffectsVolumeLinear);
		EffectsVolumeCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.EffectsVolumeLinear);
		SliderUIControl effectsVolumeCarousel = EffectsVolumeCarousel;
		effectsVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(effectsVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.EffectsVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		UiVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		UiVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.UiVolumeLinear);
		UiVolumeCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.UiVolumeLinear);
		SliderUIControl uiVolumeCarousel = UiVolumeCarousel;
		uiVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(uiVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.UiVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		VoiceModifierCarousel.SetCurrentValue(SettingsManager.Current.Audio.EnableVoiceModifier ? 1 : 0);
		VoiceModifierCarousel.SetDefaultValue(SettingsManager.Current.Audio.Defaults.EnableVoiceModifier ? 1 : 0);
		CarouselUIControl voiceModifierCarousel = VoiceModifierCarousel;
		voiceModifierCarousel.OnValueChanged = (Action<int>)Delegate.Combine(voiceModifierCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Audio.EnableVoiceModifier = index == 1;
			SettingsManager.Current.Audio.ApplyVoiceModifier();
			SettingsManager.SaveSettings();
		});
		ButtonUIControl steamVoiceButton = SteamVoiceButton;
		steamVoiceButton.OnButtonPressed = (Action)Delegate.Combine(steamVoiceButton.OnButtonPressed, new Action(OnSteamVoiceSettingsButtonPressed));
	}

	public override void OnViewDidAppear()
	{
		base.OnViewDidAppear();
		SettingsManager.Current.Audio.UpdateVolumeLevels();
		MasterVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MasterVolumeLinear);
		MusicVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MusicVolumeLinear);
		EnvironmentVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EnvironmentVolumeLinear);
		VoiceVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.VoiceVolumeLinear);
		EffectsVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EffectsVolumeLinear);
		VoiceModifierCarousel.SetCurrentValue(SettingsManager.Current.Audio.EnableVoiceModifier ? 1 : 0);
		UiVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.UiVolumeLinear);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		MasterVolumeCarousel.OnUIUpdate(delta);
		MusicVolumeCarousel.OnUIUpdate(delta);
		EnvironmentVolumeCarousel.OnUIUpdate(delta);
		VoiceVolumeCarousel.OnUIUpdate(delta);
		EffectsVolumeCarousel.OnUIUpdate(delta);
		UiVolumeCarousel.OnUIUpdate(delta);
		VoiceModifierCarousel.OnUIUpdate(delta);
		SteamVoiceButton.OnUIUpdate(delta);
	}

	protected override void UpdateText()
	{
		MasterVolumeCarousel.Title.Text = Localization.MasterVolumeText;
		MusicVolumeCarousel.Title.Text = Localization.MusicVolumeText;
		EnvironmentVolumeCarousel.Title.Text = Localization.EnvironmentVolumeText;
		VoiceVolumeCarousel.Title.Text = Localization.VoiceVolumeText;
		EffectsVolumeCarousel.Title.Text = Localization.EffectsVolumeText;
		UiVolumeCarousel.Title.Text = Localization.UiVolumeText;
		VoiceModifierCarousel.Title.Text = Localization.VoiceModifierText;
		VoiceModifierCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		SteamVoiceButton.Title.Text = Localization.VoiceSettingsText;
		SteamVoiceButton.Button.Text = Localization.OpenSteamVoiceSettingsText;
	}

	private void OnSteamVoiceSettingsButtonPressed()
	{
		if (SteamVoiceSettingsHelper.Instance.IsValid())
		{
			SteamVoiceSettingsHelper.Instance.OpenSteamVoiceSettings();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnViewDidAppear, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSteamVoiceSettingsButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.OnSteamVoiceSettingsButtonPressed && args.Count == 0)
		{
			OnSteamVoiceSettingsButtonPressed();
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
		if (method == MethodName.OnViewDidAppear)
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
		if (method == MethodName.OnSteamVoiceSettingsButtonPressed)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MasterVolumeCarousel)
		{
			MasterVolumeCarousel = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.MusicVolumeCarousel)
		{
			MusicVolumeCarousel = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.EnvironmentVolumeCarousel)
		{
			EnvironmentVolumeCarousel = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.VoiceVolumeCarousel)
		{
			VoiceVolumeCarousel = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.EffectsVolumeCarousel)
		{
			EffectsVolumeCarousel = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.UiVolumeCarousel)
		{
			UiVolumeCarousel = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.VoiceModifierCarousel)
		{
			VoiceModifierCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SteamVoiceButton)
		{
			SteamVoiceButton = VariantUtils.ConvertTo<ButtonUIControl>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MasterVolumeCarousel)
		{
			value = VariantUtils.CreateFrom(in MasterVolumeCarousel);
			return true;
		}
		if (name == PropertyName.MusicVolumeCarousel)
		{
			value = VariantUtils.CreateFrom(in MusicVolumeCarousel);
			return true;
		}
		if (name == PropertyName.EnvironmentVolumeCarousel)
		{
			value = VariantUtils.CreateFrom(in EnvironmentVolumeCarousel);
			return true;
		}
		if (name == PropertyName.VoiceVolumeCarousel)
		{
			value = VariantUtils.CreateFrom(in VoiceVolumeCarousel);
			return true;
		}
		if (name == PropertyName.EffectsVolumeCarousel)
		{
			value = VariantUtils.CreateFrom(in EffectsVolumeCarousel);
			return true;
		}
		if (name == PropertyName.UiVolumeCarousel)
		{
			value = VariantUtils.CreateFrom(in UiVolumeCarousel);
			return true;
		}
		if (name == PropertyName.VoiceModifierCarousel)
		{
			value = VariantUtils.CreateFrom(in VoiceModifierCarousel);
			return true;
		}
		if (name == PropertyName.SteamVoiceButton)
		{
			value = VariantUtils.CreateFrom(in SteamVoiceButton);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.MasterVolumeCarousel, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MusicVolumeCarousel, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EnvironmentVolumeCarousel, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VoiceVolumeCarousel, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EffectsVolumeCarousel, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.UiVolumeCarousel, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VoiceModifierCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SteamVoiceButton, PropertyHint.NodeType, "ButtonUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MasterVolumeCarousel, Variant.From(in MasterVolumeCarousel));
		info.AddProperty(PropertyName.MusicVolumeCarousel, Variant.From(in MusicVolumeCarousel));
		info.AddProperty(PropertyName.EnvironmentVolumeCarousel, Variant.From(in EnvironmentVolumeCarousel));
		info.AddProperty(PropertyName.VoiceVolumeCarousel, Variant.From(in VoiceVolumeCarousel));
		info.AddProperty(PropertyName.EffectsVolumeCarousel, Variant.From(in EffectsVolumeCarousel));
		info.AddProperty(PropertyName.UiVolumeCarousel, Variant.From(in UiVolumeCarousel));
		info.AddProperty(PropertyName.VoiceModifierCarousel, Variant.From(in VoiceModifierCarousel));
		info.AddProperty(PropertyName.SteamVoiceButton, Variant.From(in SteamVoiceButton));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MasterVolumeCarousel, out var value))
		{
			MasterVolumeCarousel = value.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.MusicVolumeCarousel, out var value2))
		{
			MusicVolumeCarousel = value2.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.EnvironmentVolumeCarousel, out var value3))
		{
			EnvironmentVolumeCarousel = value3.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.VoiceVolumeCarousel, out var value4))
		{
			VoiceVolumeCarousel = value4.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.EffectsVolumeCarousel, out var value5))
		{
			EffectsVolumeCarousel = value5.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.UiVolumeCarousel, out var value6))
		{
			UiVolumeCarousel = value6.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.VoiceModifierCarousel, out var value7))
		{
			VoiceModifierCarousel = value7.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SteamVoiceButton, out var value8))
		{
			SteamVoiceButton = value8.As<ButtonUIControl>();
		}
	}
}
