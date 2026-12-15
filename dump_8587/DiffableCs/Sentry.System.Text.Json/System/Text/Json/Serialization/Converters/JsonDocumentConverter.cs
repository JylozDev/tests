namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonDocumentConverter : JsonConverter<JsonDocument>
{

	public JsonDocumentConverter() { }

	public virtual JsonDocument Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonDocument value, JsonSerializerOptions options) { }

}

