namespace System.Collections.Immutable;

internal struct DisposableEnumeratorAdapter : IDisposable
{
	private readonly IEnumerator<T> _enumeratorObject; //Field offset: 0x0
	private TEnumerator _enumeratorStruct; //Field offset: 0x0

	[Nullable(1)]
	public T Current
	{
		[NullableContext(1)]
		 get { } //Length: 322
	}

	internal DisposableEnumeratorAdapter`2(TEnumerator enumerator) { }

	[NullableContext(1)]
	internal DisposableEnumeratorAdapter`2(IEnumerator<T> enumerator) { }

	public override void Dispose() { }

	[NullableContext(1)]
	public T get_Current() { }

	public DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerator() { }

	public bool MoveNext() { }

}

