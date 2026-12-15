namespace CommunityToolkit.HighPerformance.Buffers.Internals;

internal sealed class StringMemoryManager : MemoryManager<TTo>, IMemoryManager
{
	[Nullable(1)]
	private readonly string text; //Field offset: 0x0
	private readonly int offset; //Field offset: 0x0
	private readonly int length; //Field offset: 0x0

	[NullableContext(1)]
	public StringMemoryManager`1(string text, int offset, int length) { }

	protected virtual void Dispose(bool disposing) { }

	public override Memory<T> GetMemory(int offset, int length) { }

	public virtual Span<TTo> GetSpan() { }

	public virtual MemoryHandle Pin(int elementIndex = 0) { }

	private static void ThrowArgumentOutOfRangeExceptionForInvalidIndex() { }

	public virtual void Unpin() { }

}

