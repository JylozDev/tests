namespace Framework.Core.Queue;

[Nullable(0)]
[NullableContext(1)]
public class ThreadSafeQueue : IQueue<T>, IQueueWriter<T>, IQueueReader<T>
{
	private readonly ConcurrentQueue<T> _items; //Field offset: 0x0

	public ThreadSafeQueue`1() { }

	public override void Enqueue(T item) { }

	public override bool TryDequeue(out T item) { }

}

