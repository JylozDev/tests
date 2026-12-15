namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonObjectConverter : JsonConverter<JsonObject>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal object <ConfigureJsonTypeInfo>b__0() { }

	}


	public JsonObjectConverter() { }

	internal virtual void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	public virtual JsonObject Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual void ReadElementAndSetProperty(object obj, string propertyName, ref Utf8JsonReader reader, JsonSerializerOptions options, ref ReadStack state) { }

	public static JsonObject ReadObject(ref Utf8JsonReader reader, Nullable<JsonNodeOptions> options) { }

	public virtual void Write(Utf8JsonWriter writer, JsonObject value, JsonSerializerOptions options) { }

}

