namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonSerializerOptions
{
	public sealed class CachingContext
	{
		private sealed class CacheEntry
		{
			public readonly bool HasResult; //Field offset: 0x10
			public readonly JsonTypeInfo TypeInfo; //Field offset: 0x18
			public readonly ExceptionDispatchInfo ExceptionDispatchInfo; //Field offset: 0x20
			public bool IsNearestAncestorResolved; //Field offset: 0x28
			public CacheEntry NearestAncestor; //Field offset: 0x30

			public CacheEntry(JsonTypeInfo typeInfo) { }

			public CacheEntry(ExceptionDispatchInfo exception) { }

			public JsonTypeInfo GetResult() { }

		}

		private readonly ConcurrentDictionary<Type, CacheEntry> _cache; //Field offset: 0x10
		private readonly Func<Type, CacheEntry> _cacheEntryFactory; //Field offset: 0x18
		[CompilerGenerated]
		private readonly JsonSerializerOptions <Options>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <HashCode>k__BackingField; //Field offset: 0x28

		public int Count
		{
			 get { } //Length: 68
		}

		public int HashCode
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public JsonSerializerOptions Options
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public CachingContext(JsonSerializerOptions options, int hashCode) { }

		[CompilerGenerated]
		private CacheEntry <.ctor>b__2_0(Type type) { }

		public void Clear() { }

		private static CacheEntry CreateCacheEntry(Type type, CachingContext context) { }

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "We only need to examine the interface types that are supported by the underlying resolver.")]
		private CacheEntry DetermineNearestAncestor(Type type, CacheEntry entry) { }

		private JsonTypeInfo FallBackToNearestAncestor(Type type, CacheEntry entry) { }

		public int get_Count() { }

		[CompilerGenerated]
		public int get_HashCode() { }

		[CompilerGenerated]
		public JsonSerializerOptions get_Options() { }

		private CacheEntry GetOrAddCacheEntry(Type type) { }

		public JsonTypeInfo GetOrAddTypeInfo(Type type, bool fallBackToNearestAncestorType = false) { }

		public bool TryGetTypeInfo(Type type, out JsonTypeInfo typeInfo) { }

	}

	private sealed class ConverterList : ConfigurationList<JsonConverter>
	{
		private readonly JsonSerializerOptions _options; //Field offset: 0x18

		public virtual bool IsReadOnly
		{
			 get { } //Length: 41
		}

		public ConverterList(JsonSerializerOptions options, IList<JsonConverter> source = null) { }

		public virtual bool get_IsReadOnly() { }

		protected virtual void OnCollectionModifying() { }

	}

	private sealed class EqualityComparer : IEqualityComparer<JsonSerializerOptions>
	{
		private struct HashCode
		{
			private int _hashCode; //Field offset: 0x0

			public void Add(T value) { }

			public int ToHashCode() { }

		}


		public EqualityComparer() { }

		[CompilerGenerated]
		internal static bool <Equals>g__CompareLists|0_0(ConfigurationList<TValue> left, ConfigurationList<TValue> right) { }

		[CompilerGenerated]
		internal static void <GetHashCode>g__AddHashCode|1_1(ref HashCode hc, TValue value) { }

		[CompilerGenerated]
		internal static void <GetHashCode>g__AddListHashCode|1_0(ref HashCode hc, ConfigurationList<TValue> list) { }

		public override bool Equals(JsonSerializerOptions left, JsonSerializerOptions right) { }

		public override int GetHashCode(JsonSerializerOptions options) { }

	}

	private sealed class OptionsBoundJsonTypeInfoResolverChain : JsonTypeInfoResolverChain
	{
		private readonly JsonSerializerOptions _options; //Field offset: 0x18

		public virtual bool IsReadOnly
		{
			 get { } //Length: 41
		}

		public OptionsBoundJsonTypeInfoResolverChain(JsonSerializerOptions options) { }

		public virtual bool get_IsReadOnly() { }

		protected virtual void OnCollectionModifying() { }

		protected virtual void ValidateAddedValue(IJsonTypeInfoResolver item) { }

	}

	public static class TrackedCachingContexts
	{
		private const int MaxTrackedContexts = 64; //Field offset: 0x0
		private static readonly WeakReference<CachingContext>[] s_trackedContexts; //Field offset: 0x0
		private static readonly EqualityComparer s_optionsComparer; //Field offset: 0x8

		private static TrackedCachingContexts() { }

		public static CachingContext GetOrCreate(JsonSerializerOptions options) { }

		private static bool TryGetContext(JsonSerializerOptions options, int hashCode, out int firstUnpopulatedIndex, out CachingContext result) { }

	}

	public static class TrackedOptionsInstances
	{
		[CompilerGenerated]
		private static readonly ConditionalWeakTable<JsonSerializerOptions, Object> <All>k__BackingField; //Field offset: 0x0

		public static ConditionalWeakTable<JsonSerializerOptions, Object> All
		{
			[CompilerGenerated]
			 get { } //Length: 78
		}

		private static TrackedOptionsInstances() { }

		[CompilerGenerated]
		public static ConditionalWeakTable<JsonSerializerOptions, Object> get_All() { }

	}

	internal const int BufferSizeDefault = 16384; //Field offset: 0x0
	internal const int DefaultMaxDepth = 64; //Field offset: 0x0
	private static JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private CachingContext _cachingContext; //Field offset: 0x10
	private JsonTypeInfo _lastTypeInfo; //Field offset: 0x18
	private JsonTypeInfo _objectTypeInfo; //Field offset: 0x20
	private IJsonTypeInfoResolver _typeInfoResolver; //Field offset: 0x28
	private JsonNamingPolicy _dictionaryKeyPolicy; //Field offset: 0x30
	private JsonNamingPolicy _jsonPropertyNamingPolicy; //Field offset: 0x38
	private JsonCommentHandling _readCommentHandling; //Field offset: 0x40
	private ReferenceHandler _referenceHandler; //Field offset: 0x48
	private JavaScriptEncoder _encoder; //Field offset: 0x50
	private ConverterList _converters; //Field offset: 0x58
	private JsonIgnoreCondition _defaultIgnoreCondition; //Field offset: 0x60
	private JsonNumberHandling _numberHandling; //Field offset: 0x64
	private JsonObjectCreationHandling _preferredObjectCreationHandling; //Field offset: 0x68
	private JsonUnknownTypeHandling _unknownTypeHandling; //Field offset: 0x6C
	private JsonUnmappedMemberHandling _unmappedMemberHandling; //Field offset: 0x70
	private int _defaultBufferSize; //Field offset: 0x74
	private int _maxDepth; //Field offset: 0x78
	private bool _allowTrailingCommas; //Field offset: 0x7C
	private bool _ignoreNullValues; //Field offset: 0x7D
	private bool _ignoreReadOnlyProperties; //Field offset: 0x7E
	private bool _ignoreReadonlyFields; //Field offset: 0x7F
	private bool _includeFields; //Field offset: 0x80
	private bool _propertyNameCaseInsensitive; //Field offset: 0x81
	private bool _writeIndented; //Field offset: 0x82
	private OptionsBoundJsonTypeInfoResolverChain _typeInfoResolverChain; //Field offset: 0x88
	[CompilerGenerated]
	private int <EffectiveMaxDepth>k__BackingField; //Field offset: 0x90
	private Nullable<Boolean> _canUseFastPathSerializationLogic; //Field offset: 0x94
	internal ReferenceHandlingStrategy ReferenceHandlingStrategy; //Field offset: 0x98
	private bool _isReadOnly; //Field offset: 0x9C
	private bool _isConfiguredForJsonSerializer; //Field offset: 0x9D
	private IJsonTypeInfoResolver _effectiveJsonTypeInfoResolver; //Field offset: 0xA0

	public bool AllowTrailingCommas
	{
		 get { } //Length: 5
		 set { } //Length: 38
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	internal CachingContext CacheContext
	{
		internal get { } //Length: 114
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal bool CanUseFastPathSerializationLogic
	{
		internal get { } //Length: 195
	}

	[Nullable(1)]
	public IList<JsonConverter> Converters
	{
		[NullableContext(1)]
		 get { } //Length: 157
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	private string DebuggerDisplay
	{
		private get { } //Length: 174
	}

	[Nullable(1)]
	public static JsonSerializerOptions Default
	{
		[NullableContext(1)]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		 get { } //Length: 531
	}

	public int DefaultBufferSize
	{
		 get { } //Length: 4
		 set { } //Length: 131
	}

	public JsonIgnoreCondition DefaultIgnoreCondition
	{
		 get { } //Length: 4
		 set { } //Length: 232
	}

	public JsonNamingPolicy DictionaryKeyPolicy
	{
		 get { } //Length: 5
		 set { } //Length: 49
	}

	internal int EffectiveMaxDepth
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public JavaScriptEncoder Encoder
	{
		 get { } //Length: 5
		 set { } //Length: 49
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("JsonSerializerOptions.IgnoreNullValues is obsolete. To ignore null values when serializing, set DefaultIgnoreCondition to JsonIgnoreCondition.WhenWritingNull.", DiagnosticId = "SYSLIB0020", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public bool IgnoreNullValues
	{
		 get { } //Length: 5
		 set { } //Length: 139
	}

	public bool IgnoreReadOnlyFields
	{
		 get { } //Length: 5
		 set { } //Length: 38
	}

	public bool IgnoreReadOnlyProperties
	{
		 get { } //Length: 5
		 set { } //Length: 38
	}

	public bool IncludeFields
	{
		 get { } //Length: 8
		 set { } //Length: 41
	}

	public bool IsReadOnly
	{
		 get { } //Length: 27
	}

	public int MaxDepth
	{
		 get { } //Length: 4
		 set { } //Length: 101
	}

	public JsonNumberHandling NumberHandling
	{
		 get { } //Length: 4
		 set { } //Length: 165
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	internal JsonTypeInfo ObjectTypeInfo
	{
		internal get { } //Length: 212
	}

	public JsonObjectCreationHandling PreferredObjectCreationHandling
	{
		 get { } //Length: 4
		 set { } //Length: 165
	}

	public bool PropertyNameCaseInsensitive
	{
		 get { } //Length: 8
		 set { } //Length: 41
	}

	public JsonNamingPolicy PropertyNamingPolicy
	{
		 get { } //Length: 5
		 set { } //Length: 49
	}

	public JsonCommentHandling ReadCommentHandling
	{
		 get { } //Length: 5
		 set { } //Length: 147
	}

	public ReferenceHandler ReferenceHandler
	{
		 get { } //Length: 5
		 set { } //Length: 85
	}

	public IJsonTypeInfoResolver TypeInfoResolver
	{
		 get { } //Length: 5
		 set { } //Length: 136
	}

	[Nullable(1)]
	public IList<IJsonTypeInfoResolver> TypeInfoResolverChain
	{
		[NullableContext(1)]
		 get { } //Length: 146
	}

	public JsonUnknownTypeHandling UnknownTypeHandling
	{
		 get { } //Length: 4
		 set { } //Length: 36
	}

	public JsonUnmappedMemberHandling UnmappedMemberHandling
	{
		 get { } //Length: 4
		 set { } //Length: 36
	}

	public bool WriteIndented
	{
		 get { } //Length: 8
		 set { } //Length: 41
	}

	public JsonSerializerOptions(JsonSerializerDefaults defaults) { }

	[NullableContext(1)]
	public JsonSerializerOptions(JsonSerializerOptions options) { }

	public JsonSerializerOptions() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(0)]
	[Obsolete("JsonSerializerOptions.AddContext is obsolete. To register a JsonSerializerContext, use either the TypeInfoResolver or TypeInfoResolverChain properties.", DiagnosticId = "SYSLIB0049", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public void AddContext() { }

	internal static void CheckConverterNullabilityIsSameAsPropertyType(JsonConverter converter, Type propertyType) { }

	internal void ClearCaches() { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private void ConfigureForJsonSerializer() { }

	internal JsonConverter ExpandConverterFactory(JsonConverter converter, Type typeToConvert) { }

	public bool get_AllowTrailingCommas() { }

	internal CachingContext get_CacheContext() { }

	internal bool get_CanUseFastPathSerializationLogic() { }

	[NullableContext(1)]
	public IList<JsonConverter> get_Converters() { }

	private string get_DebuggerDisplay() { }

	[NullableContext(1)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonSerializerOptions get_Default() { }

	public int get_DefaultBufferSize() { }

	public JsonIgnoreCondition get_DefaultIgnoreCondition() { }

	public JsonNamingPolicy get_DictionaryKeyPolicy() { }

	[CompilerGenerated]
	internal int get_EffectiveMaxDepth() { }

	public JavaScriptEncoder get_Encoder() { }

	public bool get_IgnoreNullValues() { }

	public bool get_IgnoreReadOnlyFields() { }

	public bool get_IgnoreReadOnlyProperties() { }

	public bool get_IncludeFields() { }

	public bool get_IsReadOnly() { }

	public int get_MaxDepth() { }

	public JsonNumberHandling get_NumberHandling() { }

	internal JsonTypeInfo get_ObjectTypeInfo() { }

	public JsonObjectCreationHandling get_PreferredObjectCreationHandling() { }

	public bool get_PropertyNameCaseInsensitive() { }

	public JsonNamingPolicy get_PropertyNamingPolicy() { }

	public JsonCommentHandling get_ReadCommentHandling() { }

	public ReferenceHandler get_ReferenceHandler() { }

	public IJsonTypeInfoResolver get_TypeInfoResolver() { }

	[NullableContext(1)]
	public IList<IJsonTypeInfoResolver> get_TypeInfoResolverChain() { }

	public JsonUnknownTypeHandling get_UnknownTypeHandling() { }

	public JsonUnmappedMemberHandling get_UnmappedMemberHandling() { }

	public bool get_WriteIndented() { }

	[NullableContext(1)]
	[RequiresDynamicCode("Getting a converter for a type may require reflection which depends on runtime code generation.")]
	[RequiresUnreferencedCode("Getting a converter for a type may require reflection which depends on unreferenced code.")]
	public JsonConverter GetConverter(Type typeToConvert) { }

	internal JsonConverter GetConverterFromList(Type typeToConvert) { }

	internal JsonConverter GetConverterInternal(Type typeToConvert) { }

	internal JsonDocumentOptions GetDocumentOptions() { }

	internal JsonNodeOptions GetNodeOptions() { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonSerializerOptions GetOrCreateDefaultOptionsInstance() { }

	internal JsonReaderOptions GetReaderOptions() { }

	[NullableContext(1)]
	public JsonTypeInfo GetTypeInfo(Type type) { }

	internal JsonTypeInfo GetTypeInfoForRootType(Type type, bool fallBackToNearestAncestorType = false) { }

	internal JsonTypeInfo GetTypeInfoInternal(Type type, bool ensureConfigured = true, Nullable<Boolean> ensureNotNull = null, bool resolveIfMutable = false, bool fallBackToNearestAncestorType = false) { }

	private JsonTypeInfo GetTypeInfoNoCaching(Type type) { }

	internal JsonWriterOptions GetWriterOptions() { }

	public void MakeReadOnly() { }

	[RequiresDynamicCode("Populating unconfigured TypeInfoResolver properties with the reflection resolver requires runtime code generation.")]
	[RequiresUnreferencedCode("Populating unconfigured TypeInfoResolver properties with the reflection resolver requires unreferenced code.")]
	public void MakeReadOnly(bool populateMissingResolver) { }

	public void set_AllowTrailingCommas(bool value) { }

	public void set_DefaultBufferSize(int value) { }

	public void set_DefaultIgnoreCondition(JsonIgnoreCondition value) { }

	public void set_DictionaryKeyPolicy(JsonNamingPolicy value) { }

	[CompilerGenerated]
	private void set_EffectiveMaxDepth(int value) { }

	public void set_Encoder(JavaScriptEncoder value) { }

	public void set_IgnoreNullValues(bool value) { }

	public void set_IgnoreReadOnlyFields(bool value) { }

	public void set_IgnoreReadOnlyProperties(bool value) { }

	public void set_IncludeFields(bool value) { }

	public void set_MaxDepth(int value) { }

	public void set_NumberHandling(JsonNumberHandling value) { }

	public void set_PreferredObjectCreationHandling(JsonObjectCreationHandling value) { }

	public void set_PropertyNameCaseInsensitive(bool value) { }

	public void set_PropertyNamingPolicy(JsonNamingPolicy value) { }

	public void set_ReadCommentHandling(JsonCommentHandling value) { }

	public void set_ReferenceHandler(ReferenceHandler value) { }

	public void set_TypeInfoResolver(IJsonTypeInfoResolver value) { }

	public void set_UnknownTypeHandling(JsonUnknownTypeHandling value) { }

	public void set_UnmappedMemberHandling(JsonUnmappedMemberHandling value) { }

	public void set_WriteIndented(bool value) { }

	private static void TrackOptionsInstance(JsonSerializerOptions options) { }

	internal bool TryGetPolymorphicTypeInfoForRootType(object rootValue, out JsonTypeInfo polymorphicTypeInfo) { }

	[NullableContext(1)]
	public bool TryGetTypeInfo(Type type, out JsonTypeInfo typeInfo) { }

	internal bool TryGetTypeInfoCached(Type type, out JsonTypeInfo typeInfo) { }

	internal void VerifyMutable() { }

}

