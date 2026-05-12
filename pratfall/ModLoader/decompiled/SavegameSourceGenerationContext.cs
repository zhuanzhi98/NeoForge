using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Savegame))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.14.16921")]
internal class SavegameSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<float>? _Single;

	private JsonTypeInfo<PerformanceMonitorType>? _PerformanceMonitorType;

	private JsonTypeInfo<Savegame>? _Savegame;

	private JsonTypeInfo<Dictionary<string, float>>? _DictionaryStringSingle;

	private JsonTypeInfo<List<PerformanceMonitorType>>? _ListPerformanceMonitorType;

	private JsonTypeInfo<List<string>>? _ListString;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<uint>? _UInt32;

	private JsonTypeInfo<ulong>? _UInt64;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_Playtime = JsonEncodedText.Encode("Playtime");

	private static readonly JsonEncodedText PropName_DebugPerformanceMonitorLimitSamples = JsonEncodedText.Encode("DebugPerformanceMonitorLimitSamples");

	private static readonly JsonEncodedText PropName_DebugPerformanceMonitorMaxSamples = JsonEncodedText.Encode("DebugPerformanceMonitorMaxSamples");

	private static readonly JsonEncodedText PropName_DebugPerformanceMonitorEnabledTypes = JsonEncodedText.Encode("DebugPerformanceMonitorEnabledTypes");

	private static readonly JsonEncodedText PropName_PlayerColorIndex = JsonEncodedText.Encode("PlayerColorIndex");

	private static readonly JsonEncodedText PropName_NoseColorIndex = JsonEncodedText.Encode("NoseColorIndex");

	private static readonly JsonEncodedText PropName_ShirtColorIndex = JsonEncodedText.Encode("ShirtColorIndex");

	private static readonly JsonEncodedText PropName_EquippedCosmeticConfigs = JsonEncodedText.Encode("EquippedCosmeticConfigs");

	private static readonly JsonEncodedText PropName_UnlockedCreatorCodes = JsonEncodedText.Encode("UnlockedCreatorCodes");

	private static readonly JsonEncodedText PropName_NewlyUnlockedStats = JsonEncodedText.Encode("NewlyUnlockedStats");

	private static readonly JsonEncodedText PropName_RunCount = JsonEncodedText.Encode("RunCount");

	private static readonly JsonEncodedText PropName_SuccessfulRunCount = JsonEncodedText.Encode("SuccessfulRunCount");

	private static readonly JsonEncodedText PropName_FailedRunCount = JsonEncodedText.Encode("FailedRunCount");

	private static readonly JsonEncodedText PropName_FlareThrowCount = JsonEncodedText.Encode("FlareThrowCount");

	private static readonly JsonEncodedText PropName_PlayerCatchCount = JsonEncodedText.Encode("PlayerCatchCount");

	private static readonly JsonEncodedText PropName_DeathByExplosionCount = JsonEncodedText.Encode("DeathByExplosionCount");

	private static readonly JsonEncodedText PropName_DirectPlayerRevivesCount = JsonEncodedText.Encode("DirectPlayerRevivesCount");

	private static readonly JsonEncodedText PropName_IndirectRevivesCount = JsonEncodedText.Encode("IndirectRevivesCount");

	private static readonly JsonEncodedText PropName_DepthDescendedAmount = JsonEncodedText.Encode("DepthDescendedAmount");

	private static readonly JsonEncodedText PropName_TotalDeaths = JsonEncodedText.Encode("TotalDeaths");

	private static readonly JsonEncodedText PropName_TotalWins = JsonEncodedText.Encode("TotalWins");

	private static readonly JsonEncodedText PropName_UnlockedStatConfigs = JsonEncodedText.Encode("UnlockedStatConfigs");

	private static readonly JsonEncodedText PropName_SavedVoiceGainLevels = JsonEncodedText.Encode("SavedVoiceGainLevels");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<float> Single => _Single ?? (_Single = (JsonTypeInfo<float>)base.Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<PerformanceMonitorType> PerformanceMonitorType => _PerformanceMonitorType ?? (_PerformanceMonitorType = (JsonTypeInfo<PerformanceMonitorType>)base.Options.GetTypeInfo(typeof(PerformanceMonitorType)));

	public JsonTypeInfo<Savegame> Savegame => _Savegame ?? (_Savegame = (JsonTypeInfo<Savegame>)base.Options.GetTypeInfo(typeof(Savegame)));

	public JsonTypeInfo<Dictionary<string, float>> DictionaryStringSingle => _DictionaryStringSingle ?? (_DictionaryStringSingle = (JsonTypeInfo<Dictionary<string, float>>)base.Options.GetTypeInfo(typeof(Dictionary<string, float>)));

	public JsonTypeInfo<List<PerformanceMonitorType>> ListPerformanceMonitorType => _ListPerformanceMonitorType ?? (_ListPerformanceMonitorType = (JsonTypeInfo<List<PerformanceMonitorType>>)base.Options.GetTypeInfo(typeof(List<PerformanceMonitorType>)));

	public JsonTypeInfo<List<string>> ListString => _ListString ?? (_ListString = (JsonTypeInfo<List<string>>)base.Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)base.Options.GetTypeInfo(typeof(uint)));

	public JsonTypeInfo<ulong> UInt64 => _UInt64 ?? (_UInt64 = (JsonTypeInfo<ulong>)base.Options.GetTypeInfo(typeof(ulong)));

	public static SavegameSourceGenerationContext Default { get; } = new SavegameSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<PerformanceMonitorType> Create_PerformanceMonitorType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PerformanceMonitorType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PerformanceMonitorType>(options, JsonMetadataServices.GetEnumConverter<PerformanceMonitorType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Savegame> Create_Savegame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Savegame> jsonTypeInfo))
		{
			JsonObjectInfoValues<Savegame> objectInfo = new JsonObjectInfoValues<Savegame>
			{
				ObjectCreator = () => new Savegame(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SavegamePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = SavegameSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SavegamePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[23];
		JsonPropertyInfoValues<ulong> propertyInfo = new JsonPropertyInfoValues<ulong>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).Playtime,
			Setter = delegate(object obj, ulong value)
			{
				((Savegame)obj).Playtime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Playtime",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).DebugPerformanceMonitorLimitSamples,
			Setter = delegate(object obj, bool value)
			{
				((Savegame)obj).DebugPerformanceMonitorLimitSamples = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebugPerformanceMonitorLimitSamples",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).DebugPerformanceMonitorMaxSamples,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).DebugPerformanceMonitorMaxSamples = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebugPerformanceMonitorMaxSamples",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<PerformanceMonitorType>> propertyInfo4 = new JsonPropertyInfoValues<List<PerformanceMonitorType>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).DebugPerformanceMonitorEnabledTypes,
			Setter = delegate(object obj, List<PerformanceMonitorType>? value)
			{
				((Savegame)obj).DebugPerformanceMonitorEnabledTypes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebugPerformanceMonitorEnabledTypes",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).PlayerColorIndex,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).PlayerColorIndex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PlayerColorIndex",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).NoseColorIndex,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).NoseColorIndex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NoseColorIndex",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).ShirtColorIndex,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).ShirtColorIndex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShirtColorIndex",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<List<string>> propertyInfo8 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).EquippedCosmeticConfigs,
			Setter = delegate(object obj, List<string>? value)
			{
				((Savegame)obj).EquippedCosmeticConfigs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EquippedCosmeticConfigs",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<List<string>> propertyInfo9 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).UnlockedCreatorCodes,
			Setter = delegate(object obj, List<string>? value)
			{
				((Savegame)obj).UnlockedCreatorCodes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UnlockedCreatorCodes",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<List<string>> propertyInfo10 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).NewlyUnlockedStats,
			Setter = delegate(object obj, List<string>? value)
			{
				((Savegame)obj).NewlyUnlockedStats = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NewlyUnlockedStats",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<uint> propertyInfo11 = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).RunCount,
			Setter = delegate(object obj, uint value)
			{
				((Savegame)obj).RunCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RunCount",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<uint> propertyInfo12 = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).SuccessfulRunCount,
			Setter = delegate(object obj, uint value)
			{
				((Savegame)obj).SuccessfulRunCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SuccessfulRunCount",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<uint> propertyInfo13 = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).FailedRunCount,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FailedRunCount",
			JsonPropertyName = null
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).FlareThrowCount,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).FlareThrowCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FlareThrowCount",
			JsonPropertyName = null
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).PlayerCatchCount,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).PlayerCatchCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PlayerCatchCount",
			JsonPropertyName = null
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).DeathByExplosionCount,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).DeathByExplosionCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DeathByExplosionCount",
			JsonPropertyName = null
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).DirectPlayerRevivesCount,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).DirectPlayerRevivesCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DirectPlayerRevivesCount",
			JsonPropertyName = null
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int> propertyInfo18 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).IndirectRevivesCount,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).IndirectRevivesCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IndirectRevivesCount",
			JsonPropertyName = null
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<int> propertyInfo19 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).DepthDescendedAmount,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).DepthDescendedAmount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DepthDescendedAmount",
			JsonPropertyName = null
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<int> propertyInfo20 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).TotalDeaths,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).TotalDeaths = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalDeaths",
			JsonPropertyName = null
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<int> propertyInfo21 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).TotalWins,
			Setter = delegate(object obj, int value)
			{
				((Savegame)obj).TotalWins = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalWins",
			JsonPropertyName = null
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<List<string>> propertyInfo22 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).UnlockedStatConfigs,
			Setter = delegate(object obj, List<string>? value)
			{
				((Savegame)obj).UnlockedStatConfigs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UnlockedStatConfigs",
			JsonPropertyName = null
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<Dictionary<string, float>> propertyInfo23 = new JsonPropertyInfoValues<Dictionary<string, float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Savegame),
			Converter = null,
			Getter = (object obj) => ((Savegame)obj).SavedVoiceGainLevels,
			Setter = delegate(object obj, Dictionary<string, float>? value)
			{
				((Savegame)obj).SavedVoiceGainLevels = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SavedVoiceGainLevels",
			JsonPropertyName = null
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		return array;
	}

	private void SavegameSerializeHandler(Utf8JsonWriter writer, Savegame? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_Playtime, value.Playtime);
		writer.WriteBoolean(PropName_DebugPerformanceMonitorLimitSamples, value.DebugPerformanceMonitorLimitSamples);
		writer.WriteNumber(PropName_DebugPerformanceMonitorMaxSamples, value.DebugPerformanceMonitorMaxSamples);
		writer.WritePropertyName(PropName_DebugPerformanceMonitorEnabledTypes);
		ListPerformanceMonitorTypeSerializeHandler(writer, value.DebugPerformanceMonitorEnabledTypes);
		writer.WriteNumber(PropName_PlayerColorIndex, value.PlayerColorIndex);
		writer.WriteNumber(PropName_NoseColorIndex, value.NoseColorIndex);
		writer.WriteNumber(PropName_ShirtColorIndex, value.ShirtColorIndex);
		writer.WritePropertyName(PropName_EquippedCosmeticConfigs);
		ListStringSerializeHandler(writer, value.EquippedCosmeticConfigs);
		writer.WritePropertyName(PropName_UnlockedCreatorCodes);
		ListStringSerializeHandler(writer, value.UnlockedCreatorCodes);
		writer.WritePropertyName(PropName_NewlyUnlockedStats);
		ListStringSerializeHandler(writer, value.NewlyUnlockedStats);
		writer.WriteNumber(PropName_RunCount, value.RunCount);
		writer.WriteNumber(PropName_SuccessfulRunCount, value.SuccessfulRunCount);
		writer.WriteNumber(PropName_FailedRunCount, value.FailedRunCount);
		writer.WriteNumber(PropName_FlareThrowCount, value.FlareThrowCount);
		writer.WriteNumber(PropName_PlayerCatchCount, value.PlayerCatchCount);
		writer.WriteNumber(PropName_DeathByExplosionCount, value.DeathByExplosionCount);
		writer.WriteNumber(PropName_DirectPlayerRevivesCount, value.DirectPlayerRevivesCount);
		writer.WriteNumber(PropName_IndirectRevivesCount, value.IndirectRevivesCount);
		writer.WriteNumber(PropName_DepthDescendedAmount, value.DepthDescendedAmount);
		writer.WriteNumber(PropName_TotalDeaths, value.TotalDeaths);
		writer.WriteNumber(PropName_TotalWins, value.TotalWins);
		writer.WritePropertyName(PropName_UnlockedStatConfigs);
		ListStringSerializeHandler(writer, value.UnlockedStatConfigs);
		writer.WritePropertyName(PropName_SavedVoiceGainLevels);
		DictionaryStringSingleSerializeHandler(writer, value.SavedVoiceGainLevels);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, float>> Create_DictionaryStringSingle(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, float>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, float>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, float>>
			{
				ObjectCreator = () => new Dictionary<string, float>(),
				SerializeHandler = DictionaryStringSingleSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, float>, string, float>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringSingleSerializeHandler(Utf8JsonWriter writer, Dictionary<string, float>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, float> item in value)
		{
			writer.WriteNumber(item.Key, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<List<PerformanceMonitorType>> Create_ListPerformanceMonitorType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<PerformanceMonitorType>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<PerformanceMonitorType>> collectionInfo = new JsonCollectionInfoValues<List<PerformanceMonitorType>>
			{
				ObjectCreator = () => new List<PerformanceMonitorType>(),
				SerializeHandler = ListPerformanceMonitorTypeSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<PerformanceMonitorType>, PerformanceMonitorType>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListPerformanceMonitorTypeSerializeHandler(Utf8JsonWriter writer, List<PerformanceMonitorType>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			JsonSerializer.Serialize(writer, value[i], PerformanceMonitorType);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<string>> Create_ListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> collectionInfo = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = ListStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListStringSerializeHandler(Utf8JsonWriter writer, List<string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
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

	private JsonTypeInfo<ulong> Create_UInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ulong> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ulong>(options, JsonMetadataServices.UInt64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public SavegameSourceGenerationContext()
		: base(null)
	{
	}

	public SavegameSourceGenerationContext(JsonSerializerOptions options)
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
		if (type == typeof(PerformanceMonitorType))
		{
			return Create_PerformanceMonitorType(options);
		}
		if (type == typeof(Savegame))
		{
			return Create_Savegame(options);
		}
		if (type == typeof(Dictionary<string, float>))
		{
			return Create_DictionaryStringSingle(options);
		}
		if (type == typeof(List<PerformanceMonitorType>))
		{
			return Create_ListPerformanceMonitorType(options);
		}
		if (type == typeof(List<string>))
		{
			return Create_ListString(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(uint))
		{
			return Create_UInt32(options);
		}
		if (type == typeof(ulong))
		{
			return Create_UInt64(options);
		}
		return null;
	}
}
