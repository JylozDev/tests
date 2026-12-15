namespace ClientCore.Models.BattleEntityDataModels;

[DefaultMember("Item")]
public interface IBattleEntityDataModels
{

	public IDataModel Item
	{
		 get { } //Length: 0
	}

	public KeyCollection<Int32, IDataModel> Keys
	{
		 get { } //Length: 0
	}

	public ValueCollection<Int32, IDataModel> Values
	{
		 get { } //Length: 0
	}

	public void Add(int id, IDataModel dataModel) { }

	public bool Contains(int id) { }

	public IDataModel get_Item(int id) { }

	public KeyCollection<Int32, IDataModel> get_Keys() { }

	public ValueCollection<Int32, IDataModel> get_Values() { }

	public void Remove(int id) { }

	public bool TryGet(int id, out IDataModel dataModel) { }

}

