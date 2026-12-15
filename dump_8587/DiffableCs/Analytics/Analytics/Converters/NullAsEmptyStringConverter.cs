namespace Analytics.Converters;

public class NullAsEmptyStringConverter : JsonConverter<String>
{

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	public NullAsEmptyStringConverter() { }

	public virtual bool get_HandleNull() { }

	public virtual string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) { }

}

