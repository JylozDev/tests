namespace System.Text.Json.Serialization.Metadata;

[Nullable(0)]
[NullableContext(1)]
public abstract class JsonParameterInfo
{
	[CompilerGenerated]
	private readonly int <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <HasDefaultValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly object <DefaultValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly object <EffectiveDefaultValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsMemberInitializer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly JsonPropertyInfo <MatchingProperty>k__BackingField; //Field offset: 0x40

	internal JsonConverter EffectiveConverter
	{
		internal get { } //Length: 27
	}

	[Nullable(2)]
	internal object EffectiveDefaultValue
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool HasDefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal bool IgnoreNullTokensOnRead
	{
		internal get { } //Length: 30
	}

	public bool IsMemberInitializer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsNullable
	{
		 get { } //Length: 30
	}

	internal bool IsRequiredParameter
	{
		internal get { } //Length: 17
	}

	internal Byte[] JsonNameAsUtf8Bytes
	{
		internal get { } //Length: 30
	}

	internal JsonTypeInfo JsonTypeInfo
	{
		internal get { } //Length: 78
	}

	internal JsonPropertyInfo MatchingProperty
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal Nullable<JsonNumberHandling> NumberHandling
	{
		internal get { } //Length: 30
	}

	internal JsonSerializerOptions Options
	{
		internal get { } //Length: 30
	}

	public Type ParameterType
	{
		 get { } //Length: 30
	}

	public int Position
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	internal bool ShouldDeserialize
	{
		internal get { } //Length: 110
	}

	internal JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo matchingProperty) { }

	internal JsonConverter get_EffectiveConverter() { }

	[CompilerGenerated]
	internal object get_EffectiveDefaultValue() { }

	[CompilerGenerated]
	public bool get_HasDefaultValue() { }

	internal bool get_IgnoreNullTokensOnRead() { }

	[CompilerGenerated]
	public bool get_IsMemberInitializer() { }

	public bool get_IsNullable() { }

	internal bool get_IsRequiredParameter() { }

	internal Byte[] get_JsonNameAsUtf8Bytes() { }

	internal JsonTypeInfo get_JsonTypeInfo() { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_MatchingProperty() { }

	[CompilerGenerated]
	public string get_Name() { }

	internal Nullable<JsonNumberHandling> get_NumberHandling() { }

	internal JsonSerializerOptions get_Options() { }

	public Type get_ParameterType() { }

	[CompilerGenerated]
	public int get_Position() { }

	internal bool get_ShouldDeserialize() { }

	[CompilerGenerated]
	 void set_EffectiveDefaultValue(object value) { }

}

