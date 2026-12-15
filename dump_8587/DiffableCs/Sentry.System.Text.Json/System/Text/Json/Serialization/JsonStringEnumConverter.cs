namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[RequiresDynamicCode("JsonStringEnumConverter cannot be statically analyzed and requires runtime code generation. Applications should use the generic JsonStringEnumConverter<TEnum> instead.")]
internal class JsonStringEnumConverter : JsonConverterFactory
{
	private readonly JsonNamingPolicy _namingPolicy; //Field offset: 0x28
	private readonly EnumConverterOptions _converterOptions; //Field offset: 0x30

	public JsonStringEnumConverter() { }

	[NullableContext(2)]
	public JsonStringEnumConverter(JsonNamingPolicy namingPolicy = null, bool allowIntegerValues = true) { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

}

