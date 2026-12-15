namespace Models.References;

public static class InventoryCostDescription
{

	public static int CharacterInventoryCost(IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, IPocketsModel pocketsModel) { }

	public static int EquipCost(IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, IPocketsModel pocketsModel) { }

	public static int InventoryCashCost(IInventoryModel inventoryModel) { }

	public static int InventoryCost(IInventoryModel inventoryModel) { }

	private static int InventoryCost(IInventoryModel inventoryModel, bool isCash) { }

	public static int InventoryItemsCost(IInventoryModel inventoryModel) { }

	private static int ItemCost(InventoryItemDescription item, int count, int ammo, int durability) { }

}

