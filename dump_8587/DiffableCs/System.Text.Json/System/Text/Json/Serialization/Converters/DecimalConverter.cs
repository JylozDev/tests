namespace System.Text.Json.Serialization.Converters;

internal sealed class DecimalConverter : JsonPrimitiveConverter<Decimal>
{

	public DecimalConverter() { }

	public virtual decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual decimal ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual decimal ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, decimal value, JsonNumberHandling handling) { }

}

