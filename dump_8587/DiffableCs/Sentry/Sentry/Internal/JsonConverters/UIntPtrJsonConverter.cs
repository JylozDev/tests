namespace Sentry.Internal.JsonConverters;

[Nullable(0)]
[NullableContext(1)]
internal class UIntPtrJsonConverter : JsonConverter<UIntPtr>
{

	public UIntPtrJsonConverter() { }

	public virtual UIntPtr Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, UIntPtr value, JsonSerializerOptions options) { }

}

