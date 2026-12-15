namespace Models.Inventory.ItemActionsController;

public class ItemActionsController : IItemActionsController
{
	private readonly UnloadAmmoModel _unloadAmmoModel; //Field offset: 0x10
	private readonly PickupLootModel _pickupLootModel; //Field offset: 0x18

	public ItemActionsController(AmmoItemsModel ammoItemsModel) { }

	public bool CheckMove(IItemActionModel fromModel, IItemActionModel toModel, int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isFromUnset, out bool isToSet) { }

	public override bool CheckPickupItem(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult) { }

	public override bool CheckSet(IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public bool CheckSwap(IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination, out InventoryItemDescription firstItem, out int firstCount, out int firstAmmo, out int firstDurability, out int firstCumulativePoints, out InventoryItemDescription secondItem, out int secondCount, out int secondAmmo, out int secondDurability, out int secondCumulativePoints) { }

	public override bool CheckUnloadAmmo(long now, IInventoryModel inventoryModel, IItemActionModel model, out InventoryItemDescription ammoItem, out int ammo, out int refilledSlotsCount, out Int32[] refilledSlots, out int freeSlotsCount, out Int32[] freeSlots) { }

	public override bool CheckUnset(IItemActionModel model) { }

	public override int GetPickupItemAmount(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult) { }

	public override void PickupItem(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, PickupLootResult pickupLootResult) { }

	public override void Set(long now, IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, bool isSet) { }

	public override bool TryMove(long now, IItemActionModel fromModel, IItemActionModel toModel, int count) { }

	public override bool TrySwap(long now, IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination) { }

	public override void UnloadAmmo(IInventoryModel inventoryModel, IItemActionModel model, InventoryItemDescription ammoItem, int ammo, int refilledSlotsCount, Int32[] refilledSlots, int freeSlotsCount, Int32[] freeSlots) { }

	public override void Unset(IItemActionModel model) { }

}

