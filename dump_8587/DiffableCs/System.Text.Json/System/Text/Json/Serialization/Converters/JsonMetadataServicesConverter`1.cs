namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonMetadataServicesConverter : JsonResumableConverter<T>
{
	[CompilerGenerated]
	private readonly JsonConverter<T> <Converter>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <HandleNull>k__BackingField; //Field offset: 0x0

	internal virtual bool CanHaveMetadata
	{
		internal get { } //Length: 42
	}

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 42
	}

	internal virtual bool ConstructorIsParameterized
	{
		internal get { } //Length: 42
	}

	internal JsonConverter<T> Converter
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal virtual Type ElementType
	{
		internal get { } //Length: 42
	}

	public virtual bool HandleNull
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal virtual Type KeyType
	{
		internal get { } //Length: 42
	}

	internal virtual JsonConverter NullableElementConverter
	{
		internal get { } //Length: 42
	}

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 42
	}

	public JsonMetadataServicesConverter`1(JsonConverter<T> converter) { }

	internal virtual void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	internal virtual bool get_CanHaveMetadata() { }

	internal virtual bool get_CanPopulate() { }

	internal virtual bool get_ConstructorIsParameterized() { }

	[CompilerGenerated]
	internal JsonConverter<T> get_Converter() { }

	internal virtual Type get_ElementType() { }

	[CompilerGenerated]
	public virtual bool get_HandleNull() { }

	internal virtual Type get_KeyType() { }

	internal virtual JsonConverter get_NullableElementConverter() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out T value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

}

