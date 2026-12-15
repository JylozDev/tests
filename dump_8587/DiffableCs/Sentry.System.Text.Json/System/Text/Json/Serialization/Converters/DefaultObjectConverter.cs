namespace System.Text.Json.Serialization.Converters;

internal sealed class DefaultObjectConverter : ObjectConverter
{

	public DefaultObjectConverter() { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out object value) { }

	public virtual object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

}

