namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfJsonBool : JsonValue
{
	private readonly bool _value; //Field offset: 0x20

	private JsonValueKind ValueKind
	{
		private get { } //Length: 10
	}

	internal JsonValueOfJsonBool(bool value, Nullable<JsonNodeOptions> options) { }

	private JsonValueKind get_ValueKind() { }

	public virtual T GetValue() { }

	virtual JsonValueKind GetValueKindCore() { }

	public virtual bool TryGetValue(out T value) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

