namespace System.Text.Json.Serialization.Converters;

internal sealed class SlimObjectConverter : ObjectConverter
{
	private readonly IJsonTypeInfoResolver _originatingResolver; //Field offset: 0x38

	public SlimObjectConverter(IJsonTypeInfoResolver originatingResolver) { }

	public virtual object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

}

