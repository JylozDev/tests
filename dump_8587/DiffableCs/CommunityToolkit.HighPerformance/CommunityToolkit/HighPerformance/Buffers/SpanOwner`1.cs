namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[IsByRefLike]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct SpanOwner
{
	private readonly int length; //Field offset: 0x0
	private readonly ArrayPool<T> pool; //Field offset: 0x0
	private readonly T[] array; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static SpanOwner<T> Empty
	{
		 get { } //Length: 224
	}

	public int Length
	{
		 get { } //Length: 3
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public Span<T> Span
	{
		 get { } //Length: 130
	}

	private SpanOwner`1(int length, ArrayPool<T> pool, AllocationMode mode) { }

	public static SpanOwner<T> Allocate(int size) { }

	public static SpanOwner<T> Allocate(int size, ArrayPool<T> pool) { }

	public static SpanOwner<T> Allocate(int size, AllocationMode mode) { }

	public static SpanOwner<T> Allocate(int size, ArrayPool<T> pool, AllocationMode mode) { }

	public ArraySegment<T> DangerousGetArray() { }

	public T DangerousGetReference() { }

	public void Dispose() { }

	public static SpanOwner<T> get_Empty() { }

	public int get_Length() { }

	public Span<T> get_Span() { }

	public virtual string ToString() { }

}

