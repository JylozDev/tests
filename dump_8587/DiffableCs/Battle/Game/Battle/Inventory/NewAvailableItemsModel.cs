namespace Game.Battle.Inventory;

public class NewAvailableItemsModel
{
	public readonly HashSet<InventoryItemDescription> Items; //Field offset: 0x10
	public readonly HashSet<InventoryItemDescription> ItemsToRemove; //Field offset: 0x18

	public NewAvailableItemsModel() { }

	public void Add(InventoryItemDescription itemDescription) { }

	public bool Contains(InventoryItemDescription itemDescription) { }

	public void Remove(InventoryItemDescription itemDescription) { }

}

