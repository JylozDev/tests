namespace System.Text.Json.Serialization.Converters;

internal sealed class UriConverter : JsonPrimitiveConverter<Uri>
{

	public UriConverter() { }

	public virtual Uri Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual Uri ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	private static Uri ReadCore(ref Utf8JsonReader reader) { }

	public virtual void Write(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

