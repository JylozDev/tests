namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableQueue : IEnumerable<T>, IEnumerable
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public IImmutableQueue<T> Clear() { }

	public IImmutableQueue<T> Dequeue() { }

	public IImmutableQueue<T> Enqueue(T value) { }

	public bool get_IsEmpty() { }

	public T Peek() { }

}

