namespace System.Text.Json.Serialization.Converters;

internal class LargeObjectWithParameterizedConstructorConverter : ObjectWithParameterizedConstructorConverter<T>
{

	public LargeObjectWithParameterizedConstructorConverter`1() { }

	protected virtual object CreateObject(ref ReadStackFrame frame) { }

	protected virtual void InitializeConstructorArgumentCaches(ref ReadStack state, JsonSerializerOptions options) { }

	protected virtual bool ReadAndCacheConstructorArgument(ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo) { }

}

