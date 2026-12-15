namespace Framework.Replication.DataObserverBuilder;

[Nullable(0)]
[NullableContext(1)]
public class DataObserverBuilder : IDataObserverBuilder, IInOutDataVisitor<IDataObserverListener, IDataObserver>
{
	private readonly IReplicationClock _clock; //Field offset: 0x10

	public DataObserverBuilder(IReplicationClock clock) { }

	public override IDataObserver Build(IData data, IDataObserverListener listener = null) { }

	private override IDataObserver Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Replication.DataObserver.IDataObserverListener,Framework.Replication.DataObserver.IDataObserver>.Visit(IPrimitiveDataProvider dataProvider, IDataObserverListener listener) { }

	private override IDataObserver Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Replication.DataObserver.IDataObserverListener,Framework.Replication.DataObserver.IDataObserver>.Visit(ICompositeDataProvider<T> dataProvider, IDataObserverListener listener) { }

	private override IDataObserver Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Replication.DataObserver.IDataObserverListener,Framework.Replication.DataObserver.IDataObserver>.Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, IDataObserverListener listener) { }

	private override IDataObserver Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Replication.DataObserver.IDataObserverListener,Framework.Replication.DataObserver.IDataObserver>.Visit(ISetDataProvider<T> dataProvider, IDataObserverListener listener) { }

	private override IDataObserver Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Replication.DataObserver.IDataObserverListener,Framework.Replication.DataObserver.IDataObserver>.Visit(IListDataProvider<T> dataProvider, IDataObserverListener listener) { }

}

