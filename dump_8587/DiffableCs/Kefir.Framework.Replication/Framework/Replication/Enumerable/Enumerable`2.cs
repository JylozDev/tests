namespace Framework.Replication.Enumerable;

[IsReadOnly]
public struct Enumerable : IEnumerable<TItem>, IEnumerable
{
	private readonly TEnumerator _enumerator; //Field offset: 0x0

	public Enumerable`2(TEnumerator enumerator) { }

	public TEnumerator GetEnumerator() { }

	[NullableContext(1)]
	private override IEnumerator<TItem> System.Collections.Generic.IEnumerable<TItem>.GetEnumerator() { }

	[NullableContext(1)]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

