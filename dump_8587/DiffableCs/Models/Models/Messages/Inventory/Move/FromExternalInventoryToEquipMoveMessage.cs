namespace Models.Messages.Inventory.Move;

public class FromExternalInventoryToEquipMoveMessage : InventoryMoveMessage
{

	public FromExternalInventoryToEquipMoveMessage(int entityId, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, int count) { }

}

