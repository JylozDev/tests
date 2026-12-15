namespace Framework.Http.Context;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
[JsonSerializable(typeof(LinkResponse))]
[JsonSerializable(typeof(GetLinkError))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = True)]
[Nullable(0)]
[NullableContext(1)]
public class GetLinkContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Database> <>9__8_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__8_2; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, DatabaseMessage> <>9__9_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, DatabaseMessage> <>9__9_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__9_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], LinkResponse> <>9__19_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__19_2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__20_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__20_1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__20_2; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal Database <Create_Database>b__8_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Database>b__8_2() { }

		internal LinkResponse <Create_LinkResponse>b__19_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_LinkResponse>b__19_2() { }

		internal DatabaseMessage <DatabasePropInit>b__9_0(object obj) { }

		internal void <DatabasePropInit>b__9_1(object obj, DatabaseMessage value) { }

		internal ICustomAttributeProvider <DatabasePropInit>b__9_2() { }

		internal string <LinkResponsePropInit>b__20_0(object obj) { }

		internal void <LinkResponsePropInit>b__20_1(object obj, string value) { }

		internal ICustomAttributeProvider <LinkResponsePropInit>b__20_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal JsonPropertyInfo[] <Create_LinkResponse>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal JsonPropertyInfo[] <Create_GetLinkError>b__0(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal JsonPropertyInfo[] <Create_Database>b__1(JsonSerializerContext _) { }

	}

	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private const BindingFlags InstanceMemberBindingFlags = 52; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly GetLinkContext <Default>k__BackingField; //Field offset: 0x8
	private static readonly JsonEncodedText PropName_message; //Field offset: 0x10
	private static readonly JsonEncodedText PropName_kefir_id; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<GetLinkError> _GetLinkError; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Database> _Database; //Field offset: 0x20
	[Nullable(2)]
	private JsonTypeInfo<DatabaseMessage> _DatabaseMessage; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<LinkResponse> _LinkResponse; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x40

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

	public static GetLinkContext Default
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
	public JsonTypeInfo<GetLinkError> GetLinkError
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<LinkResponse> LinkResponse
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

	private static GetLinkContext() { }

	public GetLinkContext(JsonSerializerOptions options) { }

	public GetLinkContext() { }

	private JsonTypeInfo<Database> Create_Database(JsonSerializerOptions options) { }

	private JsonTypeInfo<DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<GetLinkError> Create_GetLinkError(JsonSerializerOptions options) { }

	private JsonTypeInfo<LinkResponse> Create_LinkResponse(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] DatabaseCtorParamInit() { }

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options) { }

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, Database value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	[NullableContext(0)]
	public JsonTypeInfo<Database> get_Database() { }

	[NullableContext(0)]
	public JsonTypeInfo<DatabaseMessage> get_DatabaseMessage() { }

	[CompilerGenerated]
	public static GetLinkContext get_Default() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	[NullableContext(0)]
	public JsonTypeInfo<GetLinkError> get_GetLinkError() { }

	[NullableContext(0)]
	public JsonTypeInfo<LinkResponse> get_LinkResponse() { }

	[NullableContext(0)]
	public JsonTypeInfo<String> get_String() { }

	private static JsonPropertyInfo[] GetLinkErrorPropInit(JsonSerializerOptions options) { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] LinkResponseCtorParamInit() { }

	private static JsonPropertyInfo[] LinkResponsePropInit(JsonSerializerOptions options) { }

	private void LinkResponseSerializeHandler(Utf8JsonWriter writer, LinkResponse value) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}

