namespace Sentry;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct SpanId : IEquatable<SpanId>, ISentryJsonSerializable
{
	private const int ByteCount = 8; //Field offset: 0x0
	private const int HexCharsPerByte = 2; //Field offset: 0x0
	private const int HexCharCount = 16; //Field offset: 0x0
	private static readonly Char[] HexChars; //Field offset: 0x0
	private static readonly RandomValuesFactory Random; //Field offset: 0x8
	public static readonly SpanId Empty; //Field offset: 0x10
	private readonly long _value; //Field offset: 0x0

	private static SpanId() { }

	public SpanId(string value) { }

	public SpanId(long value) { }

	public static SpanId Create() { }

	public override bool Equals(SpanId other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public static SpanId FromJson(JsonElement json) { }

	public virtual int GetHashCode() { }

	private long GetValue() { }

	public static bool op_Equality(SpanId left, SpanId right) { }

	public static string op_Implicit(SpanId id) { }

	public static bool op_Inequality(SpanId left, SpanId right) { }

	public static SpanId Parse(string value) { }

	public virtual string ToString() { }

	[NullableContext(0)]
	internal bool TryFormat(Span<Char> destination) { }

	[NullableContext(0)]
	internal bool TryWriteBytes(Span<Byte> destination) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

