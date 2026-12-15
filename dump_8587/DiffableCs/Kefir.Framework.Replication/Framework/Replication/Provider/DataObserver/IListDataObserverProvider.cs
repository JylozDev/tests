namespace Framework.Replication.Provider.DataObserver;

[DefaultMember("Item")]
[NullableContext(1)]
public interface IListDataObserverProvider
{

	public int Capacity
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 0
	}

	public IDataObserverNode Item
	{
		 get { } //Length: 0
	}

	public int get_Capacity() { }

	public int get_Count() { }

	public IDataObserverNode get_Item(int index) { }

	public int KeptCount(int sinceTick) { }

}

