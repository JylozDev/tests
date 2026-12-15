namespace System.Text.Json.Serialization.Converters;

internal sealed class DateTimeConverter : JsonPrimitiveConverter<DateTime>
{

	public DateTimeConverter() { }

	public virtual DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual DateTime ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

