namespace Models.Messages.Inventory.Move;

public class FromInventoryToExternalInventoryMoveMessage : InventoryMoveMessage
{

	public FromInventoryToExternalInventoryMoveMessage(InventorySlotDescription fromSlot, int entityId, InventorySlotDescription toSlot, int count) { }

}

