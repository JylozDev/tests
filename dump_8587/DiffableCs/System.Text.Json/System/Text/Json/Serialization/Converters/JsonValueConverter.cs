namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonValueConverter : JsonConverter<JsonValue>
{

	public JsonValueConverter() { }

	public virtual JsonValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal static JsonValue ReadNonNullPrimitiveValue(ref Utf8JsonReader reader, JsonNodeOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonValue value, JsonSerializerOptions options) { }

}

