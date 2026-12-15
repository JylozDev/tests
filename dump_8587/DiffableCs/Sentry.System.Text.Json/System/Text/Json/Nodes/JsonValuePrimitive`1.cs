namespace System.Text.Json.Nodes;

internal sealed class JsonValuePrimitive : JsonValue<TValue>
{
	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private readonly JsonConverter<TValue> _converter; //Field offset: 0x0

	private static JsonValuePrimitive`1() { }

	public JsonValuePrimitive`1(TValue value, JsonConverter<TValue> converter, Nullable<JsonNodeOptions> options = null) { }

	internal virtual JsonNode DeepCloneCore() { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

