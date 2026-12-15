namespace Framework.Replication.Provider.DataObserver.Dictionary;

[NullableContext(1)]
public interface IDictionaryDataObserverProvider
{

	public int Capacity
	{
		 get { } //Length: 0
	}

	public IPrimitiveSerializer<T> KeySerializer
	{
		 get { } //Length: 0
	}

	public int get_Capacity() { }

	public IPrimitiveSerializer<T> get_KeySerializer() { }

	public ValueTuple<ChangedItems`1<T>, RemovedKeys`1<T>> GetDelta(int sinceTick) { }

}

