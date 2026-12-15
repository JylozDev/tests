namespace System.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class TaskAsyncEnumerableExtensions
{

	[Extension]
	public static ConfiguredAsyncDisposable ConfigureAwait(IAsyncDisposable source, bool continueOnCapturedContext) { }

	[Extension]
	public static ConfiguredCancelableAsyncEnumerable<T> ConfigureAwait(IAsyncEnumerable<T> source, bool continueOnCapturedContext) { }

	[Extension]
	public static ConfiguredCancelableAsyncEnumerable<T> WithCancellation(IAsyncEnumerable<T> source, CancellationToken cancellationToken) { }

}

