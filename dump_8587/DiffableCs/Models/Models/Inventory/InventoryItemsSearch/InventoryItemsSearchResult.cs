namespace Models.Inventory.InventoryItemsSearch;

public class InventoryItemsSearchResult
{
	public Dictionary<IInventorySlotModel, Int32> InventorySourceSlotToIndex; //Field offset: 0x10
	public IInventorySlotModel[] InventorySourceSlot; //Field offset: 0x18
	public Int32[] InventorySourceEntityId; //Field offset: 0x20
	public Int32[] InventorySourceItemAmount; //Field offset: 0x28
	public Dictionary<IMoneyWorkbenchModel, Int32> MoneyWorkbenchSourceToIndex; //Field offset: 0x30
	public IMoneyWorkbenchModel[] MoneyWorkbenchSource; //Field offset: 0x38
	public LaunderingState[] MoneyWorkbenchSourceState; //Field offset: 0x40
	public Int32[] MoneyWorkbenchSourceDirtyCashAmount; //Field offset: 0x48
	public Dictionary<CharacterLaunderingModel, Int32> CharacterLaunderingSourceToIndex; //Field offset: 0x50
	public CharacterLaunderingModel[] CharacterLaunderingSource; //Field offset: 0x58
	public LaunderingState[] CharacterLaunderingSourceState; //Field offset: 0x60
	public Int32[] CharacterLaunderingSourceDirtyCashAmount; //Field offset: 0x68

	public InventoryItemsSearchResult(int inventorySourceCapacity = 16, int moneyWorkbenchCapacity = 1, int characterLaunderingCapacity = 1) { }

	public void AddCharacterLaunderingSource(CharacterLaunderingModel characterLaunderingSource, LaunderingState state, int dirtyCashAmount) { }

	public void AddInventorySource(IInventorySlotModel inventorySourceSlot, int inventorySourceEntityId, int itemAmount) { }

	public void AddMoneyWorkbenchSource(IMoneyWorkbenchModel moneyWorkbenchSource, LaunderingState state, int dirtyCashAmount) { }

	public void Clear() { }

}

