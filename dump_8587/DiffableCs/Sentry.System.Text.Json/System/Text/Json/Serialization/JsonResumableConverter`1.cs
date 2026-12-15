namespace System.Text.Json.Serialization;

internal abstract class JsonResumableConverter : JsonConverter<T>
{

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	protected JsonResumableConverter`1() { }

	public virtual bool get_HandleNull() { }

	public virtual T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}

