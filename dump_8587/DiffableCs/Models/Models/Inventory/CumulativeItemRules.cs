namespace Models.Inventory;

public static class CumulativeItemRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public CumulativeItemDescription cumulativeItemDescription; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal bool <TryGetInventoryItemWithMaxCumulativePoints>b__0(CumulativeItemDescription itemCumulativeItemDescription) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public CumulativeItemTypeDescription cumulativeItemTypeDescription; //Field offset: 0x10
		public RobberAuthorityModel authorityModel; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal bool <TryGetInventoryItemWithMaxCumulativePoints>g__CumulativeItemFilter|0(CumulativeItemDescription cumulativeItemDescription) { }

	}

	public static readonly CumulativeItemTypeDescription ExchangeCargoCumulativePointsItemType; //Field offset: 0x0
	public const int KillVigilantNpcCumulativePoints = 1; //Field offset: 0x0
	public const int HackSecurityPanelCumulativePoints = 1; //Field offset: 0x0
	public const int BreakCameraCumulativePoints = 1; //Field offset: 0x0
	public const int LootObjectCumulativePoints = 1; //Field offset: 0x0
	public static readonly CumulativeItemTypeDescription CriminalActionCumulativePointsItemType; //Field offset: 0x8

	private static CumulativeItemRules() { }

	public static void AddPoints(IInventorySlotModel inventorySlotModel, int points, IClientNotificationsCollection clientNotifications) { }

	public static bool TryGetInventoryItemWithMaxCumulativePoints(IInventoryModel inventoryModel, CumulativeItemDescription cumulativeItemDescription, out IInventorySlotModel slot) { }

	public static bool TryGetInventoryItemWithMaxCumulativePoints(IInventoryModel inventoryModel, CumulativeItemTypeDescription cumulativeItemTypeDescription, RobberAuthorityModel authorityModel, out IInventorySlotModel slot) { }

	private static bool TryGetInventoryItemWithMaxCumulativePoints(IInventoryModel inventoryModel, Func<CumulativeItemDescription, Boolean> cumulativeItemFilter, out IInventorySlotModel resultInventorySlotModel) { }

}

