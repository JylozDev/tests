namespace Models.Inventory;

public static class InventorySearchRules
{

	public static bool FindItem(IInventoryModel inventoryModel, InventoryItemDescription itemDescription, out IInventorySlotModel slot) { }

	public static bool FindItemByCondition(IInventoryModel inventoryModel, Func<InventoryItemDescription, Boolean> predicate, out IInventorySlotModel slot) { }

	public static bool FindItemByType(IInventoryModel inventoryModel, InventoryItemType type, out IInventorySlotModel slot) { }

}

