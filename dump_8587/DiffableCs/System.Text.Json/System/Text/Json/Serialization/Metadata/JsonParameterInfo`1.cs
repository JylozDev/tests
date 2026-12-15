namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonParameterInfo : JsonParameterInfo
{
	[CompilerGenerated]
	private readonly JsonPropertyInfo<T> <MatchingProperty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <EffectiveDefaultValue>k__BackingField; //Field offset: 0x0

	public JsonConverter<T> EffectiveConverter
	{
		 get { } //Length: 30
	}

	public T EffectiveDefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public JsonPropertyInfo<T> MatchingProperty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonParameterInfo`1(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo<T> matchingPropertyInfo) { }

	public JsonConverter<T> get_EffectiveConverter() { }

	[CompilerGenerated]
	public T get_EffectiveDefaultValue() { }

	[CompilerGenerated]
	public JsonPropertyInfo<T> get_MatchingProperty() { }

}

