namespace Game.Battle.Inventory;

public interface IInventoryItemMoveContext : IItemMoveContext
{

	public IInventoryModel Inventory
	{
		 get { } //Length: 0
	}

	public IInventorySlotModel Slot
	{
		 get { } //Length: 0
	}

	public static IInventoryItemMoveContext Create(IInventory currentInventoryModel, InventorySlotDescription slotDescription) { }

	public IInventoryModel get_Inventory() { }

	public IInventorySlotModel get_Slot() { }

}

