namespace Models.Models.DataCollection;

[DefaultMember("Item")]
public interface IDataCollection
{

	public IData Item
	{
		 get { } //Length: 0
	}

	public void Add(int id, IData data) { }

	public bool Contains(int id) { }

	public IData get_Item(int id) { }

	public bool Remove(int id) { }

	public bool TryGetData(int id, out IData data) { }

}

