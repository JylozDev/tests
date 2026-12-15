namespace Game.Battle.Laptop.ShopBuy;

public static class TraderCardRules
{
	private static readonly Dictionary<InventoryItemDescription, Int32> _noPriceItems; //Field offset: 0x0

	private static TraderCardRules() { }

	public static bool CanUnlock(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, IBattleEntitiesModel battleEntitiesModel, long now) { }

	public static TraderCardState GetState(TraderItemMoveContext context, GlobalModel globalModel, BattleModel battleModel) { }

	public static int GetUnlockCashPrice(VendorTreeNodeDescription node, RealmVersion realmVersion) { }

	public static bool HasEnoughPrice(VendorTreeNodeDescription node, RealmVersion realmVersion, DirtyCashModel dirtyCashModel) { }

	private static bool IsCashOnlyPrice(VendorTreeNodeParams nodeParams) { }

}

