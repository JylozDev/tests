namespace System.Text.Json.Serialization.Converters;

internal sealed class UInt16Converter : JsonPrimitiveConverter<UInt16>
{

	public UInt16Converter() { }

	public virtual ushort Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual ushort ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual ushort ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, ushort value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, ushort value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, ushort value, JsonNumberHandling handling) { }

}

