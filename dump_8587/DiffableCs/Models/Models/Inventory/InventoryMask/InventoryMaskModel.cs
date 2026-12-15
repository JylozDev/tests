namespace Models.Inventory.InventoryMask;

public static class InventoryMaskModel
{

	public static Boolean[] Build() { }

	public static void Clear(Boolean[] mask) { }

	private static void SetItemInMask(Boolean[] mask, int itemIndex, InventoryItemCellsSize itemCellsSize, InventoryCellsSizeDescription inventoryCellsSizeDescription) { }

	public static void UpdateMaskByInventory(Boolean[] mask, IInventorySlotsModel inventorySlotsModel, int slotsCount, InventoryCellsSizeDescription inventoryCellsSizeDescription) { }

}

