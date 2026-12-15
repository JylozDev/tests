namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Nullable(0)]
[NullableContext(1)]
internal static class JsonMetadataServices
{
	private static JsonConverter<Boolean> s_booleanConverter; //Field offset: 0x0
	private static JsonConverter<Byte[]> s_byteArrayConverter; //Field offset: 0x8
	private static JsonConverter<Byte> s_byteConverter; //Field offset: 0x10
	private static JsonConverter<Char> s_charConverter; //Field offset: 0x18
	private static JsonConverter<DateTime> s_dateTimeConverter; //Field offset: 0x20
	private static JsonConverter<DateTimeOffset> s_dateTimeOffsetConverter; //Field offset: 0x28
	private static JsonConverter<Decimal> s_decimalConverter; //Field offset: 0x30
	private static JsonConverter<Double> s_doubleConverter; //Field offset: 0x38
	private static JsonConverter<Guid> s_guidConverter; //Field offset: 0x40
	private static JsonConverter<Int16> s_int16Converter; //Field offset: 0x48
	private static JsonConverter<Int32> s_int32Converter; //Field offset: 0x50
	private static JsonConverter<Int64> s_int64Converter; //Field offset: 0x58
	private static JsonConverter<JsonArray> s_jsonArrayConverter; //Field offset: 0x60
	private static JsonConverter<JsonElement> s_jsonElementConverter; //Field offset: 0x68
	private static JsonConverter<JsonNode> s_jsonNodeConverter; //Field offset: 0x70
	private static JsonConverter<JsonObject> s_jsonObjectConverter; //Field offset: 0x78
	private static JsonConverter<JsonValue> s_jsonValueConverter; //Field offset: 0x80
	private static JsonConverter<JsonDocument> s_jsonDocumentConverter; //Field offset: 0x88
	private static JsonConverter<Memory`1<Byte>> s_memoryByteConverter; //Field offset: 0x90
	private static JsonConverter<ReadOnlyMemory`1<Byte>> s_readOnlyMemoryByteConverter; //Field offset: 0x98
	private static JsonConverter<Object> s_objectConverter; //Field offset: 0xA0
	private static JsonConverter<Single> s_singleConverter; //Field offset: 0xA8
	private static JsonConverter<SByte> s_sbyteConverter; //Field offset: 0xB0
	private static JsonConverter<String> s_stringConverter; //Field offset: 0xB8
	private static JsonConverter<TimeSpan> s_timeSpanConverter; //Field offset: 0xC0
	private static JsonConverter<UInt16> s_uint16Converter; //Field offset: 0xC8
	private static JsonConverter<UInt32> s_uint32Converter; //Field offset: 0xD0
	private static JsonConverter<UInt64> s_uint64Converter; //Field offset: 0xD8
	private static JsonConverter<Uri> s_uriConverter; //Field offset: 0xE0
	private static JsonConverter<Version> s_versionConverter; //Field offset: 0xE8

	public static JsonConverter<Boolean> BooleanConverter
	{
		 get { } //Length: 181
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Byte[]> ByteArrayConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<Byte> ByteConverter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<Char> CharConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<DateTime> DateTimeConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<DateTimeOffset> DateTimeOffsetConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<Decimal> DecimalConverter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<Double> DoubleConverter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<Guid> GuidConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<Int16> Int16Converter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<Int32> Int32Converter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<Int64> Int64Converter
	{
		 get { } //Length: 191
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<JsonArray> JsonArrayConverter
	{
		 get { } //Length: 187
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<JsonDocument> JsonDocumentConverter
	{
		 get { } //Length: 196
	}

	public static JsonConverter<JsonElement> JsonElementConverter
	{
		 get { } //Length: 187
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<JsonNode> JsonNodeConverter
	{
		 get { } //Length: 187
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<JsonObject> JsonObjectConverter
	{
		 get { } //Length: 187
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<JsonValue> JsonValueConverter
	{
		 get { } //Length: 193
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public static JsonConverter<Memory`1<Byte>> MemoryByteConverter
	{
		 get { } //Length: 196
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Object> ObjectConverter
	{
		 get { } //Length: 202
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public static JsonConverter<ReadOnlyMemory`1<Byte>> ReadOnlyMemoryByteConverter
	{
		 get { } //Length: 196
	}

	[CLSCompliant(False)]
	public static JsonConverter<SByte> SByteConverter
	{
		 get { } //Length: 200
	}

	public static JsonConverter<Single> SingleConverter
	{
		 get { } //Length: 200
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<String> StringConverter
	{
		 get { } //Length: 196
	}

	public static JsonConverter<TimeSpan> TimeSpanConverter
	{
		 get { } //Length: 196
	}

	[CLSCompliant(False)]
	public static JsonConverter<UInt16> UInt16Converter
	{
		 get { } //Length: 200
	}

	[CLSCompliant(False)]
	public static JsonConverter<UInt32> UInt32Converter
	{
		 get { } //Length: 200
	}

	[CLSCompliant(False)]
	public static JsonConverter<UInt64> UInt64Converter
	{
		 get { } //Length: 200
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Uri> UriConverter
	{
		 get { } //Length: 196
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Version> VersionConverter
	{
		 get { } //Length: 196
	}

	public static JsonTypeInfo<TElement[]> CreateArrayInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TElement[]> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateConcurrentQueueInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateConcurrentStackInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	private static JsonTypeInfo<T> CreateCore(JsonSerializerOptions options, JsonObjectInfoValues<T> objectInfo) { }

	private static JsonTypeInfo<T> CreateCore(JsonSerializerOptions options, JsonCollectionInfoValues<T> collectionInfo, JsonConverter<T> converter, object createObjectWithArgs = null, object addFunc = null) { }

	private static JsonTypeInfo<T> CreateCore(JsonConverter converter, JsonSerializerOptions options) { }

	public static JsonTypeInfo<TCollection> CreateDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIAsyncEnumerableInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateICollectionInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIEnumerableInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIEnumerableInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIListInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIListInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateImmutableDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Func<IEnumerable`1<KeyValuePair`2<TKey, TValue>>, TCollection> createRangeFunc) { }

	public static JsonTypeInfo<TCollection> CreateImmutableEnumerableInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Func<IEnumerable`1<TElement>, TCollection> createRangeFunc) { }

	public static JsonTypeInfo<TCollection> CreateIReadOnlyDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateISetInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateListInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<Memory`1<TElement>> CreateMemoryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<Memory`1<TElement>> collectionInfo) { }

	public static JsonTypeInfo<T> CreateObjectInfo(JsonSerializerOptions options, JsonObjectInfoValues<T> objectInfo) { }

	public static JsonPropertyInfo CreatePropertyInfo(JsonSerializerOptions options, JsonPropertyInfoValues<T> propertyInfo) { }

	private static JsonPropertyInfo<T> CreatePropertyInfoCore(JsonPropertyInfoValues<T> propertyInfoValues, JsonSerializerOptions options) { }

	public static JsonTypeInfo<TCollection> CreateQueueInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Action<TCollection, Object> addFunc) { }

	public static JsonTypeInfo<TCollection> CreateQueueInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<ReadOnlyMemory`1<TElement>> CreateReadOnlyMemoryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<ReadOnlyMemory`1<TElement>> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateStackInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Action<TCollection, Object> addFunc) { }

	public static JsonTypeInfo<TCollection> CreateStackInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	private static JsonTypeInfo<TCollection> CreateStackOrQueueInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Action<TCollection, Object> addFunc) { }

	public static JsonTypeInfo<T> CreateValueInfo(JsonSerializerOptions options, JsonConverter converter) { }

	private static void DeterminePropertyName(JsonPropertyInfo propertyInfo, string declaredPropertyName, string declaredJsonPropertyName) { }

	public static JsonConverter<Boolean> get_BooleanConverter() { }

	public static JsonConverter<Byte[]> get_ByteArrayConverter() { }

	public static JsonConverter<Byte> get_ByteConverter() { }

	public static JsonConverter<Char> get_CharConverter() { }

	public static JsonConverter<DateTime> get_DateTimeConverter() { }

	public static JsonConverter<DateTimeOffset> get_DateTimeOffsetConverter() { }

	public static JsonConverter<Decimal> get_DecimalConverter() { }

	public static JsonConverter<Double> get_DoubleConverter() { }

	public static JsonConverter<Guid> get_GuidConverter() { }

	public static JsonConverter<Int16> get_Int16Converter() { }

	public static JsonConverter<Int32> get_Int32Converter() { }

	public static JsonConverter<Int64> get_Int64Converter() { }

	public static JsonConverter<JsonArray> get_JsonArrayConverter() { }

	public static JsonConverter<JsonDocument> get_JsonDocumentConverter() { }

	public static JsonConverter<JsonElement> get_JsonElementConverter() { }

	public static JsonConverter<JsonNode> get_JsonNodeConverter() { }

	public static JsonConverter<JsonObject> get_JsonObjectConverter() { }

	public static JsonConverter<JsonValue> get_JsonValueConverter() { }

	public static JsonConverter<Memory`1<Byte>> get_MemoryByteConverter() { }

	public static JsonConverter<Object> get_ObjectConverter() { }

	public static JsonConverter<ReadOnlyMemory`1<Byte>> get_ReadOnlyMemoryByteConverter() { }

	public static JsonConverter<SByte> get_SByteConverter() { }

	public static JsonConverter<Single> get_SingleConverter() { }

	public static JsonConverter<String> get_StringConverter() { }

	public static JsonConverter<TimeSpan> get_TimeSpanConverter() { }

	public static JsonConverter<UInt16> get_UInt16Converter() { }

	public static JsonConverter<UInt32> get_UInt32Converter() { }

	public static JsonConverter<UInt64> get_UInt64Converter() { }

	public static JsonConverter<Uri> get_UriConverter() { }

	public static JsonConverter<Version> get_VersionConverter() { }

	private static JsonConverter<T> GetConverter(JsonObjectInfoValues<T> objectInfo) { }

	public static JsonConverter<T> GetEnumConverter(JsonSerializerOptions options) { }

	[NullableContext(0)]
	public static JsonConverter<Nullable`1<T>> GetNullableConverter(JsonSerializerOptions options) { }

	[NullableContext(0)]
	public static JsonConverter<Nullable`1<T>> GetNullableConverter(JsonTypeInfo<T> underlyingTypeInfo) { }

	internal static JsonConverter<T> GetTypedConverter(JsonConverter converter) { }

	public static JsonConverter<T> GetUnsupportedTypeConverter() { }

	private static void PopulateParameterInfoValues(JsonTypeInfo typeInfo, Func<JsonParameterInfoValues[]> paramFactory) { }

	internal static void PopulateProperties(JsonTypeInfo typeInfo, JsonPropertyInfoList propertyList, Func<JsonSerializerContext, JsonPropertyInfo[]> propInitFunc) { }

}

