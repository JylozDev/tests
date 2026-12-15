namespace Framework.Replication.DataObserver;

[Nullable(0)]
[NullableContext(1)]
public class PrimitiveDataObserver : DataObserver
{
	private readonly IPrimitiveDataProvider _dataProvider; //Field offset: 0x28

	public PrimitiveDataObserver(IPrimitiveDataProvider dataProvider, IReplicationClock clock, IDataObserverListener listener) { }

	protected virtual void Attach() { }

	protected virtual void Detach() { }

	private void OnChanged() { }

	public virtual void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public virtual TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public virtual TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

}

