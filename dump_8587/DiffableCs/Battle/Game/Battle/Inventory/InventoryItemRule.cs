namespace Game.Battle.Inventory;

public static class InventoryItemRule
{

	public static Vector2 CalculateItemCellPosition(InventoryCellsSizeDescription sizeDesc, int slotIndex, float viewSize, float padding = 0) { }

	public static Vector2 CalculateItemCellSize(InventoryItemCellsSize cellSize, Vector2 padding, float viewSize) { }

	public static bool IsBuyActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context) { }

	public static bool IsCollectActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context) { }

	public static bool IsDropActive(IItemMoveContext context) { }

	public static bool IsEquipActive(IItemMoveContext context) { }

	public static bool IsInstallActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context) { }

	public static bool IsMoveActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context) { }

	public static bool IsReloadActive(IItemMoveContext context) { }

	public static bool IsSellActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context) { }

	public static bool IsSplitActive(IItemMoveContext context) { }

	public static bool IsUnequipActive(IItemMoveContext context) { }

	public static bool IsUnloadActive(IItemMoveContext context) { }

	public static void RemoveActivities(IItemMoveContext context, InventoryModels inventoryModels) { }

	public static void SetEmptyItemActivities(IItemMoveContext context, PointerButtonView pointerButtonView, InventoryModels inventoryModels) { }

	public static void SetFilledItemActivities(IItemMoveContext context, DraggableItemView draggableItemView, PointerButtonView pointerButtonView, InventoryModels inventoryModels) { }

}

