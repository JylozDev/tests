namespace System.Text.Json.Serialization;

internal abstract class JsonDictionaryConverter : JsonDictionaryConverter<TDictionary>
{
	protected JsonConverter<TKey> _keyConverter; //Field offset: 0x0
	protected JsonConverter<TValue> _valueConverter; //Field offset: 0x0

	internal virtual Type ElementType
	{
		internal get { } //Length: 56
	}

	internal virtual Type KeyType
	{
		internal get { } //Length: 57
	}

	protected JsonDictionaryConverter`3() { }

	[CompilerGenerated]
	internal static TKey <OnTryRead>g__ReadDictionaryKey|10_0(JsonConverter<TKey> keyConverter, ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	protected abstract void Add(TKey key, in TValue value, JsonSerializerOptions options, ref ReadStack state) { }

	protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options) { }

	protected override void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state) { }

	internal virtual Type get_ElementType() { }

	internal virtual Type get_KeyType() { }

	protected static JsonConverter<T> GetConverter(JsonTypeInfo typeInfo) { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out TDictionary value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state) { }

}

