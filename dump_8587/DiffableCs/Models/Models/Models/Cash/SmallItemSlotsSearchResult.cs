namespace Models.Models.Cash;

public class SmallItemSlotsSearchResult
{
	public readonly InventorySlotDescription[] Slots; //Field offset: 0x10
	public int SlotsCount; //Field offset: 0x18
	public int Amount; //Field offset: 0x1C

	public SmallItemSlotsSearchResult() { }

	public void Reset() { }

}

