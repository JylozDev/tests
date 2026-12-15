namespace Framework.Replication.Provider.DataObserver.Set;

[NullableContext(1)]
public interface ISetDataObserverProvider
{

	public int Capacity
	{
		 get { } //Length: 0
	}

	public IPrimitiveSerializer<T> Serializer
	{
		 get { } //Length: 0
	}

	public int get_Capacity() { }

	public IPrimitiveSerializer<T> get_Serializer() { }

	public ValueTuple<Items`1<T>, Items`1<T>> GetDelta(int sinceTick) { }

}

