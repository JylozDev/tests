namespace System.Text.Json.Nodes;

[Nullable(0)]
[NullableContext(2)]
public abstract class JsonValue : JsonNode
{

	 JsonValue(Nullable<JsonNodeOptions> options) { }

	internal static JsonValue CreateFromElement(in JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public abstract bool TryGetValue(out T value) { }

}

