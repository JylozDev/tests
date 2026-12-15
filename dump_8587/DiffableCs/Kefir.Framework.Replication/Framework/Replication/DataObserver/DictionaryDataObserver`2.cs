namespace Framework.Replication.DataObserver;

[Nullable(0)]
[NullableContext(1)]
public class DictionaryDataObserver : DataObserver, IDictionaryDataObserverProvider<TKey>, IObservedNodeListener<TKey>
{
	private readonly IDictionaryDataProvider<TKey, TValue> _dataProvider; //Field offset: 0x0
	private readonly IDataObserverBuilder _observerBuilder; //Field offset: 0x0
	private readonly Dictionary<TKey, ObservedNode`1<TKey>> _observers; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly IndexedQueue<RemovedKey`1<TKey>> _removed; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ObservedNode<TKey> _head; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ObservedNode<TKey> _tail; //Field offset: 0x0

	private override int Framework.Replication.Provider.DataObserver.Dictionary.IDictionaryDataObserverProvider<TKey>.Capacity
	{
		private get { } //Length: 73
	}

	private override IPrimitiveSerializer<TKey> Framework.Replication.Provider.DataObserver.Dictionary.IDictionaryDataObserverProvider<TKey>.KeySerializer
	{
		private get { } //Length: 73
	}

	public DictionaryDataObserver`2(IDictionaryDataProvider<TKey, TValue> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, IDataObserverListener listener) { }

	private void AddItem(TKey key, IData data) { }

	protected virtual void Attach() { }

	protected virtual void Detach() { }

	private override int Framework.Replication.Provider.DataObserver.Dictionary.IDictionaryDataObserverProvider<TKey>.get_Capacity() { }

	private override IPrimitiveSerializer<TKey> Framework.Replication.Provider.DataObserver.Dictionary.IDictionaryDataObserverProvider<TKey>.get_KeySerializer() { }

	private override ValueTuple<ChangedItems`1<TKey>, RemovedKeys`1<TKey>> Framework.Replication.Provider.DataObserver.Dictionary.IDictionaryDataObserverProvider<TKey>.GetDelta(int sinceTick) { }

	private override void Framework.Replication.Provider.DataObserver.Dictionary.IObservedNodeListener<TKey>.Notify(ObservedNode<TKey> node) { }

	private void LinkLast(ObservedNode<TKey> node) { }

	private void OnAdded(TKey key, TValue data) { }

	private void OnCleared() { }

	private void OnRemoved(TKey key) { }

	private void Prune() { }

	private void RemoveItem(TKey key) { }

	private void Reset() { }

	private void Unlink(ObservedNode<TKey> node) { }

	public virtual TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public virtual void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public virtual TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

}

