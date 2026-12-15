namespace System.Reflection.Internal;

internal sealed class ByteArrayMemoryProvider : MemoryBlockProvider
{
	private readonly ImmutableArray<Byte> _array; //Field offset: 0x10
	private PinnedObject _pinned; //Field offset: 0x18

	public ImmutableArray<Byte> Array
	{
		 get { } //Length: 5
	}

	internal Byte* Pointer
	{
		internal get { } //Length: 181
	}

	public virtual int Size
	{
		 get { } //Length: 102
	}

	public ByteArrayMemoryProvider(ImmutableArray<Byte> array) { }

	protected virtual void Dispose(bool disposing) { }

	public ImmutableArray<Byte> get_Array() { }

	internal Byte* get_Pointer() { }

	public virtual int get_Size() { }

	[NullableContext(1)]
	protected virtual AbstractMemoryBlock GetMemoryBlockImpl(int start, int size) { }

	[NullableContext(1)]
	public virtual Stream GetStream(out StreamConstraints constraints) { }

}

