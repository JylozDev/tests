namespace Models.Inventory.InventoryItemsSearch;

public static class InventoryItemsSearchExtensions
{
	private static readonly InventoryItemsSearchResult _inventoryItemsSearchResult; //Field offset: 0x0

	private static InventoryItemsSearchExtensions() { }

	public static int CountItem(InventoryItemsSearchSources searchSources, InventoryItemDescription item) { }

	public static void CountItems(InventoryItemsSearchSources searchSources, IReadOnlyCollection<InventoryItemDescription> items, Dictionary<InventoryItemDescription, Int32> countResult) { }

	private static int SearchItem(InventoryItemsSearchSources searchSources, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult) { }

	public static bool SearchItemForPrice(InventoryItemsSearchSources searchSources, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult) { }

	private static int SearchItemInCharacterLaunderings(IReadOnlyList<CharacterLaunderingInventoryItemsSearchSource> characterLaunderings, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult) { }

	private static int SearchItemInInventories(IReadOnlyList<InventoryModelInventoryItemsSearchSource> inventories, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult) { }

	private static int SearchItemInMoneyWorkbenches(IReadOnlyList<MoneyWorkbenchInventoryItemsSearchSource> moneyWorkbenches, InventoryItemDescription item, int amount, InventoryItemsSearchResult searchResult) { }

	public static bool SearchItemsForPrice(InventoryItemsSearchSources searchSources, InventoryItemsPrice inventoryItemsPrice, InventoryItemsSearchResult searchResult) { }

}

