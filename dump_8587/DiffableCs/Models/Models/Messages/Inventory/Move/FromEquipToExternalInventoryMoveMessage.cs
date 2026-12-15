namespace Models.Messages.Inventory.Move;

public class FromEquipToExternalInventoryMoveMessage : InventoryMoveMessage
{

	public FromEquipToExternalInventoryMoveMessage(EquipSlotDescription fromSlot, int entityId, InventorySlotDescription inventorySlot, int count) { }

}

