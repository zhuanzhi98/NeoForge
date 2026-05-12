using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Godot;

[JsonSourceGenerationOptions(WriteIndented = true, AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip, PropertyNameCaseInsensitive = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(SettingsFile))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.14.16921")]
internal class SettingsFileSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<float>? _Single;

	private JsonTypeInfo<Antialiasing>? _Antialiasing;

	private JsonTypeInfo<AudioSettings>? _AudioSettings;

	private JsonTypeInfo<ButtonPromptStyle>? _ButtonPromptStyle;

	private JsonTypeInfo<FoliageDensity>? _FoliageDensity;

	private JsonTypeInfo<GeneralSettings>? _GeneralSettings;

	private JsonTypeInfo<JoyAxis>? _JoyAxis;

	private JsonTypeInfo<JoyButton>? _JoyButton;

	private JsonTypeInfo<Key>? _Key;

	private JsonTypeInfo<KeyLocation>? _KeyLocation;

	private JsonTypeInfo<MouseButton>? _MouseButton;

	private JsonTypeInfo<MouseButtonMask>? _MouseButtonMask;

	private JsonTypeInfo<InputSettings>? _InputSettings;

	private JsonTypeInfo<InputSettingsKeyRemapping>? _InputSettingsKeyRemapping;

	private JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton>? _InputSettingsKeyRemapping_JoypadButton;

	private JsonTypeInfo<InputSettingsKeyRemapping_Key>? _InputSettingsKeyRemapping_Key;

	private JsonTypeInfo<LobbyVisibilityMode>? _LobbyVisibilityMode;

	private JsonTypeInfo<NameTagSize>? _NameTagSize;

	private JsonTypeInfo<SettingsFile>? _SettingsFile;

	private JsonTypeInfo<SettingsFile.MetadataSettings>? _MetadataSettings;

	private JsonTypeInfo<ShadowQuality>? _ShadowQuality;

	private JsonTypeInfo<List<InputSettingsKeyRemapping>>? _ListInputSettingsKeyRemapping;

	private JsonTypeInfo<VideoSettings>? _VideoSettings;

	private JsonTypeInfo<WindowMode>? _WindowMode;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<long>? _Int64;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<uint>? _UInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		AllowTrailingCommas = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
		PropertyNameCaseInsensitive = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_MasterVolumeLinear = JsonEncodedText.Encode("MasterVolumeLinear");

	private static readonly JsonEncodedText PropName_MusicVolumeLinear = JsonEncodedText.Encode("MusicVolumeLinear");

	private static readonly JsonEncodedText PropName_EnvironmentVolumeLinear = JsonEncodedText.Encode("EnvironmentVolumeLinear");

	private static readonly JsonEncodedText PropName_VoiceVolumeLinear = JsonEncodedText.Encode("VoiceVolumeLinear");

	private static readonly JsonEncodedText PropName_EffectsVolumeLinear = JsonEncodedText.Encode("EffectsVolumeLinear");

	private static readonly JsonEncodedText PropName_UiVolumeLinear = JsonEncodedText.Encode("UiVolumeLinear");

	private static readonly JsonEncodedText PropName_EnableVoiceModifier = JsonEncodedText.Encode("EnableVoiceModifier");

	private static readonly JsonEncodedText PropName_LobbyVisibility = JsonEncodedText.Encode("LobbyVisibility");

	private static readonly JsonEncodedText PropName_Locale = JsonEncodedText.Encode("Locale");

	private static readonly JsonEncodedText PropName_UseMetricUnits = JsonEncodedText.Encode("UseMetricUnits");

	private static readonly JsonEncodedText PropName_CameraFov = JsonEncodedText.Encode("CameraFov");

	private static readonly JsonEncodedText PropName_ScreenshakeIntensity = JsonEncodedText.Encode("ScreenshakeIntensity");

	private static readonly JsonEncodedText PropName_NameTagSize = JsonEncodedText.Encode("NameTagSize");

	private static readonly JsonEncodedText PropName_ButtonPromptStyle = JsonEncodedText.Encode("ButtonPromptStyle");

	private static readonly JsonEncodedText PropName_IsAnalyticsEnabled = JsonEncodedText.Encode("IsAnalyticsEnabled");

	private static readonly JsonEncodedText PropName_InputActions = JsonEncodedText.Encode("InputActions");

	private static readonly JsonEncodedText PropName_MouseSensitivity = JsonEncodedText.Encode("MouseSensitivity");

	private static readonly JsonEncodedText PropName_GamepadCameraSensitivity = JsonEncodedText.Encode("GamepadCameraSensitivity");

	private static readonly JsonEncodedText PropName_InvertXAxis = JsonEncodedText.Encode("InvertXAxis");

	private static readonly JsonEncodedText PropName_InvertYAxis = JsonEncodedText.Encode("InvertYAxis");

	private static readonly JsonEncodedText PropName_ActionName = JsonEncodedText.Encode("ActionName");

	private static readonly JsonEncodedText PropName_Key = JsonEncodedText.Encode("Key");

	private static readonly JsonEncodedText PropName_HasKeyOverride = JsonEncodedText.Encode("HasKeyOverride");

	private static readonly JsonEncodedText PropName_GamepadButton = JsonEncodedText.Encode("GamepadButton");

	private static readonly JsonEncodedText PropName_HasGamepadButtonOverride = JsonEncodedText.Encode("HasGamepadButtonOverride");

	private static readonly JsonEncodedText PropName_ButtonIndex = JsonEncodedText.Encode("ButtonIndex");

	private static readonly JsonEncodedText PropName_Axis = JsonEncodedText.Encode("Axis");

	private static readonly JsonEncodedText PropName_MouseButton = JsonEncodedText.Encode("MouseButton");

	private static readonly JsonEncodedText PropName_MouseButtonMask = JsonEncodedText.Encode("MouseButtonMask");

	private static readonly JsonEncodedText PropName_Keycode = JsonEncodedText.Encode("Keycode");

	private static readonly JsonEncodedText PropName_PhysicalKeycode = JsonEncodedText.Encode("PhysicalKeycode");

	private static readonly JsonEncodedText PropName_KeyLabel = JsonEncodedText.Encode("KeyLabel");

	private static readonly JsonEncodedText PropName_Unicode = JsonEncodedText.Encode("Unicode");

	private static readonly JsonEncodedText PropName_Location = JsonEncodedText.Encode("Location");

	private static readonly JsonEncodedText PropName_CommandOrControlAutoremap = JsonEncodedText.Encode("CommandOrControlAutoremap");

	private static readonly JsonEncodedText PropName_AltPressed = JsonEncodedText.Encode("AltPressed");

	private static readonly JsonEncodedText PropName_ShiftPressed = JsonEncodedText.Encode("ShiftPressed");

	private static readonly JsonEncodedText PropName_CtrlPressed = JsonEncodedText.Encode("CtrlPressed");

	private static readonly JsonEncodedText PropName_MetaPressed = JsonEncodedText.Encode("MetaPressed");

	private static readonly JsonEncodedText PropName_Metadata = JsonEncodedText.Encode("Metadata");

	private static readonly JsonEncodedText PropName_General = JsonEncodedText.Encode("General");

	private static readonly JsonEncodedText PropName_Video = JsonEncodedText.Encode("Video");

	private static readonly JsonEncodedText PropName_Audio = JsonEncodedText.Encode("Audio");

	private static readonly JsonEncodedText PropName_Input = JsonEncodedText.Encode("Input");

	private static readonly JsonEncodedText PropName_Version = JsonEncodedText.Encode("Version");

	private static readonly JsonEncodedText PropName_GameVersion = JsonEncodedText.Encode("GameVersion");

	private static readonly JsonEncodedText PropName_WindowMode = JsonEncodedText.Encode("WindowMode");

	private static readonly JsonEncodedText PropName_VSync = JsonEncodedText.Encode("VSync");

	private static readonly JsonEncodedText PropName_MaxFps = JsonEncodedText.Encode("MaxFps");

	private static readonly JsonEncodedText PropName_ResolutionScaleFactor = JsonEncodedText.Encode("ResolutionScaleFactor");

	private static readonly JsonEncodedText PropName_DynamicResolution = JsonEncodedText.Encode("DynamicResolution");

	private static readonly JsonEncodedText PropName_UIScale = JsonEncodedText.Encode("UIScale");

	private static readonly JsonEncodedText PropName_Brightness = JsonEncodedText.Encode("Brightness");

	private static readonly JsonEncodedText PropName_ShadowQuality = JsonEncodedText.Encode("ShadowQuality");

	private static readonly JsonEncodedText PropName_Antialiasing = JsonEncodedText.Encode("Antialiasing");

	private static readonly JsonEncodedText PropName_FoliageDensity = JsonEncodedText.Encode("FoliageDensity");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<float> Single => _Single ?? (_Single = (JsonTypeInfo<float>)base.Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<Antialiasing> Antialiasing => _Antialiasing ?? (_Antialiasing = (JsonTypeInfo<Antialiasing>)base.Options.GetTypeInfo(typeof(Antialiasing)));

	public JsonTypeInfo<AudioSettings> AudioSettings => _AudioSettings ?? (_AudioSettings = (JsonTypeInfo<AudioSettings>)base.Options.GetTypeInfo(typeof(AudioSettings)));

	public JsonTypeInfo<ButtonPromptStyle> ButtonPromptStyle => _ButtonPromptStyle ?? (_ButtonPromptStyle = (JsonTypeInfo<ButtonPromptStyle>)base.Options.GetTypeInfo(typeof(ButtonPromptStyle)));

	public JsonTypeInfo<FoliageDensity> FoliageDensity => _FoliageDensity ?? (_FoliageDensity = (JsonTypeInfo<FoliageDensity>)base.Options.GetTypeInfo(typeof(FoliageDensity)));

	public JsonTypeInfo<GeneralSettings> GeneralSettings => _GeneralSettings ?? (_GeneralSettings = (JsonTypeInfo<GeneralSettings>)base.Options.GetTypeInfo(typeof(GeneralSettings)));

	public JsonTypeInfo<JoyAxis> JoyAxis => _JoyAxis ?? (_JoyAxis = (JsonTypeInfo<JoyAxis>)base.Options.GetTypeInfo(typeof(JoyAxis)));

	public JsonTypeInfo<JoyButton> JoyButton => _JoyButton ?? (_JoyButton = (JsonTypeInfo<JoyButton>)base.Options.GetTypeInfo(typeof(JoyButton)));

	public JsonTypeInfo<Key> Key => _Key ?? (_Key = (JsonTypeInfo<Key>)base.Options.GetTypeInfo(typeof(Key)));

	public JsonTypeInfo<KeyLocation> KeyLocation => _KeyLocation ?? (_KeyLocation = (JsonTypeInfo<KeyLocation>)base.Options.GetTypeInfo(typeof(KeyLocation)));

	public JsonTypeInfo<MouseButton> MouseButton => _MouseButton ?? (_MouseButton = (JsonTypeInfo<MouseButton>)base.Options.GetTypeInfo(typeof(MouseButton)));

	public JsonTypeInfo<MouseButtonMask> MouseButtonMask => _MouseButtonMask ?? (_MouseButtonMask = (JsonTypeInfo<MouseButtonMask>)base.Options.GetTypeInfo(typeof(MouseButtonMask)));

	public JsonTypeInfo<InputSettings> InputSettings => _InputSettings ?? (_InputSettings = (JsonTypeInfo<InputSettings>)base.Options.GetTypeInfo(typeof(InputSettings)));

	public JsonTypeInfo<InputSettingsKeyRemapping> InputSettingsKeyRemapping => _InputSettingsKeyRemapping ?? (_InputSettingsKeyRemapping = (JsonTypeInfo<InputSettingsKeyRemapping>)base.Options.GetTypeInfo(typeof(InputSettingsKeyRemapping)));

	public JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton> InputSettingsKeyRemapping_JoypadButton => _InputSettingsKeyRemapping_JoypadButton ?? (_InputSettingsKeyRemapping_JoypadButton = (JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton>)base.Options.GetTypeInfo(typeof(InputSettingsKeyRemapping_JoypadButton)));

	public JsonTypeInfo<InputSettingsKeyRemapping_Key> InputSettingsKeyRemapping_Key => _InputSettingsKeyRemapping_Key ?? (_InputSettingsKeyRemapping_Key = (JsonTypeInfo<InputSettingsKeyRemapping_Key>)base.Options.GetTypeInfo(typeof(InputSettingsKeyRemapping_Key)));

	public JsonTypeInfo<LobbyVisibilityMode> LobbyVisibilityMode => _LobbyVisibilityMode ?? (_LobbyVisibilityMode = (JsonTypeInfo<LobbyVisibilityMode>)base.Options.GetTypeInfo(typeof(LobbyVisibilityMode)));

	public JsonTypeInfo<NameTagSize> NameTagSize => _NameTagSize ?? (_NameTagSize = (JsonTypeInfo<NameTagSize>)base.Options.GetTypeInfo(typeof(NameTagSize)));

	public JsonTypeInfo<SettingsFile> SettingsFile => _SettingsFile ?? (_SettingsFile = (JsonTypeInfo<SettingsFile>)base.Options.GetTypeInfo(typeof(SettingsFile)));

	public JsonTypeInfo<SettingsFile.MetadataSettings> MetadataSettings => _MetadataSettings ?? (_MetadataSettings = (JsonTypeInfo<SettingsFile.MetadataSettings>)base.Options.GetTypeInfo(typeof(SettingsFile.MetadataSettings)));

	public JsonTypeInfo<ShadowQuality> ShadowQuality => _ShadowQuality ?? (_ShadowQuality = (JsonTypeInfo<ShadowQuality>)base.Options.GetTypeInfo(typeof(ShadowQuality)));

	public JsonTypeInfo<List<InputSettingsKeyRemapping>> ListInputSettingsKeyRemapping => _ListInputSettingsKeyRemapping ?? (_ListInputSettingsKeyRemapping = (JsonTypeInfo<List<InputSettingsKeyRemapping>>)base.Options.GetTypeInfo(typeof(List<InputSettingsKeyRemapping>)));

	public JsonTypeInfo<VideoSettings> VideoSettings => _VideoSettings ?? (_VideoSettings = (JsonTypeInfo<VideoSettings>)base.Options.GetTypeInfo(typeof(VideoSettings)));

	public JsonTypeInfo<WindowMode> WindowMode => _WindowMode ?? (_WindowMode = (JsonTypeInfo<WindowMode>)base.Options.GetTypeInfo(typeof(WindowMode)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<long> Int64 => _Int64 ?? (_Int64 = (JsonTypeInfo<long>)base.Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)base.Options.GetTypeInfo(typeof(uint)));

	public static SettingsFileSourceGenerationContext Default { get; } = new SettingsFileSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> Create_Single(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(options, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Antialiasing> Create_Antialiasing(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Antialiasing> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Antialiasing>(options, JsonMetadataServices.GetEnumConverter<Antialiasing>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<AudioSettings> Create_AudioSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AudioSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<AudioSettings> objectInfo = new JsonObjectInfoValues<AudioSettings>
			{
				ObjectCreator = () => new AudioSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => AudioSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = AudioSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AudioSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<AudioSettings> propertyInfo = new JsonPropertyInfoValues<AudioSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Defaults",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).MasterVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).MasterVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MasterVolumeLinear",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<float> propertyInfo3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).MusicVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).MusicVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MusicVolumeLinear",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<float> propertyInfo4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).EnvironmentVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).EnvironmentVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EnvironmentVolumeLinear",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<float> propertyInfo5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).VoiceVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).VoiceVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VoiceVolumeLinear",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<float> propertyInfo6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).EffectsVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).EffectsVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EffectsVolumeLinear",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<float> propertyInfo7 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).UiVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).UiVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UiVolumeLinear",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).EnableVoiceModifier,
			Setter = delegate(object obj, bool value)
			{
				((AudioSettings)obj).EnableVoiceModifier = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EnableVoiceModifier",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void AudioSettingsSerializeHandler(Utf8JsonWriter writer, AudioSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_MasterVolumeLinear, value.MasterVolumeLinear);
		writer.WriteNumber(PropName_MusicVolumeLinear, value.MusicVolumeLinear);
		writer.WriteNumber(PropName_EnvironmentVolumeLinear, value.EnvironmentVolumeLinear);
		writer.WriteNumber(PropName_VoiceVolumeLinear, value.VoiceVolumeLinear);
		writer.WriteNumber(PropName_EffectsVolumeLinear, value.EffectsVolumeLinear);
		writer.WriteNumber(PropName_UiVolumeLinear, value.UiVolumeLinear);
		writer.WriteBoolean(PropName_EnableVoiceModifier, value.EnableVoiceModifier);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ButtonPromptStyle> Create_ButtonPromptStyle(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ButtonPromptStyle> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ButtonPromptStyle>(options, JsonMetadataServices.GetEnumConverter<ButtonPromptStyle>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<FoliageDensity> Create_FoliageDensity(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<FoliageDensity> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<FoliageDensity>(options, JsonMetadataServices.GetEnumConverter<FoliageDensity>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<GeneralSettings> Create_GeneralSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GeneralSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<GeneralSettings> objectInfo = new JsonObjectInfoValues<GeneralSettings>
			{
				ObjectCreator = () => new GeneralSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GeneralSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = GeneralSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GeneralSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<GeneralSettings> propertyInfo = new JsonPropertyInfoValues<GeneralSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Defaults",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<LobbyVisibilityMode> propertyInfo2 = new JsonPropertyInfoValues<LobbyVisibilityMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).LobbyVisibility,
			Setter = delegate(object obj, LobbyVisibilityMode value)
			{
				((GeneralSettings)obj).LobbyVisibility = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LobbyVisibility",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).Locale,
			Setter = delegate(object obj, string? value)
			{
				((GeneralSettings)obj).Locale = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Locale",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).UseMetricUnits,
			Setter = delegate(object obj, bool value)
			{
				((GeneralSettings)obj).UseMetricUnits = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UseMetricUnits",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<float> propertyInfo5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).CameraFov,
			Setter = delegate(object obj, float value)
			{
				((GeneralSettings)obj).CameraFov = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CameraFov",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<float> propertyInfo6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).ScreenshakeIntensity,
			Setter = delegate(object obj, float value)
			{
				((GeneralSettings)obj).ScreenshakeIntensity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScreenshakeIntensity",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<NameTagSize> propertyInfo7 = new JsonPropertyInfoValues<NameTagSize>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).NameTagSize,
			Setter = delegate(object obj, NameTagSize value)
			{
				((GeneralSettings)obj).NameTagSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NameTagSize",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<ButtonPromptStyle> propertyInfo8 = new JsonPropertyInfoValues<ButtonPromptStyle>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).ButtonPromptStyle,
			Setter = delegate(object obj, ButtonPromptStyle value)
			{
				((GeneralSettings)obj).ButtonPromptStyle = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ButtonPromptStyle",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).IsAnalyticsEnabled,
			Setter = delegate(object obj, bool value)
			{
				((GeneralSettings)obj).IsAnalyticsEnabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsAnalyticsEnabled",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		return array;
	}

	private void GeneralSettingsSerializeHandler(Utf8JsonWriter writer, GeneralSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_LobbyVisibility);
		JsonSerializer.Serialize(writer, value.LobbyVisibility, LobbyVisibilityMode);
		string locale = value.Locale;
		if (locale != null)
		{
			writer.WriteString(PropName_Locale, locale);
		}
		writer.WriteBoolean(PropName_UseMetricUnits, value.UseMetricUnits);
		writer.WriteNumber(PropName_CameraFov, value.CameraFov);
		writer.WriteNumber(PropName_ScreenshakeIntensity, value.ScreenshakeIntensity);
		writer.WritePropertyName(PropName_NameTagSize);
		JsonSerializer.Serialize(writer, value.NameTagSize, NameTagSize);
		writer.WritePropertyName(PropName_ButtonPromptStyle);
		JsonSerializer.Serialize(writer, value.ButtonPromptStyle, ButtonPromptStyle);
		writer.WriteBoolean(PropName_IsAnalyticsEnabled, value.IsAnalyticsEnabled);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<JoyAxis> Create_JoyAxis(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JoyAxis> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JoyAxis>(options, JsonMetadataServices.GetEnumConverter<JoyAxis>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<JoyButton> Create_JoyButton(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JoyButton> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JoyButton>(options, JsonMetadataServices.GetEnumConverter<JoyButton>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Key> Create_Key(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Key> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Key>(options, JsonMetadataServices.GetEnumConverter<Key>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<KeyLocation> Create_KeyLocation(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<KeyLocation> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<KeyLocation>(options, JsonMetadataServices.GetEnumConverter<KeyLocation>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MouseButton> Create_MouseButton(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MouseButton> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MouseButton>(options, JsonMetadataServices.GetEnumConverter<MouseButton>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MouseButtonMask> Create_MouseButtonMask(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MouseButtonMask> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MouseButtonMask>(options, JsonMetadataServices.GetEnumConverter<MouseButtonMask>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<InputSettings> Create_InputSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettings> objectInfo = new JsonObjectInfoValues<InputSettings>
			{
				ObjectCreator = () => new InputSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<InputSettings> propertyInfo = new JsonPropertyInfoValues<InputSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Defaults",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<List<InputSettingsKeyRemapping>> propertyInfo2 = new JsonPropertyInfoValues<List<InputSettingsKeyRemapping>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).InputActions,
			Setter = delegate(object obj, List<InputSettingsKeyRemapping>? value)
			{
				((InputSettings)obj).InputActions = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InputActions",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<float> propertyInfo3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).MouseSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).MouseSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MouseSensitivity",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<float> propertyInfo4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).GamepadCameraSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).GamepadCameraSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GamepadCameraSensitivity",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).InvertXAxis,
			Setter = delegate(object obj, bool value)
			{
				((InputSettings)obj).InvertXAxis = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InvertXAxis",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).InvertYAxis,
			Setter = delegate(object obj, bool value)
			{
				((InputSettings)obj).InvertYAxis = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InvertYAxis",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void InputSettingsSerializeHandler(Utf8JsonWriter writer, InputSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		List<InputSettingsKeyRemapping> inputActions = value.InputActions;
		if (inputActions != null)
		{
			writer.WritePropertyName(PropName_InputActions);
			ListInputSettingsKeyRemappingSerializeHandler(writer, inputActions);
		}
		writer.WriteNumber(PropName_MouseSensitivity, value.MouseSensitivity);
		writer.WriteNumber(PropName_GamepadCameraSensitivity, value.GamepadCameraSensitivity);
		writer.WriteBoolean(PropName_InvertXAxis, value.InvertXAxis);
		writer.WriteBoolean(PropName_InvertYAxis, value.InvertYAxis);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<InputSettingsKeyRemapping> Create_InputSettingsKeyRemapping(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettingsKeyRemapping> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettingsKeyRemapping> objectInfo = new JsonObjectInfoValues<InputSettingsKeyRemapping>
			{
				ObjectCreator = () => new InputSettingsKeyRemapping(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsKeyRemappingPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsKeyRemappingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsKeyRemappingPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).ActionName,
			Setter = delegate(object obj, string? value)
			{
				((InputSettingsKeyRemapping)obj).ActionName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ActionName",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<InputSettingsKeyRemapping_Key> propertyInfo2 = new JsonPropertyInfoValues<InputSettingsKeyRemapping_Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).Key,
			Setter = delegate(object obj, InputSettingsKeyRemapping_Key? value)
			{
				((InputSettingsKeyRemapping)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).HasKeyOverride,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping)obj).HasKeyOverride = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasKeyOverride",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<InputSettingsKeyRemapping_JoypadButton> propertyInfo4 = new JsonPropertyInfoValues<InputSettingsKeyRemapping_JoypadButton>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).GamepadButton,
			Setter = delegate(object obj, InputSettingsKeyRemapping_JoypadButton? value)
			{
				((InputSettingsKeyRemapping)obj).GamepadButton = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GamepadButton",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).HasGamepadButtonOverride,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping)obj).HasGamepadButtonOverride = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasGamepadButtonOverride",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void InputSettingsKeyRemappingSerializeHandler(Utf8JsonWriter writer, InputSettingsKeyRemapping? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string actionName = value.ActionName;
		if (actionName != null)
		{
			writer.WriteString(PropName_ActionName, actionName);
		}
		InputSettingsKeyRemapping_Key key = value.Key;
		if (key != null)
		{
			writer.WritePropertyName(PropName_Key);
			InputSettingsKeyRemapping_KeySerializeHandler(writer, key);
		}
		writer.WriteBoolean(PropName_HasKeyOverride, value.HasKeyOverride);
		InputSettingsKeyRemapping_JoypadButton gamepadButton = value.GamepadButton;
		if (gamepadButton != null)
		{
			writer.WritePropertyName(PropName_GamepadButton);
			InputSettingsKeyRemapping_JoypadButtonSerializeHandler(writer, gamepadButton);
		}
		writer.WriteBoolean(PropName_HasGamepadButtonOverride, value.HasGamepadButtonOverride);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton> Create_InputSettingsKeyRemapping_JoypadButton(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettingsKeyRemapping_JoypadButton> objectInfo = new JsonObjectInfoValues<InputSettingsKeyRemapping_JoypadButton>
			{
				ObjectCreator = () => new InputSettingsKeyRemapping_JoypadButton(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsKeyRemapping_JoypadButtonPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsKeyRemapping_JoypadButtonSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsKeyRemapping_JoypadButtonPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<JoyButton> propertyInfo = new JsonPropertyInfoValues<JoyButton>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_JoypadButton),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_JoypadButton)obj).ButtonIndex,
			Setter = delegate(object obj, JoyButton value)
			{
				((InputSettingsKeyRemapping_JoypadButton)obj).ButtonIndex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ButtonIndex",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<JoyAxis> propertyInfo2 = new JsonPropertyInfoValues<JoyAxis>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_JoypadButton),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_JoypadButton)obj).Axis,
			Setter = delegate(object obj, JoyAxis value)
			{
				((InputSettingsKeyRemapping_JoypadButton)obj).Axis = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Axis",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void InputSettingsKeyRemapping_JoypadButtonSerializeHandler(Utf8JsonWriter writer, InputSettingsKeyRemapping_JoypadButton? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_ButtonIndex);
		JsonSerializer.Serialize(writer, value.ButtonIndex, JoyButton);
		writer.WritePropertyName(PropName_Axis);
		JsonSerializer.Serialize(writer, value.Axis, JoyAxis);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<InputSettingsKeyRemapping_Key> Create_InputSettingsKeyRemapping_Key(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettingsKeyRemapping_Key> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettingsKeyRemapping_Key> objectInfo = new JsonObjectInfoValues<InputSettingsKeyRemapping_Key>
			{
				ObjectCreator = () => new InputSettingsKeyRemapping_Key(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsKeyRemapping_KeyPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsKeyRemapping_KeySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsKeyRemapping_KeyPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[12];
		JsonPropertyInfoValues<MouseButton> propertyInfo = new JsonPropertyInfoValues<MouseButton>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).MouseButton,
			Setter = delegate(object obj, MouseButton value)
			{
				((InputSettingsKeyRemapping_Key)obj).MouseButton = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MouseButton",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<MouseButtonMask> propertyInfo2 = new JsonPropertyInfoValues<MouseButtonMask>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).MouseButtonMask,
			Setter = delegate(object obj, MouseButtonMask value)
			{
				((InputSettingsKeyRemapping_Key)obj).MouseButtonMask = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MouseButtonMask",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<Key> propertyInfo3 = new JsonPropertyInfoValues<Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).Keycode,
			Setter = delegate(object obj, Key value)
			{
				((InputSettingsKeyRemapping_Key)obj).Keycode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Keycode",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<Key> propertyInfo4 = new JsonPropertyInfoValues<Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).PhysicalKeycode,
			Setter = delegate(object obj, Key value)
			{
				((InputSettingsKeyRemapping_Key)obj).PhysicalKeycode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PhysicalKeycode",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<Key> propertyInfo5 = new JsonPropertyInfoValues<Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).KeyLabel,
			Setter = delegate(object obj, Key value)
			{
				((InputSettingsKeyRemapping_Key)obj).KeyLabel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyLabel",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).Unicode,
			Setter = delegate(object obj, long value)
			{
				((InputSettingsKeyRemapping_Key)obj).Unicode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Unicode",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<KeyLocation> propertyInfo7 = new JsonPropertyInfoValues<KeyLocation>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).Location,
			Setter = delegate(object obj, KeyLocation value)
			{
				((InputSettingsKeyRemapping_Key)obj).Location = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Location",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).CommandOrControlAutoremap,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).CommandOrControlAutoremap = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CommandOrControlAutoremap",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).AltPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).AltPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AltPressed",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).ShiftPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).ShiftPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShiftPressed",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<bool> propertyInfo11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).CtrlPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).CtrlPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CtrlPressed",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).MetaPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).MetaPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MetaPressed",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		return array;
	}

	private void InputSettingsKeyRemapping_KeySerializeHandler(Utf8JsonWriter writer, InputSettingsKeyRemapping_Key? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_MouseButton);
		JsonSerializer.Serialize(writer, value.MouseButton, MouseButton);
		writer.WritePropertyName(PropName_MouseButtonMask);
		JsonSerializer.Serialize(writer, value.MouseButtonMask, MouseButtonMask);
		writer.WritePropertyName(PropName_Keycode);
		JsonSerializer.Serialize(writer, value.Keycode, Key);
		writer.WritePropertyName(PropName_PhysicalKeycode);
		JsonSerializer.Serialize(writer, value.PhysicalKeycode, Key);
		writer.WritePropertyName(PropName_KeyLabel);
		JsonSerializer.Serialize(writer, value.KeyLabel, Key);
		writer.WriteNumber(PropName_Unicode, value.Unicode);
		writer.WritePropertyName(PropName_Location);
		JsonSerializer.Serialize(writer, value.Location, KeyLocation);
		writer.WriteBoolean(PropName_CommandOrControlAutoremap, value.CommandOrControlAutoremap);
		writer.WriteBoolean(PropName_AltPressed, value.AltPressed);
		writer.WriteBoolean(PropName_ShiftPressed, value.ShiftPressed);
		writer.WriteBoolean(PropName_CtrlPressed, value.CtrlPressed);
		writer.WriteBoolean(PropName_MetaPressed, value.MetaPressed);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<LobbyVisibilityMode> Create_LobbyVisibilityMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LobbyVisibilityMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LobbyVisibilityMode>(options, JsonMetadataServices.GetEnumConverter<LobbyVisibilityMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<NameTagSize> Create_NameTagSize(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NameTagSize> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NameTagSize>(options, JsonMetadataServices.GetEnumConverter<NameTagSize>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<SettingsFile> Create_SettingsFile(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SettingsFile> jsonTypeInfo))
		{
			JsonObjectInfoValues<SettingsFile> objectInfo = new JsonObjectInfoValues<SettingsFile>
			{
				ObjectCreator = () => new SettingsFile(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SettingsFilePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = SettingsFileSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SettingsFilePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<SettingsFile.MetadataSettings> propertyInfo = new JsonPropertyInfoValues<SettingsFile.MetadataSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Metadata,
			Setter = delegate(object obj, SettingsFile.MetadataSettings value)
			{
				((SettingsFile)obj).Metadata = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Metadata",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<GeneralSettings> propertyInfo2 = new JsonPropertyInfoValues<GeneralSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).General,
			Setter = delegate(object obj, GeneralSettings? value)
			{
				((SettingsFile)obj).General = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "General",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<VideoSettings> propertyInfo3 = new JsonPropertyInfoValues<VideoSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Video,
			Setter = delegate(object obj, VideoSettings? value)
			{
				((SettingsFile)obj).Video = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Video",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<AudioSettings> propertyInfo4 = new JsonPropertyInfoValues<AudioSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Audio,
			Setter = delegate(object obj, AudioSettings? value)
			{
				((SettingsFile)obj).Audio = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Audio",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<InputSettings> propertyInfo5 = new JsonPropertyInfoValues<InputSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Input,
			Setter = delegate(object obj, InputSettings? value)
			{
				((SettingsFile)obj).Input = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Input",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void SettingsFileSerializeHandler(Utf8JsonWriter writer, SettingsFile? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_Metadata);
		MetadataSettingsSerializeHandler(writer, value.Metadata);
		GeneralSettings general = value.General;
		if (general != null)
		{
			writer.WritePropertyName(PropName_General);
			GeneralSettingsSerializeHandler(writer, general);
		}
		VideoSettings video = value.Video;
		if (video != null)
		{
			writer.WritePropertyName(PropName_Video);
			VideoSettingsSerializeHandler(writer, video);
		}
		AudioSettings audio = value.Audio;
		if (audio != null)
		{
			writer.WritePropertyName(PropName_Audio);
			AudioSettingsSerializeHandler(writer, audio);
		}
		InputSettings input = value.Input;
		if (input != null)
		{
			writer.WritePropertyName(PropName_Input);
			InputSettingsSerializeHandler(writer, input);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<SettingsFile.MetadataSettings> Create_MetadataSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SettingsFile.MetadataSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<SettingsFile.MetadataSettings> objectInfo = new JsonObjectInfoValues<SettingsFile.MetadataSettings>
			{
				ObjectCreator = () => default(SettingsFile.MetadataSettings),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MetadataSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = MetadataSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MetadataSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile.MetadataSettings),
			Converter = null,
			Getter = (object obj) => ((SettingsFile.MetadataSettings)obj).Version,
			Setter = delegate(object obj, int value)
			{
				Unsafe.Unbox<SettingsFile.MetadataSettings>(obj).Version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<uint> propertyInfo2 = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile.MetadataSettings),
			Converter = null,
			Getter = (object obj) => ((SettingsFile.MetadataSettings)obj).GameVersion,
			Setter = delegate(object obj, uint value)
			{
				Unsafe.Unbox<SettingsFile.MetadataSettings>(obj).GameVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GameVersion",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MetadataSettingsSerializeHandler(Utf8JsonWriter writer, SettingsFile.MetadataSettings value)
	{
		writer.WriteStartObject();
		JsonEncodedText propName_Version = PropName_Version;
		SettingsFile.MetadataSettings metadataSettings = value;
		writer.WriteNumber(propName_Version, metadataSettings.Version);
		JsonEncodedText propName_GameVersion = PropName_GameVersion;
		metadataSettings = value;
		writer.WriteNumber(propName_GameVersion, metadataSettings.GameVersion);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ShadowQuality> Create_ShadowQuality(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ShadowQuality> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ShadowQuality>(options, JsonMetadataServices.GetEnumConverter<ShadowQuality>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<InputSettingsKeyRemapping>> Create_ListInputSettingsKeyRemapping(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<InputSettingsKeyRemapping>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<InputSettingsKeyRemapping>> collectionInfo = new JsonCollectionInfoValues<List<InputSettingsKeyRemapping>>
			{
				ObjectCreator = () => new List<InputSettingsKeyRemapping>(),
				SerializeHandler = ListInputSettingsKeyRemappingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<InputSettingsKeyRemapping>, InputSettingsKeyRemapping>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListInputSettingsKeyRemappingSerializeHandler(Utf8JsonWriter writer, List<InputSettingsKeyRemapping>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			InputSettingsKeyRemappingSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<VideoSettings> Create_VideoSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<VideoSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<VideoSettings> objectInfo = new JsonObjectInfoValues<VideoSettings>
			{
				ObjectCreator = () => new VideoSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => VideoSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = VideoSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] VideoSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<VideoSettings> propertyInfo = new JsonPropertyInfoValues<VideoSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Defaults",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<WindowMode> propertyInfo2 = new JsonPropertyInfoValues<WindowMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).WindowMode,
			Setter = delegate(object obj, WindowMode value)
			{
				((VideoSettings)obj).WindowMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WindowMode",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).VSync,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).VSync = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VSync",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).MaxFps,
			Setter = delegate(object obj, int value)
			{
				((VideoSettings)obj).MaxFps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MaxFps",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<float> propertyInfo5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).ResolutionScaleFactor,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).ResolutionScaleFactor = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResolutionScaleFactor",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).DynamicResolution,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).DynamicResolution = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DynamicResolution",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<float> propertyInfo7 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).UIScale,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).UIScale = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UIScale",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<float> propertyInfo8 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).Brightness,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).Brightness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brightness",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<ShadowQuality> propertyInfo9 = new JsonPropertyInfoValues<ShadowQuality>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).ShadowQuality,
			Setter = delegate(object obj, ShadowQuality value)
			{
				((VideoSettings)obj).ShadowQuality = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShadowQuality",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<Antialiasing> propertyInfo10 = new JsonPropertyInfoValues<Antialiasing>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).Antialiasing,
			Setter = delegate(object obj, Antialiasing value)
			{
				((VideoSettings)obj).Antialiasing = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Antialiasing",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<FoliageDensity> propertyInfo11 = new JsonPropertyInfoValues<FoliageDensity>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).FoliageDensity,
			Setter = delegate(object obj, FoliageDensity value)
			{
				((VideoSettings)obj).FoliageDensity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FoliageDensity",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		return array;
	}

	private void VideoSettingsSerializeHandler(Utf8JsonWriter writer, VideoSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_WindowMode);
		JsonSerializer.Serialize(writer, value.WindowMode, WindowMode);
		writer.WriteBoolean(PropName_VSync, value.VSync);
		writer.WriteNumber(PropName_MaxFps, value.MaxFps);
		writer.WriteNumber(PropName_ResolutionScaleFactor, value.ResolutionScaleFactor);
		writer.WriteBoolean(PropName_DynamicResolution, value.DynamicResolution);
		writer.WriteNumber(PropName_UIScale, value.UIScale);
		writer.WriteNumber(PropName_Brightness, value.Brightness);
		writer.WritePropertyName(PropName_ShadowQuality);
		JsonSerializer.Serialize(writer, value.ShadowQuality, ShadowQuality);
		writer.WritePropertyName(PropName_Antialiasing);
		JsonSerializer.Serialize(writer, value.Antialiasing, Antialiasing);
		writer.WritePropertyName(PropName_FoliageDensity);
		JsonSerializer.Serialize(writer, value.FoliageDensity, FoliageDensity);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<WindowMode> Create_WindowMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<WindowMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<WindowMode>(options, JsonMetadataServices.GetEnumConverter<WindowMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<uint> Create_UInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<uint> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<uint>(options, JsonMetadataServices.UInt32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public SettingsFileSourceGenerationContext()
		: base(null)
	{
	}

	public SettingsFileSourceGenerationContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		base.Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(float))
		{
			return Create_Single(options);
		}
		if (type == typeof(Antialiasing))
		{
			return Create_Antialiasing(options);
		}
		if (type == typeof(AudioSettings))
		{
			return Create_AudioSettings(options);
		}
		if (type == typeof(ButtonPromptStyle))
		{
			return Create_ButtonPromptStyle(options);
		}
		if (type == typeof(FoliageDensity))
		{
			return Create_FoliageDensity(options);
		}
		if (type == typeof(GeneralSettings))
		{
			return Create_GeneralSettings(options);
		}
		if (type == typeof(JoyAxis))
		{
			return Create_JoyAxis(options);
		}
		if (type == typeof(JoyButton))
		{
			return Create_JoyButton(options);
		}
		if (type == typeof(Key))
		{
			return Create_Key(options);
		}
		if (type == typeof(KeyLocation))
		{
			return Create_KeyLocation(options);
		}
		if (type == typeof(MouseButton))
		{
			return Create_MouseButton(options);
		}
		if (type == typeof(MouseButtonMask))
		{
			return Create_MouseButtonMask(options);
		}
		if (type == typeof(InputSettings))
		{
			return Create_InputSettings(options);
		}
		if (type == typeof(InputSettingsKeyRemapping))
		{
			return Create_InputSettingsKeyRemapping(options);
		}
		if (type == typeof(InputSettingsKeyRemapping_JoypadButton))
		{
			return Create_InputSettingsKeyRemapping_JoypadButton(options);
		}
		if (type == typeof(InputSettingsKeyRemapping_Key))
		{
			return Create_InputSettingsKeyRemapping_Key(options);
		}
		if (type == typeof(LobbyVisibilityMode))
		{
			return Create_LobbyVisibilityMode(options);
		}
		if (type == typeof(NameTagSize))
		{
			return Create_NameTagSize(options);
		}
		if (type == typeof(SettingsFile))
		{
			return Create_SettingsFile(options);
		}
		if (type == typeof(SettingsFile.MetadataSettings))
		{
			return Create_MetadataSettings(options);
		}
		if (type == typeof(ShadowQuality))
		{
			return Create_ShadowQuality(options);
		}
		if (type == typeof(List<InputSettingsKeyRemapping>))
		{
			return Create_ListInputSettingsKeyRemapping(options);
		}
		if (type == typeof(VideoSettings))
		{
			return Create_VideoSettings(options);
		}
		if (type == typeof(WindowMode))
		{
			return Create_WindowMode(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(uint))
		{
			return Create_UInt32(options);
		}
		return null;
	}
}
