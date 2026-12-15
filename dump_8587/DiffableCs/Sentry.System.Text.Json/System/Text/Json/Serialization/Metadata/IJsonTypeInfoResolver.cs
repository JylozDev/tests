namespace System.Text.Json.Serialization.Metadata;

[NullableContext(1)]
internal interface IJsonTypeInfoResolver
{

	public JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options) { }

}

