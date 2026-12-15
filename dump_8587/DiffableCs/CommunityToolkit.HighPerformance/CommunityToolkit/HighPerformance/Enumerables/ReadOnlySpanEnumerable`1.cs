namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct ReadOnlySpanEnumerable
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
		private readonly ReadOnlySpan<T> span; //Field offset: 0x0

		public int Index
		{
			 get { } //Length: 36
		}

		[IsReadOnly]
		public T Value
		{
			 get { } //Length: 70
		}

		public Item(ref T value, int index) { }

		public int get_Index() { }

		public T get_Value() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly ReadOnlySpan<T> span; //Field offset: 0x0
	private int index; //Field offset: 0x0

	public Item<T> Current
	{
		[IsReadOnly]
		 get { } //Length: 232
	}

	public ReadOnlySpanEnumerable`1(ReadOnlySpan<T> span) { }

	[IsReadOnly]
	public Item<T> get_Current() { }

	[IsReadOnly]
	public ReadOnlySpanEnumerable<T> GetEnumerator() { }

	public bool MoveNext() { }

}

