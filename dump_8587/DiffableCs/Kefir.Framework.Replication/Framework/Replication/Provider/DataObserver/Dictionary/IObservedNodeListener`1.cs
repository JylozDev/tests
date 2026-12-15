namespace Framework.Replication.Provider.DataObserver.Dictionary;

[NullableContext(1)]
public interface IObservedNodeListener
{

	public void Notify(ObservedNode<T> node) { }

}

