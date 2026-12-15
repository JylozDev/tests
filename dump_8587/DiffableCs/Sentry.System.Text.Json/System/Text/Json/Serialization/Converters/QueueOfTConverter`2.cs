namespace System.Text.Json.Serialization.Converters;

internal sealed class QueueOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public QueueOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanPopulate() { }

}

