namespace Framework.Core.BufferProvider;

[Nullable(0)]
[NullableContext(1)]
public class PooledBufferProvider : IPooledBufferProvider<T>, IBufferProvider<T>, IDisposable
{
	private const int _growthFactor = 2; //Field offset: 0x0
	private readonly ArrayPool<T> _pool; //Field offset: 0x0
	private readonly int _capacity; //Field offset: 0x0
	private T[] _array; //Field offset: 0x0
	private int _length; //Field offset: 0x0

	public PooledBufferProvider`1(int capacity = 2048) { }

	public PooledBufferProvider`1(ArrayPool<T> pool, int capacity = 2048) { }

	private void Clear() { }

	public override IMemoryOwner<T> Detach() { }

	public override void Dispose() { }

	public override Span<T> GetSpan(int size) { }

	private void Grow(int sizeHint) { }

}

