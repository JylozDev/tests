namespace System.Text.Json.Serialization.Converters;

internal sealed class VersionConverter : JsonPrimitiveConverter<Version>
{

	public VersionConverter() { }

	public virtual Version Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual Version ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	private static Version ReadCore(ref Utf8JsonReader reader) { }

	public virtual void Write(Utf8JsonWriter writer, Version value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, Version value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

