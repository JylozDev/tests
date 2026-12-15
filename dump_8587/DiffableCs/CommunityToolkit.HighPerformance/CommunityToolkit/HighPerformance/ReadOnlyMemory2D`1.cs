namespace CommunityToolkit.HighPerformance;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView2D`1))]
[DefaultMember("Item")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct ReadOnlyMemory2D : IEquatable<ReadOnlyMemory2D`1<T>>
{
	[Nullable(2)]
	private readonly object instance; //Field offset: 0x0
	[NativeInteger]
	private readonly IntPtr offset; //Field offset: 0x0
	private readonly int height; //Field offset: 0x0
	private readonly int width; //Field offset: 0x0
	private readonly int pitch; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static ReadOnlyMemory2D<T> Empty
	{
		 get { } //Length: 14
	}

	public int Height
	{
		 get { } //Length: 95
	}

	public bool IsEmpty
	{
		 get { } //Length: 17
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlyMemory2D<T> Item
	{
		 get { } //Length: 242
	}

	[NativeInteger]
	public IntPtr Length
	{
		 get { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan2D<T> Span
	{
		 get { } //Length: 635
	}

	public int Width
	{
		 get { } //Length: 4
	}

	public ReadOnlyMemory2D`1(string text, int height, int width) { }

	private ReadOnlyMemory2D`1(object instance, IntPtr offset, int height, int width, int pitch) { }

	internal ReadOnlyMemory2D`1(ReadOnlyMemory<T> memory, int offset, int height, int width, int pitch) { }

	internal ReadOnlyMemory2D`1(ReadOnlyMemory<T> memory, int height, int width) { }

	public ReadOnlyMemory2D`1(MemoryManager<T> memoryManager, int height, int width) { }

	public ReadOnlyMemory2D`1(T[3] array, int depth, int row, int column, int height, int width) { }

	public ReadOnlyMemory2D`1(MemoryManager<T> memoryManager, int offset, int height, int width, int pitch) { }

	public ReadOnlyMemory2D`1(T[2] array, int row, int column, int height, int width) { }

	public ReadOnlyMemory2D`1(T[2] array) { }

	public ReadOnlyMemory2D`1(T[] array, int offset, int height, int width, int pitch) { }

	public ReadOnlyMemory2D`1(T[] array, int height, int width) { }

	public ReadOnlyMemory2D`1(string text, int offset, int height, int width, int pitch) { }

	public ReadOnlyMemory2D`1(T[3] array, int depth) { }

	public void CopyTo(Memory2D<T> destination) { }

	public void CopyTo(Memory<T> destination) { }

	public static ReadOnlyMemory2D<T> DangerousCreate(object instance, ref T value, int height, int width, int pitch) { }

	public override bool Equals(ReadOnlyMemory2D<T> other) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public static ReadOnlyMemory2D<T> get_Empty() { }

	public int get_Height() { }

	public bool get_IsEmpty() { }

	public ReadOnlyMemory2D<T> get_Item(Range rows, Range columns) { }

	public IntPtr get_Length() { }

	public ReadOnlySpan2D<T> get_Span() { }

	public int get_Width() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual int GetHashCode() { }

	public static ReadOnlyMemory2D<T> op_Implicit(T[2] array) { }

	public static ReadOnlyMemory2D<T> op_Implicit(Memory2D<T> memory) { }

	public MemoryHandle Pin() { }

	public ReadOnlyMemory2D<T> Slice(int row, int column, int height, int width) { }

	public T[2] ToArray() { }

	public virtual string ToString() { }

	public bool TryCopyTo(Memory<T> destination) { }

	public bool TryCopyTo(Memory2D<T> destination) { }

	public bool TryGetMemory(out ReadOnlyMemory<T>& memory) { }

}

