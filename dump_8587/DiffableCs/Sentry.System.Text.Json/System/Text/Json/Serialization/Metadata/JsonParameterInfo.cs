namespace System.Text.Json.Serialization.Metadata;

internal abstract class JsonParameterInfo
{
	[CompilerGenerated]
	private readonly object <DefaultValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IgnoreNullTokensOnRead>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly JsonSerializerOptions <Options>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Byte[] <NameAsUtf8Bytes>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Nullable<JsonNumberHandling> <NumberHandling>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <Position>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Type <ParameterType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <ShouldDeserialize>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly JsonPropertyInfo <MatchingProperty>k__BackingField; //Field offset: 0x50

	public object DefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public JsonConverter EffectiveConverter
	{
		 get { } //Length: 27
	}

	public bool IgnoreNullTokensOnRead
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonTypeInfo JsonTypeInfo
	{
		 get { } //Length: 78
	}

	public JsonPropertyInfo MatchingProperty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Byte[] NameAsUtf8Bytes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<JsonNumberHandling> NumberHandling
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonSerializerOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Type ParameterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Position
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool ShouldDeserialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo matchingProperty) { }

	[CompilerGenerated]
	public object get_DefaultValue() { }

	public JsonConverter get_EffectiveConverter() { }

	[CompilerGenerated]
	public bool get_IgnoreNullTokensOnRead() { }

	public JsonTypeInfo get_JsonTypeInfo() { }

	[CompilerGenerated]
	public JsonPropertyInfo get_MatchingProperty() { }

	[CompilerGenerated]
	public Byte[] get_NameAsUtf8Bytes() { }

	[CompilerGenerated]
	public Nullable<JsonNumberHandling> get_NumberHandling() { }

	[CompilerGenerated]
	public JsonSerializerOptions get_Options() { }

	[CompilerGenerated]
	public Type get_ParameterType() { }

	[CompilerGenerated]
	public int get_Position() { }

	[CompilerGenerated]
	public bool get_ShouldDeserialize() { }

	[CompilerGenerated]
	 void set_DefaultValue(object value) { }

}

