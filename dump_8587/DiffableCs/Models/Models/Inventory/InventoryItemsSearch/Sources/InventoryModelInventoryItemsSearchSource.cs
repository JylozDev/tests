namespace Models.Inventory.InventoryItemsSearch.Sources;

[IsReadOnly]
public struct InventoryModelInventoryItemsSearchSource
{
	public readonly IInventoryModel Inventory; //Field offset: 0x0
	public readonly int InventoryEntityId; //Field offset: 0x8

	public InventoryModelInventoryItemsSearchSource(IInventoryModel inventory, int inventoryEntityId) { }

}

