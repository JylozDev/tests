namespace Models.Models.Cash;

public static class SmallItemSearchRules
{
	private static readonly Boolean[] _occupiedSlots; //Field offset: 0x0
	private static readonly InventorySlotDescription[] _emptySlots; //Field offset: 0x8
	private static int _emptySlotsCount; //Field offset: 0x10

	private static SmallItemSearchRules() { }

	private static int AddAmountToSlot(IInventorySlotModel inventorySlotModel, InventoryItemDescription checkingItem, int restAmount) { }

	public static void AddItems(IInventoryModel inventoryModel, InventoryItemDescription checkingItem, SmallItemSlotsSearchResult searchResult) { }

	private static bool CanPlaceItemInSlot(int slotIndex, IInventoryModel inventoryModel, InventoryItemDescription checkingItem) { }

	public static bool CheckInventoryHasPlaceForItem(IInventoryModel inventoryModel, InventoryItemDescription checkingItem) { }

	private static void ClearOccupiedSlots(int inventorySlotsCount) { }

	private static int CountSlotItemAmountToPlace(int slotIndex, int restAmount, IInventoryModel inventoryModel, InventoryItemDescription checkingItem, out bool isEmptySlot) { }

	public static bool TryFindInventorySlotsForItem(int requestedAmount, IInventoryModel inventoryModel, InventoryItemDescription checkingItem, SmallItemSlotsSearchResult searchResult) { }

	private static void UpdateOccupiedSlots(int itemSlotIndex, InventoryItemCellsSize itemCellsSize, InventoryCellsSizeDescription inventoryCellsSizeDescription) { }

}

