namespace Framework.Replication.DataObserver;

[Nullable(0)]
[NullableContext(1)]
public class ListDataObserver : DataObserver, IListDataObserverProvider, IDataObserverListener
{
	[IsReadOnly]
	[NullableContext(0)]
	private struct HistoryRecord
	{
		public readonly int Tick; //Field offset: 0x0
		public readonly int Kept; //Field offset: 0x0

		public HistoryRecord(int tick, int kept) { }

	}

	private readonly IListDataProvider<T> _dataProvider; //Field offset: 0x0
	private readonly IDataObserverBuilder _observerBuilder; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
	private readonly IndexedQueue<HistoryRecord<T>> _history; //Field offset: 0x0
	private readonly List<IDataObserver> _observers; //Field offset: 0x0

	private override int Framework.Replication.Provider.DataObserver.IListDataObserverProvider.Capacity
	{
		private get { } //Length: 73
	}

	private override int Framework.Replication.Provider.DataObserver.IListDataObserverProvider.Count
	{
		private get { } //Length: 60
	}

	private override IDataObserverNode Framework.Replication.Provider.DataObserver.IListDataObserverProvider.Item
	{
		private get { } //Length: 81
	}

	public ListDataObserver`1(IListDataProvider<T> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, IDataObserverListener listener) { }

	private void AddItem(T data) { }

	protected virtual void Attach() { }

	private void Clear() { }

	protected virtual void Detach() { }

	private override void Framework.Replication.DataObserver.IDataObserverListener.Notify(IDataObserver observer) { }

	private override int Framework.Replication.Provider.DataObserver.IListDataObserverProvider.get_Capacity() { }

	private override int Framework.Replication.Provider.DataObserver.IListDataObserverProvider.get_Count() { }

	private override IDataObserverNode Framework.Replication.Provider.DataObserver.IListDataObserverProvider.get_Item(int index) { }

	private override int Framework.Replication.Provider.DataObserver.IListDataObserverProvider.KeptCount(int sinceTick) { }

	private void OnAdded(T item) { }

	private void OnCleared() { }

	private void OnRemoved() { }

	private void Prune() { }

	public virtual TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public virtual void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public virtual TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

	private void WriteHistory(int kept) { }

}

