namespace Models.Inventory.PickupLootObject;

public class PickupLootResult
{
	[CompilerGenerated]
	private readonly IEventsSet<Int32> <RefilledInventorySlots>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEventsSet<Int32> <RefilledPockets>k__BackingField; //Field offset: 0x18
	public int InventorySlot; //Field offset: 0x20
	public int PocketSlot; //Field offset: 0x24
	public EquipSlotDescription EquipSlotDescription; //Field offset: 0x28

	public IEventsSet<Int32> RefilledInventorySlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventsSet<Int32> RefilledPockets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PickupLootResult() { }

	public void Clear() { }

	[CompilerGenerated]
	public IEventsSet<Int32> get_RefilledInventorySlots() { }

	[CompilerGenerated]
	public IEventsSet<Int32> get_RefilledPockets() { }

}

