namespace Analytics.Converters;

public class ShortestFloatConverter : JsonConverter<Single>
{

	public ShortestFloatConverter() { }

	public virtual float Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options) { }

}

