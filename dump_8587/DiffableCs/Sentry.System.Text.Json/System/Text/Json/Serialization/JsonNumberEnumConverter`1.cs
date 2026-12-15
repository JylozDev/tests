namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal sealed class JsonNumberEnumConverter : JsonConverterFactory
{

	public JsonNumberEnumConverter`1() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

}

