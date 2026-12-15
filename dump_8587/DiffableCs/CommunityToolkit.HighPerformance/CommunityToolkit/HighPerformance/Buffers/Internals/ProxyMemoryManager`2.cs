namespace CommunityToolkit.HighPerformance.Buffers.Internals;

internal sealed class ProxyMemoryManager : MemoryManager<TTo>, IMemoryManager
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	private readonly MemoryManager<TFrom> memoryManager; //Field offset: 0x0
	private readonly int offset; //Field offset: 0x0
	private readonly int length; //Field offset: 0x0

	public ProxyMemoryManager`2(MemoryManager<TFrom> memoryManager, int offset, int length) { }

	protected virtual void Dispose(bool disposing) { }

	public override Memory<T> GetMemory(int offset, int length) { }

	public virtual Span<TTo> GetSpan() { }

	public virtual MemoryHandle Pin(int elementIndex = 0) { }

	private static void ThrowArgumentExceptionForInvalidAlignment() { }

	private static void ThrowArgumentExceptionForInvalidIndex() { }

	public virtual void Unpin() { }

}

