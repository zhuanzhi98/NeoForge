using System;
using System.CodeDom.Compiler;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(MetaSavegame))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.14.16921")]
internal class MetaSavegameSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<MetaSavegame>? _MetaSavegame;

	private JsonTypeInfo<uint>? _UInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_GameVersion = JsonEncodedText.Encode("GameVersion");

	public JsonTypeInfo<MetaSavegame> MetaSavegame => _MetaSavegame ?? (_MetaSavegame = (JsonTypeInfo<MetaSavegame>)base.Options.GetTypeInfo(typeof(MetaSavegame)));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)base.Options.GetTypeInfo(typeof(uint)));

	public static MetaSavegameSourceGenerationContext Default { get; } = new MetaSavegameSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<MetaSavegame> Create_MetaSavegame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MetaSavegame> jsonTypeInfo))
		{
			JsonObjectInfoValues<MetaSavegame> objectInfo = new JsonObjectInfoValues<MetaSavegame>
			{
				ObjectCreator = () => new MetaSavegame(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MetaSavegamePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = MetaSavegameSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MetaSavegamePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<uint> propertyInfo = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MetaSavegame),
			Converter = null,
			Getter = (object obj) => ((MetaSavegame)obj).GameVersion,
			Setter = delegate(object obj, uint value)
			{
				((MetaSavegame)obj).GameVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GameVersion",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private void MetaSavegameSerializeHandler(Utf8JsonWriter writer, MetaSavegame? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_GameVersion, value.GameVersion);
		writer.WriteEndObject();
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

	public MetaSavegameSourceGenerationContext()
		: base(null)
	{
	}

	public MetaSavegameSourceGenerationContext(JsonSerializerOptions options)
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
		if (type == typeof(MetaSavegame))
		{
			return Create_MetaSavegame(options);
		}
		if (type == typeof(uint))
		{
			return Create_UInt32(options);
		}
		return null;
	}
}
