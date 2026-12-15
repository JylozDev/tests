namespace System.Text.Json.Serialization.Metadata;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[Nullable(0)]
[NullableContext(2)]
public abstract class JsonTypeInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonPropertyInfo, Int32> <>9__204_0; //Field offset: 0x8
		public static Action<Object> <>9__211_0; //Field offset: 0x10
		public static Action<Object> <>9__211_1; //Field offset: 0x18
		public static Action<Object> <>9__211_2; //Field offset: 0x20
		public static Action<Object> <>9__211_3; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal int <ConfigureProperties>b__204_0(JsonPropertyInfo propInfo) { }

		internal void <MapInterfaceTypesToCallbacks>b__211_0(object obj) { }

		internal void <MapInterfaceTypesToCallbacks>b__211_1(object obj) { }

		internal void <MapInterfaceTypesToCallbacks>b__211_2(object obj) { }

		internal void <MapInterfaceTypesToCallbacks>b__211_3(object obj) { }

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
			 get { } //Length: 58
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

		public override T Invoke(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3) { }

	}

	[IsReadOnly]
	internal struct ParameterLookupKey : IEquatable<ParameterLookupKey>
	{
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x8

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Type Type
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public ParameterLookupKey(Type type, string name) { }

		public override bool Equals(ParameterLookupKey other) { }

		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public Type get_Type() { }

		public virtual int GetHashCode() { }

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
	[CompilerGenerated]
	private int <ParameterCount>k__BackingField; //Field offset: 0x10
	private JsonParameterInfo[] _parameterCache; //Field offset: 0x18
	private JsonPropertyInfo[] _propertyCache; //Field offset: 0x20
	private Dictionary<String, JsonPropertyInfo> _propertyIndex; //Field offset: 0x28
	private PropertyRef[] _utf8PropertyCache; //Field offset: 0x30
	[CompilerGenerated]
	private BitArray <OptionalPropertiesMask>k__BackingField; //Field offset: 0x38
	private Action<Object> _onSerializing; //Field offset: 0x40
	private Action<Object> _onSerialized; //Field offset: 0x48
	private Action<Object> _onDeserializing; //Field offset: 0x50
	private Action<Object> _onDeserialized; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Type <ElementType>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Type <KeyType>k__BackingField; //Field offset: 0x68
	 Func<Object> _createObject; //Field offset: 0x70
	[CompilerGenerated]
	private Func<Object> <CreateObjectForExtensionDataProperty>k__BackingField; //Field offset: 0x78
	private Func<JsonSerializerContext, JsonPropertyInfo[]> _sourceGenDelayedPropertyInitializer; //Field offset: 0x80
	private JsonPropertyInfoList _properties; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsReadOnly>k__BackingField; //Field offset: 0x90
	 JsonPolymorphismOptions _polymorphismOptions; //Field offset: 0x98
	[CompilerGenerated]
	private object <CreateObjectWithArgs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private object <AddMethodDelegate>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private JsonPropertyInfo <ExtensionDataProperty>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private PolymorphicTypeResolver <PolymorphicTypeResolver>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private bool <HasSerializeHandler>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <CanUseSerializeHandler>k__BackingField; //Field offset: 0xC1
	[CompilerGenerated]
	private bool <PropertyMetadataSerializationNotSupported>k__BackingField; //Field offset: 0xC2
	private JsonTypeInfo _elementTypeInfo; //Field offset: 0xC8
	private JsonTypeInfo _keyTypeInfo; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly JsonSerializerOptions <Options>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly JsonConverter <Converter>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly JsonTypeInfoKind <Kind>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly JsonPropertyInfo <PropertyInfoForTypeInfo>k__BackingField; //Field offset: 0xF8
	private Nullable<JsonNumberHandling> _numberHandling; //Field offset: 0x100
	private Nullable<JsonUnmappedMemberHandling> _unmappedMemberHandling; //Field offset: 0x108
	[CompilerGenerated]
	private JsonUnmappedMemberHandling <EffectiveUnmappedMemberHandling>k__BackingField; //Field offset: 0x110
	private Nullable<JsonObjectCreationHandling> _preferredPropertyObjectCreationHandling; //Field offset: 0x114
	private IJsonTypeInfoResolver _originatingResolver; //Field offset: 0x120
	internal Func<ICustomAttributeProvider> ConstructorAttributeProviderFactory; //Field offset: 0x128
	private ICustomAttributeProvider _constructorAttributeProvider; //Field offset: 0x130
	[CompilerGenerated]
	private bool <IsCustomized>k__BackingField; //Field offset: 0x138
	private ConfigurationState _configurationState; //Field offset: 0x139
	private ExceptionDispatchInfo _cachedConfigureError; //Field offset: 0x140
	private JsonTypeInfo _ancestorPolymorhicType; //Field offset: 0x148
	private bool _isAncestorPolymorphicTypeResolved; //Field offset: 0x150
	[CompilerGenerated]
	private bool <IsCompatibleWithCurrentOptions>k__BackingField; //Field offset: 0x151
	 Dictionary<ParameterLookupKey, JsonParameterInfoValues> _parameterInfoValuesIndex; //Field offset: 0x158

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

	internal ICustomAttributeProvider ConstructorAttributeProvider
	{
		internal set { } //Length: 63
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

	internal JsonUnmappedMemberHandling EffectiveUnmappedMemberHandling
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public Type ElementType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal JsonTypeInfo ElementTypeInfo
	{
		internal get { } //Length: 72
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

	internal bool IsNullable
	{
		internal get { } //Length: 51
	}

	public private bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public Type KeyType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal JsonTypeInfo KeyTypeInfo
	{
		internal get { } //Length: 72
		internal set { } //Length: 19
	}

	public JsonTypeInfoKind Kind
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public Nullable<JsonNumberHandling> NumberHandling
	{
		 get { } //Length: 8
		 set { } //Length: 248
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnDeserialized
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnDeserializing
	{
		 get { } //Length: 5
		 set { } //Length: 145
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnSerialized
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Object> OnSerializing
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	internal BitArray OptionalPropertiesMask
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal ReadOnlySpan<JsonParameterInfo> ParameterCache
	{
		internal get { } //Length: 87
	}

	internal int ParameterCount
	{
		[CompilerGenerated]
		internal get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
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

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal ReadOnlySpan<JsonPropertyInfo> PropertyCache
	{
		internal get { } //Length: 87
	}

	[Nullable(1)]
	internal Dictionary<String, JsonPropertyInfo> PropertyIndex
	{
		internal get { } //Length: 5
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
		internal get { } //Length: 236
	}

	internal bool PropertyMetadataSerializationNotSupported
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal bool ShouldTrackRequiredProperties
	{
		internal get { } //Length: 9
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	internal Func<JsonSerializerContext, JsonPropertyInfo[]> SourceGenDelayedPropertyInitializer
	{
		internal set { } //Length: 16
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
	private bool <DetermineIsCompatibleWithCurrentOptions>g__IsCurrentNodeCompatible|180_0() { }

	[CompilerGenerated]
	private void <EnsureConfigured>g__ConfigureSynchronized|174_0() { }

	[CompilerGenerated]
	private JsonPropertyInfoList <get_PropertyList>g__CreatePropertyList|63_0() { }

	private void Configure() { }

	internal void ConfigureConstructorParameters() { }

	internal void ConfigureProperties() { }

	abstract JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal static JsonTypeInfo CreateJsonTypeInfo(Type type, JsonConverter converter, JsonSerializerOptions options) { }

	abstract JsonPropertyInfo CreatePropertyInfoForTypeInfo() { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonPropertyInfo CreatePropertyUsingReflection(Type propertyType, Type declaringType) { }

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

	[CompilerGenerated]
	internal JsonUnmappedMemberHandling get_EffectiveUnmappedMemberHandling() { }

	[CompilerGenerated]
	public Type get_ElementType() { }

	internal JsonTypeInfo get_ElementTypeInfo() { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_ExtensionDataProperty() { }

	[CompilerGenerated]
	internal bool get_HasSerializeHandler() { }

	[CompilerGenerated]
	private bool get_IsCompatibleWithCurrentOptions() { }

	internal bool get_IsConfigured() { }

	[CompilerGenerated]
	internal bool get_IsCustomized() { }

	internal bool get_IsNullable() { }

	[CompilerGenerated]
	public bool get_IsReadOnly() { }

	[CompilerGenerated]
	public Type get_KeyType() { }

	internal JsonTypeInfo get_KeyTypeInfo() { }

	[CompilerGenerated]
	public JsonTypeInfoKind get_Kind() { }

	public Nullable<JsonNumberHandling> get_NumberHandling() { }

	public Action<Object> get_OnDeserialized() { }

	public Action<Object> get_OnDeserializing() { }

	public Action<Object> get_OnSerialized() { }

	public Action<Object> get_OnSerializing() { }

	[CompilerGenerated]
	internal BitArray get_OptionalPropertiesMask() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public JsonSerializerOptions get_Options() { }

	public IJsonTypeInfoResolver get_OriginatingResolver() { }

	internal ReadOnlySpan<JsonParameterInfo> get_ParameterCache() { }

	[CompilerGenerated]
	internal int get_ParameterCount() { }

	[CompilerGenerated]
	internal PolymorphicTypeResolver get_PolymorphicTypeResolver() { }

	public JsonPolymorphismOptions get_PolymorphismOptions() { }

	public Nullable<JsonObjectCreationHandling> get_PreferredPropertyObjectCreationHandling() { }

	[NullableContext(1)]
	public IList<JsonPropertyInfo> get_Properties() { }

	internal ReadOnlySpan<JsonPropertyInfo> get_PropertyCache() { }

	internal Dictionary<String, JsonPropertyInfo> get_PropertyIndex() { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_PropertyInfoForTypeInfo() { }

	internal JsonPropertyInfoList get_PropertyList() { }

	[CompilerGenerated]
	internal bool get_PropertyMetadataSerializationNotSupported() { }

	internal bool get_ShouldTrackRequiredProperties() { }

	internal bool get_SupportsPolymorphicDeserialization() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public Type get_Type() { }

	public Nullable<JsonUnmappedMemberHandling> get_UnmappedMemberHandling() { }

	internal bool get_UsesParameterizedConstructor() { }

	internal JsonPropertyInfo GetProperty(ReadOnlySpan<Byte> propertyName, ref ReadStackFrame frame, out Byte[] utf8PropertyName) { }

	private static JsonTypeInfoKind GetTypeInfoKind(Type type, JsonConverter converter) { }

	private static bool IsByRefLike(Type type) { }

	internal static bool IsInvalidForSerialization(Type type) { }

	internal static bool IsValidExtensionDataProperty(Type propertyType) { }

	public void MakeReadOnly() { }

	internal void MapInterfaceTypesToCallbacks() { }

	internal void PopulateParameterInfoValues(JsonParameterInfoValues[] parameterInfoValues) { }

	internal void PopulatePolymorphismMetadata() { }

	internal void ResolveMatchingParameterInfo(JsonPropertyInfo propertyInfo) { }

	internal abstract void SerializeAsObject(Utf8JsonWriter writer, object rootValue) { }

	[CompilerGenerated]
	internal void set_AddMethodDelegate(object value) { }

	[CompilerGenerated]
	private void set_CanUseSerializeHandler(bool value) { }

	internal void set_ConstructorAttributeProvider(ICustomAttributeProvider value) { }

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

	public void set_NumberHandling(Nullable<JsonNumberHandling> value) { }

	public void set_OnDeserialized(Action<Object> value) { }

	public void set_OnDeserializing(Action<Object> value) { }

	public void set_OnSerialized(Action<Object> value) { }

	public void set_OnSerializing(Action<Object> value) { }

	[CompilerGenerated]
	private void set_OptionalPropertiesMask(BitArray value) { }

	public void set_OriginatingResolver(IJsonTypeInfoResolver value) { }

	[CompilerGenerated]
	 void set_ParameterCount(int value) { }

	[CompilerGenerated]
	private void set_PolymorphicTypeResolver(PolymorphicTypeResolver value) { }

	public void set_PreferredPropertyObjectCreationHandling(Nullable<JsonObjectCreationHandling> value) { }

	[CompilerGenerated]
	internal void set_PropertyMetadataSerializationNotSupported(bool value) { }

	internal void set_SourceGenDelayedPropertyInitializer(Func<JsonSerializerContext, JsonPropertyInfo[]> value) { }

	public void set_UnmappedMemberHandling(Nullable<JsonUnmappedMemberHandling> value) { }

	abstract void SetCreateObject(Delegate createObject) { }

	internal void SetCreateObjectIfCompatible(Delegate createObject) { }

	internal void UpdateUtf8PropertyCache(ref ReadStackFrame frame) { }

	internal void ValidateCanBeUsedForPropertyMetadataSerialization() { }

	internal static void ValidateType(Type type) { }

	internal void VerifyMutable() { }

}

