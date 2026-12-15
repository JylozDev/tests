namespace System.Text.Json.Serialization.Converters;

internal sealed class ArrayConverter : IEnumerableDefaultConverter<TElement[], TElement>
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

	public ArrayConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	protected virtual void ConvertCollection(ref ReadStack state, JsonSerializerOptions options) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanHaveMetadata() { }

	internal virtual bool get_IsConvertibleCollection() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TElement[] array, JsonSerializerOptions options, ref WriteStack state) { }

}

