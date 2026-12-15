namespace System.Text.Json.Serialization.Metadata;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[Nullable(0)]
[NullableContext(2)]
internal abstract class JsonTypeInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, JsonPropertyInfo>, Int32> <>9__201_0; //Field offset: 0x8
		public static Action<Object> <>9__206_0; //Field offset: 0x10
		public static Action<Object> <>9__206_1; //Field offset: 0x18
		public static Action<Object> <>9__206_2; //Field offset: 0x20
		public static Action<Object> <>9__206_3; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal int <ConfigureProperties>b__201_0(KeyValuePair<String, JsonPropertyInfo> propInfo) { }

		internal void <MapInterfaceTypesToCallbacks>b__206_0(object obj) { }

		internal void <MapInterfaceTypesToCallbacks>b__206_1(object obj) { }

		internal void <MapInterfaceTypesToCallbacks>b__206_2(object obj) { }

		internal void <MapInterfaceTypesToCallbacks>b__206_3(object obj) { }

	}

	private enum ConfigurationState : byte
	{
		NotConfigured = 0,
		Configuring = 1,
		Configured = 2,
	}

	public sealed class JsonPropertyInfoList : ConfigurationList<JsonPropertyInfo>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<JsonPropertyInfo, Int32> <>9__6_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <SortProperties>b__6_0(JsonPropertyInfo propInfo) { }

		}

		private readonly JsonTypeInfo _jsonTypeInfo; //Field offset: 0x18

		public virtual bool IsReadOnly
		{
			 get { } //Length: 55
		}

		public JsonPropertyInfoList(JsonTypeInfo jsonTypeInfo) { }

		public void AddPropertyWithConflictResolution(JsonPropertyInfo jsonPropertyInfo, ref PropertyHierarchyResolutionState state) { }

		public virtual bool get_IsReadOnly() { }

		protected virtual void OnCollectionModifying() { }

		public void SortProperties() { }

		protected virtual void ValidateAddedValue(JsonPropertyInfo item) { }

	}

	public sealed class ParameterizedConstructorDelegate : MulticastDelegate
	{

		public ParameterizedConstructorDelegate`5(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3, AsyncCallback callback, object object) { }

		public override T EndInvoke(IAsyncResult result) { }

		public override T Invoke(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3) { }

	}

	private sealed class ParameterLookupKey
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField; //Field offset: 0x18

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Type Type
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public ParameterLookupKey(string name, Type type) { }

		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public Type get_Type() { }

		public virtual int GetHashCode() { }

	}

	private sealed class ParameterLookupValue
	{
		[CompilerGenerated]
		private string <DuplicateName>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly JsonPropertyInfo <JsonPropertyInfo>k__BackingField; //Field offset: 0x18

		public string DuplicateName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public JsonPropertyInfo JsonPropertyInfo
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public ParameterLookupValue(JsonPropertyInfo jsonPropertyInfo) { }

		[CompilerGenerated]
		public string get_DuplicateName() { }

		[CompilerGenerated]
		public JsonPropertyInfo get_JsonPropertyInfo() { }

		[CompilerGenerated]
		public void set_DuplicateName(string value) { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct PropertyHierarchyResolutionState
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, "index"})]
		public Dictionary<String, ValueTuple`2<JsonPropertyInfo, Int32>> AddedProperties; //Field offset: 0x0
		public Dictionary<String, JsonPropertyInfo> IgnoredProperties; //Field offset: 0x8
		public bool IsPropertyOrderSpecified; //Field offset: 0x10

		public PropertyHierarchyResolutionState(JsonSerializerOptions options) { }

	}

	internal static readonly Type ObjectType; //Field offset: 0x0
	private const int PropertyNameKeyLength = 7; //Field offset: 0x0
	private const int ParameterNameCountCacheThreshold = 32; //Field offset: 0x0
	private const int PropertyNameCountCacheThreshold = 64; //Field offset: 0x0
	internal const string MetadataFactoryRequiresUnreferencedCode = "JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications."; //Field offset: 0x0
	internal const string JsonObjectTypeName = "System.Text.Json.Nodes.JsonObject"; //Field offset: 0x0
	[CompilerGenerated]
	private int <ParameterCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private JsonPropertyDictionary<JsonParameterInfo> <ParameterCache>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private JsonPropertyDictionary<JsonPropertyInfo> <PropertyCache>k__BackingField; //Field offset: 0x20
	private ParameterRef[] _parameterRefsSorted; //Field offset: 0x28
	private PropertyRef[] _propertyRefsSorted; //Field offset: 0x30
	[CompilerGenerated]
	private int <NumberOfRequiredProperties>k__BackingField; //Field offset: 0x38
	private Action<Object> _onSerializing; //Field offset: 0x40
	private Action<Object> _onSerialized; //Field offset: 0x48
	private Action<Object> _onDeserializing; //Field offset: 0x50
	private Action<Object> _onDeserialized; //Field offset: 0x58
	 Func<Object> _createObject; //Field offset: 0x60
	[CompilerGenerated]
	private Func<Object> <CreateObjectForExtensionDataProperty>k__BackingField; //Field offset: 0x68
	private Func<JsonSerializerContext, JsonPropertyInfo[]> _sourceGenDelayedPropertyInitializer; //Field offset: 0x70
	private JsonPropertyInfoList _properties; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IsReadOnly>k__BackingField; //Field offset: 0x80
	 JsonPolymorphismOptions _polymorphismOptions; //Field offset: 0x88
	[CompilerGenerated]
	private object <CreateObjectWithArgs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private object <AddMethodDelegate>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private JsonPropertyInfo <ExtensionDataProperty>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PolymorphicTypeResolver <PolymorphicTypeResolver>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <HasSerializeHandler>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <CanUseSerializeHandler>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	private bool <PropertyMetadataSerializationNotSupported>k__BackingField; //Field offset: 0xB2
	[CompilerGenerated]
	private readonly Type <ElementType>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly Type <KeyType>k__BackingField; //Field offset: 0xC0
	private JsonTypeInfo _elementTypeInfo; //Field offset: 0xC8
	private JsonTypeInfo _keyTypeInfo; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly JsonSerializerOptions <Options>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly JsonConverter <Converter>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private JsonTypeInfoKind <Kind>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly JsonPropertyInfo <PropertyInfoForTypeInfo>k__BackingField; //Field offset: 0xF8
	private Nullable<JsonNumberHandling> _numberHandling; //Field offset: 0x100
	private Nullable<JsonUnmappedMemberHandling> _unmappedMemberHandling; //Field offset: 0x108
	[CompilerGenerated]
	private JsonUnmappedMemberHandling <EffectiveUnmappedMemberHandling>k__BackingField; //Field offset: 0x110
	private Nullable<JsonObjectCreationHandling> _preferredPropertyObjectCreationHandling; //Field offset: 0x114
	private IJsonTypeInfoResolver _originatingResolver; //Field offset: 0x120
	[CompilerGenerated]
	private bool <IsCustomized>k__BackingField; //Field offset: 0x128
	private ConfigurationState _configurationState; //Field offset: 0x129
	private ExceptionDispatchInfo _cachedConfigureError; //Field offset: 0x130
	private JsonTypeInfo _ancestorPolymorhicType; //Field offset: 0x138
	private bool _isAncestorPolymorphicTypeResolved; //Field offset: 0x140
	[CompilerGenerated]
	private bool <IsCompatibleWithCurrentOptions>k__BackingField; //Field offset: 0x141
	[CompilerGenerated]
	private JsonParameterInfoValues[] <ParameterInfoValues>k__BackingField; //Field offset: 0x148

	internal object AddMethodDelegate
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal JsonTypeInfo AncestorPolymorphicType
	{
		internal get { } //Length: 91
	}

	internal bool CanUseSerializeHandler
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[Nullable(1)]
	public JsonConverter Converter
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<Object> CreateObject
	{
		 get { } //Length: 5
		 set { } //Length: 20
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal Func<Object> CreateObjectForExtensionDataProperty
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal object CreateObjectWithArgs
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	private string DebuggerDisplay
	{
		private get { } //Length: 152
	}

	internal JsonUnmappedMemberHandling EffectiveUnmappedMemberHandling
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal Type ElementType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal JsonTypeInfo ElementTypeInfo
	{
		internal get { } //Length: 64
		internal set { } //Length: 19
	}

	internal JsonPropertyInfo ExtensionDataProperty
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool HasSerializeHandler
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private bool IsCompatibleWithCurrentOptions
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool IsConfigurationStarted
	{
		internal get { } //Length: 29
	}

	internal bool IsConfigured
	{
		internal get { } //Length: 30
	}

	internal bool IsCustomized
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public private bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal Type KeyType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal JsonTypeInfo KeyTypeInfo
	{
		internal get { } //Length: 64
		internal set { } //Length: 19
	}

	public private JsonTypeInfoKind Kind
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public Nullable<JsonNumberHandling> NumberHandling
	{
		 get { } //Length: 8
		 set { } //Length: 248
	}

	internal int NumberOfRequiredProperties
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnDeserialized
	{
		 get { } //Length: 5
		 set { } //Length: 87
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnDeserializing
	{
		 get { } //Length: 5
		 set { } //Length: 87
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnSerialized
	{
		 get { } //Length: 5
		 set { } //Length: 87
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnSerializing
	{
		 get { } //Length: 5
		 set { } //Length: 87
	}

	[Nullable(1)]
	public JsonSerializerOptions Options
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public IJsonTypeInfoResolver OriginatingResolver
	{
		 get { } //Length: 8
		 set { } //Length: 154
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal JsonPropertyDictionary<JsonParameterInfo> ParameterCache
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal int ParameterCount
	{
		[CompilerGenerated]
		internal get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal JsonParameterInfoValues[] ParameterInfoValues
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal PolymorphicTypeResolver PolymorphicTypeResolver
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public JsonPolymorphismOptions PolymorphismOptions
	{
		 get { } //Length: 8
		 set { } //Length: 169
	}

	public Nullable<JsonObjectCreationHandling> PreferredPropertyObjectCreationHandling
	{
		 get { } //Length: 8
		 set { } //Length: 270
	}

	[Nullable(1)]
	public IList<JsonPropertyInfo> Properties
	{
		[NullableContext(1)]
		 get { } //Length: 7
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal JsonPropertyDictionary<JsonPropertyInfo> PropertyCache
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Nullable(1)]
	internal JsonPropertyInfo PropertyInfoForTypeInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	internal JsonPropertyInfoList PropertyList
	{
		internal get { } //Length: 221
	}

	internal bool PropertyMetadataSerializationNotSupported
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	internal Func<JsonSerializerContext, JsonPropertyInfo[]> SourceGenDelayedPropertyInitializer
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal bool SupportsPolymorphicDeserialization
	{
		internal get { } //Length: 18
	}

	[Nullable(1)]
	public Type Type
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public Nullable<JsonUnmappedMemberHandling> UnmappedMemberHandling
	{
		 get { } //Length: 8
		 set { } //Length: 270
	}

	internal bool UsesParameterizedConstructor
	{
		internal get { } //Length: 9
	}

	private static JsonTypeInfo() { }

	internal JsonTypeInfo(Type type, JsonConverter converter, JsonSerializerOptions options) { }

	[CompilerGenerated]
	private bool <DetermineIsCompatibleWithCurrentOptions>g__IsCurrentNodeCompatible|178_0() { }

	[CompilerGenerated]
	private void <EnsureConfigured>g__ConfigureSynchronized|172_0() { }

	[CompilerGenerated]
	private JsonPropertyInfoList <get_PropertyList>g__CreatePropertyList|65_0() { }

	private void Configure() { }

	internal void ConfigureConstructorParameters() { }

	internal void ConfigureProperties() { }

	[NullableContext(1)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	public JsonPropertyInfo CreateJsonPropertyInfo(Type propertyType, string name) { }

	abstract JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal static JsonTypeInfo CreateJsonTypeInfo(Type type, JsonConverter converter, JsonSerializerOptions options) { }

	[NullableContext(1)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	public static JsonTypeInfo CreateJsonTypeInfo(Type type, JsonSerializerOptions options) { }

	[NullableContext(1)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	public static JsonTypeInfo<T> CreateJsonTypeInfo(JsonSerializerOptions options) { }

	internal JsonPropertyDictionary<JsonPropertyInfo> CreatePropertyCache(int capacity) { }

	abstract JsonPropertyInfo CreatePropertyInfoForTypeInfo() { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonPropertyInfo CreatePropertyUsingReflection(Type propertyType, Type declaringType) { }

	internal abstract object DeserializeAsObject(Stream utf8Json) { }

	internal abstract object DeserializeAsObject(ref Utf8JsonReader reader, ref ReadStack state) { }

	internal abstract ValueTask<Object> DeserializeAsObjectAsync(Stream utf8Json, CancellationToken cancellationToken) { }

	private void DetermineIsCompatibleWithCurrentOptions() { }

	internal bool DetermineUsesParameterizedConstructor() { }

	internal void EnsureConfigured() { }

	[CompilerGenerated]
	internal object get_AddMethodDelegate() { }

	internal JsonTypeInfo get_AncestorPolymorphicType() { }

	[CompilerGenerated]
	internal bool get_CanUseSerializeHandler() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public JsonConverter get_Converter() { }

	public Func<Object> get_CreateObject() { }

	[CompilerGenerated]
	internal Func<Object> get_CreateObjectForExtensionDataProperty() { }

	[CompilerGenerated]
	internal object get_CreateObjectWithArgs() { }

	private string get_DebuggerDisplay() { }

	[CompilerGenerated]
	internal JsonUnmappedMemberHandling get_EffectiveUnmappedMemberHandling() { }

	[CompilerGenerated]
	internal Type get_ElementType() { }

	internal JsonTypeInfo get_ElementTypeInfo() { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_ExtensionDataProperty() { }

	[CompilerGenerated]
	internal bool get_HasSerializeHandler() { }

	[CompilerGenerated]
	private bool get_IsCompatibleWithCurrentOptions() { }

	internal bool get_IsConfigurationStarted() { }

	internal bool get_IsConfigured() { }

	[CompilerGenerated]
	internal bool get_IsCustomized() { }

	[CompilerGenerated]
	public bool get_IsReadOnly() { }

	[CompilerGenerated]
	internal Type get_KeyType() { }

	internal JsonTypeInfo get_KeyTypeInfo() { }

	[CompilerGenerated]
	public JsonTypeInfoKind get_Kind() { }

	public Nullable<JsonNumberHandling> get_NumberHandling() { }

	[CompilerGenerated]
	internal int get_NumberOfRequiredProperties() { }

	public Action<Object> get_OnDeserialized() { }

	public Action<Object> get_OnDeserializing() { }

	public Action<Object> get_OnSerialized() { }

	public Action<Object> get_OnSerializing() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public JsonSerializerOptions get_Options() { }

	public IJsonTypeInfoResolver get_OriginatingResolver() { }

	[CompilerGenerated]
	internal JsonPropertyDictionary<JsonParameterInfo> get_ParameterCache() { }

	[CompilerGenerated]
	internal int get_ParameterCount() { }

	[CompilerGenerated]
	internal JsonParameterInfoValues[] get_ParameterInfoValues() { }

	[CompilerGenerated]
	internal PolymorphicTypeResolver get_PolymorphicTypeResolver() { }

	public JsonPolymorphismOptions get_PolymorphismOptions() { }

	public Nullable<JsonObjectCreationHandling> get_PreferredPropertyObjectCreationHandling() { }

	[NullableContext(1)]
	public IList<JsonPropertyInfo> get_Properties() { }

	[CompilerGenerated]
	internal JsonPropertyDictionary<JsonPropertyInfo> get_PropertyCache() { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_PropertyInfoForTypeInfo() { }

	internal JsonPropertyInfoList get_PropertyList() { }

	[CompilerGenerated]
	internal bool get_PropertyMetadataSerializationNotSupported() { }

	internal Func<JsonSerializerContext, JsonPropertyInfo[]> get_SourceGenDelayedPropertyInitializer() { }

	internal bool get_SupportsPolymorphicDeserialization() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public Type get_Type() { }

	public Nullable<JsonUnmappedMemberHandling> get_UnmappedMemberHandling() { }

	internal bool get_UsesParameterizedConstructor() { }

	internal static ulong GetKey(ReadOnlySpan<Byte> name) { }

	internal JsonParameterInfo GetParameter(ReadOnlySpan<Byte> propertyName, ref ReadStackFrame frame, out Byte[] utf8PropertyName) { }

	internal JsonPropertyInfo GetProperty(ReadOnlySpan<Byte> propertyName, ref ReadStackFrame frame, out Byte[] utf8PropertyName) { }

	private static JsonTypeInfoKind GetTypeInfoKind(Type type, JsonConverter converter) { }

	private static bool IsByRefLike(Type type) { }

	internal static bool IsInvalidForSerialization(Type type) { }

	private static bool IsParameterRefEqual(in ParameterRef parameterRef, ReadOnlySpan<Byte> parameterName, ulong key) { }

	private static bool IsPropertyRefEqual(in PropertyRef propertyRef, ReadOnlySpan<Byte> propertyName, ulong key) { }

	internal static bool IsValidExtensionDataProperty(Type propertyType) { }

	public void MakeReadOnly() { }

	internal void MapInterfaceTypesToCallbacks() { }

	internal void PopulatePolymorphismMetadata() { }

	internal abstract void SerializeAsObject(Stream utf8Json, object rootValue) { }

	internal abstract void SerializeAsObject(Utf8JsonWriter writer, object rootValue) { }

	internal abstract Task SerializeAsObjectAsync(Stream utf8Json, object rootValue, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	internal void set_AddMethodDelegate(object value) { }

	[CompilerGenerated]
	private void set_CanUseSerializeHandler(bool value) { }

	public void set_CreateObject(Func<Object> value) { }

	[CompilerGenerated]
	internal void set_CreateObjectForExtensionDataProperty(Func<Object> value) { }

	[CompilerGenerated]
	internal void set_CreateObjectWithArgs(object value) { }

	[CompilerGenerated]
	private void set_EffectiveUnmappedMemberHandling(JsonUnmappedMemberHandling value) { }

	internal void set_ElementTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	private void set_ExtensionDataProperty(JsonPropertyInfo value) { }

	[CompilerGenerated]
	 void set_HasSerializeHandler(bool value) { }

	[CompilerGenerated]
	private void set_IsCompatibleWithCurrentOptions(bool value) { }

	[CompilerGenerated]
	internal void set_IsCustomized(bool value) { }

	[CompilerGenerated]
	private void set_IsReadOnly(bool value) { }

	internal void set_KeyTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	private void set_Kind(JsonTypeInfoKind value) { }

	public void set_NumberHandling(Nullable<JsonNumberHandling> value) { }

	[CompilerGenerated]
	private void set_NumberOfRequiredProperties(int value) { }

	public void set_OnDeserialized(Action<Object> value) { }

	public void set_OnDeserializing(Action<Object> value) { }

	public void set_OnSerialized(Action<Object> value) { }

	public void set_OnSerializing(Action<Object> value) { }

	public void set_OriginatingResolver(IJsonTypeInfoResolver value) { }

	[CompilerGenerated]
	private void set_ParameterCache(JsonPropertyDictionary<JsonParameterInfo> value) { }

	[CompilerGenerated]
	private void set_ParameterCount(int value) { }

	[CompilerGenerated]
	internal void set_ParameterInfoValues(JsonParameterInfoValues[] value) { }

	[CompilerGenerated]
	private void set_PolymorphicTypeResolver(PolymorphicTypeResolver value) { }

	public void set_PolymorphismOptions(JsonPolymorphismOptions value) { }

	public void set_PreferredPropertyObjectCreationHandling(Nullable<JsonObjectCreationHandling> value) { }

	[CompilerGenerated]
	private void set_PropertyCache(JsonPropertyDictionary<JsonPropertyInfo> value) { }

	[CompilerGenerated]
	internal void set_PropertyMetadataSerializationNotSupported(bool value) { }

	internal void set_SourceGenDelayedPropertyInitializer(Func<JsonSerializerContext, JsonPropertyInfo[]> value) { }

	public void set_UnmappedMemberHandling(Nullable<JsonUnmappedMemberHandling> value) { }

	abstract void SetCreateObject(Delegate createObject) { }

	internal void SetCreateObjectIfCompatible(Delegate createObject) { }

	internal void UpdateSortedParameterCache(ref ReadStackFrame frame) { }

	internal void UpdateSortedPropertyCache(ref ReadStackFrame frame) { }

	internal void ValidateCanBeUsedForPropertyMetadataSerialization() { }

	internal static void ValidateType(Type type) { }

	internal void VerifyMutable() { }

}

