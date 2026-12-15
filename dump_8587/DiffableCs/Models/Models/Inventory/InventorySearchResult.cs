namespace Models.Inventory;

public class InventorySearchResult
{
	public readonly InventorySlotDescription[] Slots; //Field offset: 0x10
	public readonly Int32[] AmountPerSlot; //Field offset: 0x18
	public int SlotsCount; //Field offset: 0x20
	public int Amount; //Field offset: 0x24

	public InventorySearchResult() { }

	public void Reset() { }

}

