namespace CommunityToolkit.HighPerformance.Streams;

internal sealed class IMemoryOwnerStream : MemoryStream<TSource>
{
	[Nullable(1)]
	private readonly IDisposable disposable; //Field offset: 0x0

	public IMemoryOwnerStream`1(TSource source, IDisposable disposable) { }

	protected virtual void Dispose(bool disposing) { }

}

