namespace System.Collections.Generic;

internal interface IAsyncEnumerator : IAsyncDisposable
{

	[Nullable(1)]
	public T Current
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public T get_Current() { }

	public ValueTask<Boolean> MoveNextAsync() { }

}

