namespace System.Reflection.Internal;

internal sealed class ByteArrayMemoryBlock : AbstractMemoryBlock
{
	private ByteArrayMemoryProvider _provider; //Field offset: 0x10
	private readonly int _start; //Field offset: 0x18
	private readonly int _size; //Field offset: 0x1C

	public virtual Byte* Pointer
	{
		 get { } //Length: 211
	}

	public virtual int Size
	{
		 get { } //Length: 4
	}

	[NullableContext(1)]
	internal ByteArrayMemoryBlock(ByteArrayMemoryProvider provider, int start, int size) { }

	public virtual void Dispose() { }

	public virtual Byte* get_Pointer() { }

	public virtual int get_Size() { }

	public virtual ImmutableArray<Byte> GetContentUnchecked(int start, int length) { }

}

