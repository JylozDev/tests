namespace Models.Models.InventoryPages;

[DefaultMember("Item")]
public class InventoryPagesModel : IEnumerable<IInventoryModel>, IEnumerable
{
	private readonly DictionaryData<Int32, InventoryData> _data; //Field offset: 0x10
	private readonly int _maxPagesCount; //Field offset: 0x18
	private readonly Dictionary<Int32, IInventoryModel> _inventories; //Field offset: 0x20
	private readonly Dictionary<IInventoryModel, Int32> _pageIndexes; //Field offset: 0x28

	public bool IsMaxPagesCount
	{
		 get { } //Length: 75
	}

	public IInventoryModel Item
	{
		 get { } //Length: 81
	}

	public int PagesCount
	{
		 get { } //Length: 68
	}

	public InventoryPagesModel(DictionaryData<Int32, InventoryData> data, int maxPagesCount) { }

	public IInventoryModel AddPage() { }

	private IInventoryModel AddPage(int pageIndex, InventoryData inventoryData) { }

	public void Clear() { }

	public bool get_IsMaxPagesCount() { }

	public IInventoryModel get_Item(int pageIndex) { }

	public int get_PagesCount() { }

	public Enumerator<Int32, IInventoryModel> GetEnumerator() { }

	public bool IsEmpty() { }

	private override IEnumerator<IInventoryModel> System.Collections.Generic.IEnumerable<Models.Models.InventoryModel.IInventoryModel>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetPageIndex(IInventoryModel inventoryModel, out int pageIndex) { }

}

