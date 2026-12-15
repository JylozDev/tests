namespace System.Text.Json.Serialization.Converters;

internal sealed class TimeSpanConverter : JsonPrimitiveConverter<TimeSpan>
{

	public TimeSpanConverter() { }

	public virtual TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual TimeSpan ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	private static TimeSpan ReadCore(ref Utf8JsonReader reader) { }

	public virtual void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

