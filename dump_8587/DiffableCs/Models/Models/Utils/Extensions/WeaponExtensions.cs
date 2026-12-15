namespace Models.Utils.Extensions;

public static class WeaponExtensions
{

	private static int FillFromInventory(WeaponDescription weapon, IAmmoModel weaponAmmoModel, IInventoryModel inventory) { }

	private static int FillFromSpecifiedSlot(IInventorySlotModel ammoSlot, WeaponDescription weapon, IAmmoModel weaponAmmoModel) { }

	public static void FillWeaponAmmo(ReloadParamsModel reloadParamsModel, WeaponDescription weapon) { }

	private static QuickSlotDescription GetQuickSlotByWeaponEquipSlot(EquipSlotDescription equipSlotDescription) { }

	public static void InterruptReload(long now, WeaponReloadModel weaponReloadModel, ReloadParamsModel reloadParamsModel) { }

	public static bool IsWeaponEquipSlot(EquipSlotDescription equipSlotDescription) { }

	public static void SetWeaponQuickSlotToEquip(EquipSlotDescription equipSlot, LastQuickSlotModel lastQuickSlotModel) { }

	public static void TryTakeWeaponInHands(BattleCharacterModel model, EquipSlotDescription equipSlotDescription) { }

}

