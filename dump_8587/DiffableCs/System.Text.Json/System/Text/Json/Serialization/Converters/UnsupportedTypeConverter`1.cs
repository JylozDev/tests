namespace System.Text.Json.Serialization.Converters;

internal sealed class UnsupportedTypeConverter : JsonConverter<T>
{
	private readonly string _errorMessage; //Field offset: 0x0

	public string ErrorMessage
	{
		 get { } //Length: 196
	}

	public UnsupportedTypeConverter`1(string errorMessage = null) { }

	public string get_ErrorMessage() { }

	public virtual T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}

