namespace System.Reflection.Internal;

internal abstract class AbstractMemoryBlock : IDisposable
{

	public abstract Byte* Pointer
	{
		 get { } //Length: 0
	}

	public abstract int Size
	{
		 get { } //Length: 0
	}

	protected AbstractMemoryBlock() { }

	public abstract void Dispose() { }

	public abstract Byte* get_Pointer() { }

	public abstract int get_Size() { }

	public override ImmutableArray<Byte> GetContentUnchecked(int start, int length) { }

	public BlobReader GetReader() { }

}

