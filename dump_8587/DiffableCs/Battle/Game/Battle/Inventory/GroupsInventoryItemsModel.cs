namespace Game.Battle.Inventory;

public class GroupsInventoryItemsModel
{
	private readonly AmmoItemsModel _ammoItemsModel; //Field offset: 0x10
	private readonly Dictionary<InventoryItemDescription, Int32> _inventoryItemCount; //Field offset: 0x18
	private readonly Dictionary<InventoryItemDescription, Int32> _inventoryItemAmount; //Field offset: 0x20
	private readonly Dictionary<InventoryItemType, Int32> _inventoryTypeCount; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount"})]
	private readonly Dictionary<IInventorySlotModel, ValueTuple`2<InventoryItemDescription, Int32>> _inventorySlotData; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Dictionary<InventoryItemDescription, Int32> <InventoryItemAmount>k__BackingField; //Field offset: 0x38

	public Dictionary<InventoryItemDescription, Int32> InventoryItemAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GroupsInventoryItemsModel() { }

	public void Add(IInventorySlotModel slot) { }

	private void AddAmountItem(InventoryItemDescription item, int amount) { }

	private void AddCountItem(InventoryItemDescription item) { }

	private void AddCountType(InventoryItemType type) { }

	private void AddItem(InventoryItemDescription item, int amount) { }

	[CompilerGenerated]
	public Dictionary<InventoryItemDescription, Int32> get_InventoryItemAmount() { }

	public int GetItemAmount(InventoryItemDescription item) { }

	public int GetItemAmount(AmmoDescription ammo) { }

	public bool HasItem(InventoryItemDescription item) { }

	public void Remove(IInventorySlotModel slot) { }

	private void RemoveAmountItem(InventoryItemDescription item, int amount) { }

	private void RemoveCountItem(InventoryItemDescription item) { }

	private void RemoveCountType(InventoryItemType type) { }

	private void RemoveItem(InventoryItemDescription item, int amount) { }

}

