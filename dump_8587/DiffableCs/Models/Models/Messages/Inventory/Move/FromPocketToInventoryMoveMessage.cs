namespace Models.Messages.Inventory.Move;

public class FromPocketToInventoryMoveMessage : InventoryMoveMessage
{

	public FromPocketToInventoryMoveMessage(PocketSlotDescription pocketSlot, InventorySlotDescription inventorySlot, int count) { }

}

