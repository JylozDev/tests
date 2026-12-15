namespace Game.Battle.UiUpdater;

public static class InventoryTooltipContextAdapterUtils
{

	public static FurnitureTooltipData GetFurnitureStats(InventoryItemDescription item) { }

	public static VehicleCharacteristicTooltipData GetUpgradeStats(InventoryItemDescription item) { }

	public static TooltipContextVehicle GetVehicleStats(InventoryItemDescription item, CarViewDescriptions carViewDescriptions, HelicopterViewDescriptions helicopterViewDescriptions) { }

	public static bool TryGetCarUpgradeStatsModel(InventoryItemDescription itemDescription, CarUpgradeItemsViewDescription carUpgradeItemsViewDescription, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, out CarUpgradeViewStatsModel model) { }

}

