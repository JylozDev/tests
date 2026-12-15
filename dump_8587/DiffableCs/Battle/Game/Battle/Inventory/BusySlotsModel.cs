namespace Game.Battle.Inventory;

public class BusySlotsModel
{
	private readonly Dictionary<IInventorySlotModel, InventoryItemCellsSize> _items; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<IInventorySlotModel, InventoryItemCellsSize> <Items>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <BusyCount>k__BackingField; //Field offset: 0x20

	public private int BusyCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool HasBusySlots
	{
		 get { } //Length: 8
	}

	public Dictionary<IInventorySlotModel, InventoryItemCellsSize> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BusySlotsModel() { }

	public void Add(IInventorySlotModel slotModel) { }

	public void Clear() { }

	[CompilerGenerated]
	public int get_BusyCount() { }

	public bool get_HasBusySlots() { }

	[CompilerGenerated]
	public Dictionary<IInventorySlotModel, InventoryItemCellsSize> get_Items() { }

	public void Remove(IInventorySlotModel slotModel) { }

	[CompilerGenerated]
	private void set_BusyCount(int value) { }

}

