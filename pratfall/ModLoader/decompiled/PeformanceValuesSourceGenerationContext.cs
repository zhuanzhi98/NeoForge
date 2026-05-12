using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

[JsonSourceGenerationOptions(WriteIndented = true, AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip, PropertyNameCaseInsensitive = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, NumberHandling = JsonNumberHandling.AllowReadingFromString, UseStringEnumConverter = true)]
[JsonSerializable(typeof(Dictionary<PerformanceMonitorType, List<double>>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.14.16921")]
internal class PeformanceValuesSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<PerformanceMonitorType>? _PerformanceMonitorType;

	private JsonTypeInfo<Dictionary<PerformanceMonitorType, List<double>>>? _DictionaryPerformanceMonitorTypeListDouble;

	private JsonTypeInfo<List<double>>? _ListDouble;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		AllowTrailingCommas = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
		PropertyNameCaseInsensitive = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		WriteIndented = true
	};

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)base.Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<PerformanceMonitorType> PerformanceMonitorType => _PerformanceMonitorType ?? (_PerformanceMonitorType = (JsonTypeInfo<PerformanceMonitorType>)base.Options.GetTypeInfo(typeof(PerformanceMonitorType)));

	public JsonTypeInfo<Dictionary<PerformanceMonitorType, List<double>>> DictionaryPerformanceMonitorTypeListDouble => _DictionaryPerformanceMonitorTypeListDouble ?? (_DictionaryPerformanceMonitorTypeListDouble = (JsonTypeInfo<Dictionary<PerformanceMonitorType, List<double>>>)base.Options.GetTypeInfo(typeof(Dictionary<PerformanceMonitorType, List<double>>)));

	public JsonTypeInfo<List<double>> ListDouble => _ListDouble ?? (_ListDouble = (JsonTypeInfo<List<double>>)base.Options.GetTypeInfo(typeof(List<double>)));

	public static PeformanceValuesSourceGenerationContext Default { get; } = new PeformanceValuesSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PerformanceMonitorType> Create_PerformanceMonitorType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PerformanceMonitorType> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(PerformanceMonitorType), new JsonStringEnumConverter<PerformanceMonitorType>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PerformanceMonitorType>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<PerformanceMonitorType, List<double>>> Create_DictionaryPerformanceMonitorTypeListDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<PerformanceMonitorType, List<double>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<PerformanceMonitorType, List<double>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<PerformanceMonitorType, List<double>>>
			{
				ObjectCreator = () => new Dictionary<PerformanceMonitorType, List<double>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<PerformanceMonitorType, List<double>>, PerformanceMonitorType, List<double>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<double>> Create_ListDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<double>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<double>> collectionInfo = new JsonCollectionInfoValues<List<double>>
			{
				ObjectCreator = () => new List<double>(),
				SerializeHandler = ListDoubleSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<double>, double>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListDoubleSerializeHandler(Utf8JsonWriter writer, List<double>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			writer.WriteNumberValue(value[i]);
		}
		writer.WriteEndArray();
	}

	public PeformanceValuesSourceGenerationContext()
		: base(null)
	{
	}

	public PeformanceValuesSourceGenerationContext(JsonSerializerOptions options)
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
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(PerformanceMonitorType))
		{
			return Create_PerformanceMonitorType(options);
		}
		if (type == typeof(Dictionary<PerformanceMonitorType, List<double>>))
		{
			return Create_DictionaryPerformanceMonitorTypeListDouble(options);
		}
		if (type == typeof(List<double>))
		{
			return Create_ListDouble(options);
		}
		return null;
	}
}
