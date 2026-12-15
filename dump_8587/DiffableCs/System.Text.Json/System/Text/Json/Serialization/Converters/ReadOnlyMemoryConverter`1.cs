namespace System.Text.Json.Serialization.Converters;

internal sealed class ReadOnlyMemoryConverter : JsonCollectionConverter<ReadOnlyMemory`1<T>, T>
{

	protected virtual void Add(in T value, ref ReadStack state) { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, ReadOnlyMemory<T> value, JsonSerializerOptions options, ref WriteStack state) { }

	internal static bool OnWriteResume(Utf8JsonWriter writer, ReadOnlySpan<T> value, JsonSerializerOptions options, ref WriteStack state) { }

}

