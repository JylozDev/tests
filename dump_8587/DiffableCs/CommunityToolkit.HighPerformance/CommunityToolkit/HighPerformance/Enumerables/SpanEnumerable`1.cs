namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct SpanEnumerable
{
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[IsByRefLike]
	[IsReadOnly]
	[Nullable(0)]
	[NullableContext(1)]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct Item
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly Span<T> span; //Field offset: 0x0

		public int Index
		{
			 get { } //Length: 112
		}

		public T Value
		{
			 get { } //Length: 117
		}

		public Item(ref T value, int index) { }

		public int get_Index() { }

		public T get_Value() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly Span<T> span; //Field offset: 0x0
	private int index; //Field offset: 0x0

	public Item<T> Current
	{
		[IsReadOnly]
		 get { } //Length: 369
	}

	public SpanEnumerable`1(Span<T> span) { }

	[IsReadOnly]
	public Item<T> get_Current() { }

	[IsReadOnly]
	public SpanEnumerable<T> GetEnumerator() { }

	public bool MoveNext() { }

}

