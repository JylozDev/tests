namespace Framework.Core.SynchronizationContext;

public class SynchronizationContext : ISynchronizationContext, IActionQueue
{
	[Nullable(1)]
	private readonly ConcurrentQueue<Action> _queue; //Field offset: 0x10

	public SynchronizationContext() { }

	[NullableContext(1)]
	public override void Enqueue(Action action) { }

	public override void Synchronize() { }

}

