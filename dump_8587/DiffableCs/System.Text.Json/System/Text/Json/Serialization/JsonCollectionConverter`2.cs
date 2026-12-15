namespace System.Text.Json.Serialization;

internal abstract class JsonCollectionConverter : JsonResumableConverter<TCollection>
{

	internal virtual Type ElementType
	{
		internal get { } //Length: 56
	}

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	protected JsonCollectionConverter`2() { }

	protected abstract void Add(in TElement value, ref ReadStack state) { }

	protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options) { }

	protected override void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual Type get_ElementType() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

	virtual ConverterStrategy GetDefaultConverterStrategy() { }

	protected static JsonConverter<TElement> GetElementConverter(JsonTypeInfo elementTypeInfo) { }

	protected static JsonConverter<TElement> GetElementConverter(ref WriteStack state) { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out TCollection value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

	protected abstract bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

