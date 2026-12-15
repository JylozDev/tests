namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[Nullable(0)]
[NullableContext(1)]
public sealed class MemoryOwner : IMemoryOwner<T>, IDisposable
{
	private readonly int start; //Field offset: 0x0
	private readonly int length; //Field offset: 0x0
	private readonly ArrayPool<T> pool; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private T[] array; //Field offset: 0x0

	public static MemoryOwner<T> Empty
	{
		 get { } //Length: 302
	}

	public int Length
	{
		 get { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override Memory<T> Memory
	{
		 get { } //Length: 138
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public Span<T> Span
	{
		 get { } //Length: 132
	}

	private MemoryOwner`1(int length, ArrayPool<T> pool, AllocationMode mode) { }

	private MemoryOwner`1(int start, int length, ArrayPool<T> pool, T[] array) { }

	public static MemoryOwner<T> Allocate(int size) { }

	public static MemoryOwner<T> Allocate(int size, ArrayPool<T> pool) { }

	public static MemoryOwner<T> Allocate(int size, AllocationMode mode) { }

	public static MemoryOwner<T> Allocate(int size, ArrayPool<T> pool, AllocationMode mode) { }

	public ArraySegment<T> DangerousGetArray() { }

	public T DangerousGetReference() { }

	public override void Dispose() { }

	public static MemoryOwner<T> get_Empty() { }

	public int get_Length() { }

	public override Memory<T> get_Memory() { }

	public Span<T> get_Span() { }

	public MemoryOwner<T> Slice(int start, int length) { }

	private static void ThrowInvalidLengthException() { }

	private static void ThrowInvalidOffsetException() { }

	private static void ThrowObjectDisposedException() { }

	public virtual string ToString() { }

}

