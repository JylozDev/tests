namespace Game.Battle.Inventory;

[DefaultMember("Item")]
public class InventoryDialogTabsModel
{
	private readonly Dictionary<Int32, Int32> _data; //Field offset: 0x10

	public int Item
	{
		 get { } //Length: 81
	}

	public InventoryDialogTabsModel() { }

	public void Add(int entityId, int tabIndex) { }

	public void Clear() { }

	public bool Contains(int tabIndex) { }

	public int get_Item(int entityId) { }

	public void Remove(int entityId) { }

	public bool TryGet(int entityId, out int tabIndex) { }

}

