namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"inventoryUseItemRequest", "inventory", "equipSlots", "equipAmmo", "pockets", "inventoryUseItem", "roleModel", "health", "usableItemCooldownModel", null, null})]
public class StartInventoryUseItemSystem : System<ValueTuple`8<RequestModel`1<InventoryUseItemInputInfo>, IInventoryModel, IEquipSlotsModel, IEquipAmmoModel, IPocketsModel, InventoryUseItemModel, IPrimitiveModel`1<PlayerRoleDescription>, ValueTuple`2<HealthModel, UsableItemCooldownModel>>>
{

	public StartInventoryUseItemSystem() { }

	private bool CheckUse(long now, InventoryUseItemInputInfo inputInfo, IInventoryModel inventory, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, IPocketsModel pockets, IPrimitiveModel<PlayerRoleDescription> role, HealthModel health, UsableItemCooldownModel usableItemCooldownModel, out InventoryItemDescription sourceItem, out InventorySlotDescription sourceInventorySlot, out PocketSlotDescription sourcePocketSlot, out InventorySlotDescription targetInventorySlot, out EquipSlotDescription targetEquipSlot) { }

	protected virtual void Tick(ITick tick) { }

	private bool TryGetEquipItem(EquipSlotDescription slotDescription, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, out InventoryItemDescription itemDescription, out IAmmoModel ammo, out IDurabilityModel durability) { }

	private bool TryGetInventoryItem(InventorySlotDescription slotDescription, IInventoryModel inventory, out InventoryItemDescription itemDescription, out IAmmoModel ammo, out IDurabilityModel durability) { }

	private bool TryGetPocketItem(PocketSlotDescription slotDescription, IPocketsModel pockets, out InventoryItemDescription itemDescription) { }

}

