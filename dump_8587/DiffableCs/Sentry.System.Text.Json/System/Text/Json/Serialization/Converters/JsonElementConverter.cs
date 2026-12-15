namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonElementConverter : JsonConverter<JsonElement>
{

	public JsonElementConverter() { }

	public virtual JsonElement Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonElement value, JsonSerializerOptions options) { }

}

