using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/GridToggleUIControl.cs")]
public class GridToggleUIControl : UIControlBase
{
	public new class MethodName : UIControlBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName ResetToCurrentSetting = "ResetToCurrentSetting";

		public static readonly StringName UpdateText = "UpdateText";

		public static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public static readonly StringName SetValues = "SetValues";

		public static readonly StringName SetCurrentValue = "SetCurrentValue";

		public static readonly StringName SetDefaultValue = "SetDefaultValue";

		public new static readonly StringName ApplyDefaultValue = "ApplyDefaultValue";

		public static readonly StringName OnButtonTogglePressed = "OnButtonTogglePressed";

		public new static readonly StringName SetEnabled = "SetEnabled";
	}

	public new class PropertyName : UIControlBase.PropertyName
	{
		public new static readonly StringName SetFocusModeOnEnabled = "SetFocusModeOnEnabled";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName ButtonToggle = "ButtonToggle";

		public static readonly StringName Values = "Values";

		public static readonly StringName AutoSetup = "AutoSetup";

		public static readonly StringName IconTexture = "IconTexture";

		public static readonly StringName CustomGameSettings = "CustomGameSettings";

		public static readonly StringName Title = "Title";

		public static readonly StringName DefaultValue = "DefaultValue";

		public static readonly StringName IconActive = "IconActive";

		public static readonly StringName IconInactive = "IconInactive";

		public static readonly StringName _currentIndex = "_currentIndex";

		public static readonly StringName _defaultValue = "_defaultValue";

		public static readonly StringName _hadFocusLastFrame = "_hadFocusLastFrame";

		public static readonly StringName _buttonToggleFocusMode = "_buttonToggleFocusMode";

		public static readonly StringName _lastInputSource = "_lastInputSource";
	}

	public new class SignalName : UIControlBase.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Button ButtonToggle;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool AutoSetup = true;

	[Export(PropertyHint.None, "")]
	public Texture2D IconTexture;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings CustomGameSettings;

	[Export(PropertyHint.None, "")]
	public LocalizedString Title;

	[Export(PropertyHint.None, "")]
	public bool DefaultValue = true;

	[Export(PropertyHint.None, "")]
	public Color IconActive;

	[Export(PropertyHint.None, "")]
	public Color IconInactive;

	public Action<int> OnValueChanged;

	private int _currentIndex;

	private int _defaultValue;

	private bool _hadFocusLastFrame;

	private FocusModeEnum _buttonToggleFocusMode;

	private InputSource _lastInputSource;

	protected override bool SetFocusModeOnEnabled => false;

	public override void _Ready()
	{
		base._Ready();
		if (AutoSetup)
		{
			if (Title.IsValid())
			{
				ButtonToggle.Text = Title.GetLocalizedValue();
			}
			Icon.Texture = IconTexture;
			SetValues(new Array<string>
			{
				Localization.OffText,
				Localization.OnText
			});
			SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings, DefaultValue ? 1 : 0));
			SetDefaultValue(DefaultValue ? 1 : 0);
			OnValueChanged = (Action<int>)Delegate.Combine(OnValueChanged, (Action<int>)delegate(int value)
			{
				if (base.IsEnabled)
				{
					if (value == (DefaultValue ? 1 : 0))
					{
						CustomGameManager.Instance.ClearSetting(CustomGameSettings);
					}
					else
					{
						CustomGameManager.Instance.SetSetting(CustomGameSettings, value);
					}
				}
			});
		}
		_buttonToggleFocusMode = ButtonToggle.FocusMode;
		ButtonToggle.MouseEntered += base.GrabFocus;
		UpdateInputChange();
	}

	public void ResetToCurrentSetting()
	{
		if (AutoSetup)
		{
			SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings, DefaultValue ? 1 : 0));
		}
	}

	public void UpdateText()
	{
		if (AutoSetup)
		{
			ButtonToggle.Text = Title.GetLocalizedValue();
		}
	}

	public void OnUIUpdate(double delta)
	{
		if (base.IsEnabled)
		{
			bool flag = HasFocus();
			if (flag && Input.IsActionJustPressed(InputActions.UiAccept))
			{
				OnButtonTogglePressed();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			_hadFocusLastFrame = flag;
			UpdateInputChange();
		}
	}

	public void UpdateInputChange()
	{
		_ = InputManager.LastInputSource;
		_ = _lastInputSource;
	}

	public void SetValues(Array<string> values)
	{
		Values = values;
		SetCurrentValue(_currentIndex, sendNotification: false);
	}

	public void SetCurrentValue(int index, bool sendNotification = true)
	{
		if (Values != null)
		{
			_currentIndex = index;
			if (_currentIndex < 0)
			{
				_currentIndex = Values.Count - 1;
			}
			else if (_currentIndex >= Values.Count)
			{
				_currentIndex = 0;
			}
			ButtonToggle.ToggleMode = _currentIndex == 1;
			ButtonToggle.ButtonPressed = _currentIndex == 1;
			Icon.SelfModulate = ((_currentIndex == 1) ? IconActive : IconInactive);
			if (sendNotification)
			{
				OnValueChanged?.Invoke(_currentIndex);
			}
		}
	}

	public void SetDefaultValue(int defaultValue)
	{
		_defaultValue = defaultValue;
	}

	public override void ApplyDefaultValue()
	{
		SetCurrentValue(_defaultValue);
	}

	public void OnButtonTogglePressed()
	{
		SetCurrentValue(_currentIndex - 1);
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ButtonToggle.Disabled = !enabled;
		ButtonToggle.FocusMode = (enabled ? _buttonToggleFocusMode : FocusModeEnum.None);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ResetToCurrentSetting, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetValues, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Array, "values", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetCurrentValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sendNotification", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "defaultValue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyDefaultValue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnButtonTogglePressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.ResetToCurrentSetting && args.Count == 0)
		{
			ResetToCurrentSetting();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateText && args.Count == 0)
		{
			UpdateText();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInputChange && args.Count == 0)
		{
			UpdateInputChange();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetValues && args.Count == 1)
		{
			SetValues(VariantUtils.ConvertToArray<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCurrentValue && args.Count == 2)
		{
			SetCurrentValue(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetDefaultValue && args.Count == 1)
		{
			SetDefaultValue(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyDefaultValue && args.Count == 0)
		{
			ApplyDefaultValue();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnButtonTogglePressed && args.Count == 0)
		{
			OnButtonTogglePressed();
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.ResetToCurrentSetting)
		{
			return true;
		}
		if (method == MethodName.UpdateText)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.UpdateInputChange)
		{
			return true;
		}
		if (method == MethodName.SetValues)
		{
			return true;
		}
		if (method == MethodName.SetCurrentValue)
		{
			return true;
		}
		if (method == MethodName.SetDefaultValue)
		{
			return true;
		}
		if (method == MethodName.ApplyDefaultValue)
		{
			return true;
		}
		if (method == MethodName.OnButtonTogglePressed)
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
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.ButtonToggle)
		{
			ButtonToggle = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.Values)
		{
			Values = VariantUtils.ConvertToArray<string>(in value);
			return true;
		}
		if (name == PropertyName.AutoSetup)
		{
			AutoSetup = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IconTexture)
		{
			IconTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.CustomGameSettings)
		{
			CustomGameSettings = VariantUtils.ConvertTo<CustomGameSettings>(in value);
			return true;
		}
		if (name == PropertyName.Title)
		{
			Title = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.DefaultValue)
		{
			DefaultValue = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IconActive)
		{
			IconActive = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.IconInactive)
		{
			IconInactive = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName._currentIndex)
		{
			_currentIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._defaultValue)
		{
			_defaultValue = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			_hadFocusLastFrame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._buttonToggleFocusMode)
		{
			_buttonToggleFocusMode = VariantUtils.ConvertTo<FocusModeEnum>(in value);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			_lastInputSource = VariantUtils.ConvertTo<InputSource>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SetFocusModeOnEnabled)
		{
			value = VariantUtils.CreateFrom<bool>(SetFocusModeOnEnabled);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
			return true;
		}
		if (name == PropertyName.ButtonToggle)
		{
			value = VariantUtils.CreateFrom(in ButtonToggle);
			return true;
		}
		if (name == PropertyName.Values)
		{
			value = VariantUtils.CreateFromArray(Values);
			return true;
		}
		if (name == PropertyName.AutoSetup)
		{
			value = VariantUtils.CreateFrom(in AutoSetup);
			return true;
		}
		if (name == PropertyName.IconTexture)
		{
			value = VariantUtils.CreateFrom(in IconTexture);
			return true;
		}
		if (name == PropertyName.CustomGameSettings)
		{
			value = VariantUtils.CreateFrom(in CustomGameSettings);
			return true;
		}
		if (name == PropertyName.Title)
		{
			value = VariantUtils.CreateFrom(in Title);
			return true;
		}
		if (name == PropertyName.DefaultValue)
		{
			value = VariantUtils.CreateFrom(in DefaultValue);
			return true;
		}
		if (name == PropertyName.IconActive)
		{
			value = VariantUtils.CreateFrom(in IconActive);
			return true;
		}
		if (name == PropertyName.IconInactive)
		{
			value = VariantUtils.CreateFrom(in IconInactive);
			return true;
		}
		if (name == PropertyName._currentIndex)
		{
			value = VariantUtils.CreateFrom(in _currentIndex);
			return true;
		}
		if (name == PropertyName._defaultValue)
		{
			value = VariantUtils.CreateFrom(in _defaultValue);
			return true;
		}
		if (name == PropertyName._hadFocusLastFrame)
		{
			value = VariantUtils.CreateFrom(in _hadFocusLastFrame);
			return true;
		}
		if (name == PropertyName._buttonToggleFocusMode)
		{
			value = VariantUtils.CreateFrom(in _buttonToggleFocusMode);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			value = VariantUtils.CreateFrom(in _lastInputSource);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonToggle, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Values, PropertyHint.TypeString, "4/0:", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AutoSetup, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IconTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CustomGameSettings, PropertyHint.Enum, "None:0,BiomeLength:1,Reverse:2,LowGravity:3,CheckpointAtHydrant:4,DisableDirectRevive:5,DisableHydrantRevive:6,ExplosionRadius:7,ExplosionDamage:8,SingleBiome:9,FixedSeed:10,FallDamage:11,FallRagdoll:12,HighSpeedPickaxe:13,DiggingStrength:14,PackageSpawnRate:15,SnackBoxSpawnRate:16,ReviveSpawnRate:17,InfiniteAmmo:18,WormSpawnFrequency:19,BatKickSpawnFrequency:20,BatBombSpawnFrequency:21,BatEatSpawnFrequency:22,HealthDrain:23,DisableRagdollWhenHitByItems:24,DisableJump:25,DisableGlowsticks:26,DisablePickaxe:27,UseFixedSeed:28,SelectedPreset:29,HazardMine:101,HazardDiggingTrap:102,HazardBonkShroom:103,HazardLavaBubble:104,PlantCucumber:105,PlantWildMint:106,PlantSplashberry:107,ItemFoodHam:200,ItemFoodCannedTuna:201,ItemFoodMilk:202,ItemFoodFreezePop:203,ItemFoodGrapeJuice:204,ItemFoodDeepDishPizza:205,ItemFoodSqueakers:206,ItemDingus:300,ItemArchBean:301,ItemTrineBean:302,ItemSproutPod:303,ItemFoamJar:304,ItemCheeseBomb:305,ItemCloudBomb:306,ItemBomb:308,ItemBeachBomb:309,ItemBoomStick:310,ItemTimeBomb:311,ItemPopFrog:312,ItemLongRangeWarp:313,ItemExtractor:314,ItemMegaphone:315,ItemFlareGun:316,ItemDrillLauncher:317,ItemFoamCannon:318,ItemBeamBlaster:319,ItemZiplineLauncher:320,MaterialStone:400,MaterialCrystals:401,MaterialRockHard:402,MaterialRockSoft:403,MaterialIce:404,MaterialFoam:405,MaterialRubber:406,MaterialBridge:407,MaterialLava:408,MaterialObsidian:409,MaterialTasty:410,MaterialExplosive:411,MaterialSnow:412,MaterialClouds:413,MaterialCarpet:414,MaterialIceHard:415,MaterialRockAsh:416", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Title, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DefaultValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.IconActive, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.IconInactive, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._defaultValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hadFocusLastFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._buttonToggleFocusMode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SetFocusModeOnEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.ButtonToggle, Variant.From(in ButtonToggle));
		info.AddProperty(PropertyName.Values, Variant.CreateFrom(Values));
		info.AddProperty(PropertyName.AutoSetup, Variant.From(in AutoSetup));
		info.AddProperty(PropertyName.IconTexture, Variant.From(in IconTexture));
		info.AddProperty(PropertyName.CustomGameSettings, Variant.From(in CustomGameSettings));
		info.AddProperty(PropertyName.Title, Variant.From(in Title));
		info.AddProperty(PropertyName.DefaultValue, Variant.From(in DefaultValue));
		info.AddProperty(PropertyName.IconActive, Variant.From(in IconActive));
		info.AddProperty(PropertyName.IconInactive, Variant.From(in IconInactive));
		info.AddProperty(PropertyName._currentIndex, Variant.From(in _currentIndex));
		info.AddProperty(PropertyName._defaultValue, Variant.From(in _defaultValue));
		info.AddProperty(PropertyName._hadFocusLastFrame, Variant.From(in _hadFocusLastFrame));
		info.AddProperty(PropertyName._buttonToggleFocusMode, Variant.From(in _buttonToggleFocusMode));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Icon, out var value))
		{
			Icon = value.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.ButtonToggle, out var value2))
		{
			ButtonToggle = value2.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.Values, out var value3))
		{
			Values = value3.AsGodotArray<string>();
		}
		if (info.TryGetProperty(PropertyName.AutoSetup, out var value4))
		{
			AutoSetup = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IconTexture, out var value5))
		{
			IconTexture = value5.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.CustomGameSettings, out var value6))
		{
			CustomGameSettings = value6.As<CustomGameSettings>();
		}
		if (info.TryGetProperty(PropertyName.Title, out var value7))
		{
			Title = value7.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.DefaultValue, out var value8))
		{
			DefaultValue = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IconActive, out var value9))
		{
			IconActive = value9.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.IconInactive, out var value10))
		{
			IconInactive = value10.As<Color>();
		}
		if (info.TryGetProperty(PropertyName._currentIndex, out var value11))
		{
			_currentIndex = value11.As<int>();
		}
		if (info.TryGetProperty(PropertyName._defaultValue, out var value12))
		{
			_defaultValue = value12.As<int>();
		}
		if (info.TryGetProperty(PropertyName._hadFocusLastFrame, out var value13))
		{
			_hadFocusLastFrame = value13.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._buttonToggleFocusMode, out var value14))
		{
			_buttonToggleFocusMode = value14.As<FocusModeEnum>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value15))
		{
			_lastInputSource = value15.As<InputSource>();
		}
	}
}
