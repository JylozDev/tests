namespace System.Text.Json.Serialization.Converters;

internal sealed class NullableConverter : JsonConverter<Nullable`1<T>>
{
	private readonly JsonConverter<T> _elementConverter; //Field offset: 0x0

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 42
	}

	internal virtual bool ConstructorIsParameterized
	{
		internal get { } //Length: 42
	}

	internal virtual Type ElementType
	{
		internal get { } //Length: 56
	}

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	internal virtual JsonConverter NullableElementConverter
	{
		internal get { } //Length: 5
	}

	public NullableConverter`1(JsonConverter<T> elementConverter) { }

	internal virtual bool get_CanPopulate() { }

	internal virtual bool get_ConstructorIsParameterized() { }

	internal virtual Type get_ElementType() { }

	public virtual bool get_HandleNull() { }

	internal virtual JsonConverter get_NullableElementConverter() { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out Nullable<T>& value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, Nullable<T> value, JsonSerializerOptions options, ref WriteStack state) { }

	public virtual Nullable<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual Nullable<T> ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling numberHandling, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, Nullable<T> value, JsonSerializerOptions options) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, Nullable<T> value, JsonNumberHandling handling) { }

}

