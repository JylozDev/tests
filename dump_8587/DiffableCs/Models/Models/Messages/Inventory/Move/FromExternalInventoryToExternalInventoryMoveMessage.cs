namespace Models.Messages.Inventory.Move;

public class FromExternalInventoryToExternalInventoryMoveMessage : InventoryMoveMessage
{

	public FromExternalInventoryToExternalInventoryMoveMessage(int entityId, InventorySlotDescription fromSlot, InventorySlotDescription toSlot, int count) { }

}

