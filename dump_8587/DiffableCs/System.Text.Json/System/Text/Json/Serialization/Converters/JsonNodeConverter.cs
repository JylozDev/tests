namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonNodeConverter : JsonConverter<JsonNode>
{
	[CompilerGenerated]
	private static readonly JsonNodeConverter <Instance>k__BackingField; //Field offset: 0x0

	internal static JsonNodeConverter Instance
	{
		[CompilerGenerated]
		internal get { } //Length: 78
	}

	private static JsonNodeConverter() { }

	public JsonNodeConverter() { }

	public static JsonNode Create(JsonElement element, Nullable<JsonNodeOptions> options) { }

	[CompilerGenerated]
	internal static JsonNodeConverter get_Instance() { }

	public virtual JsonNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal static JsonNode ReadAsJsonElement(ref Utf8JsonReader reader, JsonNodeOptions options) { }

	internal static JsonNode ReadAsJsonNode(ref Utf8JsonReader reader, JsonNodeOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonNode value, JsonSerializerOptions options) { }

}

