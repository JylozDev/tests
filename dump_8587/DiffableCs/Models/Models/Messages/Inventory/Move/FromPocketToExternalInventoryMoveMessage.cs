namespace Models.Messages.Inventory.Move;

public class FromPocketToExternalInventoryMoveMessage : InventoryMoveMessage
{

	public FromPocketToExternalInventoryMoveMessage(PocketSlotDescription pocketSlot, int entityId, InventorySlotDescription toSlot, int count) { }

}

