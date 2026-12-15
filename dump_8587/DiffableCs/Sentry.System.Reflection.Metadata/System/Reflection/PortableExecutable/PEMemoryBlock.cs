namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct PEMemoryBlock
{
	private readonly AbstractMemoryBlock _block; //Field offset: 0x0
	private readonly int _offset; //Field offset: 0x8

	public int Length
	{
		 get { } //Length: 184
	}

	public Byte* Pointer
	{
		 get { } //Length: 58
	}

	[NullableContext(1)]
	internal PEMemoryBlock(AbstractMemoryBlock block, int offset = 0) { }

	public int get_Length() { }

	public Byte* get_Pointer() { }

	public ImmutableArray<Byte> GetContent() { }

	public ImmutableArray<Byte> GetContent(int start, int length) { }

	public BlobReader GetReader() { }

	public BlobReader GetReader(int start, int length) { }

}

