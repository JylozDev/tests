namespace Models.Utils.Extensions;

[Extension]
public static class InventoryItemExtensions
{

	[Extension]
	public static int GetAmmoOrArmor(InventoryItemDescription item) { }

	[Extension]
	public static bool IsCash(InventoryItemDescription item) { }

	[Extension]
	public static bool IsCash(InventoryItemDescription item, CashConfig cashConfig) { }

	public static bool IsItemBroken(InventoryItemDescription item, IDurabilityModel durabilityModel) { }

	public static bool IsItemBroken(IEquipSlotModel equipSlotModel) { }

	public static bool IsSelectedWeaponBroken(SelectedQuickSlotModel selectedQuickSlot, IEquipSlotsModel equipSlots) { }

}

