namespace Models.Inventory.InventoryItemsSearch;

public class InventoryItemsSearchSources
{
	public readonly List<InventoryModelInventoryItemsSearchSource> Inventories; //Field offset: 0x10
	public readonly List<MoneyWorkbenchInventoryItemsSearchSource> MoneyWorkbenches; //Field offset: 0x18
	public readonly List<CharacterLaunderingInventoryItemsSearchSource> CharacterLaunderings; //Field offset: 0x20

	public InventoryItemsSearchSources() { }

	public void Clear() { }

}

