namespace System.Text.Json.Serialization.Converters;

internal sealed class CharConverter : JsonPrimitiveConverter<Char>
{
	private const int MaxEscapedCharacterLength = 6; //Field offset: 0x0

	public CharConverter() { }

	public virtual char Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual char ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, char value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, char value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

