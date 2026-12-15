namespace Models.Inventory;

public static class InventoryRules
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<InventoryItemDescription, Int32>, InventoryItemDescription> <>9__66_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<InventoryItemDescription, Int32>, Int32> <>9__66_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal InventoryItemDescription <CheckItemsForRecipe>b__66_0(KeyValuePair<InventoryItemDescription, Int32> item) { }

		internal int <CheckItemsForRecipe>b__66_1(KeyValuePair<InventoryItemDescription, Int32> item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public IInventorySlotModel ignoredSlotModel1; //Field offset: 0x10
		public IInventorySlotModel ignoredSlotModel2; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal bool <CheckInventoryGroupUpperLeftRectangle>b__0(IInventorySlotModel slot) { }

		internal bool <CheckInventoryGroupUpperLeftRectangle>b__1(IInventorySlotModel slot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public HashSet<IInventorySlotModel> ignoredSlotModels; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <CheckInventoryGroupUpperLeftRectangle>b__0(IInventorySlotModel slot) { }

		internal bool <CheckInventoryGroupUpperLeftRectangle>b__1(IInventorySlotModel slot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public IInventorySlotModel ignoredSlotModel1; //Field offset: 0x10
		public IInventorySlotModel ignoredSlotModel2; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal bool <CheckItemRectangle>b__0(IInventorySlotModel slot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public HashSet<IInventorySlotModel> ignoredSlotModels; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <CheckItemRectangle>b__0(IInventorySlotModel slot) { }

	}

	private static readonly InventorySearchResult _inventorySearchResult; //Field offset: 0x0

	private static InventoryRules() { }

	private static bool CanClaimItemsByCharacterPosition(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	public static bool CanClaimItemsHere(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	public static bool CanEquip(IEquipSlotModel equipSlotModel, InventoryItemDescription itemDescription, int count, int ammo, int durability, int cumulativePoints) { }

	public static bool CanMoveFromInventorySlot(IInventorySlotModel slotModel, int count, out bool isUnset) { }

	public static bool CanMoveFromPockets(IPocketSlotModel pocketSlotModel, int count, out bool isUnset) { }

	private static bool CanMoveFromSlot(IInventoryItemModel itemModel, IInventoryStackModel stackModel, int count, out bool isUnset) { }

	public static bool CanMoveToInventory(IInventoryModel inventoryModel, IInventorySlotModel slotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IInventorySlotModel ignoredSlotModel, int linesDiff, out bool isSet) { }

	public static bool CanMoveToPockets(IPocketSlotModel pocketSlotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	private static bool CanMoveToSlot(IInventoryItemModel itemModel, IInventoryStackModel stackModel, InventoryItemDescription item, int count, out bool isSet) { }

	public static bool CanSetToLootInventory(IInventorySlotModel slotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoits, out bool isSet) { }

	public static bool CanSwapEquip(IEquipSlotModel equipSlotModel, InventoryItemDescription itemDescription, int count, int ammo, int durability, int cumulativePoints) { }

	public static bool CanSwapInventorySlot(IInventoryModel inventoryModel, IInventorySlotModel slotModel, IInventorySlotModel ignoredSlotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, int linesDiff) { }

	public static bool CanSwapPocket(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public static bool CanUnequip(IEquipSlotModel equipSlotModel) { }

	private static bool CheckAmmo(bool isSet, InventoryItemDescription itemDescription, int ammo) { }

	private static bool CheckCumulativePoints(InventoryItemDescription itemDescription, int cumulativePoints) { }

	private static bool CheckDurability(InventoryItemDescription itemDescription, int durability) { }

	private static bool CheckInRect(int minX, int minY, int maxX, int maxY, int x, int y) { }

	public static bool CheckInventoryBoundaries(IInventoryModel inventory, IInventoryModel sourceItems, int linesDiff) { }

	public static bool CheckInventoryBoundaries(IInventoryModel inventory, InventoryItemDescription item, int x, int y, int linesDiff) { }

	public static bool CheckInventoryGroupUpperLeftRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2, out int occupiedSlotIndex) { }

	public static bool CheckInventoryGroupUpperLeftRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, HashSet<IInventorySlotModel> ignoredSlotModels, out int occupiedSlotIndex) { }

	private static bool CheckInventoryRectangleForIntersectedItems(int startX, int endX, int startY, int endY, int x, int y, IInventoryModel inventoryModel, Func<IInventorySlotModel, Boolean> isIgnoredFunc, out int occupiedSlotIndex) { }

	public static bool CheckInventorySpaceToSet(IInventoryModel inventoryModel, InventoryItemDescription item, int index, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2, int linesDiff) { }

	public static bool CheckInventorySpaceToSet(IInventoryModel inventoryModel, InventoryItemDescription item, int index, HashSet<IInventorySlotModel> ignoredSlotModels, int linesDiff) { }

	private static bool CheckItemBetweenLines(InventoryItemDescription item, int y, int line0, int line1) { }

	public static bool CheckItemRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2, out int occupiedSlotIndex) { }

	public static bool CheckItemRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, HashSet<IInventorySlotModel> ignoredSlotModels, out int occupiedSlotIndex) { }

	private static bool CheckItemRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, Func<IInventorySlotModel, Boolean> isIgnoredFunc, out int occupiedSlotIndex) { }

	public static bool CheckItemsForRecipe(IInventoryModel inventory, BarterRecipeDescription recipe, HashSet<IInventorySlotModel> slotsToUnset, Dictionary<IInventorySlotModel, Int32> slotsToReduceStack) { }

	public static bool CheckItemsNotIntersect(InventoryCellsSizeDescription inventoryCellsSizeDescription, InventoryItemCellsSize firstItemCellsSize, int firstIndex, InventoryItemCellsSize secondItemCellsSize, int secondIndex) { }

	public static bool CheckItemsUnderLine(IInventoryModel inventory, int line) { }

	public static bool CheckPayItemPrice(IInventoryModel inventory, InventoryItemWithAmount itemWithAmount, out InventorySearchResult searchResult) { }

	public static bool CheckPayItemPrice(IInventoryModel inventory, InventoryItemDescription item, int amount, out InventorySearchResult searchResult) { }

	public static bool CheckPayItemsPrice(IInventoryModel inventory, InventoryItemsPrice inventoryItemsPrice) { }

	public static bool CheckPocketsBoundaries(IPocketsModel pocketsModel, int index) { }

	public static bool CheckPocketsEmpty(IPocketsModel pocketsModel, int startIndex) { }

	public static bool CheckPointInventoryBoundaries(IInventoryModel inventory, int x, int y, int linesDiff) { }

	private static bool CheckRectanglesNotIntersect(int firstMinX, int firstMinY, int firstMaxX, int firstMaxY, int secondMinX, int secondMinY, int secondMaxX, int secondMaxY) { }

	public static bool CheckResizeInventory(IInventoryModel inventoryModel, int linesDiff) { }

	public static bool CheckResizePockets(IPocketsModel pocketsModel, int pocketsDiff) { }

	private static bool CheckSetAmmo(InventoryItemDescription itemDescription, int ammo) { }

	public static bool CheckSetEquip(IEquipSlotModel equipSlotModel, InventoryItemDescription itemDescription, int count, int ammo, int durability, int cumulativePoints) { }

	public static bool CheckSquare(IInventorySlotsModel inventorySlotsModel, int square) { }

	private static bool CheckStackMergeBoundaries(IInventoryModel inventoryModel, InventoryItemDescription item, int index, int linesDiff) { }

	public static bool CheckSwapInDifferentInventories(IInventoryModel inventoryModel, IInventorySlotModel slotModel, IInventoryModel storageInventoryModel, InventoryItemDescription selfItem, IInventorySlotModel newSelfSlotModel, InventoryItemDescription otherItem, IInventorySlotModel otherSlotModel, IInventorySlotModel newOtherSlotModel) { }

	public static bool CheckSwapInSameInventory(IInventoryModel inventoryModel, IInventorySlotModel selfModel, InventoryItemDescription selfItem, IInventorySlotModel newSelfModel, InventoryItemDescription otherItem, IInventorySlotModel otherModel, IInventorySlotModel newOtherModel) { }

	public static bool CheckSwapInventoryWithOther(IInventoryModel inventoryModel, IInventorySlotModel slotModel, InventoryItemDescription otherItem, int otherCount, int otherAmmo, int otherDurability, int otherCumulativePoints, IInventorySlotModel otherSlotModelDestination) { }

	public static bool CheckSwapWithEquip(IInventoryModel inventoryModel, IInventorySlotModel slotModel, InventoryItemDescription otherItem, int otherCount, int otherAmmo, int otherDurability, int otherCumulativePoints, IInventorySlotModel otherDestinationSlotModel, IInventoryModel characterInventory, IPocketsModel pocketsModel) { }

	public static bool CheckUnset(IInventoryItemModel itemModel) { }

	public static void ClearEquip(IEquipSlotsModel equipSlotsModel) { }

	public static void ClearEquipAmmo(IEquipAmmoModel equipAmmoModel) { }

	public static void ClearInventory(IInventoryModel inventoryModel) { }

	private static void ClearInventorySlot(IInventorySlotModel slotModel) { }

	public static void ClearInventorySlots(IInventorySlotsModel slots) { }

	public static void ClearPockets(IPocketsModel pocketsModel) { }

	public static void CollectItemsFromInventory(IInventoryModel inventory, List<InventoryItem> items) { }

	public static int CountItemsInInventory(IInventoryModel inventory, InventoryItemDescription description) { }

	public static int GetCellSizeFactor(InventoryItemDescription item) { }

	public static int GetDefaultAmmo(InventoryItemDescription item) { }

	public static int GetNotEmptyLineCount(IInventoryModel inventory) { }

	private static bool IsClaimItemsAvailableByCharacterRole(BattleCharacterModel battleCharacterModel) { }

	private static bool IsClaimItemsAvailableOnLocation(BattleModeDescription battleMode) { }

	public static bool IsEmptySlots(IInventorySlotsModel slots) { }

	private static bool IsIgnored(IInventorySlotModel slotModel, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2) { }

	private static bool IsIgnored(IInventorySlotModel slotModel, HashSet<IInventorySlotModel> ignoredSlotModels) { }

	public static void MoveInventoryItems(IInventoryModel fromInventory, IInventoryModel toInventory) { }

	public static bool MoveItemsToInventory(IInventoryModel inventoryModel, List<InventoryItem> items) { }

	public static void PayItemPrice(IInventoryModel inventory, InventorySearchResult searchResult) { }

	public static void PayItemPrice(IInventoryModel inventory, InventoryItemWithAmount itemWithAmount) { }

	public static void PayItemPrice(IInventoryModel inventory, InventoryItemDescription item, int amount) { }

	public static void PayItemsPrice(IInventoryModel inventory, InventoryItemsPrice inventoryItemsPrice) { }

	public static bool TryAddItemToInventory(IInventoryModel inventory, InventoryItemDescription item, int stackAmount, int ammo, int durability, int cumulativePoints) { }

	public static bool TryFindSlotForItem(IInventoryModel inventoryModel, InventoryItemDescription item, out IInventorySlotModel slot) { }

	public static bool TryFindSlotForItem(IInventoryModel inventoryModel, InventoryItemDescription item, HashSet<IInventorySlotModel> ignoredSlots, out IInventorySlotModel slot) { }

}

