namespace Framework.Http.Context;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
[JsonSerializable(typeof(Credentials))]
[JsonSerializable(typeof(LinkError))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = True)]
[Nullable(0)]
[NullableContext(1)]
public class LinkContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Authorization> <>9__8_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__8_2; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, AuthorizationMessage> <>9__9_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, AuthorizationMessage> <>9__9_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__9_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Database> <>9__19_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__19_2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, DatabaseMessage> <>9__20_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, DatabaseMessage> <>9__20_1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__20_2; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Credentials> <>9__30_0; //Field offset: 0x58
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

		internal AuthorizationMessage <AuthorizationPropInit>b__9_0(object obj) { }

		internal void <AuthorizationPropInit>b__9_1(object obj, AuthorizationMessage value) { }

		internal ICustomAttributeProvider <AuthorizationPropInit>b__9_2() { }

		internal Authorization <Create_Authorization>b__8_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Authorization>b__8_2() { }

		internal Credentials <Create_Credentials>b__30_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Credentials>b__30_2() { }

		internal Database <Create_Database>b__19_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Database>b__19_2() { }

		internal string <CredentialsPropInit>b__31_0(object obj) { }

		internal void <CredentialsPropInit>b__31_1(object obj, string value) { }

		internal ICustomAttributeProvider <CredentialsPropInit>b__31_2() { }

		internal DatabaseMessage <DatabasePropInit>b__20_0(object obj) { }

		internal void <DatabasePropInit>b__20_1(object obj, DatabaseMessage value) { }

		internal ICustomAttributeProvider <DatabasePropInit>b__20_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal JsonPropertyInfo[] <Create_Database>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal JsonPropertyInfo[] <Create_LinkError>b__0(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal JsonPropertyInfo[] <Create_Credentials>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal JsonPropertyInfo[] <Create_Authorization>b__1(JsonSerializerContext _) { }

	}

	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private const BindingFlags InstanceMemberBindingFlags = 52; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly LinkContext <Default>k__BackingField; //Field offset: 0x8
	private static readonly JsonEncodedText PropName_message; //Field offset: 0x10
	private static readonly JsonEncodedText PropName_jwt; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<LinkError> _LinkError; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Authorization> _Authorization; //Field offset: 0x20
	[Nullable(2)]
	private JsonTypeInfo<AuthorizationMessage> _AuthorizationMessage; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Database> _Database; //Field offset: 0x30
	[Nullable(2)]
	private JsonTypeInfo<DatabaseMessage> _DatabaseMessage; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Credentials> _Credentials; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x50

	[Nullable(0)]
	public JsonTypeInfo<Authorization> Authorization
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<AuthorizationMessage> AuthorizationMessage
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<Credentials> Credentials
	{
		[NullableContext(0)]
		 get { } //Length: 212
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

	public static LinkContext Default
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
	public JsonTypeInfo<LinkError> LinkError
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

	private static LinkContext() { }

	public LinkContext(JsonSerializerOptions options) { }

	public LinkContext() { }

	private static JsonParameterInfoValues[] AuthorizationCtorParamInit() { }

	private static JsonPropertyInfo[] AuthorizationPropInit(JsonSerializerOptions options) { }

	private void AuthorizationSerializeHandler(Utf8JsonWriter writer, Authorization value) { }

	private JsonTypeInfo<Authorization> Create_Authorization(JsonSerializerOptions options) { }

	private JsonTypeInfo<AuthorizationMessage> Create_AuthorizationMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<Credentials> Create_Credentials(JsonSerializerOptions options) { }

	private JsonTypeInfo<Database> Create_Database(JsonSerializerOptions options) { }

	private JsonTypeInfo<DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<LinkError> Create_LinkError(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] CredentialsCtorParamInit() { }

	private static JsonPropertyInfo[] CredentialsPropInit(JsonSerializerOptions options) { }

	private void CredentialsSerializeHandler(Utf8JsonWriter writer, Credentials value) { }

	private static JsonParameterInfoValues[] DatabaseCtorParamInit() { }

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options) { }

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, Database value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	[NullableContext(0)]
	public JsonTypeInfo<Authorization> get_Authorization() { }

	[NullableContext(0)]
	public JsonTypeInfo<AuthorizationMessage> get_AuthorizationMessage() { }

	[NullableContext(0)]
	public JsonTypeInfo<Credentials> get_Credentials() { }

	[NullableContext(0)]
	public JsonTypeInfo<Database> get_Database() { }

	[NullableContext(0)]
	public JsonTypeInfo<DatabaseMessage> get_DatabaseMessage() { }

	[CompilerGenerated]
	public static LinkContext get_Default() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	[NullableContext(0)]
	public JsonTypeInfo<LinkError> get_LinkError() { }

	[NullableContext(0)]
	public JsonTypeInfo<String> get_String() { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	private static JsonPropertyInfo[] LinkErrorPropInit(JsonSerializerOptions options) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}

