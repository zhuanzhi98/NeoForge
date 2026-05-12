using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/options/GeneralOptionsContentUIView.cs")]
public class GeneralOptionsContentUIView : OptionsContentUIViewBase
{
	public new class MethodName : OptionsContentUIViewBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName UpdateText = "UpdateText";

		public static readonly StringName UpdateChaosTricksButtonText = "UpdateChaosTricksButtonText";

		public static readonly StringName OnCrowdControlConnect = "OnCrowdControlConnect";

		public static readonly StringName OnCrowdControlReadyToLogin = "OnCrowdControlReadyToLogin";

		public static readonly StringName OnCrowdControlLoggedIn = "OnCrowdControlLoggedIn";

		public static readonly StringName OnSpeedrunButtonConnectPressed = "OnSpeedrunButtonConnectPressed";

		public static readonly StringName OnChaosTricksButtonPressed = "OnChaosTricksButtonPressed";
	}

	public new class PropertyName : OptionsContentUIViewBase.PropertyName
	{
		public static readonly StringName LanguageCarousel = "LanguageCarousel";

		public static readonly StringName UseMetricUnitsCarousel = "UseMetricUnitsCarousel";

		public static readonly StringName CameraFovSlider = "CameraFovSlider";

		public static readonly StringName ScreenshakeSlider = "ScreenshakeSlider";

		public static readonly StringName NameTagsCarousel = "NameTagsCarousel";

		public static readonly StringName LobbyVisibilityModeCarousel = "LobbyVisibilityModeCarousel";

		public static readonly StringName AnalyticsModeCarousel = "AnalyticsModeCarousel";

		public static readonly StringName CrowdControlButtonConnect = "CrowdControlButtonConnect";

		public static readonly StringName CrowdControlButton_Twitch = "CrowdControlButton_Twitch";

		public static readonly StringName CrowdControlButton_Youtube = "CrowdControlButton_Youtube";

		public static readonly StringName CrowdControlButton_Discord = "CrowdControlButton_Discord";

		public static readonly StringName ChaosTricksButtonConnect = "ChaosTricksButtonConnect";

		public static readonly StringName SpeedrunButtonConnect = "SpeedrunButtonConnect";

		public static readonly StringName _languages = "_languages";
	}

	public new class SignalName : OptionsContentUIViewBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CarouselUIControl LanguageCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl UseMetricUnitsCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl CameraFovSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl ScreenshakeSlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl NameTagsCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl LobbyVisibilityModeCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AnalyticsModeCarousel;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl CrowdControlButtonConnect;

	[Export(PropertyHint.None, "")]
	public Button CrowdControlButton_Twitch;

	[Export(PropertyHint.None, "")]
	public Button CrowdControlButton_Youtube;

	[Export(PropertyHint.None, "")]
	public Button CrowdControlButton_Discord;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl ChaosTricksButtonConnect;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl SpeedrunButtonConnect;

	private Array<string> _languages = new Array<string>();

	public override void _Ready()
	{
		base._Ready();
		LanguageCarousel.SetCurrentValue(LocalizationManager.Instance.GetIndexOfLocale(SettingsManager.Current.General.Locale));
		LanguageCarousel.SetDefaultValue(LocalizationManager.Instance.GetIndexOfLocale(SettingsManager.Current.General.Defaults.Locale));
		CarouselUIControl languageCarousel = LanguageCarousel;
		languageCarousel.OnValueChanged = (Action<int>)Delegate.Combine(languageCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.Locale = LocalizationManager.Instance.GetLocaleForIndex(index);
			SettingsManager.Current.General.ApplyLanguage();
			SettingsManager.SaveSettings();
		});
		UseMetricUnitsCarousel.SetCurrentValue(SettingsManager.Current.General.UseMetricUnits ? 1 : 0);
		UseMetricUnitsCarousel.SetDefaultValue(SettingsManager.Current.General.Defaults.UseMetricUnits ? 1 : 0);
		CarouselUIControl useMetricUnitsCarousel = UseMetricUnitsCarousel;
		useMetricUnitsCarousel.OnValueChanged = (Action<int>)Delegate.Combine(useMetricUnitsCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.UseMetricUnits = index == 1;
			SettingsManager.SaveSettings();
		});
		CameraFovSlider.SetValues(45f, 100f, 1f, "F0");
		CameraFovSlider.SetCurrentValue(SettingsManager.Current.General.CameraFov);
		CameraFovSlider.SetDefaultValue(SettingsManager.Current.General.Defaults.CameraFov);
		SliderUIControl cameraFovSlider = CameraFovSlider;
		cameraFovSlider.OnValueChanged = (Action<float>)Delegate.Combine(cameraFovSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.General.CameraFov = value;
			SettingsManager.SaveSettings();
		});
		ScreenshakeSlider.SetValues(0f, 100f, 1f, "F0", "%");
		ScreenshakeSlider.SetCurrentValue(SettingsManager.Current.General.ScreenshakeIntensity * 100f);
		ScreenshakeSlider.SetDefaultValue(SettingsManager.Current.General.Defaults.ScreenshakeIntensity * 100f);
		SliderUIControl screenshakeSlider = ScreenshakeSlider;
		screenshakeSlider.OnValueChanged = (Action<float>)Delegate.Combine(screenshakeSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.General.ScreenshakeIntensity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		NameTagsCarousel.SetCurrentValue((int)SettingsManager.Current.General.NameTagSize);
		NameTagsCarousel.SetDefaultValue((int)SettingsManager.Current.General.Defaults.NameTagSize);
		CarouselUIControl nameTagsCarousel = NameTagsCarousel;
		nameTagsCarousel.OnValueChanged = (Action<int>)Delegate.Combine(nameTagsCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.NameTagSize = (NameTagSize)index;
			SettingsManager.SaveSettings();
		});
		LobbyVisibilityModeCarousel.SetCurrentValue((int)SettingsManager.Current.General.LobbyVisibility);
		LobbyVisibilityModeCarousel.SetDefaultValue((int)SettingsManager.Current.General.Defaults.LobbyVisibility);
		CarouselUIControl lobbyVisibilityModeCarousel = LobbyVisibilityModeCarousel;
		lobbyVisibilityModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(lobbyVisibilityModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.LobbyVisibility = (LobbyVisibilityMode)index;
			SettingsManager.Current.General.ApplyLobbyVisibility();
			SettingsManager.SaveSettings();
		});
		AnalyticsModeCarousel.SetCurrentValue(SettingsManager.Current.General.IsAnalyticsEnabled ? 1 : 0);
		AnalyticsModeCarousel.SetDefaultValue(SettingsManager.Current.General.Defaults.IsAnalyticsEnabled ? 1 : 0);
		CarouselUIControl analyticsModeCarousel = AnalyticsModeCarousel;
		analyticsModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(analyticsModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			bool flag = index == 1;
			if (flag)
			{
				GameController.Instance.ShowAnalyticsDialog(delegate(bool response)
				{
					SettingsManager.Current.General.IsAnalyticsEnabled = response;
					SettingsManager.Current.General.Apply();
					SettingsManager.SaveSettings();
					AnalyticsModeCarousel.SetCurrentValue(response ? 1 : 0, sendNotification: false);
				});
			}
			else
			{
				SettingsManager.Current.General.IsAnalyticsEnabled = flag;
				SettingsManager.Current.General.ApplyDataCollection();
				SettingsManager.SaveSettings();
			}
		});
		ButtonUIControl crowdControlButtonConnect = CrowdControlButtonConnect;
		crowdControlButtonConnect.OnButtonPressed = (Action)Delegate.Combine(crowdControlButtonConnect.OnButtonPressed, (Action)delegate
		{
			OnCrowdControlConnect();
		});
		CrowdControlButton_Twitch.Pressed += delegate
		{
			CrowdControlManager.Instance.LoginWithPlatform("twitch");
		};
		CrowdControlButton_Youtube.Pressed += delegate
		{
			CrowdControlManager.Instance.LoginWithPlatform("youtube");
		};
		CrowdControlButton_Discord.Pressed += delegate
		{
			CrowdControlManager.Instance.LoginWithPlatform("discord");
		};
		ButtonUIControl chaosTricksButtonConnect = ChaosTricksButtonConnect;
		chaosTricksButtonConnect.OnButtonPressed = (Action)Delegate.Combine(chaosTricksButtonConnect.OnButtonPressed, new Action(OnChaosTricksButtonPressed));
		ButtonUIControl speedrunButtonConnect = SpeedrunButtonConnect;
		speedrunButtonConnect.OnButtonPressed = (Action)Delegate.Combine(speedrunButtonConnect.OnButtonPressed, new Action(OnSpeedrunButtonConnectPressed));
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		CrowdControlManager instance = CrowdControlManager.Instance;
		instance.OnReadyToLogin = (Action)Delegate.Combine(instance.OnReadyToLogin, new Action(OnCrowdControlReadyToLogin));
		CrowdControlManager instance2 = CrowdControlManager.Instance;
		instance2.OnLoggedIn = (Action)Delegate.Combine(instance2.OnLoggedIn, new Action(OnCrowdControlLoggedIn));
		ChaosTricksManager instance3 = ChaosTricksManager.Instance;
		instance3.OnConnectionChanged = (Action)Delegate.Combine(instance3.OnConnectionChanged, new Action(UpdateChaosTricksButtonText));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		CrowdControlManager instance = CrowdControlManager.Instance;
		instance.OnReadyToLogin = (Action)Delegate.Remove(instance.OnReadyToLogin, new Action(OnCrowdControlReadyToLogin));
		CrowdControlManager instance2 = CrowdControlManager.Instance;
		instance2.OnLoggedIn = (Action)Delegate.Remove(instance2.OnLoggedIn, new Action(OnCrowdControlLoggedIn));
		ChaosTricksManager instance3 = ChaosTricksManager.Instance;
		instance3.OnConnectionChanged = (Action)Delegate.Remove(instance3.OnConnectionChanged, new Action(UpdateChaosTricksButtonText));
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		LanguageCarousel.OnUIUpdate(delta);
		UseMetricUnitsCarousel.OnUIUpdate(delta);
		NameTagsCarousel.OnUIUpdate(delta);
		LobbyVisibilityModeCarousel.OnUIUpdate(delta);
		CameraFovSlider.OnUIUpdate(delta);
		ScreenshakeSlider.OnUIUpdate(delta);
		if (AnalyticsModeCarousel.IsValid())
		{
			AnalyticsModeCarousel.OnUIUpdate(delta);
		}
		CrowdControlButtonConnect.OnUIUpdate(delta);
		SpeedrunButtonConnect.OnUIUpdate(delta);
		ChaosTricksButtonConnect.OnUIUpdate(delta);
	}

	protected override void UpdateText()
	{
		LanguageCarousel.Title.Text = Localization.LanguageText;
		_languages.Clear();
		foreach (string availableLocale in LocalizationManager.Instance.AvailableLocales)
		{
			if (availableLocale == "en")
			{
				_languages.Add("English");
			}
			else if (availableLocale.StartsWith("zuser"))
			{
				_languages.Add(LocalizationManager.Instance.GetUserLanguageName(availableLocale));
			}
			else
			{
				_languages.Add(Localization.LanguageName);
			}
		}
		LanguageCarousel.SetValues(_languages);
		UseMetricUnitsCarousel.Title.Text = Localization.UnitsSystemText;
		UseMetricUnitsCarousel.SetValues(new Array<string>
		{
			Localization.ImperialText,
			Localization.MetricText
		});
		CameraFovSlider.Title.Text = Localization.FovText;
		ScreenshakeSlider.Title.Text = Localization.ScreenshakeIntensityText;
		NameTagsCarousel.Title.Text = Localization.ShowPlayerNamesText;
		NameTagsCarousel.SetValues(new Array<string>
		{
			Localization.NameTagSizeNone,
			Localization.NameTagSizeSmall,
			Localization.NameTagSizeMedium,
			Localization.NameTagSizeBig
		});
		LobbyVisibilityModeCarousel.Title.Text = Localization.LobbyVisibilityModeText;
		LobbyVisibilityModeCarousel.SetValues(new Array<string>
		{
			Localization.InviteOnlyText,
			Localization.OpenFriendsText,
			Localization.PublicText
		});
		if (AnalyticsModeCarousel.IsValid())
		{
			AnalyticsModeCarousel.Title.Text = Localization.AnalyticsText;
			AnalyticsModeCarousel.SetValues(new Array<string>
			{
				Localization.DisabledText,
				Localization.EnabledText
			});
		}
		CrowdControlButtonConnect.Title.Text = "Crowd Control";
		if (!CrowdControlManager.Instance.IsConnected())
		{
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlConnectText;
		}
		else if (CrowdControlManager.Instance.IsLoggedIn())
		{
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlDisconnectText;
		}
		else
		{
			CrowdControlButton_Twitch.Visible = true;
			CrowdControlButton_Youtube.Visible = true;
			CrowdControlButton_Discord.Visible = true;
			CrowdControlButtonConnect.Button.Visible = false;
		}
		CrowdControlButtonConnect.Button.Disabled = false;
		ChaosTricksButtonConnect.Title.Text = "Chaos Tricks";
		UpdateChaosTricksButtonText();
		SpeedrunButtonConnect.Title.Text = Localization.SpeedrunText;
		SpeedrunButtonConnect.Button.Text = (LiveSplitManager.Instance.IsConnectedAndEnabled ? Localization.SpeedrunDisconnectText : Localization.SpeedrunConnectText);
	}

	private void UpdateChaosTricksButtonText()
	{
		if (ChaosTricksButtonConnect.IsValid())
		{
			ChaosTricksButtonConnect.Button.Text = (ChaosTricksManager.Instance.IsConnected() ? Localization.CrowdControlDisconnectText : Localization.CrowdControlConnectText);
		}
	}

	private void OnCrowdControlConnect()
	{
		if (CrowdControlManager.Instance.IsConnected())
		{
			CrowdControlManager.Instance.Disconnect();
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlConnectText;
		}
		else
		{
			CrowdControlManager.Instance.Connect();
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlConnectingText;
			CrowdControlButtonConnect.Button.Disabled = true;
		}
	}

	private void OnCrowdControlReadyToLogin()
	{
		CrowdControlButton_Twitch.Visible = true;
		CrowdControlButton_Youtube.Visible = true;
		CrowdControlButton_Discord.Visible = true;
		CrowdControlButtonConnect.Button.Visible = false;
	}

	private void OnCrowdControlLoggedIn()
	{
		CrowdControlButton_Twitch.Visible = false;
		CrowdControlButton_Youtube.Visible = false;
		CrowdControlButton_Discord.Visible = false;
		CrowdControlButtonConnect.Button.Visible = true;
		CrowdControlButtonConnect.Button.Text = Localization.CrowdControlDisconnectText;
		CrowdControlButtonConnect.Button.Disabled = false;
	}

	private void OnSpeedrunButtonConnectPressed()
	{
		if (LiveSplitManager.Instance.IsConnectedAndEnabled)
		{
			LiveSplitManager.Instance.Disconnect();
			SpeedrunButtonConnect.Button.Text = Localization.SpeedrunConnectText;
		}
		else
		{
			LiveSplitManager.Instance.Connect();
			SpeedrunButtonConnect.Button.Text = (LiveSplitManager.Instance.IsConnectedAndEnabled ? Localization.SpeedrunDisconnectText : Localization.SpeedrunConnectText);
		}
	}

	private void OnChaosTricksButtonPressed()
	{
		if (ChaosTricksManager.Instance.IsConnected())
		{
			ChaosTricksManager.Instance.Disconnect();
			ChaosTricksButtonConnect.Button.Text = Localization.CrowdControlConnectText;
		}
		else
		{
			ChaosTricksManager.Instance.Connect();
			ChaosTricksButtonConnect.Button.Text = Localization.CrowdControlConnectingText;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateChaosTricksButtonText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCrowdControlConnect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCrowdControlReadyToLogin, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCrowdControlLoggedIn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSpeedrunButtonConnectPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnChaosTricksButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.UpdateChaosTricksButtonText && args.Count == 0)
		{
			UpdateChaosTricksButtonText();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCrowdControlConnect && args.Count == 0)
		{
			OnCrowdControlConnect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCrowdControlReadyToLogin && args.Count == 0)
		{
			OnCrowdControlReadyToLogin();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCrowdControlLoggedIn && args.Count == 0)
		{
			OnCrowdControlLoggedIn();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSpeedrunButtonConnectPressed && args.Count == 0)
		{
			OnSpeedrunButtonConnectPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnChaosTricksButtonPressed && args.Count == 0)
		{
			OnChaosTricksButtonPressed();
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
		if (method == MethodName._EnterTree)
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
		if (method == MethodName.UpdateChaosTricksButtonText)
		{
			return true;
		}
		if (method == MethodName.OnCrowdControlConnect)
		{
			return true;
		}
		if (method == MethodName.OnCrowdControlReadyToLogin)
		{
			return true;
		}
		if (method == MethodName.OnCrowdControlLoggedIn)
		{
			return true;
		}
		if (method == MethodName.OnSpeedrunButtonConnectPressed)
		{
			return true;
		}
		if (method == MethodName.OnChaosTricksButtonPressed)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.LanguageCarousel)
		{
			LanguageCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.UseMetricUnitsCarousel)
		{
			UseMetricUnitsCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.CameraFovSlider)
		{
			CameraFovSlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ScreenshakeSlider)
		{
			ScreenshakeSlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.NameTagsCarousel)
		{
			NameTagsCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.LobbyVisibilityModeCarousel)
		{
			LobbyVisibilityModeCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.AnalyticsModeCarousel)
		{
			AnalyticsModeCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.CrowdControlButtonConnect)
		{
			CrowdControlButtonConnect = VariantUtils.ConvertTo<ButtonUIControl>(in value);
			return true;
		}
		if (name == PropertyName.CrowdControlButton_Twitch)
		{
			CrowdControlButton_Twitch = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.CrowdControlButton_Youtube)
		{
			CrowdControlButton_Youtube = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.CrowdControlButton_Discord)
		{
			CrowdControlButton_Discord = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.ChaosTricksButtonConnect)
		{
			ChaosTricksButtonConnect = VariantUtils.ConvertTo<ButtonUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SpeedrunButtonConnect)
		{
			SpeedrunButtonConnect = VariantUtils.ConvertTo<ButtonUIControl>(in value);
			return true;
		}
		if (name == PropertyName._languages)
		{
			_languages = VariantUtils.ConvertToArray<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LanguageCarousel)
		{
			value = VariantUtils.CreateFrom(in LanguageCarousel);
			return true;
		}
		if (name == PropertyName.UseMetricUnitsCarousel)
		{
			value = VariantUtils.CreateFrom(in UseMetricUnitsCarousel);
			return true;
		}
		if (name == PropertyName.CameraFovSlider)
		{
			value = VariantUtils.CreateFrom(in CameraFovSlider);
			return true;
		}
		if (name == PropertyName.ScreenshakeSlider)
		{
			value = VariantUtils.CreateFrom(in ScreenshakeSlider);
			return true;
		}
		if (name == PropertyName.NameTagsCarousel)
		{
			value = VariantUtils.CreateFrom(in NameTagsCarousel);
			return true;
		}
		if (name == PropertyName.LobbyVisibilityModeCarousel)
		{
			value = VariantUtils.CreateFrom(in LobbyVisibilityModeCarousel);
			return true;
		}
		if (name == PropertyName.AnalyticsModeCarousel)
		{
			value = VariantUtils.CreateFrom(in AnalyticsModeCarousel);
			return true;
		}
		if (name == PropertyName.CrowdControlButtonConnect)
		{
			value = VariantUtils.CreateFrom(in CrowdControlButtonConnect);
			return true;
		}
		if (name == PropertyName.CrowdControlButton_Twitch)
		{
			value = VariantUtils.CreateFrom(in CrowdControlButton_Twitch);
			return true;
		}
		if (name == PropertyName.CrowdControlButton_Youtube)
		{
			value = VariantUtils.CreateFrom(in CrowdControlButton_Youtube);
			return true;
		}
		if (name == PropertyName.CrowdControlButton_Discord)
		{
			value = VariantUtils.CreateFrom(in CrowdControlButton_Discord);
			return true;
		}
		if (name == PropertyName.ChaosTricksButtonConnect)
		{
			value = VariantUtils.CreateFrom(in ChaosTricksButtonConnect);
			return true;
		}
		if (name == PropertyName.SpeedrunButtonConnect)
		{
			value = VariantUtils.CreateFrom(in SpeedrunButtonConnect);
			return true;
		}
		if (name == PropertyName._languages)
		{
			value = VariantUtils.CreateFromArray(_languages);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.LanguageCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.UseMetricUnitsCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CameraFovSlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScreenshakeSlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NameTagsCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LobbyVisibilityModeCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AnalyticsModeCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrowdControlButtonConnect, PropertyHint.NodeType, "ButtonUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrowdControlButton_Twitch, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrowdControlButton_Youtube, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrowdControlButton_Discord, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChaosTricksButtonConnect, PropertyHint.NodeType, "ButtonUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpeedrunButtonConnect, PropertyHint.NodeType, "ButtonUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName._languages, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LanguageCarousel, Variant.From(in LanguageCarousel));
		info.AddProperty(PropertyName.UseMetricUnitsCarousel, Variant.From(in UseMetricUnitsCarousel));
		info.AddProperty(PropertyName.CameraFovSlider, Variant.From(in CameraFovSlider));
		info.AddProperty(PropertyName.ScreenshakeSlider, Variant.From(in ScreenshakeSlider));
		info.AddProperty(PropertyName.NameTagsCarousel, Variant.From(in NameTagsCarousel));
		info.AddProperty(PropertyName.LobbyVisibilityModeCarousel, Variant.From(in LobbyVisibilityModeCarousel));
		info.AddProperty(PropertyName.AnalyticsModeCarousel, Variant.From(in AnalyticsModeCarousel));
		info.AddProperty(PropertyName.CrowdControlButtonConnect, Variant.From(in CrowdControlButtonConnect));
		info.AddProperty(PropertyName.CrowdControlButton_Twitch, Variant.From(in CrowdControlButton_Twitch));
		info.AddProperty(PropertyName.CrowdControlButton_Youtube, Variant.From(in CrowdControlButton_Youtube));
		info.AddProperty(PropertyName.CrowdControlButton_Discord, Variant.From(in CrowdControlButton_Discord));
		info.AddProperty(PropertyName.ChaosTricksButtonConnect, Variant.From(in ChaosTricksButtonConnect));
		info.AddProperty(PropertyName.SpeedrunButtonConnect, Variant.From(in SpeedrunButtonConnect));
		info.AddProperty(PropertyName._languages, Variant.CreateFrom(_languages));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LanguageCarousel, out var value))
		{
			LanguageCarousel = value.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.UseMetricUnitsCarousel, out var value2))
		{
			UseMetricUnitsCarousel = value2.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.CameraFovSlider, out var value3))
		{
			CameraFovSlider = value3.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ScreenshakeSlider, out var value4))
		{
			ScreenshakeSlider = value4.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.NameTagsCarousel, out var value5))
		{
			NameTagsCarousel = value5.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.LobbyVisibilityModeCarousel, out var value6))
		{
			LobbyVisibilityModeCarousel = value6.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.AnalyticsModeCarousel, out var value7))
		{
			AnalyticsModeCarousel = value7.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.CrowdControlButtonConnect, out var value8))
		{
			CrowdControlButtonConnect = value8.As<ButtonUIControl>();
		}
		if (info.TryGetProperty(PropertyName.CrowdControlButton_Twitch, out var value9))
		{
			CrowdControlButton_Twitch = value9.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.CrowdControlButton_Youtube, out var value10))
		{
			CrowdControlButton_Youtube = value10.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.CrowdControlButton_Discord, out var value11))
		{
			CrowdControlButton_Discord = value11.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.ChaosTricksButtonConnect, out var value12))
		{
			ChaosTricksButtonConnect = value12.As<ButtonUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SpeedrunButtonConnect, out var value13))
		{
			SpeedrunButtonConnect = value13.As<ButtonUIControl>();
		}
		if (info.TryGetProperty(PropertyName._languages, out var value14))
		{
			_languages = value14.AsGodotArray<string>();
		}
	}
}
