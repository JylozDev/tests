namespace Framework.Core.BinaryStream;

public interface IBinaryWriteStream
{

	public void WriteBool(bool value) { }

	public void WriteByte(byte value, byte minValue, byte maxValue) { }

	public void WriteByte(byte value) { }

	public void WriteBytes(ReadOnlySpan<Byte> value, int maxLength) { }

	public void WriteBytes(ReadOnlySpan<Byte> value) { }

	public void WriteDouble(double value) { }

	public void WriteFloat(float value) { }

	public void WriteInt(int value, int minValue, int maxValue) { }

	public void WriteInt(int value) { }

	public void WriteLong(long value, long minValue, long maxValue) { }

	public void WriteLong(long value) { }

	public void WriteShort(short value, short minValue, short maxValue) { }

	public void WriteShort(short value) { }

	[NullableContext(1)]
	public void WriteString(string value, int maxLength) { }

	[NullableContext(1)]
	public void WriteString(string value) { }

}

