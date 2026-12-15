namespace Framework.Network.CommandQueue;

[Nullable(0)]
[NullableContext(1)]
public class CommandQueue : ICommandQueue<T>, IQueueWriter<T>
{
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ConcurrentQueue<T> _commands; //Field offset: 0x0

	public CommandQueue`1() { }

	public override void Close() { }

	private static void Dispose(ConcurrentQueue<T> commands) { }

	public override void Enqueue(T command) { }

	public override void Execute(long ts) { }

	public override void Open() { }

}

