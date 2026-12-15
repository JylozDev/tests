namespace CommunityToolkit.HighPerformance.Enumerables;

[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct RefEnumerable
{
	[IsByRefLike]
	[Nullable(0)]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct Enumerator
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly Span<T> span; //Field offset: 0x0
		private readonly int step; //Field offset: 0x0
		private int position; //Field offset: 0x0

		public T Current
		{
			[IsReadOnly]
			 get { } //Length: 233
		}

		internal Enumerator(Span<T> span, int step) { }

		[IsReadOnly]
		public T get_Current() { }

		public bool MoveNext() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal readonly Span<T> Span; //Field offset: 0x0
	internal readonly int Step; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 327
	}

	public T Item
	{
		 get { } //Length: 229
	}

	public int Length
	{
		 get { } //Length: 112
	}

	internal RefEnumerable`1(ref T reference, int length, int step) { }

	public void Clear() { }

	internal void CopyFrom(ReadOnlySpan<T> source) { }

	public void CopyTo(RefEnumerable<T> destination) { }

	public void CopyTo(Span<T> destination) { }

	public static RefEnumerable<T> DangerousCreate(ref T value, int length, int step) { }

	public void Fill(T value) { }

	public T get_Item(int index) { }

	public T get_Item(Index index) { }

	public int get_Length() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	private static void ThrowArgumentExceptionForDestinationTooShort() { }

	private static void ThrowArgumentOutOfRangeExceptionForLength() { }

	private static void ThrowArgumentOutOfRangeExceptionForStep() { }

	public T[] ToArray() { }

	public bool TryCopyFrom(ReadOnlySpan<T> source) { }

	public bool TryCopyTo(Span<T> destination) { }

	public bool TryCopyTo(RefEnumerable<T> destination) { }

}

