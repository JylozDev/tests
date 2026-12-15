namespace Models.Models.WeaponReload;

public static class WeaponReloadRules
{

	public static bool CheckReloadParams(long now, IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotsDelaysModel equipSlotsDelays, InventorySlotDescription ammoInventorySlot, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot) { }

	public static void GetAmmoForReload(long now, IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotsDelaysModel equipSlotsDelays, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot, out InventorySlotDescription slot) { }

	private static InventorySlotDescription GetAmmoInInventory(IInventoryModel inventoryModel, AmmoDescription ammo) { }

	public static bool HasAmmo(AmmoDescription weaponAmmo, IInventoryModel ammoInventory, IInventoryModel inventoryModel, InventorySlotDescription ammoInventorySlot) { }

	public static bool HasAmmoInInventory(IInventoryModel inventoryModel, AmmoDescription ammo) { }

	public static bool IsBackground(SelectedQuickSlotModel selectedQuickSlotModel, EquipSlotDescription weaponEquipSlot) { }

	public static bool IsEquipSlotUsedInReload(ReloadParamsModel reloadParamsModel, IEquipSlotModel slotModel) { }

	public static bool IsInventorySlotUsedInReload(ReloadParamsModel reloadParamsModel, IInventoryModel inventoryModel, IInventorySlotModel slotModel) { }

	private static bool IsSingleAmmoSlotInInventory(IInventoryModel inventoryModel, IInventorySlotModel slotModel, AmmoDescription ammo) { }

	private static bool IsSlotUsedInReload(ReloadParamsModel reloadParamsModel, IInventoryModel inventoryModel, IInventorySlotModel slotModel) { }

	private static bool TryGetSpecifiedAmmo(IInventoryModel inventoryModel, InventorySlotDescription inventorySlot, out AmmoDescription ammoDescription, out IInventoryStackModel stackModel) { }

	private static bool TryGetWeapon(long now, IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotsDelaysModel equipSlotsDelays, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, out WeaponDescription weapon, out IAmmoModel ammoModel, out IInventoryModel ammoInventory) { }

	private static bool ValidateAmmoInput(IInventoryModel inventory, InventorySlotDescription ammoInventorySlot) { }

	public static bool ValidateInput(IInventoryModel inventory, InventorySlotDescription ammoInventorySlot, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot) { }

	private static bool ValidateWeaponInput(IInventoryModel inventory, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot) { }

}

