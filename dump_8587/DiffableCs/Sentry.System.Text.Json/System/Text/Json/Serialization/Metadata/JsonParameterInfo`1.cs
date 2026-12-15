namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonParameterInfo : JsonParameterInfo
{
	[CompilerGenerated]
	private readonly JsonPropertyInfo<T> <MatchingProperty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <DefaultValue>k__BackingField; //Field offset: 0x0

	public T DefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public JsonConverter<T> EffectiveConverter
	{
		 get { } //Length: 30
	}

	public JsonPropertyInfo<T> MatchingProperty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonParameterInfo`1(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo<T> matchingPropertyInfo) { }

	[CompilerGenerated]
	public T get_DefaultValue() { }

	public JsonConverter<T> get_EffectiveConverter() { }

	[CompilerGenerated]
	public JsonPropertyInfo<T> get_MatchingProperty() { }

}

