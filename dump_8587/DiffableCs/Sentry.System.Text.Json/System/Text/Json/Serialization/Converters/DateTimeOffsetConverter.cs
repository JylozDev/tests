namespace System.Text.Json.Serialization.Converters;

internal sealed class DateTimeOffsetConverter : JsonPrimitiveConverter<DateTimeOffset>
{

	public DateTimeOffsetConverter() { }

	public virtual DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual DateTimeOffset ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

