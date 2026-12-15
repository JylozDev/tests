namespace CommunityToolkit.HighPerformance.Enumerables;

[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct ReadOnlyRefEnumerable
{
	[IsByRefLike]
	[Nullable(0)]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct Enumerator
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly ReadOnlySpan<T> span; //Field offset: 0x0
		private readonly int step; //Field offset: 0x0
		private int position; //Field offset: 0x0

		[IsReadOnly]
		public T Current
		{
			[IsReadOnly]
			 get { } //Length: 233
		}

		internal Enumerator(ReadOnlySpan<T> span, int step) { }

		[IsReadOnly]
		public T get_Current() { }

		public bool MoveNext() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly ReadOnlySpan<T> span; //Field offset: 0x0
	private readonly int step; //Field offset: 0x0

	[IsReadOnly]
	public T Item
	{
		 get { } //Length: 327
	}

	[IsReadOnly]
	public T Item
	{
		 get { } //Length: 229
	}

	public int Length
	{
		 get { } //Length: 112
	}

	private ReadOnlyRefEnumerable`1(ReadOnlySpan<T> span, int step) { }

	internal ReadOnlyRefEnumerable`1(in T reference, int length, int step) { }

	public void CopyTo(RefEnumerable<T> destination) { }

	public void CopyTo(Span<T> destination) { }

	public static ReadOnlyRefEnumerable<T> DangerousCreate(in T value, int length, int step) { }

	public T get_Item(int index) { }

	public T get_Item(Index index) { }

	public int get_Length() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public static ReadOnlyRefEnumerable<T> op_Implicit(RefEnumerable<T> enumerable) { }

	private static void ThrowArgumentExceptionForDestinationTooShort() { }

	private static void ThrowArgumentOutOfRangeExceptionForLength() { }

	private static void ThrowArgumentOutOfRangeExceptionForStep() { }

	public T[] ToArray() { }

	public bool TryCopyTo(RefEnumerable<T> destination) { }

	public bool TryCopyTo(Span<T> destination) { }

}

