namespace CommunityToolkit.HighPerformance.Buffers.Internals;

internal sealed class ArrayMemoryManager : MemoryManager<TTo>, IMemoryManager
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	private readonly TFrom[] array; //Field offset: 0x0
	private readonly int offset; //Field offset: 0x0
	private readonly int length; //Field offset: 0x0

	public ArrayMemoryManager`2(TFrom[] array, int offset, int length) { }

	protected virtual void Dispose(bool disposing) { }

	public override Memory<T> GetMemory(int offset, int length) { }

	public virtual Span<TTo> GetSpan() { }

	public virtual MemoryHandle Pin(int elementIndex = 0) { }

	private static void ThrowArgumentOutOfRangeExceptionForInvalidIndex() { }

	public virtual void Unpin() { }

}

