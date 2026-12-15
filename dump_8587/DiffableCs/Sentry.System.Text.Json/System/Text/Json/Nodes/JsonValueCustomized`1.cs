namespace System.Text.Json.Nodes;

internal sealed class JsonValueCustomized : JsonValue<TValue>
{
	private readonly JsonTypeInfo<TValue> _jsonTypeInfo; //Field offset: 0x0

	public JsonValueCustomized`1(TValue value, JsonTypeInfo<TValue> jsonTypeInfo, Nullable<JsonNodeOptions> options = null) { }

	internal virtual JsonNode DeepCloneCore() { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

