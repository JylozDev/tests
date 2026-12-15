namespace Framework.Http.Context;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
[JsonSerializable(typeof(OpsTokenResponse))]
[JsonSerializable(typeof(OpsTokenError))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = True)]
[Nullable(0)]
[NullableContext(1)]
public class OpsTokenContext : JsonSerializerContext, IJsonTypeInfoResolver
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
		public static Func<Object[], Token> <>9__19_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__19_2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, TokenMessage> <>9__20_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, TokenMessage> <>9__20_1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__20_2; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], OpsTokenResponse> <>9__30_0; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__30_2; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__31_0; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__31_1; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__31_2; //Field offset: 0x78

		private static <>c() { }

		public <>c() { }

		internal Database <Create_Database>b__8_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Database>b__8_2() { }

		internal OpsTokenResponse <Create_OpsTokenResponse>b__30_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_OpsTokenResponse>b__30_2() { }

		internal Token <Create_Token>b__19_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Token>b__19_2() { }

		internal DatabaseMessage <DatabasePropInit>b__9_0(object obj) { }

		internal void <DatabasePropInit>b__9_1(object obj, DatabaseMessage value) { }

		internal ICustomAttributeProvider <DatabasePropInit>b__9_2() { }

		internal string <OpsTokenResponsePropInit>b__31_0(object obj) { }

		internal void <OpsTokenResponsePropInit>b__31_1(object obj, string value) { }

		internal ICustomAttributeProvider <OpsTokenResponsePropInit>b__31_2() { }

		internal TokenMessage <TokenPropInit>b__20_0(object obj) { }

		internal void <TokenPropInit>b__20_1(object obj, TokenMessage value) { }

		internal ICustomAttributeProvider <TokenPropInit>b__20_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal JsonPropertyInfo[] <Create_Token>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal JsonPropertyInfo[] <Create_OpsTokenError>b__0(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal JsonPropertyInfo[] <Create_OpsTokenResponse>b__1(JsonSerializerContext _) { }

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
	private static readonly OpsTokenContext <Default>k__BackingField; //Field offset: 0x8
	private static readonly JsonEncodedText PropName_message; //Field offset: 0x10
	private static readonly JsonEncodedText PropName_token; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<OpsTokenError> _OpsTokenError; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Database> _Database; //Field offset: 0x20
	[Nullable(2)]
	private JsonTypeInfo<DatabaseMessage> _DatabaseMessage; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Token> _Token; //Field offset: 0x30
	[Nullable(2)]
	private JsonTypeInfo<TokenMessage> _TokenMessage; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<OpsTokenResponse> _OpsTokenResponse; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x50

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

	public static OpsTokenContext Default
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
	public JsonTypeInfo<OpsTokenError> OpsTokenError
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<OpsTokenResponse> OpsTokenResponse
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

	[Nullable(0)]
	public JsonTypeInfo<Token> Token
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<TokenMessage> TokenMessage
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	private static OpsTokenContext() { }

	public OpsTokenContext(JsonSerializerOptions options) { }

	public OpsTokenContext() { }

	private JsonTypeInfo<Database> Create_Database(JsonSerializerOptions options) { }

	private JsonTypeInfo<DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<OpsTokenError> Create_OpsTokenError(JsonSerializerOptions options) { }

	private JsonTypeInfo<OpsTokenResponse> Create_OpsTokenResponse(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private JsonTypeInfo<Token> Create_Token(JsonSerializerOptions options) { }

	private JsonTypeInfo<TokenMessage> Create_TokenMessage(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] DatabaseCtorParamInit() { }

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options) { }

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, Database value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	[NullableContext(0)]
	public JsonTypeInfo<Database> get_Database() { }

	[NullableContext(0)]
	public JsonTypeInfo<DatabaseMessage> get_DatabaseMessage() { }

	[CompilerGenerated]
	public static OpsTokenContext get_Default() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	[NullableContext(0)]
	public JsonTypeInfo<OpsTokenError> get_OpsTokenError() { }

	[NullableContext(0)]
	public JsonTypeInfo<OpsTokenResponse> get_OpsTokenResponse() { }

	[NullableContext(0)]
	public JsonTypeInfo<String> get_String() { }

	[NullableContext(0)]
	public JsonTypeInfo<Token> get_Token() { }

	[NullableContext(0)]
	public JsonTypeInfo<TokenMessage> get_TokenMessage() { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	private static JsonPropertyInfo[] OpsTokenErrorPropInit(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] OpsTokenResponseCtorParamInit() { }

	private static JsonPropertyInfo[] OpsTokenResponsePropInit(JsonSerializerOptions options) { }

	private void OpsTokenResponseSerializeHandler(Utf8JsonWriter writer, OpsTokenResponse value) { }

	private static JsonParameterInfoValues[] TokenCtorParamInit() { }

	private static JsonPropertyInfo[] TokenPropInit(JsonSerializerOptions options) { }

	private void TokenSerializeHandler(Utf8JsonWriter writer, Token value) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}

