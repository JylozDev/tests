namespace Models.Replication.EntitiesParamsCollection;

[DefaultMember("Item")]
public interface IEntitiesParamsCollectionModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public T Item
	{
		 get { } //Length: 0
	}

	public bool ContainsKey(int id) { }

	public int get_Count() { }

	public T get_Item(int id) { }

	public bool TryGet(int id, out T value) { }

}

