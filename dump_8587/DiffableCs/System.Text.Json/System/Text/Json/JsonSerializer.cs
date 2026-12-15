namespace System.Text.Json;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class JsonSerializer
{
	[CompilerGenerated]
	private static readonly bool <IsReflectionEnabledByDefault>k__BackingField; //Field offset: 0x0
	private static readonly Byte[] s_idPropertyName; //Field offset: 0x8
	private static readonly Byte[] s_refPropertyName; //Field offset: 0x10
	private static readonly Byte[] s_typePropertyName; //Field offset: 0x18
	private static readonly Byte[] s_valuesPropertyName; //Field offset: 0x20
	internal static readonly JsonEncodedText s_metadataId; //Field offset: 0x28
	internal static readonly JsonEncodedText s_metadataRef; //Field offset: 0x38
	internal static readonly JsonEncodedText s_metadataType; //Field offset: 0x48
	internal static readonly JsonEncodedText s_metadataValues; //Field offset: 0x58

	[FeatureSwitchDefinition("System.Text.Json.JsonSerializer.IsReflectionEnabledByDefault")]
	public static bool IsReflectionEnabledByDefault
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static JsonSerializer() { }

	[CompilerGenerated]
	internal static string <TryHandleReferenceFromJsonNode>g__ReadAsStringMetadataValue|76_0(JsonNode jsonNode) { }

	[CompilerGenerated]
	internal static void <UnboxOnRead>g__ThrowUnableToCastValue|60_0(object value) { }

	internal static void CreateExtensionDataProperty(object obj, JsonPropertyInfo jsonPropertyInfo, JsonSerializerOptions options) { }

	[NullableContext(2)]
	public static TValue Deserialize(ReadOnlySpan<Byte> utf8Json, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(ReadOnlySpan<Byte> utf8Json, JsonSerializerOptions options = null) { }

	[Extension]
	[NullableContext(2)]
	public static TValue Deserialize(JsonElement element, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[CompilerGenerated]
	public static bool get_IsReflectionEnabledByDefault() { }

	internal static MetadataPropertyName GetMetadataPropertyName(ReadOnlySpan<Byte> propertyName, PolymorphicTypeResolver resolver) { }

	internal static ReadOnlySpan<Byte> GetPropertyName(ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options, out bool isAlreadyReadMetadataProperty) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonTypeInfo GetTypeInfo(JsonSerializerOptions options, Type inputType) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonTypeInfo<T> GetTypeInfo(JsonSerializerOptions options) { }

	internal static bool IsMetadataPropertyName(ReadOnlySpan<Byte> propertyName, PolymorphicTypeResolver resolver) { }

	internal static bool IsValidCreationHandlingValue(JsonObjectCreationHandling handling) { }

	internal static bool IsValidNumberHandlingValue(JsonNumberHandling handling) { }

	internal static bool IsValidUnmappedMemberHandlingValue(JsonUnmappedMemberHandling handling) { }

	internal static JsonPropertyInfo LookupProperty(object obj, ReadOnlySpan<Byte> unescapedPropertyName, ref ReadStack state, JsonSerializerOptions options, out bool useExtensionProperty, bool createExtensionProperty = true) { }

	private static TValue ReadFromSpan(ReadOnlySpan<Byte> utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, Nullable<Int32> actualByteCount = null) { }

	internal static T ResolveReferenceId(ref ReadStack state) { }

	public static void Serialize(Utf8JsonWriter writer, object value, JsonTypeInfo jsonTypeInfo) { }

	public static void Serialize(Utf8JsonWriter writer, TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static Byte[] SerializeToUtf8Bytes(TValue value, JsonSerializerOptions options = null) { }

	public static Byte[] SerializeToUtf8Bytes(TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	public static Byte[] SerializeToUtf8Bytes(object value, JsonTypeInfo jsonTypeInfo) { }

	internal static bool TryGetReferenceForValue(object currentValue, ref WriteStack state, Utf8JsonWriter writer) { }

	internal static bool TryHandleReferenceFromJsonElement(ref Utf8JsonReader reader, ref ReadStack state, JsonElement element, out object referenceValue) { }

	internal static bool TryHandleReferenceFromJsonNode(ref Utf8JsonReader reader, ref ReadStack state, JsonNode jsonNode, out object referenceValue) { }

	internal static bool TryReadMetadata(JsonConverter converter, JsonTypeInfo jsonTypeInfo, ref Utf8JsonReader reader, ref ReadStack state) { }

	internal static T UnboxOnRead(object value) { }

	internal static T UnboxOnWrite(object value) { }

	internal static void ValidateMetadataForArrayConverter(JsonConverter converter, ref Utf8JsonReader reader, ref ReadStack state) { }

	internal static void ValidateMetadataForObjectConverter(ref ReadStack state) { }

	private static Byte[] WriteBytes(in TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static Byte[] WriteBytesAsObject(object value, JsonTypeInfo jsonTypeInfo) { }

	internal static MetadataPropertyName WriteMetadataForCollection(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer) { }

	internal static MetadataPropertyName WriteMetadataForObject(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer) { }

}

