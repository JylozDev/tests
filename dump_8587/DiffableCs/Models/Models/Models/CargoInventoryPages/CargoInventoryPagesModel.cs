namespace Models.Models.CargoInventoryPages;

[DefaultMember("Item")]
public class CargoInventoryPagesModel : IEnumerable<CargoInventoryModel>, IEnumerable
{
	private readonly DictionaryData<Int32, CargoInventoryData> _data; //Field offset: 0x10
	private readonly CargoInventoryDescription _cargoInventoryDescription; //Field offset: 0x18
	private readonly int _maxPagesCount; //Field offset: 0x20
	private readonly Dictionary<Int32, CargoInventoryModel> _inventories; //Field offset: 0x28
	private readonly Dictionary<CargoInventoryModel, Int32> _pageIndexes; //Field offset: 0x30

	public bool IsMaxPagesCount
	{
		 get { } //Length: 75
	}

	public CargoInventoryModel Item
	{
		 get { } //Length: 81
	}

	public int PagesCount
	{
		 get { } //Length: 68
	}

	public CargoInventoryPagesModel(DictionaryData<Int32, CargoInventoryData> data, CargoInventoryDescription cargoInventoryDescription, int maxPagesCount) { }

	private CargoInventoryModel Add(int pageIndex, CargoInventoryData inventoryData) { }

	public CargoInventoryModel AddPage() { }

	public void Clear() { }

	public bool get_IsMaxPagesCount() { }

	public CargoInventoryModel get_Item(int pageIndex) { }

	public int get_PagesCount() { }

	public Enumerator<Int32, CargoInventoryModel> GetEnumerator() { }

	public bool IsEmpty() { }

	private override IEnumerator<CargoInventoryModel> System.Collections.Generic.IEnumerable<Models.Models.CargoInventory.CargoInventoryModel>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetNotEmptySlot(out CargoInventorySlotModel slot) { }

	public bool TryGetPageIndex(CargoInventoryModel inventoryModel, out int pageIndex) { }

}

