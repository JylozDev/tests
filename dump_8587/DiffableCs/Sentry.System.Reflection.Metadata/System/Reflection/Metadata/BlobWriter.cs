namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal struct BlobWriter
{
	private readonly Byte[] _buffer; //Field offset: 0x0
	private readonly int _start; //Field offset: 0x8
	private readonly int _end; //Field offset: 0xC
	private int _position; //Field offset: 0x10

	public Blob Blob
	{
		 get { } //Length: 73
	}

	internal bool IsDefault
	{
		internal get { } //Length: 8
	}

	public int Length
	{
		 get { } //Length: 7
	}

	public int Offset
	{
		 get { } //Length: 7
		 set { } //Length: 36
	}

	public int RemainingBytes
	{
		 get { } //Length: 7
	}

	public BlobWriter(int size) { }

	public BlobWriter(Byte[] buffer) { }

	public BlobWriter(Blob blob) { }

	public BlobWriter(Byte[] buffer, int start, int count) { }

	private int Advance(int value) { }

	public void Align(int alignment) { }

	public void Clear() { }

	public bool ContentEquals(BlobWriter other) { }

	public Blob get_Blob() { }

	internal bool get_IsDefault() { }

	public int get_Length() { }

	public int get_Offset() { }

	public int get_RemainingBytes() { }

	public void PadTo(int offset) { }

	public void set_Offset(int value) { }

	public Byte[] ToArray() { }

	public Byte[] ToArray(int start, int byteCount) { }

	[NullableContext(0)]
	public ImmutableArray<Byte> ToImmutableArray() { }

	[NullableContext(0)]
	public ImmutableArray<Byte> ToImmutableArray(int start, int byteCount) { }

	public void WriteBoolean(bool value) { }

	public void WriteByte(byte value) { }

	public int WriteBytes(Stream source, int byteCount) { }

	[NullableContext(0)]
	public void WriteBytes(ImmutableArray<Byte> buffer) { }

	[NullableContext(0)]
	public void WriteBytes(ImmutableArray<Byte> buffer, int start, int byteCount) { }

	public void WriteBytes(Byte[] buffer) { }

	public void WriteBytes(Byte[] buffer, int start, int byteCount) { }

	[NullableContext(0)]
	public void WriteBytes(Byte* buffer, int byteCount) { }

	public void WriteBytes(BlobBuilder source) { }

	public void WriteBytes(byte value, int byteCount) { }

	private void WriteBytesUnchecked(Byte* buffer, int byteCount) { }

	public void WriteCompressedInteger(int value) { }

	public void WriteCompressedSignedInteger(int value) { }

	[NullableContext(2)]
	public void WriteConstant(object value) { }

	public void WriteDateTime(DateTime value) { }

	public void WriteDecimal(decimal value) { }

	public void WriteDouble(double value) { }

	public void WriteGuid(Guid value) { }

	public void WriteInt16(short value) { }

	public void WriteInt16BE(short value) { }

	public void WriteInt32(int value) { }

	public void WriteInt32BE(int value) { }

	public void WriteInt64(long value) { }

	public void WriteReference(int reference, bool isSmall) { }

	public void WriteSByte(sbyte value) { }

	[NullableContext(2)]
	public void WriteSerializedString(string str) { }

	public void WriteSingle(float value) { }

	public void WriteUInt16(ushort value) { }

	public void WriteUInt16BE(ushort value) { }

	public void WriteUInt32(uint value) { }

	public void WriteUInt32BE(uint value) { }

	public void WriteUInt64(ulong value) { }

	public void WriteUserString(string value) { }

	public void WriteUTF16(Char[] value) { }

	public void WriteUTF16(string value) { }

	public void WriteUTF8(string value, bool allowUnpairedSurrogates) { }

	private void WriteUTF8(string str, int start, int length, bool allowUnpairedSurrogates, bool prependSize) { }

}

