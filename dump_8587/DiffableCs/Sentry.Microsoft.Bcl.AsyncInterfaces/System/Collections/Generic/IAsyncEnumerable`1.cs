namespace System.Collections.Generic;

[NullableContext(1)]
internal interface IAsyncEnumerable
{

	public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

}

