namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
public abstract class JsonConverterFactory : JsonConverter
{

	public virtual Type Type
	{
		 get { } //Length: 3
	}

	protected JsonConverterFactory() { }

	[NullableContext(1)]
	public abstract JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

	public virtual Type get_Type() { }

	internal JsonConverter GetConverterInternal(Type typeToConvert, JsonSerializerOptions options) { }

	virtual ConverterStrategy GetDefaultConverterStrategy() { }

	internal virtual bool OnTryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out object value) { }

	internal virtual bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual object ReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual object ReadAsPropertyNameAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual object ReadAsPropertyNameCoreAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual object ReadNumberWithCustomHandlingAsObject(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	internal virtual bool TryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out object value) { }

	internal virtual bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling) { }

}

