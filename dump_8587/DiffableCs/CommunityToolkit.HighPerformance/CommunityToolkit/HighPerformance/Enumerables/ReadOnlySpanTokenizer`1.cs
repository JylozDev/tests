namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[IsByRefLike]
[Nullable(0)]
[NullableContext(1)]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct ReadOnlySpanTokenizer
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly ReadOnlySpan<T> span; //Field offset: 0x0
	private readonly T separator; //Field offset: 0x0
	private int start; //Field offset: 0x0
	private int end; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan<T> Current
	{
		[IsReadOnly]
		 get { } //Length: 176
	}

	public ReadOnlySpanTokenizer`1(ReadOnlySpan<T> span, T separator) { }

	[IsReadOnly]
	public ReadOnlySpan<T> get_Current() { }

	[IsReadOnly]
	public ReadOnlySpanTokenizer<T> GetEnumerator() { }

	public bool MoveNext() { }

}

