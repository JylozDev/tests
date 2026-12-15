namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfJsonNumber : JsonValue
{
	private readonly Byte[] _value; //Field offset: 0x20

	internal JsonValueOfJsonNumber(Byte[] number, Nullable<JsonNodeOptions> options) { }

	public virtual T GetValue() { }

	virtual JsonValueKind GetValueKindCore() { }

	public virtual bool TryGetValue(out T value) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

