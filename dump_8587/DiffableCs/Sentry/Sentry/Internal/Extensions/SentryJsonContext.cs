namespace Sentry.Internal.Extensions;

[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.46610")]
[JsonSerializable(typeof(Sentry.Internal.GrowableArray`1<System.Int32>))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary`2<System.String, System.Boolean>))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary`2<System.String, System.Object>))]
[Nullable(0)]
[NullableContext(1)]
internal class SentryJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GrowableArray`1<Int32>> <>9__7_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Dictionary`2<String, Boolean>> <>9__12_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Dictionary`2<String, Object>> <>9__17_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Dictionary<String, Boolean> <Create_DictionaryStringBoolean>b__12_0() { }

		internal Dictionary<String, Object> <Create_DictionaryStringObject>b__17_0() { }

		[NullableContext(0)]
		internal GrowableArray<Int32> <Create_GrowableArrayInt32>b__7_0() { }

	}

	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SentryJsonContext <Default>k__BackingField; //Field offset: 0x8
	[Nullable(2)]
	private JsonTypeInfo<Boolean> _Boolean; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
	private JsonTypeInfo<GrowableArray`1<Int32>> _GrowableArrayInt32; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private JsonTypeInfo<Dictionary`2<String, Boolean>> _DictionaryStringBoolean; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	private JsonTypeInfo<Dictionary`2<String, Object>> _DictionaryStringObject; //Field offset: 0x30
	[Nullable(2)]
	private JsonTypeInfo<Int32> _Int32; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Object> _Object; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x50

	public JsonTypeInfo<Boolean> Boolean
	{
		 get { } //Length: 201
	}

	public static SentryJsonContext Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public JsonTypeInfo<Dictionary`2<String, Boolean>> DictionaryStringBoolean
	{
		 get { } //Length: 212
	}

	public JsonTypeInfo<Dictionary`2<String, Object>> DictionaryStringObject
	{
		 get { } //Length: 212
	}

	[Nullable(2)]
	protected virtual JsonSerializerOptions GeneratedSerializerOptions
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public JsonTypeInfo<GrowableArray`1<Int32>> GrowableArrayInt32
	{
		 get { } //Length: 212
	}

	public JsonTypeInfo<Int32> Int32
	{
		 get { } //Length: 201
	}

	public JsonTypeInfo<Object> Object
	{
		 get { } //Length: 201
	}

	public JsonTypeInfo<String> String
	{
		 get { } //Length: 201
	}

	private static SentryJsonContext() { }

	public SentryJsonContext(JsonSerializerOptions options) { }

	public SentryJsonContext() { }

	private JsonTypeInfo<Boolean> Create_Boolean(JsonSerializerOptions options) { }

	private JsonTypeInfo<Dictionary`2<String, Boolean>> Create_DictionaryStringBoolean(JsonSerializerOptions options) { }

	private JsonTypeInfo<Dictionary`2<String, Object>> Create_DictionaryStringObject(JsonSerializerOptions options) { }

	private JsonTypeInfo<GrowableArray`1<Int32>> Create_GrowableArrayInt32(JsonSerializerOptions options) { }

	private JsonTypeInfo<Int32> Create_Int32(JsonSerializerOptions options) { }

	private JsonTypeInfo<Object> Create_Object(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, Dictionary<String, Boolean> value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	public JsonTypeInfo<Boolean> get_Boolean() { }

	[CompilerGenerated]
	public static SentryJsonContext get_Default() { }

	public JsonTypeInfo<Dictionary`2<String, Boolean>> get_DictionaryStringBoolean() { }

	public JsonTypeInfo<Dictionary`2<String, Object>> get_DictionaryStringObject() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	public JsonTypeInfo<GrowableArray`1<Int32>> get_GrowableArrayInt32() { }

	public JsonTypeInfo<Int32> get_Int32() { }

	public JsonTypeInfo<Object> get_Object() { }

	public JsonTypeInfo<String> get_String() { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	[NullableContext(0)]
	private void GrowableArrayInt32SerializeHandler(Utf8JsonWriter writer, GrowableArray<Int32> value) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}

