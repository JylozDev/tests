namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonArrayConverter : JsonConverter<JsonArray>
{

	public JsonArrayConverter() { }

	public virtual JsonArray Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public static JsonArray ReadList(ref Utf8JsonReader reader, Nullable<JsonNodeOptions> options = null) { }

	public virtual void Write(Utf8JsonWriter writer, JsonArray value, JsonSerializerOptions options) { }

}

