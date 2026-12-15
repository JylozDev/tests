namespace System.Text.Json.Serialization.Converters;

internal sealed class TimeSpanConverter : JsonPrimitiveConverter<TimeSpan>
{
	private const int MinimumTimeSpanFormatLength = 8; //Field offset: 0x0
	private const int MaximumTimeSpanFormatLength = 26; //Field offset: 0x0
	private const int MaximumEscapedTimeSpanFormatLength = 156; //Field offset: 0x0

	public TimeSpanConverter() { }

	public virtual TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual TimeSpan ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	private static TimeSpan ReadCore(ref Utf8JsonReader reader) { }

	public virtual void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

