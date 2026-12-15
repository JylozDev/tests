namespace Models.Models.UsableItem;

public static class UsableItemRules
{

	public static bool CheckRestoreVestArmor(long now, ArmorModel armorModel) { }

	public static bool CheckRestoreVestArmor(InventoryItemDescription vestItem, IDurabilityModel vestDurabilityModel, IAmmoModel vestAmmoModel) { }

	public static bool CheckUseHealItem(PlayerRoleDescription role, UsableItemDescription usableItem, HealthModel healthModel) { }

	public static bool CheckUseItem(long now, PlayerRoleDescription role, UsableItemDescription usableItem, HealthModel healthModel, ArmorModel armorModel) { }

	public static bool CheckUseItemByContextMenu(PlayerRoleDescription role, QuickSlotDescription targetQuickSlot, InventorySlotDescription inventorySlotTarget, IPocketsModel pocketsModel, IInventoryModel inventoryModel, UsableItemCooldownModel cooldownModel, long now, HealthModel health, ArmorModel armorModel) { }

	public static bool CheckUseItemInHands(PlayerRoleDescription role, UsableItemModel usableItemModel, UsableItemCooldownModel cooldownModel, long now, HealthModel health, ArmorModel armorModel) { }

	public static bool IsArmorPlateItem(UsableItemDescription usableItem) { }

	public static bool IsHealItem(UsableItemDescription usableItem) { }

	private static bool IsVestArmorMax(int amount, ArmorDescription armorDescription) { }

	public static bool TryGetItemForUse(QuickSlotDescription quickSlotTarget, InventorySlotDescription inventorySlotTarget, IPocketsModel pocketsModel, IInventoryModel inventoryModel, out InventoryItemDescription item) { }

}

