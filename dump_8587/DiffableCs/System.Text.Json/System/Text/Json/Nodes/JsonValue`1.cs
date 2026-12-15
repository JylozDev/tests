namespace System.Text.Json.Nodes;

[DebuggerDisplay("{ToJsonString(),nq}")]
[DebuggerTypeProxy(typeof(DebugView))]
internal abstract class JsonValue : JsonValue
{
	[DebuggerDisplay("{Json,nq}")]
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{

	}

	private static readonly Nullable<JsonValueKind> s_valueKind; //Field offset: 0x0
	internal readonly TValue Value; //Field offset: 0x0

	private static JsonValue`1() { }

	protected JsonValue`1(TValue value, Nullable<JsonNodeOptions> options) { }

	private static Nullable<JsonValueKind> DetermineValueKindForType(Type type) { }

	public virtual T GetValue() { }

	public virtual bool TryGetValue(out T value) { }

}

