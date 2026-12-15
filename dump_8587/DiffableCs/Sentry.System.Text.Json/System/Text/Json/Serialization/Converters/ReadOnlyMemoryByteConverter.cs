namespace System.Text.Json.Serialization.Converters;

internal sealed class ReadOnlyMemoryByteConverter : JsonConverter<ReadOnlyMemory`1<Byte>>
{

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	public ReadOnlyMemoryByteConverter() { }

	public virtual bool get_HandleNull() { }

	public virtual ReadOnlyMemory<Byte> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, ReadOnlyMemory<Byte> value, JsonSerializerOptions options) { }

}

