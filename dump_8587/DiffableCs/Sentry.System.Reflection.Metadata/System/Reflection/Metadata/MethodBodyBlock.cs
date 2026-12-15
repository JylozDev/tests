namespace System.Reflection.Metadata;

internal sealed class MethodBodyBlock
{
	private const byte ILTinyFormat = 2; //Field offset: 0x0
	private const byte ILFatFormat = 3; //Field offset: 0x0
	private const byte ILFormatMask = 3; //Field offset: 0x0
	private const int ILTinyFormatSizeShift = 2; //Field offset: 0x0
	private const byte ILMoreSects = 8; //Field offset: 0x0
	private const byte ILInitLocals = 16; //Field offset: 0x0
	private const byte ILFatFormatHeaderSize = 3; //Field offset: 0x0
	private const int ILFatFormatHeaderSizeShift = 4; //Field offset: 0x0
	private const byte SectEHTable = 1; //Field offset: 0x0
	private const byte SectFatFormat = 64; //Field offset: 0x0
	private readonly MemoryBlock _il; //Field offset: 0x10
	private readonly int _size; //Field offset: 0x20
	private readonly ushort _maxStack; //Field offset: 0x24
	private readonly bool _localVariablesInitialized; //Field offset: 0x26
	private readonly StandaloneSignatureHandle _localSignature; //Field offset: 0x28
	private readonly ImmutableArray<ExceptionRegion> _exceptionRegions; //Field offset: 0x30

	public ImmutableArray<ExceptionRegion> ExceptionRegions
	{
		 get { } //Length: 5
	}

	public StandaloneSignatureHandle LocalSignature
	{
		 get { } //Length: 4
	}

	public bool LocalVariablesInitialized
	{
		 get { } //Length: 5
	}

	public int MaxStack
	{
		 get { } //Length: 5
	}

	public int Size
	{
		 get { } //Length: 4
	}

	private MethodBodyBlock(bool localVariablesInitialized, ushort maxStack, StandaloneSignatureHandle localSignatureHandle, MemoryBlock il, ImmutableArray<ExceptionRegion> exceptionRegions, int size) { }

	[NullableContext(1)]
	public static MethodBodyBlock Create(BlobReader reader) { }

	public ImmutableArray<ExceptionRegion> get_ExceptionRegions() { }

	public StandaloneSignatureHandle get_LocalSignature() { }

	public bool get_LocalVariablesInitialized() { }

	public int get_MaxStack() { }

	public int get_Size() { }

	[NullableContext(2)]
	public Byte[] GetILBytes() { }

	public ImmutableArray<Byte> GetILContent() { }

	public BlobReader GetILReader() { }

	private static ImmutableArray<ExceptionRegion> ReadFatExceptionHandlers(ref BlobReader memReader, int count) { }

	private static ImmutableArray<ExceptionRegion> ReadSmallExceptionHandlers(ref BlobReader memReader, int count) { }

}

