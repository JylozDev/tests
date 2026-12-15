namespace System.Text.Json.Serialization.Converters;

internal class StackOrQueueConverter : JsonCollectionConverter<TCollection, Object>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public StackOrQueueConverter`1() { }

	protected virtual void Add(in object value, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanPopulate() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

