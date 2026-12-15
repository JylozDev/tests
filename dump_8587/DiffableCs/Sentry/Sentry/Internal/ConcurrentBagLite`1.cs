namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ConcurrentBagLite : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> _items; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 154
	}

	public bool IsEmpty
	{
		 get { } //Length: 34
	}

	public ConcurrentBagLite`1() { }

	public ConcurrentBagLite`1(IEnumerable<T> collection) { }

	public void Add(T item) { }

	public void Clear() { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override IEnumerator<T> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

}

