namespace Game.Battle.Inventory;

public class ChangedSlotsInventoryModel
{
	private readonly List<IInventorySlotModel> _slotsWithAddedItems; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"slot", "wasValue"})]
	private readonly List<ValueTuple`2<IInventorySlotModel, InventoryItemDescription>> _slotsWithRemovedItems; //Field offset: 0x18
	public readonly List<IInventorySlotModel> SlotsWithAddedItems; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"slot", "wasValue"})]
	public readonly List<ValueTuple`2<IInventorySlotModel, InventoryItemDescription>> SlotsWithRemovedItems; //Field offset: 0x28

	public ChangedSlotsInventoryModel() { }

	public void Add(IInventorySlotModel slot) { }

	public void Clear() { }

	public void Remove(IInventorySlotModel slot, InventoryItemDescription wasValue) { }

}

