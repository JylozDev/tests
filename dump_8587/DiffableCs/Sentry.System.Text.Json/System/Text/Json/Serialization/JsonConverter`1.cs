namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonConverter : JsonConverter
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x0
	private JsonConverter<T> _fallbackConverterForPropertyNameSerialization; //Field offset: 0x0

	[Nullable(2)]
	internal virtual Type ElementType
	{
		internal get { } //Length: 3
	}

	public override bool HandleNull
	{
		 get { } //Length: 25
	}

	[Nullable(2)]
	internal virtual Type KeyType
	{
		internal get { } //Length: 3
	}

	public virtual Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected private JsonConverter`1() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	internal virtual JsonTypeInfo CreateJsonTypeInfo(JsonSerializerOptions options) { }

	internal virtual Type get_ElementType() { }

	public override bool get_HandleNull() { }

	internal virtual Type get_KeyType() { }

	[CompilerGenerated]
	public virtual Type get_Type() { }

	virtual ConverterStrategy GetDefaultConverterStrategy() { }

	private JsonConverter<T> GetFallbackConverterForPropertyNameSerialization(JsonSerializerOptions options) { }

	private static bool IsNull(T value) { }

	internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out T value) { }

	internal virtual bool OnTryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out object value) { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	public abstract T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual object ReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual object ReadAsPropertyNameAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal override T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual object ReadAsPropertyNameCoreAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal T ReadCore(ref Utf8JsonReader reader, JsonSerializerOptions options, ref ReadStack state) { }

	internal override T ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	internal virtual object ReadNumberWithCustomHandlingAsObject(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options) { }

	internal bool TryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out T value, out bool isPopulatedValue) { }

	internal virtual bool TryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out object value) { }

	internal bool TryWrite(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal bool TryWriteDataExtensionProperty(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal void VerifyRead(JsonTokenType tokenType, int depth, long bytesConsumed, bool isValueConverter, ref Utf8JsonReader reader) { }

	internal void VerifyWrite(int originalDepth, Utf8JsonWriter writer) { }

	public abstract void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal virtual void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal bool WriteCore(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling) { }

	internal virtual void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling) { }

}

