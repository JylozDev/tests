namespace Sentry;

[IsReadOnly]
public struct SentryId : IEquatable<SentryId>, ISentryJsonSerializable
{
	private const int HexCharsPerByte = 2; //Field offset: 0x0
	private static readonly int ByteCount; //Field offset: 0x0
	private static readonly int HexCharCount; //Field offset: 0x4
	public static readonly SentryId Empty; //Field offset: 0x8
	private readonly Guid _guid; //Field offset: 0x0

	private static SentryId() { }

	public SentryId(Guid guid) { }

	public static SentryId Create() { }

	public override bool Equals(SentryId other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public static SentryId FromJson(JsonElement json) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SentryId left, SentryId right) { }

	public static Guid op_Implicit(SentryId sentryId) { }

	public static SentryId op_Implicit(Guid guid) { }

	public static bool op_Inequality(SentryId left, SentryId right) { }

	[NullableContext(1)]
	public static SentryId Parse(string value) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	internal bool TryFormat(Span<Char> destination) { }

	internal bool TryWriteBytes(Span<Byte> destination) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

