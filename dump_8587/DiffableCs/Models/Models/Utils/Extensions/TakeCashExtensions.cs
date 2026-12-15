namespace Models.Utils.Extensions;

public static class TakeCashExtensions
{
	private static readonly InventoryItemDescription _cashItem; //Field offset: 0x0
	private static readonly SmallItemSlotsSearchResult _smallItemSlotsSearchResult; //Field offset: 0x8

	private static TakeCashExtensions() { }

	public static void AddCashItems(IInventoryModel inventoryModel, SmallItemSlotsSearchResult searchResult) { }

	public static bool CheckInventoryHasPlaceForCash(int amount, IInventoryModel inventoryModel) { }

	public static int GetCargoExchangerAmountToTake(int amount) { }

	public static int GetCashLootNodeAmountToTake(int amount) { }

	public static int GetCharacterLaunderingAmountToTake(int amount) { }

	public static int GetMoneyWorkbenchAmountToTake(int amount) { }

	public static int GetSettlementCashAmountToTake(int amount) { }

	public static bool TryFindInventorySlotsForCash(int amount, IInventoryModel inventoryModel, out SmallItemSlotsSearchResult smallItemSlotsSearchResult) { }

}

