namespace Framework.Core.BinaryStream;

[NullableContext(1)]
public interface IBinaryReadStream
{

	public int ReadBitsCount
	{
		 get { } //Length: 0
	}

	public int get_ReadBitsCount() { }

	public IBinaryReadStream GetPointer() { }

	public bool TryReadBool(out bool value) { }

	public bool TryReadByte(out byte value, byte minValue, byte maxValue) { }

	public bool TryReadByte(out byte value) { }

	[NullableContext(0)]
	public bool TryReadBytes(out ReadOnlySpan<Byte>& value, int maxLength) { }

	[NullableContext(0)]
	public bool TryReadBytes(out ReadOnlySpan<Byte>& value) { }

	public bool TryReadDouble(out double value) { }

	public bool TryReadFloat(out float value) { }

	public bool TryReadInt(out int value, int minValue, int maxValue) { }

	public bool TryReadInt(out int value) { }

	public bool TryReadLong(out long value, long minValue, long maxValue) { }

	public bool TryReadLong(out long value) { }

	public bool TryReadShort(out short value, short minValue, short maxValue) { }

	public bool TryReadShort(out short value) { }

	public bool TryReadString(out string value, int maxLength) { }

	public bool TryReadString(out string value) { }

}

