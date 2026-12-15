namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal struct BlobReader
{
	private static readonly Char[] s_nullCharArray; //Field offset: 0x0
	internal const int InvalidCompressedInteger = 2147483647; //Field offset: 0x0
	private static readonly UInt32[] s_corEncodeTokenArray; //Field offset: 0x8
	private readonly MemoryBlock _block; //Field offset: 0x0
	private readonly Byte* _endPointer; //Field offset: 0x10
	private Byte* _currentPointer; //Field offset: 0x18

	public Byte* CurrentPointer
	{
		 get { } //Length: 5
	}

	public int Length
	{
		 get { } //Length: 4
	}

	public int Offset
	{
		 get { } //Length: 6
		 set { } //Length: 49
	}

	public int RemainingBytes
	{
		 get { } //Length: 7
	}

	public Byte* StartPointer
	{
		 get { } //Length: 4
	}

	private static BlobReader() { }

	public BlobReader(Byte* buffer, int length) { }

	internal BlobReader(MemoryBlock block) { }

	public void Align(byte alignment) { }

	private void CheckBounds(int byteCount) { }

	private void CheckBounds(int offset, int byteCount) { }

	public Byte* get_CurrentPointer() { }

	public int get_Length() { }

	public int get_Offset() { }

	public int get_RemainingBytes() { }

	public Byte* get_StartPointer() { }

	private Byte* GetCurrentPointerAndAdvance(int length) { }

	private Byte* GetCurrentPointerAndAdvance1() { }

	[NullableContext(1)]
	internal string GetDebuggerDisplay() { }

	internal MemoryBlock GetMemoryBlockAt(int offset, int length) { }

	public int IndexOf(byte value) { }

	public BlobHandle ReadBlobHandle() { }

	public bool ReadBoolean() { }

	public byte ReadByte() { }

	[NullableContext(1)]
	public void ReadBytes(int byteCount, Byte[] buffer, int bufferOffset) { }

	[NullableContext(1)]
	public Byte[] ReadBytes(int byteCount) { }

	public char ReadChar() { }

	public int ReadCompressedInteger() { }

	private int ReadCompressedIntegerOrInvalid() { }

	public int ReadCompressedSignedInteger() { }

	[NullableContext(2)]
	public object ReadConstant(ConstantTypeCode typeCode) { }

	public DateTime ReadDateTime() { }

	public decimal ReadDecimal() { }

	public double ReadDouble() { }

	public Guid ReadGuid() { }

	public short ReadInt16() { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public sbyte ReadSByte() { }

	public SerializationTypeCode ReadSerializationTypeCode() { }

	[NullableContext(2)]
	public string ReadSerializedString() { }

	public SignatureHeader ReadSignatureHeader() { }

	public SignatureTypeCode ReadSignatureTypeCode() { }

	public float ReadSingle() { }

	public EntityHandle ReadTypeHandle() { }

	public ushort ReadUInt16() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	[NullableContext(1)]
	public string ReadUTF16(int byteCount) { }

	[NullableContext(1)]
	public string ReadUTF8(int byteCount) { }

	[NullableContext(1)]
	internal string ReadUtf8NullTerminated() { }

	public void Reset() { }

	public void set_Offset(int value) { }

	internal bool TryAlign(byte alignment) { }

	public bool TryReadCompressedInteger(out int value) { }

	public bool TryReadCompressedSignedInteger(out int value) { }

}

