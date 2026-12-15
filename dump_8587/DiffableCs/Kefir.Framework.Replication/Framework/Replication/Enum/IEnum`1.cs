namespace Framework.Replication.Enum;

[DefaultMember("Item")]
[NullableContext(1)]
public interface IEnum : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{

	public T Item
	{
		 get { } //Length: 0
	}

	public T Item
	{
		 get { } //Length: 0
	}

	public IEnumerable<String> Keys
	{
		 get { } //Length: 0
	}

	public T get_Item(int index) { }

	public T get_Item(string key) { }

	public IEnumerable<String> get_Keys() { }

	public bool TryFromId(string id, out T item) { }

	public bool TryFromIndex(int index, out T item) { }

}

