namespace Framework.Replication.Provider.DataObserver;

public interface ICompositeDataObserverProvider
{

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan<IDataObserverNode> Items
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<IDataObserverNode> get_Items() { }

}

