namespace System.Text.Json.Serialization.Converters;

internal sealed class EnumConverter : JsonPrimitiveConverter<T>
{
	private static readonly TypeCode s_enumTypeCode; //Field offset: 0x0
	private static readonly bool s_isSignedEnum; //Field offset: 0x0
	private const string ValueSeparator = ", "; //Field offset: 0x0
	private const int NameCacheSizeSoftLimit = 64; //Field offset: 0x0
	private readonly EnumConverterOptions _converterOptions; //Field offset: 0x0
	private readonly JsonNamingPolicy _namingPolicy; //Field offset: 0x0
	private readonly ConcurrentDictionary<UInt64, JsonEncodedText> _nameCacheForWriting; //Field offset: 0x0
	private readonly ConcurrentDictionary<String, T> _nameCacheForReading; //Field offset: 0x0

	private static EnumConverter`1() { }

	public EnumConverter`1(EnumConverterOptions converterOptions, JsonSerializerOptions serializerOptions) { }

	public EnumConverter`1(EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions serializerOptions) { }

	public virtual bool CanConvert(Type type) { }

	private static ulong ConvertToUInt64(object value) { }

	private static string FormatJsonName(string value, JsonNamingPolicy namingPolicy) { }

	private static bool IsValidIdentifier(string value) { }

	public virtual T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	private T ReadEnumUsingNamingPolicy(string enumString) { }

	private static String[] SplitFlagsEnum(string value) { }

	private static bool TryParseEnumCore(string enumString, JsonSerializerOptions _, out T value) { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

