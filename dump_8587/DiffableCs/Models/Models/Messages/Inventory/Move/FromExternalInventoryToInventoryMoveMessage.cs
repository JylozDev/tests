namespace Models.Messages.Inventory.Move;

public class FromExternalInventoryToInventoryMoveMessage : InventoryMoveMessage
{

	public FromExternalInventoryToInventoryMoveMessage(int entityId, InventorySlotDescription fromSlot, InventorySlotDescription toSlot, int count) { }

}

