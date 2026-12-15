namespace System.Runtime.CompilerServices;

[IsReadOnly]
internal struct ConfiguredCancelableAsyncEnumerable
{
	[IsReadOnly]
	internal struct Enumerator
	{
		private readonly IAsyncEnumerator<T> _enumerator; //Field offset: 0x0
		private readonly bool _continueOnCapturedContext; //Field offset: 0x0

		[Nullable(1)]
		public T Current
		{
			[NullableContext(1)]
			 get { } //Length: 349
		}

		internal Enumerator(IAsyncEnumerator<T> enumerator, bool continueOnCapturedContext) { }

		public ConfiguredValueTaskAwaitable DisposeAsync() { }

		[NullableContext(1)]
		public T get_Current() { }

		public ConfiguredValueTaskAwaitable<Boolean> MoveNextAsync() { }

	}

	private readonly IAsyncEnumerable<T> _enumerable; //Field offset: 0x0
	private readonly CancellationToken _cancellationToken; //Field offset: 0x0
	private readonly bool _continueOnCapturedContext; //Field offset: 0x0

	internal ConfiguredCancelableAsyncEnumerable`1(IAsyncEnumerable<T> enumerable, bool continueOnCapturedContext, CancellationToken cancellationToken) { }

	public ConfiguredCancelableAsyncEnumerable<T> ConfigureAwait(bool continueOnCapturedContext) { }

	public Enumerator<T> GetAsyncEnumerator() { }

	public ConfiguredCancelableAsyncEnumerable<T> WithCancellation(CancellationToken cancellationToken) { }

}

