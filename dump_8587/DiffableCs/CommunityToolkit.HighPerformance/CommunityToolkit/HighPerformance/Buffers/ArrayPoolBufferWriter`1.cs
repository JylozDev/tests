namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[Nullable(0)]
[NullableContext(1)]
public sealed class ArrayPoolBufferWriter : IBuffer<T>, IBufferWriter<T>, IMemoryOwner<T>, IDisposable
{
	private const int DefaultInitialBufferSize = 256; //Field offset: 0x0
	private readonly ArrayPool<T> pool; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private T[] array; //Field offset: 0x0
	private int index; //Field offset: 0x0

	public override int Capacity
	{
		 get { } //Length: 50
	}

	public override int FreeCapacity
	{
		 get { } //Length: 53
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private override Memory<T> System.Buffers.IMemoryOwner<T>.Memory
	{
		private get { } //Length: 223
	}

	public override int WrittenCount
	{
		 get { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override ReadOnlyMemory<T> WrittenMemory
	{
		 get { } //Length: 153
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override ReadOnlySpan<T> WrittenSpan
	{
		 get { } //Length: 211
	}

	public ArrayPoolBufferWriter`1() { }

	public ArrayPoolBufferWriter`1(ArrayPool<T> pool) { }

	public ArrayPoolBufferWriter`1(int initialCapacity) { }

	public ArrayPoolBufferWriter`1(ArrayPool<T> pool, int initialCapacity) { }

	public override void Advance(int count) { }

	private void CheckBufferAndEnsureCapacity(int sizeHint) { }

	public override void Clear() { }

	public ArraySegment<T> DangerousGetArray() { }

	public override void Dispose() { }

	public override int get_Capacity() { }

	public override int get_FreeCapacity() { }

	public override int get_WrittenCount() { }

	public override ReadOnlyMemory<T> get_WrittenMemory() { }

	public override ReadOnlySpan<T> get_WrittenSpan() { }

	public override Memory<T> GetMemory(int sizeHint = 0) { }

	public override Span<T> GetSpan(int sizeHint = 0) { }

	private void ResizeBuffer(int sizeHint) { }

	private override Memory<T> System.Buffers.IMemoryOwner<T>.get_Memory() { }

	private static void ThrowArgumentExceptionForAdvancedTooFar() { }

	private static void ThrowArgumentOutOfRangeExceptionForNegativeCount() { }

	private static void ThrowArgumentOutOfRangeExceptionForNegativeSizeHint() { }

	private static void ThrowObjectDisposedException() { }

	public virtual string ToString() { }

}

