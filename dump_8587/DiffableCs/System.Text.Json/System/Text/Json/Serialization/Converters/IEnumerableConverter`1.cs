namespace System.Text.Json.Serialization.Converters;

internal sealed class IEnumerableConverter : JsonCollectionConverter<TCollection, Object>
{
	private readonly bool _isDeserializable; //Field offset: 0x0

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public IEnumerableConverter`1() { }

	protected virtual void Add(in object value, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

