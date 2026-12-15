namespace System.Text.Json.Serialization;

internal abstract class JsonSerializerContext : IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
{
	private JsonSerializerOptions _options; //Field offset: 0x10

	[Nullable(2)]
	protected abstract JsonSerializerOptions GeneratedSerializerOptions
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	[Nullable(1)]
	public JsonSerializerOptions Options
	{
		[NullableContext(1)]
		 get { } //Length: 139
	}

	[NullableContext(2)]
	protected JsonSerializerContext(JsonSerializerOptions options) { }

	internal void AssociateWithOptions(JsonSerializerOptions options) { }

	[NullableContext(2)]
	protected abstract JsonSerializerOptions get_GeneratedSerializerOptions() { }

	[NullableContext(1)]
	public JsonSerializerOptions get_Options() { }

	[NullableContext(1)]
	public abstract JsonTypeInfo GetTypeInfo(Type type) { }

	private override bool System.Text.Json.Serialization.Metadata.IBuiltInJsonTypeInfoResolver.IsCompatibleWithOptions(JsonSerializerOptions options) { }

	private override JsonTypeInfo System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

}

