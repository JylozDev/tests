namespace Models.Models.ClanConfirmations;

public class ClanConfirmationsModel
{
	private readonly DictionaryData<Int32, IPrimitiveData`1<String>> _data; //Field offset: 0x10
	private readonly Dictionary<String, Int32> _privateIds; //Field offset: 0x18
	private int _index; //Field offset: 0x20

	public IEnumerable<String> PrivateIds
	{
		 get { } //Length: 68
	}

	public ClanConfirmationsModel(DictionaryData<Int32, IPrimitiveData`1<String>> data) { }

	public void Add(string privateId) { }

	public bool Contains(string privateId) { }

	public IEnumerable<String> get_PrivateIds() { }

	public bool Remove(string privateId) { }

	public void UpdateAfterLoad() { }

}

