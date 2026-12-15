namespace Models.Replication.EntitiesParamsCollection;

[DefaultMember("Item")]
public class EntitiesParamsCollectionModel : IEntitiesParamsCollectionModel<T>
{
	private readonly Dictionary<Int32, T> _items; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 46
	}

	public override T Item
	{
		 get { } //Length: 194
	}

	public EntitiesParamsCollectionModel`1() { }

	public void Add(int id, T value) { }

	public void Clear() { }

	public override bool ContainsKey(int id) { }

	public override int get_Count() { }

	public override T get_Item(int id) { }

	public void Remove(int id) { }

	public override bool TryGet(int id, out T value) { }

}

