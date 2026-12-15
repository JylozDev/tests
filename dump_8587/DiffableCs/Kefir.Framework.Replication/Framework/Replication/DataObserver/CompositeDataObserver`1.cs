namespace Framework.Replication.DataObserver;

[Nullable(0)]
[NullableContext(1)]
public class CompositeDataObserver : DataObserver, ICompositeDataObserverProvider, IDataObserverListener
{
	private readonly IDataObserver[] _observers; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private override ReadOnlySpan<IDataObserverNode> Framework.Replication.Provider.DataObserver.ICompositeDataObserverProvider.Items
	{
		private get { } //Length: 87
	}

	public CompositeDataObserver`1(ICompositeDataProvider<T> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, IDataObserverListener listener) { }

	protected virtual void Attach() { }

	protected virtual void Detach() { }

	private override void Framework.Replication.DataObserver.IDataObserverListener.Notify(IDataObserver observer) { }

	private override ReadOnlySpan<IDataObserverNode> Framework.Replication.Provider.DataObserver.ICompositeDataObserverProvider.get_Items() { }

	public virtual void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public virtual TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public virtual TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

}

