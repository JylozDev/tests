namespace System.Text.Json.Serialization.Converters;

internal sealed class UInt32Converter : JsonPrimitiveConverter<UInt32>
{

	public UInt32Converter() { }

	public virtual uint Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual uint ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual uint ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, uint value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, uint value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, uint value, JsonNumberHandling handling) { }

}

