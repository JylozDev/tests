namespace Models.Inventory.PickupLootObject.PickupLootObjectModel;

public class PickupLootModel
{
	private readonly Boolean[] _inventoryMask; //Field offset: 0x10

	public PickupLootModel() { }

	private bool CheckMaskForItem(Boolean[] inventoryMask, int x, int y, InventoryItemDescription item, InventoryCellsSizeDescription inventoryCellsSizeDescription) { }

	private bool FindInventorySlotForSingleItem(Boolean[] inventoryMask, InventoryItemDescription item, int slotsCount, IInventoryModel inventoryModel, PickupLootResult pickupLootResult) { }

	private int FindSlotsForStackableItem(InventoryItemDescription item, int amount, IInventoryModel inventoryModel, Boolean[] inventoryMask, PickupLootResult pickupLootResult) { }

	public bool TryFindInventorySlotForSingleItem(InventoryItemDescription item, IInventoryModel inventoryModel, PickupLootResult pickupLootResult) { }

	public int TryFindPocketsForItem(InventoryItemDescription item, int amount, IPocketsModel pockets, PickupLootResult pickupLootResult) { }

	public int TryFindSlotsForStackableItem(InventoryItemDescription item, int amount, IInventoryModel inventoryModel, PickupLootResult pickupLootResult) { }

}

