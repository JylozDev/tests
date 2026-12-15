namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonArrayConverter : JsonConverter<JsonArray>
{

	public JsonArrayConverter() { }

	public virtual JsonArray Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal static JsonArray ReadAsJsonElement(ref Utf8JsonReader reader, JsonNodeOptions options) { }

	internal static JsonArray ReadAsJsonNode(ref Utf8JsonReader reader, JsonNodeOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonArray value, JsonSerializerOptions options) { }

}

