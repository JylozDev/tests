namespace ClientCore.Models.BattleEntityDataModels;

[DefaultMember("Item")]
public class BattleEntityDataModels : IBattleEntityDataModels
{
	private readonly Dictionary<Int32, IDataModel> _dataModels; //Field offset: 0x10

	public override IDataModel Item
	{
		 get { } //Length: 81
	}

	public override KeyCollection<Int32, IDataModel> Keys
	{
		 get { } //Length: 68
	}

	public override ValueCollection<Int32, IDataModel> Values
	{
		 get { } //Length: 68
	}

	public BattleEntityDataModels() { }

	public override void Add(int id, IDataModel dataModel) { }

	public override bool Contains(int id) { }

	public override IDataModel get_Item(int id) { }

	public override KeyCollection<Int32, IDataModel> get_Keys() { }

	public override ValueCollection<Int32, IDataModel> get_Values() { }

	public override void Remove(int id) { }

	public override bool TryGet(int id, out IDataModel dataModel) { }

}

