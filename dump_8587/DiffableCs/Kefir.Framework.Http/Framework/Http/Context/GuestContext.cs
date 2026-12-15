namespace Framework.Http.Context;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
[JsonSerializable(typeof(GuestResponse))]
[JsonSerializable(typeof(GuestError))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = True)]
[Nullable(0)]
[NullableContext(1)]
public class GuestContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Database> <>9__12_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__12_2; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, DatabaseMessage> <>9__13_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, DatabaseMessage> <>9__13_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__13_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], GuestResponse> <>9__23_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__23_2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__24_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__24_1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__24_2; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, Boolean> <>9__24_3; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, Boolean> <>9__24_4; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__24_5; //Field offset: 0x68

		private static <>c() { }

		public <>c() { }

		internal Database <Create_Database>b__12_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Database>b__12_2() { }

		internal GuestResponse <Create_GuestResponse>b__23_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_GuestResponse>b__23_2() { }

		internal DatabaseMessage <DatabasePropInit>b__13_0(object obj) { }

		internal void <DatabasePropInit>b__13_1(object obj, DatabaseMessage value) { }

		internal ICustomAttributeProvider <DatabasePropInit>b__13_2() { }

		internal string <GuestResponsePropInit>b__24_0(object obj) { }

		internal void <GuestResponsePropInit>b__24_1(object obj, string value) { }

		internal ICustomAttributeProvider <GuestResponsePropInit>b__24_2() { }

		internal bool <GuestResponsePropInit>b__24_3(object obj) { }

		internal void <GuestResponsePropInit>b__24_4(object obj, bool value) { }

		internal ICustomAttributeProvider <GuestResponsePropInit>b__24_5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal JsonPropertyInfo[] <Create_Database>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal JsonPropertyInfo[] <Create_GuestResponse>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal JsonPropertyInfo[] <Create_GuestError>b__0(JsonSerializerContext _) { }

	}

	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private const BindingFlags InstanceMemberBindingFlags = 52; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly GuestContext <Default>k__BackingField; //Field offset: 0x8
	private static readonly JsonEncodedText PropName_message; //Field offset: 0x10
	private static readonly JsonEncodedText PropName_auth_token; //Field offset: 0x20
	private static readonly JsonEncodedText PropName_new_user; //Field offset: 0x30
	[Nullable(2)]
	private JsonTypeInfo<Boolean> _Boolean; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<GuestError> _GuestError; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Database> _Database; //Field offset: 0x28
	[Nullable(2)]
	private JsonTypeInfo<DatabaseMessage> _DatabaseMessage; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<GuestResponse> _GuestResponse; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x48

	[Nullable(0)]
	public JsonTypeInfo<Boolean> Boolean
	{
		[NullableContext(0)]
		 get { } //Length: 201
	}

	[Nullable(0)]
	public JsonTypeInfo<Database> Database
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<DatabaseMessage> DatabaseMessage
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	public static GuestContext Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	[Nullable(2)]
	protected virtual JsonSerializerOptions GeneratedSerializerOptions
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[Nullable(0)]
	public JsonTypeInfo<GuestError> GuestError
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<GuestResponse> GuestResponse
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<String> String
	{
		[NullableContext(0)]
		 get { } //Length: 201
	}

	private static GuestContext() { }

	public GuestContext(JsonSerializerOptions options) { }

	public GuestContext() { }

	private JsonTypeInfo<Boolean> Create_Boolean(JsonSerializerOptions options) { }

	private JsonTypeInfo<Database> Create_Database(JsonSerializerOptions options) { }

	private JsonTypeInfo<DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<GuestError> Create_GuestError(JsonSerializerOptions options) { }

	private JsonTypeInfo<GuestResponse> Create_GuestResponse(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] DatabaseCtorParamInit() { }

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options) { }

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, Database value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	[NullableContext(0)]
	public JsonTypeInfo<Boolean> get_Boolean() { }

	[NullableContext(0)]
	public JsonTypeInfo<Database> get_Database() { }

	[NullableContext(0)]
	public JsonTypeInfo<DatabaseMessage> get_DatabaseMessage() { }

	[CompilerGenerated]
	public static GuestContext get_Default() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	[NullableContext(0)]
	public JsonTypeInfo<GuestError> get_GuestError() { }

	[NullableContext(0)]
	public JsonTypeInfo<GuestResponse> get_GuestResponse() { }

	[NullableContext(0)]
	public JsonTypeInfo<String> get_String() { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	private static JsonPropertyInfo[] GuestErrorPropInit(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] GuestResponseCtorParamInit() { }

	private static JsonPropertyInfo[] GuestResponsePropInit(JsonSerializerOptions options) { }

	private void GuestResponseSerializeHandler(Utf8JsonWriter writer, GuestResponse value) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}

