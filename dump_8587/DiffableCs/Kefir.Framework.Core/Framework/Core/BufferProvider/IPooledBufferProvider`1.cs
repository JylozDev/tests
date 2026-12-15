namespace Framework.Core.BufferProvider;

public interface IPooledBufferProvider : IBufferProvider<T>, IDisposable
{

	[NullableContext(1)]
	public IMemoryOwner<T> Detach() { }

}

