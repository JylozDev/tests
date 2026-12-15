namespace Framework.Replication.DataObserver;

[Nullable(0)]
[NullableContext(1)]
public class SetDataObserver : DataObserver, ISetDataObserverProvider<T>
{
	private const int _noIndex = -1; //Field offset: 0x0
	private readonly ISetDataProvider<T> _dataProvider; //Field offset: 0x0
	private readonly Dictionary<T, Int32> _items; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly RefList<ObservedNode`1<T>> _nodes; //Field offset: 0x0
	private int _free; //Field offset: 0x0
	private int _addedHead; //Field offset: 0x0
	private int _addedTail; //Field offset: 0x0
	private int _removedHead; //Field offset: 0x0
	private int _removedTail; //Field offset: 0x0

	private override int Framework.Replication.Provider.DataObserver.Set.ISetDataObserverProvider<T>.Capacity
	{
		private get { } //Length: 73
	}

	private override IPrimitiveSerializer<T> Framework.Replication.Provider.DataObserver.Set.ISetDataObserverProvider<T>.Serializer
	{
		private get { } //Length: 73
	}

	public SetDataObserver`1(ISetDataProvider<T> dataProvider, IReplicationClock clock, IDataObserverListener listener) { }

	protected virtual void Attach() { }

	protected virtual void Detach() { }

	private override int Framework.Replication.Provider.DataObserver.Set.ISetDataObserverProvider<T>.get_Capacity() { }

	private override IPrimitiveSerializer<T> Framework.Replication.Provider.DataObserver.Set.ISetDataObserverProvider<T>.get_Serializer() { }

	private override ValueTuple<Items`1<T>, Items`1<T>> Framework.Replication.Provider.DataObserver.Set.ISetDataObserverProvider<T>.GetDelta(int sinceTick) { }

	private void LinkLast(int index, ref int head, ref int tail) { }

	private void OnAdded(T item) { }

	private void OnClearing() { }

	private void OnRemoved(T item) { }

	private void Prune() { }

	private void Prune(int oldest, ref int head, ref int tail) { }

	private int Rent() { }

	private void Return(int index) { }

	private int Touch(T item, int tick, ref int previousHead, ref int previousTail) { }

	private void TouchAdded(T item, int tick) { }

	private void TouchRemoved(T item, int tick) { }

	private void Unlink(ref ObservedNode<T>& node, ref int head, ref int tail) { }

	public virtual TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public virtual void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public virtual TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

}

