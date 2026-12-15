namespace System.Text.Json.Nodes;

[DebuggerDisplay("{ToJsonString(),nq}")]
[DebuggerTypeProxy(typeof(DebugView))]
internal abstract class JsonValue : JsonValue
{
	[DebuggerDisplay("{Json,nq}")]
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		public JsonValue<TValue> _node; //Field offset: 0x0

		public string Json
		{
			 get { } //Length: 32
		}

		public string Path
		{
			 get { } //Length: 29
		}

		public TValue Value
		{
			 get { } //Length: 169
		}

		public DebugView(JsonValue<TValue> node) { }

		public string get_Json() { }

		public string get_Path() { }

		public TValue get_Value() { }

	}

	internal readonly TValue Value; //Field offset: 0x0

	protected JsonValue`1(TValue value, Nullable<JsonNodeOptions> options = null) { }

	internal TypeToConvert ConvertJsonElement() { }

	internal virtual bool DeepEqualsCore(JsonNode otherNode) { }

	public virtual T GetValue() { }

	internal virtual JsonValueKind GetValueKindCore() { }

	internal bool TryConvertJsonElement(out TypeToConvert result) { }

	public virtual bool TryGetValue(out T value) { }

}

