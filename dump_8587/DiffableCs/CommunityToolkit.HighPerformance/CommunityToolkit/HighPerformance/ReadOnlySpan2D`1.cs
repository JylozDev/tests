namespace CommunityToolkit.HighPerformance;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView2D`1))]
[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct ReadOnlySpan2D
{
	[IsByRefLike]
	[Nullable(0)]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct Enumerator
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly ReadOnlySpan<T> span; //Field offset: 0x0
		private readonly int width; //Field offset: 0x0
		private readonly int stride; //Field offset: 0x0
		private int x; //Field offset: 0x0
		private int y; //Field offset: 0x0

		[IsReadOnly]
		public T Current
		{
			[IsReadOnly]
			 get { } //Length: 240
		}

		internal Enumerator(ReadOnlySpan2D<T> span) { }

		[IsReadOnly]
		public T get_Current() { }

		public bool MoveNext() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly ReadOnlySpan<T> span; //Field offset: 0x0
	private readonly int width; //Field offset: 0x0
	private readonly int stride; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static ReadOnlySpan2D<T> Empty
	{
		 get { } //Length: 16
	}

	public int Height
	{
		 get { } //Length: 118
	}

	public bool IsEmpty
	{
		 get { } //Length: 144
	}

	[IsReadOnly]
	public T Item
	{
		 get { } //Length: 324
	}

	[IsReadOnly]
	public T Item
	{
		 get { } //Length: 273
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan2D<T> Item
	{
		 get { } //Length: 339
	}

	[NativeInteger]
	public IntPtr Length
	{
		 get { } //Length: 125
	}

	public int Width
	{
		 get { } //Length: 95
	}

	internal ReadOnlySpan2D`1(in T value, int height, int width, int pitch) { }

	[NullableContext(0)]
	public ReadOnlySpan2D`1(Void* pointer, int height, int width, int pitch) { }

	public ReadOnlySpan2D`1(T[] array, int height, int width) { }

	public ReadOnlySpan2D`1(T[] array, int offset, int height, int width, int pitch) { }

	public ReadOnlySpan2D`1(T[2] array) { }

	public ReadOnlySpan2D`1(T[2] array, int row, int column, int height, int width) { }

	public ReadOnlySpan2D`1(T[3] array, int depth) { }

	public ReadOnlySpan2D`1(T[3] array, int depth, int row, int column, int height, int width) { }

	internal ReadOnlySpan2D`1(ReadOnlySpan<T> span, int height, int width) { }

	internal ReadOnlySpan2D`1(ReadOnlySpan<T> span, int offset, int height, int width, int pitch) { }

	public void CopyTo(Span2D<T> destination) { }

	public void CopyTo(Span<T> destination) { }

	public static ReadOnlySpan2D<T> DangerousCreate(in T value, int height, int width, int pitch) { }

	public T DangerousGetReference() { }

	public T DangerousGetReferenceAt(int i, int j) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
	public virtual bool Equals(object obj) { }

	public static ReadOnlySpan2D<T> get_Empty() { }

	public int get_Height() { }

	public bool get_IsEmpty() { }

	public T get_Item(Index row, Index column) { }

	public ReadOnlySpan2D<T> get_Item(Range rows, Range columns) { }

	public T get_Item(int row, int column) { }

	public IntPtr get_Length() { }

	public int get_Width() { }

	public ReadOnlyRefEnumerable<T> GetColumn(int column) { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("GetHashCode() on Span will always throw an exception.")]
	public virtual int GetHashCode() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public T GetPinnableReference() { }

	public ReadOnlyRefEnumerable<T> GetRow(int row) { }

	public ReadOnlySpan<T> GetRowSpan(int row) { }

	public static bool op_Equality(ReadOnlySpan2D<T> left, ReadOnlySpan2D<T> right) { }

	public static ReadOnlySpan2D<T> op_Implicit(T[2] array) { }

	public static ReadOnlySpan2D<T> op_Implicit(Span2D<T> span) { }

	public static bool op_Inequality(ReadOnlySpan2D<T> left, ReadOnlySpan2D<T> right) { }

	public ReadOnlySpan2D<T> Slice(int row, int column, int height, int width) { }

	public T[2] ToArray() { }

	public virtual string ToString() { }

	public bool TryCopyTo(Span2D<T> destination) { }

	public bool TryCopyTo(Span<T> destination) { }

	public bool TryGetSpan(out ReadOnlySpan<T>& span) { }

}

