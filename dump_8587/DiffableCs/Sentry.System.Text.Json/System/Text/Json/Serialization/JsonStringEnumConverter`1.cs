namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class JsonStringEnumConverter : JsonConverterFactory
{
	private readonly JsonNamingPolicy _namingPolicy; //Field offset: 0x0
	private readonly EnumConverterOptions _converterOptions; //Field offset: 0x0

	public JsonStringEnumConverter`1() { }

	[NullableContext(2)]
	public JsonStringEnumConverter`1(JsonNamingPolicy namingPolicy = null, bool allowIntegerValues = true) { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

}

