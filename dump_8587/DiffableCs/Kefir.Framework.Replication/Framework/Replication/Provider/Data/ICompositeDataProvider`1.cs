namespace Framework.Replication.Provider.Data;

[DefaultMember("Item")]
[NullableContext(1)]
public interface ICompositeDataProvider
{

	public int Count
	{
		 get { } //Length: 0
	}

	public T Item
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

	public T get_Item(int index) { }

	public string GetKey(int index) { }

}

