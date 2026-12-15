namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpValueOptionConverter : JsonConverter<TValueOption>
{
	private readonly JsonConverter<TElement> _elementConverter; //Field offset: 0x0
	private readonly StructGetter<TValueOption, TElement> _optionValueGetter; //Field offset: 0x0
	private readonly Func<TElement, TValueOption> _optionConstructor; //Field offset: 0x0

	internal virtual Type ElementType
	{
		internal get { } //Length: 56
	}

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	internal virtual JsonConverter NullableElementConverter
	{
		internal get { } //Length: 5
	}

	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpValueOptionConverter`2(JsonConverter<TElement> elementConverter) { }

	internal virtual Type get_ElementType() { }

	public virtual bool get_HandleNull() { }

	internal virtual JsonConverter get_NullableElementConverter() { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out TValueOption value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options, ref WriteStack state) { }

	public virtual TValueOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	public virtual void Write(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options) { }

}

