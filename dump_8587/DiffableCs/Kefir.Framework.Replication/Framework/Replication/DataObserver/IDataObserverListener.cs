namespace Framework.Replication.DataObserver;

[NullableContext(1)]
public interface IDataObserverListener
{

	public void Notify(IDataObserver observer) { }

}

