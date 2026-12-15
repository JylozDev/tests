namespace Game.Battle.Inventory;

public static class InventoryPackRules
{
	private static readonly List<InventorySlotDescription> _result; //Field offset: 0x0
	private static Boolean[2] _slots; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"x", "y"})]
	private static ValueTuple<Int32, Int32> _size; //Field offset: 0x10

	private static InventoryPackRules() { }

	private static void Add(InventoryItemCellsSize itemSize, int startX, int startY, Boolean[2] slots) { }

	private static bool CanAdd(InventoryItemCellsSize itemSize, int startX, int startY, InventoryCellsSizeDescription size, Boolean[2] slots) { }

	private static void CheckAndClearSlotLength(int x, int y) { }

	public static IReadOnlyList<InventorySlotDescription> Pack(IEnumerable<InventoryItemCellsSize> items, InventoryCellsSizeDescription size, int startLine, out int lastLine) { }

}

