namespace System.Text.Json.Serialization.Converters;

internal sealed class DictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TCollection, TKey, TValue>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public DictionaryOfTKeyTValueConverter`3() { }

	protected virtual void Add(TKey key, in TValue value, JsonSerializerOptions options, ref ReadStack state) { }

	internal virtual bool get_CanPopulate() { }

	protected private virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

