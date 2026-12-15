namespace Framework.Utility.CsvWriter;

[IsByRefLike]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct CsvWriter
{
	private const int _byteMaxLength = 3; //Field offset: 0x0
	private const int _shortMaxLength = 6; //Field offset: 0x0
	private const int _intMaxLength = 11; //Field offset: 0x0
	private const int _longMaxLength = 20; //Field offset: 0x0
	private const int _floatMaxLength = 16; //Field offset: 0x0
	private const int _doubleMaxLength = 24; //Field offset: 0x0
	private readonly IBufferWriter<Byte> _writer; //Field offset: 0x0
	private bool _isFirst; //Field offset: 0x8

	public CsvWriter(IBufferWriter<Byte> writer) { }

	private void AppendComma() { }

	public void EndRecord() { }

	public void Write(bool value) { }

	public void Write(byte value) { }

	public void Write(short value) { }

	public void Write(int value) { }

	public void Write(long value) { }

	public void Write(float value) { }

	public void Write(double value) { }

	public void Write(string value) { }

	private void WriteAscii(string value) { }

	private void WriteAscii(char value) { }

	[NullableContext(0)]
	private void WriteUtf8(ReadOnlySpan<Char> chars) { }

}

