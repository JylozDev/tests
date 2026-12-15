namespace Models.Inventory.InventoryItemsSearch.Sources;

[IsReadOnly]
public struct MoneyWorkbenchInventoryItemsSearchSource
{
	public readonly IMoneyWorkbenchModel MoneyWorkbench; //Field offset: 0x0
	public readonly LaunderingState State; //Field offset: 0x8

	public MoneyWorkbenchInventoryItemsSearchSource(IMoneyWorkbenchModel moneyWorkbench, LaunderingState state) { }

}

