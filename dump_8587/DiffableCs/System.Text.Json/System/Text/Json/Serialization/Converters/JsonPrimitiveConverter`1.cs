namespace System.Text.Json.Serialization.Converters;

internal abstract class JsonPrimitiveConverter : JsonConverter<T>
{

	protected JsonPrimitiveConverter`1() { }

	public virtual T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}

