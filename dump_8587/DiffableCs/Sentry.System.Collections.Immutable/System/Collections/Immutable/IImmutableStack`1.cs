namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableStack : IEnumerable<T>, IEnumerable
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public IImmutableStack<T> Clear() { }

	public bool get_IsEmpty() { }

	public T Peek() { }

	public IImmutableStack<T> Pop() { }

	public IImmutableStack<T> Push(T value) { }

}

