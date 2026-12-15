namespace Framework.Core.BinaryStream;

public class BinaryReadStream : IBinaryReadStream
{
	private readonly ReadOnlyMemory<Byte> _buffer; //Field offset: 0x10
	private readonly int _readBitsCountOffset; //Field offset: 0x20
	private int _curBytePos; //Field offset: 0x24
	private int _remainingSpaceInBitsBuffer; //Field offset: 0x28
	private ulong _bitsBuffer; //Field offset: 0x30

	public override int ReadBitsCount
	{
		 get { } //Length: 13
	}

	public BinaryReadStream(ReadOnlyMemory<Byte> buffer) { }

	private BinaryReadStream(ReadOnlyMemory<Byte> buffer, int curBytePos, int remainingSpaceInBitsBuffer, ulong bitsBuffer, int readBitsCountOffset) { }

	private static int CalculateReadBitsCount(int curBytePos, int remainingSpaceInBitsBuffer) { }

	private void FillBitsBufferFull() { }

	public override int get_ReadBitsCount() { }

	[NullableContext(1)]
	public override IBinaryReadStream GetPointer() { }

	private bool TryFillBitsBuffer(out int bitsBufferBitsLoaded) { }

	private bool TryFillBitsBufferPart(out int bitsBufferBytePos) { }

	public override bool TryReadBool(out bool value) { }

	public override bool TryReadByte(out byte value, byte minValue, byte maxValue) { }

	public override bool TryReadByte(out byte value) { }

	public override bool TryReadBytes(out ReadOnlySpan<Byte>& value) { }

	public override bool TryReadBytes(out ReadOnlySpan<Byte>& value, int maxLength) { }

	public override bool TryReadDouble(out double value) { }

	public override bool TryReadFloat(out float value) { }

	public override bool TryReadInt(out int value) { }

	public override bool TryReadInt(out int value, int minValue, int maxValue) { }

	private bool TryReadInternal(byte bitCount, out ulong value) { }

	public override bool TryReadLong(out long value, long minValue, long maxValue) { }

	public override bool TryReadLong(out long value) { }

	public override bool TryReadShort(out short value) { }

	public override bool TryReadShort(out short value, short minValue, short maxValue) { }

	[NullableContext(1)]
	public override bool TryReadString(out string value, int maxLength) { }

	[NullableContext(1)]
	public override bool TryReadString(out string value) { }

}

