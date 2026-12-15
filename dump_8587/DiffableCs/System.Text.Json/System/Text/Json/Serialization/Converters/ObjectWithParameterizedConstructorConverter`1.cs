namespace System.Text.Json.Serialization.Converters;

internal abstract class ObjectWithParameterizedConstructorConverter : ObjectDefaultConverter<T>
{

	internal virtual bool ConstructorIsParameterized
	{
		internal get { } //Length: 3
	}

	protected ObjectWithParameterizedConstructorConverter`1() { }

	private void BeginRead(ref ReadStack state, JsonSerializerOptions options) { }

	protected abstract object CreateObject(ref ReadStackFrame frame) { }

	internal virtual bool get_ConstructorIsParameterized() { }

	private bool HandleConstructorArgumentWithContinuation(ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo) { }

	private static bool HandlePropertyWithContinuation(ref ReadStack state, ref Utf8JsonReader reader, JsonPropertyInfo jsonPropertyInfo) { }

	protected abstract void InitializeConstructorArgumentCaches(ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out T value) { }

	protected abstract bool ReadAndCacheConstructorArgument(ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo) { }

	private void ReadConstructorArguments(ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options) { }

	private bool ReadConstructorArgumentsWithContinuation(ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options) { }

	protected static bool TryLookupConstructorParameter(ReadOnlySpan<Byte> unescapedPropertyName, ref ReadStack state, JsonSerializerOptions options, out JsonPropertyInfo jsonPropertyInfo, out JsonParameterInfo jsonParameterInfo) { }

}

