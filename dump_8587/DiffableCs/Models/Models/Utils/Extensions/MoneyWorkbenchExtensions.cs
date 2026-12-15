namespace Models.Utils.Extensions;

public static class MoneyWorkbenchExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanConquestObjectTypeDescription, Single> <>9__3_0; //Field offset: 0x8
		public static Func<MoneyWorkbenchDescription, Int32> <>9__6_0; //Field offset: 0x10
		public static Func<String, Int32, MoneyWorkbenchSpeedupUpgradeSlotDescription> <>9__6_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int <BuildSpeedupUpgradeSlotEnum>b__6_0(MoneyWorkbenchDescription description) { }

		internal MoneyWorkbenchSpeedupUpgradeSlotDescription <BuildSpeedupUpgradeSlotEnum>b__6_1(string id, int index) { }

		internal float <GetClanLaunderingDirtyCashPerPeriodModifier>b__3_0(ClanConquestObjectTypeDescription description) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public RealmVersion realmVersion; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal float <GetClanLaunderingDirtyCashPerPeriodModifier>b__1(SectorDescription description) { }

	}


	public static MoneyWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationMoneyWorkbenchDescription BuildLocationDescription(PlotMoneyWorkbenchDescription plotMoneyWorkbenchDescription, MoneyWorkbenchEntityIds entityIds, Vector3 worldPosition, Quaternion worldOrientation) { }

	public static ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeSlotDescription> BuildSpeedupUpgradeSlotEnum(ReadOnlyEnum<MoneyWorkbenchDescription> moneyWorkbenchDescriptions) { }

	public static int GetAssetsValue(IMoneyWorkbenchModel moneyWorkbenchModel) { }

	public static float GetClanLaunderingDirtyCashPerPeriodModifier(IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> ownedObjects, IOwnedClanConquestItemsModel<SectorDescription> ownedSectors, RealmVersion realmVersion) { }

	public static MoneyWorkbenchLaunderingBonuses GetLaunderingBonuses(PlotModel plotModel) { }

	public static int GetTotalClearCash(IMoneyWorkbenchModel moneyWorkbenchModel) { }

}

