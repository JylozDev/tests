namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfJsonString : JsonValue
{
	[CompilerGenerated]
	private sealed class <>c__6
	{
		public static readonly <>c__6<T> <>9; //Field offset: 0x0
		public static WriteCallback<JsonElement> <>9__6_0; //Field offset: 0x0

		private static <>c__6`1() { }

		public <>c__6`1() { }

		internal JsonElement <TryGetValue>b__6_0(ReadOnlySpan<Byte> serialized) { }

	}

	private readonly ReadOnlyMemory<Byte> _value; //Field offset: 0x20

	internal JsonValueOfJsonString(ReadOnlyMemory<Byte> utf8String, Nullable<JsonNodeOptions> options) { }

	public virtual T GetValue() { }

	virtual JsonValueKind GetValueKindCore() { }

	public virtual bool TryGetValue(out T value) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

