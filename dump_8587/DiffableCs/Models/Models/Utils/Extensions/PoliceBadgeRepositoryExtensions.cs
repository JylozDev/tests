namespace Models.Utils.Extensions;

[Extension]
public static class PoliceBadgeRepositoryExtensions
{
	public static readonly Func<InventoryItemDescription, Boolean> IsItemAllowedFunc; //Field offset: 0x0

	private static PoliceBadgeRepositoryExtensions() { }

	public static int GetTotalAmount(PoliceBadgeDescription policeBadgeDescription, IInventoryModel inventoryModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel) { }

	public static int GetTotalAmount(PoliceBadgeDescription policeBadgeDescription, BackupInventoryPoliceBadgesModel backupInventoryPoliceBadgesModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel) { }

	public static bool IsItemAllowed(InventoryItemDescription item) { }

	[Extension]
	public static void UpdateValuesByInventory(PoliceBadgeRepositoryAmountsModel repositoryAmountsModel, IInventoryModel inventoryModel) { }

}

