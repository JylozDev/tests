namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
internal sealed class JsonSourceGenerationOptionsAttribute : JsonAttribute
{
	[CompilerGenerated]
	private bool <AllowTrailingCommas>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type[] <Converters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <DefaultBufferSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private JsonIgnoreCondition <DefaultIgnoreCondition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private JsonKnownNamingPolicy <DictionaryKeyPolicy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IgnoreReadOnlyFields>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IgnoreReadOnlyProperties>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private bool <IncludeFields>k__BackingField; //Field offset: 0x2E
	[CompilerGenerated]
	private int <MaxDepth>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private JsonNumberHandling <NumberHandling>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private JsonObjectCreationHandling <PreferredObjectCreationHandling>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <PropertyNameCaseInsensitive>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private JsonKnownNamingPolicy <PropertyNamingPolicy>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private JsonCommentHandling <ReadCommentHandling>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private JsonUnknownTypeHandling <UnknownTypeHandling>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private JsonUnmappedMemberHandling <UnmappedMemberHandling>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private bool <WriteIndented>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private JsonSourceGenerationMode <GenerationMode>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <UseStringEnumConverter>k__BackingField; //Field offset: 0x58

	public bool AllowTrailingCommas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Type[] Converters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int DefaultBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonIgnoreCondition DefaultIgnoreCondition
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonKnownNamingPolicy DictionaryKeyPolicy
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonSourceGenerationMode GenerationMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IgnoreReadOnlyFields
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IgnoreReadOnlyProperties
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IncludeFields
	{
		[CompilerGenerated]
		 get { } //Length: 1241
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MaxDepth
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonNumberHandling NumberHandling
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonObjectCreationHandling PreferredObjectCreationHandling
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool PropertyNameCaseInsensitive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonKnownNamingPolicy PropertyNamingPolicy
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonCommentHandling ReadCommentHandling
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonUnknownTypeHandling UnknownTypeHandling
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonUnmappedMemberHandling UnmappedMemberHandling
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool UseStringEnumConverter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool WriteIndented
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonSourceGenerationOptionsAttribute() { }

	public JsonSourceGenerationOptionsAttribute(JsonSerializerDefaults defaults) { }

	[CompilerGenerated]
	public bool get_AllowTrailingCommas() { }

	[CompilerGenerated]
	public Type[] get_Converters() { }

	[CompilerGenerated]
	public int get_DefaultBufferSize() { }

	[CompilerGenerated]
	public JsonIgnoreCondition get_DefaultIgnoreCondition() { }

	[CompilerGenerated]
	public JsonKnownNamingPolicy get_DictionaryKeyPolicy() { }

	[CompilerGenerated]
	public JsonSourceGenerationMode get_GenerationMode() { }

	[CompilerGenerated]
	public bool get_IgnoreReadOnlyFields() { }

	[CompilerGenerated]
	public bool get_IgnoreReadOnlyProperties() { }

	[CompilerGenerated]
	public bool get_IncludeFields() { }

	[CompilerGenerated]
	public int get_MaxDepth() { }

	[CompilerGenerated]
	public JsonNumberHandling get_NumberHandling() { }

	[CompilerGenerated]
	public JsonObjectCreationHandling get_PreferredObjectCreationHandling() { }

	[CompilerGenerated]
	public bool get_PropertyNameCaseInsensitive() { }

	[CompilerGenerated]
	public JsonKnownNamingPolicy get_PropertyNamingPolicy() { }

	[CompilerGenerated]
	public JsonCommentHandling get_ReadCommentHandling() { }

	[CompilerGenerated]
	public JsonUnknownTypeHandling get_UnknownTypeHandling() { }

	[CompilerGenerated]
	public JsonUnmappedMemberHandling get_UnmappedMemberHandling() { }

	[CompilerGenerated]
	public bool get_UseStringEnumConverter() { }

	[CompilerGenerated]
	public bool get_WriteIndented() { }

	[CompilerGenerated]
	public void set_AllowTrailingCommas(bool value) { }

	[CompilerGenerated]
	public void set_Converters(Type[] value) { }

	[CompilerGenerated]
	public void set_DefaultBufferSize(int value) { }

	[CompilerGenerated]
	public void set_DefaultIgnoreCondition(JsonIgnoreCondition value) { }

	[CompilerGenerated]
	public void set_DictionaryKeyPolicy(JsonKnownNamingPolicy value) { }

	[CompilerGenerated]
	public void set_GenerationMode(JsonSourceGenerationMode value) { }

	[CompilerGenerated]
	public void set_IgnoreReadOnlyFields(bool value) { }

	[CompilerGenerated]
	public void set_IgnoreReadOnlyProperties(bool value) { }

	[CompilerGenerated]
	public void set_IncludeFields(bool value) { }

	[CompilerGenerated]
	public void set_MaxDepth(int value) { }

	[CompilerGenerated]
	public void set_NumberHandling(JsonNumberHandling value) { }

	[CompilerGenerated]
	public void set_PreferredObjectCreationHandling(JsonObjectCreationHandling value) { }

	[CompilerGenerated]
	public void set_PropertyNameCaseInsensitive(bool value) { }

	[CompilerGenerated]
	public void set_PropertyNamingPolicy(JsonKnownNamingPolicy value) { }

	[CompilerGenerated]
	public void set_ReadCommentHandling(JsonCommentHandling value) { }

	[CompilerGenerated]
	public void set_UnknownTypeHandling(JsonUnknownTypeHandling value) { }

	[CompilerGenerated]
	public void set_UnmappedMemberHandling(JsonUnmappedMemberHandling value) { }

	[CompilerGenerated]
	public void set_UseStringEnumConverter(bool value) { }

	[CompilerGenerated]
	public void set_WriteIndented(bool value) { }

}

