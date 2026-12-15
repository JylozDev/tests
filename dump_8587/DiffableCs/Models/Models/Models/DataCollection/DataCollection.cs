namespace Models.Models.DataCollection;

[DefaultMember("Item")]
public class DataCollection : IDataCollection
{
	private readonly Dictionary<Int32, IData> _items; //Field offset: 0x10

	public override IData Item
	{
		 get { } //Length: 81
	}

	public DataCollection() { }

	public override void Add(int id, IData data) { }

	public override bool Contains(int id) { }

	public override IData get_Item(int id) { }

	public override bool Remove(int id) { }

	public override bool TryGetData(int id, out IData data) { }

}

