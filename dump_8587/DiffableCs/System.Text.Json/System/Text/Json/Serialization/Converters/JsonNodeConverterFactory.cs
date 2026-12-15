namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonNodeConverterFactory : JsonConverterFactory
{
	private static readonly JsonArrayConverter s_arrayConverter; //Field offset: 0x0
	private static readonly JsonObjectConverter s_objectConverter; //Field offset: 0x8
	private static readonly JsonValueConverter s_valueConverter; //Field offset: 0x10

	private static JsonNodeConverterFactory() { }

	public JsonNodeConverterFactory() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

}

