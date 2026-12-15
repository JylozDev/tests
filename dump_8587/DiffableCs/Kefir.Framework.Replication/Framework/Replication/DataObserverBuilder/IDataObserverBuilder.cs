namespace Framework.Replication.DataObserverBuilder;

[NullableContext(1)]
public interface IDataObserverBuilder
{

	public IDataObserver Build(IData data, IDataObserverListener listener = null) { }

}

