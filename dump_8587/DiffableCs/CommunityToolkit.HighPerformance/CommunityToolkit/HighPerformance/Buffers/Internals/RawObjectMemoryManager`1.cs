namespace CommunityToolkit.HighPerformance.Buffers.Internals;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class RawObjectMemoryManager : MemoryManager<T>
{
	private readonly object instance; //Field offset: 0x0
	private readonly IntPtr offset; //Field offset: 0x0
	private readonly int length; //Field offset: 0x0

	public RawObjectMemoryManager`1(object instance, IntPtr offset, int length) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual Span<T> GetSpan() { }

	public virtual MemoryHandle Pin(int elementIndex = 0) { }

	private static void ThrowArgumentOutOfRangeExceptionForInvalidElementIndex() { }

	public virtual void Unpin() { }

}

