namespace System.Text.Json.Serialization.Converters;

internal sealed class IEnumerableOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{
	private readonly bool _isDeserializable; //Field offset: 0x0

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public IEnumerableOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

}

