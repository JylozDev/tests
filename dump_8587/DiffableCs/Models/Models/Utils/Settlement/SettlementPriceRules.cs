namespace Models.Utils.Settlement;

public static class SettlementPriceRules
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<InventoryItemDescription, Int32>, InventoryItemWithAmount> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal InventoryItemWithAmount <ConcatenateAsList>b__1_0(KeyValuePair<InventoryItemDescription, Int32> kvp) { }

	}

	private static readonly Dictionary<InventoryItemDescription, Int32> _concatenationHelper; //Field offset: 0x0

	private static SettlementPriceRules() { }

	public static bool CheckLocalMovePlotItemsPrice(IInventoryModel inventory, SectorDescription sector, RealmVersion realmVersion) { }

	public static bool CheckPlotItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static bool CheckSettlementItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static IReadOnlyList<InventoryItemWithAmount> ConcatenateAsList(InventoryItemsPrice[] inventoryItemsPrice) { }

	public static InventoryItemsPrice GetLocalMovePlotItemsPrice(SectorDescription sector, RealmVersion realmVersion) { }

	public static InventoryItemsPrice GetPlotItemsPrice(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static InventoryItemsPrice GetSettlementItemsPrice(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static void PayLocalMovePlotItemsPrice(IInventoryModel inventory, SectorDescription sector, RealmVersion realmVersion) { }

	public static void PayPlotItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	public static void PaySettlementItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

}

