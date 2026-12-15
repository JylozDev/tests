namespace Models.Utils.Extensions;

public static class VendorTreeExtensions
{

	public static bool CanUnlockByCharacterPosition(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	public static bool CanUnlockClient(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel, Dictionary<InventoryItemDescription, Int32> lockedNodesPriceItemsCount, int dirtyCashInWorkbench) { }

	public static bool CanUnlockServer(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel, InventoryItemsSearchSources itemsPriceSearchSources, InventoryItemsSearchResult itemsPriceSearchResult, out VendorTreeNodeParams nodeParams) { }

	public static bool CheckCoins(BattleCharacterModel battleCharacterModel, VendorTreeNodeParams nodeParams) { }

	public static bool CheckImprisonmentYears(BattleCharacterModel battleCharacterModel, VendorTreeNodeParams nodeParams) { }

	public static bool CheckItemsPrice(Dictionary<InventoryItemDescription, Int32> lockedNodesPriceItemsCount, int dirtyCashInWorkbench, VendorTreeNodeParams nodeParams) { }

	public static bool CheckTierRequirement(SectorDescription selfSector, VendorTreeNodeParams nodeParams, RealmVersion realmVersion) { }

	public static void CollectLockedNodesPriceItems(BattleCharacterModel battleCharacterModel, RealmVersion realmVersion, HashSet<InventoryItemDescription> result) { }

	public static int GetCashPrice(VendorTreeNodeParams nodeParams) { }

	public static int GetItemCount(Dictionary<InventoryItemDescription, Int32> lockedNodesPriceItemsCount, int dirtyCashInWorkbench, InventoryItemDescription item) { }

	public static bool HasImprisonmentYearsRequirement(VendorTreeNodeParams nodeParams) { }

	public static bool IsAvailableOnLocation(BattleModeDescription battleMode) { }

	public static bool IsNodeUnlocked(VendorTreeNodeDescription node, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes) { }

	public static bool IsUnlockAvailable(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	public static bool IsUnlockAvailableByCharacter(BattleCharacterModel battleCharacterModel) { }

	public static bool IsVendorTreeLockedByRaid(long now, PlotModel plotModel) { }

	public static bool TryCanUnlockCommon(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel, out VendorTreeNodeParams nodeParams) { }

	public static bool TryGetNodeByItem(InventoryItemDescription item, RealmVersion realmVersion, out VendorTreeNodeDescription node) { }

}

