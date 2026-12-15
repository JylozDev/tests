namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonTypeInfoResolverWithAddedModifiers : IJsonTypeInfoResolver
{
	private readonly IJsonTypeInfoResolver _source; //Field offset: 0x10
	private readonly Action<JsonTypeInfo>[] _modifiers; //Field offset: 0x18

	public JsonTypeInfoResolverWithAddedModifiers(IJsonTypeInfoResolver source, Action<JsonTypeInfo>[] modifiers) { }

	public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options) { }

	public JsonTypeInfoResolverWithAddedModifiers WithAddedModifier(Action<JsonTypeInfo> modifier) { }

}

