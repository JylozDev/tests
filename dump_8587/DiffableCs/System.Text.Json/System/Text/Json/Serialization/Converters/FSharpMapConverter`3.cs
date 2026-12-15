namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpMapConverter : DictionaryDefaultConverter<TMap, TKey, TValue>
{
	private readonly Func<IEnumerable`1<Tuple`2<TKey, TValue>>, TMap> _mapConstructor; //Field offset: 0x0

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

	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpMapConverter`3() { }

	protected virtual void Add(TKey key, in TValue value, JsonSerializerOptions options, ref ReadStack state) { }

	protected virtual void ConvertCollection(ref ReadStack state, JsonSerializerOptions options) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state) { }

	internal virtual bool get_CanHaveMetadata() { }

	internal virtual bool get_IsConvertibleCollection() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

}

