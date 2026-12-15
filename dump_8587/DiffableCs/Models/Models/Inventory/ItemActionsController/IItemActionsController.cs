namespace Models.Inventory.ItemActionsController;

public interface IItemActionsController
{

	public bool CheckPickupItem(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult) { }

	public bool CheckSet(IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public bool CheckUnloadAmmo(long now, IInventoryModel inventoryModel, IItemActionModel model, out InventoryItemDescription ammoItem, out int ammo, out int refilledSlotsCount, out Int32[] refilledSlots, out int freeSlotsCount, out Int32[] freeSlots) { }

	public bool CheckUnset(IItemActionModel model) { }

	public int GetPickupItemAmount(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult) { }

	public void PickupItem(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, PickupLootResult pickupLootResult) { }

	public void Set(long now, IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, bool isSet) { }

	public bool TryMove(long now, IItemActionModel fromModel, IItemActionModel toModel, int count) { }

	public bool TrySwap(long now, IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination) { }

	public void UnloadAmmo(IInventoryModel inventoryModel, IItemActionModel model, InventoryItemDescription ammoItem, int ammo, int refilledSlotsCount, Int32[] refilledSlots, int freeSlotsCount, Int32[] freeSlots) { }

	public void Unset(IItemActionModel model) { }

}

