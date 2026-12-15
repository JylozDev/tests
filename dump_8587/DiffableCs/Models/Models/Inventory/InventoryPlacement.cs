namespace Models.Inventory;

public static class InventoryPlacement
{
	private static readonly List<InventoryItem> _items; //Field offset: 0x0

	private static InventoryPlacement() { }

	private static bool CanPlace(int x, int y, InventoryItem item, InventoryItem[2] grid) { }

	private static int CompareItemsSize(InventoryItem x, InventoryItem y) { }

	private static InventoryItem ConvertSlotModelToItem(IInventorySlotModel slotModel) { }

	private static bool PlaceFit(InventoryItem item, int width, int height, InventoryItem[2] grid, List<ValueTuple`2<InventoryItem, ValueTuple`2<Int32, Int32>>> movedItems, List<InventoryItem> skipItems) { }

	public static bool PlaceItemsGreedy(int width, int height, List<InventoryItem> items, List<ValueTuple`2<InventoryItem, ValueTuple`2<Int32, Int32>>> movedItems = null, List<InventoryItem> skipItems = null, InventoryItem[2] gridDefault = null) { }

	private static void SetItem(int x, int y, InventoryItem item, InventoryItem[2] grid, List<ValueTuple`2<InventoryItem, ValueTuple`2<Int32, Int32>>> movedItems) { }

	public static bool TryPlaceItemsPartly(int width, int height, IInventoryModel inventoryModel, List<ValueTuple`2<InventoryItem, ValueTuple`2<Int32, Int32>>> movedItems = null, List<InventoryItem> skipItems = null) { }

	public static bool TryPlaceItemsToInventory(List<InventoryItem> items, IInventoryModel inventoryModelTo, List<ValueTuple`2<InventoryItem, ValueTuple`2<Int32, Int32>>> movedItems = null, List<InventoryItem> skipItems = null) { }

}

