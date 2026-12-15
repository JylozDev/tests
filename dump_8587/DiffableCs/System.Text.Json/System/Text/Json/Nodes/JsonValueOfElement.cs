namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfElement : JsonValue<JsonElement>
{

	public JsonValueOfElement(JsonElement value, Nullable<JsonNodeOptions> options) { }

	public virtual TypeToConvert GetValue() { }

	virtual JsonValueKind GetValueKindCore() { }

	public virtual bool TryGetValue(out TypeToConvert value) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

