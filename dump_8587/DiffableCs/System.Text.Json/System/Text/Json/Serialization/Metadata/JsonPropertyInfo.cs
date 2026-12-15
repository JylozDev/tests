namespace System.Text.Json.Serialization.Metadata;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[Nullable(0)]
[NullableContext(1)]
public abstract class JsonPropertyInfo
{
	internal static readonly JsonPropertyInfo s_missingProperty; //Field offset: 0x0
	[CompilerGenerated]
	private JsonTypeInfo <DeclaringTypeInfo>k__BackingField; //Field offset: 0x10
	 JsonConverter _effectiveConverter; //Field offset: 0x18
	private JsonConverter _customConverter; //Field offset: 0x20
	 Func<Object, Object> _untypedGet; //Field offset: 0x28
	 Action<Object, Object> _untypedSet; //Field offset: 0x30
	private bool _isUserSpecifiedSetter; //Field offset: 0x38
	 Func<Object, Object, Boolean> _shouldSerialize; //Field offset: 0x40
	private bool _isUserSpecifiedShouldSerialize; //Field offset: 0x48
	private Nullable<JsonIgnoreCondition> _ignoreCondition; //Field offset: 0x4C
	internal Func<ICustomAttributeProvider> AttributeProviderFactory; //Field offset: 0x58
	private ICustomAttributeProvider _attributeProvider; //Field offset: 0x60
	private Nullable<JsonObjectCreationHandling> _objectCreationHandling; //Field offset: 0x68
	[CompilerGenerated]
	private JsonObjectCreationHandling <EffectiveObjectCreationHandling>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <MemberName>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private MemberTypes <MemberType>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <IsVirtual>k__BackingField; //Field offset: 0x84
	private bool _isGetNullable; //Field offset: 0x85
	 bool _isSetNullable; //Field offset: 0x86
	private bool _isExtensionDataProperty; //Field offset: 0x87
	 bool _isRequired; //Field offset: 0x88
	[CompilerGenerated]
	private JsonParameterInfo <AssociatedParameter>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Type <DeclaringType>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Type <PropertyType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <IsConfigured>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <IgnoreNullTokensOnRead>k__BackingField; //Field offset: 0xA9
	[CompilerGenerated]
	private bool <IgnoreDefaultValuesOnWrite>k__BackingField; //Field offset: 0xAA
	[CompilerGenerated]
	private readonly bool <IsForTypeInfo>k__BackingField; //Field offset: 0xAB
	private string _name; //Field offset: 0xB0
	[CompilerGenerated]
	private Byte[] <NameAsUtf8Bytes>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Byte[] <EscapedNameSection>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly JsonSerializerOptions <Options>k__BackingField; //Field offset: 0xC8
	private int _order; //Field offset: 0xD0
	private JsonTypeInfo _jsonTypeInfo; //Field offset: 0xD8
	[CompilerGenerated]
	private bool <CanSerialize>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private bool <CanDeserialize>k__BackingField; //Field offset: 0xE1
	[CompilerGenerated]
	private bool <CanDeserializeOrPopulate>k__BackingField; //Field offset: 0xE2
	[CompilerGenerated]
	private bool <SrcGen_HasJsonInclude>k__BackingField; //Field offset: 0xE3
	[CompilerGenerated]
	private bool <SrcGen_IsPublic>k__BackingField; //Field offset: 0xE4
	private Nullable<JsonNumberHandling> _numberHandling; //Field offset: 0xE8
	[CompilerGenerated]
	private Nullable<JsonNumberHandling> <EffectiveNumberHandling>k__BackingField; //Field offset: 0xF0
	private int _propertyIndex; //Field offset: 0xF8

	[Nullable(2)]
	public internal JsonParameterInfo AssociatedParameter
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	public ICustomAttributeProvider AttributeProvider
	{
		[NullableContext(2)]
		 set { } //Length: 108
	}

	internal bool CanDeserialize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool CanDeserializeOrPopulate
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool CanSerialize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[Nullable(2)]
	public JsonConverter CustomConverter
	{
		[NullableContext(2)]
		 get { } //Length: 5
		[NullableContext(2)]
		 set { } //Length: 84
	}

	public Type DeclaringType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	internal JsonTypeInfo DeclaringTypeInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal JsonConverter EffectiveConverter
	{
		internal get { } //Length: 5
	}

	internal Nullable<JsonNumberHandling> EffectiveNumberHandling
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal JsonObjectCreationHandling EffectiveObjectCreationHandling
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Byte[] EscapedNameSection
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	public Func<Object, Object> Get
	{
		 get { } //Length: 5
	}

	internal bool HasGetter
	{
		internal get { } //Length: 9
	}

	internal bool HasSetter
	{
		internal get { } //Length: 9
	}

	internal Nullable<JsonIgnoreCondition> IgnoreCondition
	{
		internal get { } //Length: 5
		internal set { } //Length: 50
	}

	internal bool IgnoreDefaultValuesOnWrite
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal bool IgnoreNullTokensOnRead
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal bool IgnoreReadOnlyMember
	{
		internal get { } //Length: 80
	}

	private bool IsConfigured
	{
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool IsExtensionData
	{
		 get { } //Length: 8
		 set { } //Length: 541
	}

	internal bool IsForTypeInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public bool IsGetNullable
	{
		 get { } //Length: 8
		 set { } //Length: 117
	}

	internal bool IsIgnored
	{
		internal get { } //Length: 95
	}

	internal bool IsPropertyTypeInfoConfigured
	{
		internal get { } //Length: 50
	}

	public bool IsRequired
	{
		 get { } //Length: 8
		 set { } //Length: 99
	}

	public bool IsSetNullable
	{
		 get { } //Length: 8
		 set { } //Length: 117
	}

	internal bool IsVirtual
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal JsonTypeInfo JsonTypeInfo
	{
		internal get { } //Length: 69
		internal set { } //Length: 19
	}

	[Nullable(2)]
	internal string MemberName
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal MemberTypes MemberType
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	internal Byte[] NameAsUtf8Bytes
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Nullable<JsonNumberHandling> NumberHandling
	{
		 get { } //Length: 8
		 set { } //Length: 99
	}

	public Nullable<JsonObjectCreationHandling> ObjectCreationHandling
	{
		 get { } //Length: 5
		 set { } //Length: 254
	}

	public JsonSerializerOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Order
	{
		 get { } //Length: 7
		 set { } //Length: 96
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal int PropertyIndex
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public Type PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal abstract bool PropertyTypeCanBeNull
	{
		internal get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	public Action<Object, Object> Set
	{
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	public Func<Object, Object, Boolean> ShouldSerialize
	{
		 get { } //Length: 5
	}

	internal bool SrcGen_HasJsonInclude
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal bool SrcGen_IsPublic
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	private static JsonPropertyInfo() { }

	internal JsonPropertyInfo(Type declaringType, Type propertyType, JsonTypeInfo declaringTypeInfo, JsonSerializerOptions options) { }

	[CompilerGenerated]
	private void <ReadJsonAndAddExtensionProperty>g__AddProperty|143_1(in ReadStackFrame current, IDictionary<String, TValue> d, TValue value) { }

	[CompilerGenerated]
	private JsonConverter<TValue> <ReadJsonAndAddExtensionProperty>g__GetDictionaryValueConverter|143_0() { }

	internal abstract void AddJsonParameterInfo(JsonParameterInfoValues parameterInfoValues) { }

	internal void Configure() { }

	abstract void ConfigureIgnoreCondition(Nullable<JsonIgnoreCondition> ignoreCondition) { }

	abstract void DetermineEffectiveConverter(JsonTypeInfo jsonTypeInfo) { }

	private void DetermineEffectiveObjectCreationHandlingForProperty() { }

	private void DetermineIgnoreCondition() { }

	private void DetermineNumberHandlingForProperty() { }

	private void DetermineNumberHandlingForTypeInfo() { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal abstract void DetermineReflectionPropertyAccessors(MemberInfo memberInfo, bool useNonPublicAccessors) { }

	private void DetermineSerializationCapabilities() { }

	internal void EnsureChildOf(JsonTypeInfo parent) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public JsonParameterInfo get_AssociatedParameter() { }

	[CompilerGenerated]
	internal bool get_CanDeserialize() { }

	[CompilerGenerated]
	internal bool get_CanDeserializeOrPopulate() { }

	[CompilerGenerated]
	internal bool get_CanSerialize() { }

	[NullableContext(2)]
	public JsonConverter get_CustomConverter() { }

	[CompilerGenerated]
	public Type get_DeclaringType() { }

	[CompilerGenerated]
	internal JsonTypeInfo get_DeclaringTypeInfo() { }

	internal JsonConverter get_EffectiveConverter() { }

	[CompilerGenerated]
	internal Nullable<JsonNumberHandling> get_EffectiveNumberHandling() { }

	[CompilerGenerated]
	internal JsonObjectCreationHandling get_EffectiveObjectCreationHandling() { }

	[CompilerGenerated]
	internal Byte[] get_EscapedNameSection() { }

	public Func<Object, Object> get_Get() { }

	internal bool get_HasGetter() { }

	internal bool get_HasSetter() { }

	internal Nullable<JsonIgnoreCondition> get_IgnoreCondition() { }

	[CompilerGenerated]
	internal bool get_IgnoreDefaultValuesOnWrite() { }

	[CompilerGenerated]
	internal bool get_IgnoreNullTokensOnRead() { }

	internal bool get_IgnoreReadOnlyMember() { }

	public bool get_IsExtensionData() { }

	[CompilerGenerated]
	internal bool get_IsForTypeInfo() { }

	public bool get_IsGetNullable() { }

	internal bool get_IsIgnored() { }

	internal bool get_IsPropertyTypeInfoConfigured() { }

	public bool get_IsRequired() { }

	public bool get_IsSetNullable() { }

	[CompilerGenerated]
	internal bool get_IsVirtual() { }

	internal JsonTypeInfo get_JsonTypeInfo() { }

	[CompilerGenerated]
	internal string get_MemberName() { }

	[CompilerGenerated]
	internal MemberTypes get_MemberType() { }

	public string get_Name() { }

	[CompilerGenerated]
	internal Byte[] get_NameAsUtf8Bytes() { }

	public Nullable<JsonNumberHandling> get_NumberHandling() { }

	public Nullable<JsonObjectCreationHandling> get_ObjectCreationHandling() { }

	[CompilerGenerated]
	public JsonSerializerOptions get_Options() { }

	public int get_Order() { }

	internal int get_PropertyIndex() { }

	[CompilerGenerated]
	public Type get_PropertyType() { }

	internal abstract bool get_PropertyTypeCanBeNull() { }

	public Action<Object, Object> get_Set() { }

	public Func<Object, Object, Boolean> get_ShouldSerialize() { }

	[CompilerGenerated]
	internal bool get_SrcGen_HasJsonInclude() { }

	[CompilerGenerated]
	internal bool get_SrcGen_IsPublic() { }

	internal abstract bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal abstract bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal static JsonPropertyInfo GetPropertyPlaceholder() { }

	internal abstract object GetValueAsObject(object obj) { }

	internal bool IsOverriddenOrShadowedBy(JsonPropertyInfo other) { }

	private bool NumberHandingIsApplicable() { }

	internal bool ReadJsonAndAddExtensionProperty(object obj, ref ReadStack state, ref Utf8JsonReader reader) { }

	internal abstract bool ReadJsonAndSetMember(object obj, ref ReadStack state, ref Utf8JsonReader reader) { }

	internal abstract bool ReadJsonAsObject(ref ReadStack state, ref Utf8JsonReader reader, out object value) { }

	internal bool ReadJsonExtensionDataValue(ref ReadStack state, ref Utf8JsonReader reader, out object value) { }

	[CompilerGenerated]
	internal void set_AssociatedParameter(JsonParameterInfo value) { }

	[NullableContext(2)]
	public void set_AttributeProvider(ICustomAttributeProvider value) { }

	[CompilerGenerated]
	private void set_CanDeserialize(bool value) { }

	[CompilerGenerated]
	private void set_CanDeserializeOrPopulate(bool value) { }

	[CompilerGenerated]
	private void set_CanSerialize(bool value) { }

	[NullableContext(2)]
	public void set_CustomConverter(JsonConverter value) { }

	[CompilerGenerated]
	private void set_DeclaringTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	private void set_EffectiveNumberHandling(Nullable<JsonNumberHandling> value) { }

	[CompilerGenerated]
	private void set_EffectiveObjectCreationHandling(JsonObjectCreationHandling value) { }

	[CompilerGenerated]
	private void set_EscapedNameSection(Byte[] value) { }

	internal void set_IgnoreCondition(Nullable<JsonIgnoreCondition> value) { }

	[CompilerGenerated]
	 void set_IgnoreDefaultValuesOnWrite(bool value) { }

	[CompilerGenerated]
	 void set_IgnoreNullTokensOnRead(bool value) { }

	[CompilerGenerated]
	private void set_IsConfigured(bool value) { }

	public void set_IsExtensionData(bool value) { }

	[CompilerGenerated]
	internal void set_IsForTypeInfo(bool value) { }

	public void set_IsGetNullable(bool value) { }

	public void set_IsRequired(bool value) { }

	public void set_IsSetNullable(bool value) { }

	[CompilerGenerated]
	internal void set_IsVirtual(bool value) { }

	internal void set_JsonTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	internal void set_MemberName(string value) { }

	[CompilerGenerated]
	internal void set_MemberType(MemberTypes value) { }

	public void set_Name(string value) { }

	[CompilerGenerated]
	private void set_NameAsUtf8Bytes(Byte[] value) { }

	public void set_NumberHandling(Nullable<JsonNumberHandling> value) { }

	public void set_ObjectCreationHandling(Nullable<JsonObjectCreationHandling> value) { }

	public void set_Order(int value) { }

	internal void set_PropertyIndex(int value) { }

	[CompilerGenerated]
	internal void set_SrcGen_HasJsonInclude(bool value) { }

	[CompilerGenerated]
	internal void set_SrcGen_IsPublic(bool value) { }

	abstract void SetGetter(Delegate getter) { }

	abstract void SetSetter(Delegate setter) { }

	abstract void SetShouldSerialize(Delegate predicate) { }

	internal bool TryGetPrePopulatedValue(ref ReadStack state) { }

	private void ValidateAndCachePropertyName() { }

	 void VerifyMutable() { }

}

