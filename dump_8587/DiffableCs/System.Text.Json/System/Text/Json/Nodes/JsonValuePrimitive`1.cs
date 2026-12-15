namespace System.Text.Json.Nodes;

internal sealed class JsonValuePrimitive : JsonValue<TValue>
{
	private readonly JsonConverter<TValue> _converter; //Field offset: 0x0
	private readonly JsonValueKind _valueKind; //Field offset: 0x0

	virtual JsonValueKind GetValueKindCore() { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

