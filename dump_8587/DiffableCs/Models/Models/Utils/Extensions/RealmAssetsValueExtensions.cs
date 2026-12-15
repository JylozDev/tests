namespace Models.Utils.Extensions;

public static class RealmAssetsValueExtensions
{

	public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, IInventoryModel inventoryModel) { }

	public static int CalculateItemAssetsValue(InventoryItemDescription item, int count, int ammo, int durability) { }

	public static int CalculatePlotAssetsValue(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static int CalculateSettlementAssetsValue(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static int GetInventoryAssetsValue(IInventoryModel inventoryModel) { }

	public static int GetInventoryItemAssetsValue(InventoryItemDescription item, int count, int ammo, int durability) { }

	public static int GetItemAssetsValue(InventoryItemDescription item) { }

}

