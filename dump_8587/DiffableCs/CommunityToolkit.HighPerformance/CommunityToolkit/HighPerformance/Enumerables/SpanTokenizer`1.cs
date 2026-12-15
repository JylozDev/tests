namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[IsByRefLike]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct SpanTokenizer
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly Span<T> span; //Field offset: 0x0
	private readonly T separator; //Field offset: 0x0
	private int start; //Field offset: 0x0
	private int end; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public Span<T> Current
	{
		[IsReadOnly]
		 get { } //Length: 379
	}

	public SpanTokenizer`1(Span<T> span, T separator) { }

	[IsReadOnly]
	public Span<T> get_Current() { }

	[IsReadOnly]
	public SpanTokenizer<T> GetEnumerator() { }

	public bool MoveNext() { }

}

