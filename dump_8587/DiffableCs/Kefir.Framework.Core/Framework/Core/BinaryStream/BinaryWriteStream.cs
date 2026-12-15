namespace Framework.Core.BinaryStream;

public abstract class BinaryWriteStream : IBinaryWriteStream
{
	[Nullable(1)]
	private readonly IBufferProvider<Byte> _bufferProvider; //Field offset: 0x10
	private int _curBitsBufferBytePos; //Field offset: 0x18
	private int _curBytePos; //Field offset: 0x1C
	private int _curBitPos; //Field offset: 0x20
	private ulong _bitsBuffer; //Field offset: 0x28

	[NullableContext(1)]
	protected BinaryWriteStream(IBufferProvider<Byte> bufferProvider) { }

	protected void Flush() { }

	private int GetByteLength() { }

	private static int NeedToWriteBitsBufferByteCount(int bitCount) { }

	protected void Reset() { }

	private void WriteBitsBufferTail(Span<Byte> destination) { }

	private void WriteBitsBufferToStreamBuffer() { }

	public override void WriteBool(bool value) { }

	public override void WriteByte(byte value) { }

	public override void WriteByte(byte value, byte minValue, byte maxValue) { }

	public override void WriteBytes(ReadOnlySpan<Byte> value, int maxLength) { }

	public override void WriteBytes(ReadOnlySpan<Byte> value) { }

	public override void WriteDouble(double value) { }

	public override void WriteFloat(float value) { }

	public override void WriteInt(int value) { }

	public override void WriteInt(int value, int minValue, int maxValue) { }

	private void WriteInternal(ulong value, byte bitCount) { }

	public override void WriteLong(long value, long minValue, long maxValue) { }

	public override void WriteLong(long value) { }

	public override void WriteShort(short value) { }

	public override void WriteShort(short value, short minValue, short maxValue) { }

	[NullableContext(1)]
	public override void WriteString(string value, int maxLength) { }

	[NullableContext(1)]
	public override void WriteString(string value) { }

}

