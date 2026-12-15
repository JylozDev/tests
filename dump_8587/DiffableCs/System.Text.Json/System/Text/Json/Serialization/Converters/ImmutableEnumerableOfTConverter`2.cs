namespace System.Text.Json.Serialization.Converters;

internal class ImmutableEnumerableOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanHaveMetadata
	{
		internal get { } //Length: 3
	}

	internal virtual bool IsConvertibleCollection
	{
		internal get { } //Length: 3
	}

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public ImmutableEnumerableOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	protected virtual void ConvertCollection(ref ReadStack state, JsonSerializerOptions options) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanHaveMetadata() { }

	internal virtual bool get_IsConvertibleCollection() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

}

