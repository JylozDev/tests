namespace System.Text.Json.Serialization.Converters;

internal sealed class ListOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public ListOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanPopulate() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

