namespace System.Text.Json.Serialization.Converters;

internal sealed class MemoryConverter : JsonCollectionConverter<Memory`1<T>, T>
{

	internal virtual bool CanHaveMetadata
	{
		internal get { } //Length: 3
	}

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	internal virtual bool IsConvertibleCollection
	{
		internal get { } //Length: 3
	}

	public MemoryConverter`1() { }

	protected virtual void Add(in T value, ref ReadStack state) { }

	protected virtual void ConvertCollection(ref ReadStack state, JsonSerializerOptions options) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanHaveMetadata() { }

	public virtual bool get_HandleNull() { }

	internal virtual bool get_IsConvertibleCollection() { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out Memory<T>& value) { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, Memory<T> value, JsonSerializerOptions options, ref WriteStack state) { }

}

