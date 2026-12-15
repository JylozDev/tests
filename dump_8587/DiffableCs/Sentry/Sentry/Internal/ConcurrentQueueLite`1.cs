namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ConcurrentQueueLite : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> _queue; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 154
	}

	public bool IsEmpty
	{
		 get { } //Length: 34
	}

	public ConcurrentQueueLite`1() { }

	public void Clear() { }

	public void Enqueue(T item) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override IEnumerator<T> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	[NullableContext(2)]
	public bool TryDequeue(out T item) { }

	[NullableContext(2)]
	public bool TryPeek(out T item) { }

}

