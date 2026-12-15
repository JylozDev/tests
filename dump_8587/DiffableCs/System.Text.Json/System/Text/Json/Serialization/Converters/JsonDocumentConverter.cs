namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonDocumentConverter : JsonConverter<JsonDocument>
{

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	public JsonDocumentConverter() { }

	public virtual bool get_HandleNull() { }

	public virtual JsonDocument Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonDocument value, JsonSerializerOptions options) { }

}

