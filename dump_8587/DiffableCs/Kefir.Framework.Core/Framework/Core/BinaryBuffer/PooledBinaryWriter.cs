namespace Framework.Core.BinaryBuffer;

[IsByRefLike]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct PooledBinaryWriter
{
	private readonly ArrayPool<Byte> _pool; //Field offset: 0x0
	[Nullable(2)]
	private Byte[] _array; //Field offset: 0x8
	[Nullable(0)]
	private Span<Byte> _span; //Field offset: 0x10
	private int _position; //Field offset: 0x20

	public PooledBinaryWriter(int size) { }

	public PooledBinaryWriter(ArrayPool<Byte> pool, int size) { }

	private void Clear() { }

	public IMemoryOwner<Byte> Detach() { }

	public void Dispose() { }

	public void WriteByte(byte value) { }

	public void WriteInt(int value) { }

	[NullableContext(0)]
	public void WriteSpan(ReadOnlySpan<Byte> span) { }

	public void WriteString(string value) { }

}

