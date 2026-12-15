namespace Framework.Core.BinaryBuffer;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct SpanReader
{
	private readonly ReadOnlySpan<Byte> _span; //Field offset: 0x0
	private int _position; //Field offset: 0x10

	public SpanReader(ReadOnlySpan<Byte> span) { }

	public ReadOnlySpan<Byte> ReadRest() { }

	public bool TryReadByte(out byte value) { }

	public bool TryReadInt(out int value) { }

	[NullableContext(1)]
	public bool TryReadString(out string value) { }

}

