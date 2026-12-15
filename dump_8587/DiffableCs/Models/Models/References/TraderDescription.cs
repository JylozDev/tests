namespace Models.References;

[Extension]
public static class TraderDescription
{
	public const float TradeDistance = 3; //Field offset: 0x0
	public const float TradeSqrDistance = 9; //Field offset: 0x0
	public const int MaxItemsInTraderInventory = 200; //Field offset: 0x0

	public static bool CheckBuyItem(InventoryItemDescription item, int count, TraderInventoryDescription traderInventoryDescription, long playerPublicId, SettlementBonusModel settlementBonusModel, InventoryItemsSearchSources itemsSearchSources, InventoryItemsSearchResult itemsSearchResult) { }

	[Extension]
	public static bool CheckPlayerRole(TraderInventoryDescription traderInventoryDescription, PlayerRoleDescription role) { }

	public static int CountBaseSellPrice(InventoryItemDescription item, int count, int ammo, int durability) { }

	public static int GetBuyPrice(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription itemDescription, long publicId, SettlementBonusModel settlementBonusModel) { }

	public static InventoryItemDescription GetTraderBuyItemByUnlockedVendorTree(InventoryItemDescription item, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, LocationDescription location, RealmVersion realmVersion) { }

	public static bool IsTraderItemLockedByVendorTree(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription item, RealmVersion realmVersion, out VendorTreeNodeDescription node) { }

	private static bool TryGetLastUnlockedWeaponMkVersionItem(WeaponDescription sourceWeapon, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, RealmVersion realmVersion, out InventoryItemDescription lastUnlockedWeaponMkVersionItem) { }

}

