namespace Models.Messages.Inventory.Move;

public class FromExternalInventoryToPocketMoveMessage : InventoryMoveMessage
{

	public FromExternalInventoryToPocketMoveMessage(int entityId, InventorySlotDescription inventorySlot, PocketSlotDescription pocketSlot, int count) { }

}

