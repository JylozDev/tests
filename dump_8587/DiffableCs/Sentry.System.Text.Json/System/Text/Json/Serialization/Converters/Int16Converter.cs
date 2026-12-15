namespace System.Text.Json.Serialization.Converters;

internal sealed class Int16Converter : JsonPrimitiveConverter<Int16>
{

	public Int16Converter() { }

	public virtual short Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual short ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual short ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, short value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, short value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, short value, JsonNumberHandling handling) { }

}

