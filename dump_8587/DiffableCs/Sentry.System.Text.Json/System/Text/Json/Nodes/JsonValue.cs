namespace System.Text.Json.Nodes;

[Nullable(0)]
[NullableContext(2)]
internal abstract class JsonValue : JsonNode
{
	internal const string CreateUnreferencedCodeMessage = "Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed."; //Field offset: 0x0
	internal const string CreateDynamicCodeMessage = "Creating JsonValue instances with non-primitive types requires generating code at runtime."; //Field offset: 0x0

	 JsonValue(Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(bool value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public static JsonValue Create(sbyte value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	public static JsonValue Create(Nullable<SByte> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(float value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Single> value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(string value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public static JsonValue Create(ushort value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	public static JsonValue Create(Nullable<UInt16> value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public static JsonValue Create(uint value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	public static JsonValue Create(Nullable<UInt32> value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public static JsonValue Create(ulong value, Nullable<JsonNodeOptions> options = null) { }

	[CLSCompliant(False)]
	public static JsonValue Create(Nullable<UInt64> value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(JsonElement value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<JsonElement> value, Nullable<JsonNodeOptions> options = null) { }

	[RequiresDynamicCode("Creating JsonValue instances with non-primitive types requires generating code at runtime.")]
	[RequiresUnreferencedCode("Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed. Use the overload that takes a JsonTypeInfo, or make sure all of the required types are preserved.")]
	public static JsonValue Create(T value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(T value, JsonTypeInfo<T> jsonTypeInfo, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Int64> value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Int32> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(long value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(DateTimeOffset value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(byte value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Byte> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(char value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Char> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(DateTime value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<DateTime> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(int value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Boolean> value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<DateTimeOffset> value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Decimal> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(double value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Double> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(Guid value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Guid> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(short value, Nullable<JsonNodeOptions> options = null) { }

	public static JsonValue Create(Nullable<Int16> value, Nullable<JsonNodeOptions> options = null) { }

	[NullableContext(1)]
	public static JsonValue Create(decimal value, Nullable<JsonNodeOptions> options = null) { }

	internal virtual void GetPath(List<String> path, JsonNode child) { }

	public abstract bool TryGetValue(out T value) { }

	private static void VerifyJsonElementIsNotArrayOrObject(ref JsonElement element) { }

}

