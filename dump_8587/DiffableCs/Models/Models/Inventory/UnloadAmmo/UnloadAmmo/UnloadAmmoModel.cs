namespace Models.Inventory.UnloadAmmo.UnloadAmmo;

public class UnloadAmmoModel
{
	private readonly AmmoItemsModel _ammoItemsModel; //Field offset: 0x10
	private readonly Int32[] _refilledSlots; //Field offset: 0x18
	private readonly Int32[] _freeSlots; //Field offset: 0x20
	private readonly Boolean[] _occupiedSlots; //Field offset: 0x28

	public UnloadAmmoModel(AmmoItemsModel ammoItemsModel) { }

	private void ClearBusySlots(Boolean[] busySlots) { }

	public InventoryItemDescription GetWeaponAmmoItem(WeaponDescription weapon) { }

	private bool IsSlotOccupied(int index) { }

	private void SetSlotIsBusy(InventoryCellsSizeDescription inventoryCellsSizeDescription, InventoryItemDescription item, int itemIndex) { }

	public bool TryFindSlotsForAmmo(IInventoryModel inventoryModel, InventoryItemDescription ammoItem, int ammo, out int refilledSlotsCount, out Int32[] refilledSlots, out int freeSlotsCount, out Int32[] freeSlots) { }

}

