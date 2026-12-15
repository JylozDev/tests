namespace System.Text.Json.Serialization.Converters;

internal sealed class IReadOnlyDictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TDictionary, TKey, TValue>
{
	private readonly bool _isDeserializable; //Field offset: 0x0

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public IReadOnlyDictionaryOfTKeyTValueConverter`3() { }

	protected virtual void Add(TKey key, in TValue value, JsonSerializerOptions options, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state) { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

}

