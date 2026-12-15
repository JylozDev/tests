namespace Framework.Replication.DataObserver;

[Nullable(0)]
[NullableContext(1)]
public abstract class DataObserver : IDataObserver, IDataObserverNode
{
	protected readonly IReplicationClock _clock; //Field offset: 0x10
	[Nullable(2)]
	private readonly IDataObserverListener _listener; //Field offset: 0x18
	private int _changeTick; //Field offset: 0x20

	public override int ChangeTick
	{
		 get { } //Length: 4
	}

	protected DataObserver(IReplicationClock clock, IDataObserverListener listener) { }

	public override void Activate() { }

	protected abstract void Attach() { }

	public override void Deactivate() { }

	protected abstract void Detach() { }

	public override int get_ChangeTick() { }

	protected void MarkChanged() { }

	public abstract void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public abstract TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public abstract TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

}

