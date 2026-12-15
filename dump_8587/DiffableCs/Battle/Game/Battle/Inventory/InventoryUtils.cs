namespace Game.Battle.Inventory;

public static class InventoryUtils
{

	public static int GetMaxBuyCount(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription buyItem, DirtyCashModel dirtyCashModel, int count, long playerPublicId, SettlementBonusModel settlementBonusModel) { }

	public static ValueTuple<Int32, Int32> GetSlotPositionByPointerPosition(float cellSize, InventoryItemCellsSize itemSize, Vector2 pointerPosition, RectTransform areaTransform, Camera camera) { }

	public static int GetSumItemsCost(IInventorySlotsModel inventorySlotsModel) { }

	public static bool IsItemLockedByLocationTier(TraderItemMoveContext traderItemMoveContext, SectorDescription sectorDescription, BattleModeDescription battleMode, RealmVersion realmVersion) { }

	public static bool IsItemLockedByVendorTree(TraderItemMoveContext traderItemMoveContext, UnlockedVendorTreeNodesModel unlockedVendorTreeNodesModel, RealmVersion realmVersion) { }

	public static int ItemCost(IInventorySlotModel slotModel) { }

	public static void TrySplit(ItemSplitModel splitModel, IItemMoveContext from, IItemMoveContext to) { }

}

