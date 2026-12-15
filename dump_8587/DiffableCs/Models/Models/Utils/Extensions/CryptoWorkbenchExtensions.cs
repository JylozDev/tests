namespace Models.Utils.Extensions;

[Extension]
public static class CryptoWorkbenchExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingDescription, Int32> <>9__3_0; //Field offset: 0x8
		public static Func<String, Int32, PlotBuildingCryptoWorkbenchSlotDescription> <>9__3_1; //Field offset: 0x10
		public static Func<CryptoWorkbenchDescription, Int32> <>9__4_0; //Field offset: 0x18
		public static Func<String, Int32, CryptoWorkbenchVideoCardSlotDescription> <>9__4_1; //Field offset: 0x20
		public static Func<CryptoWorkbenchDescription, Int32> <>9__5_0; //Field offset: 0x28
		public static Func<String, Int32, CryptoWorkbenchEfficiencyUpgradeSlotDescription> <>9__5_1; //Field offset: 0x30
		public static Func<CryptoWorkbenchDescription, Int32> <>9__6_0; //Field offset: 0x38
		public static Func<String, Int32, CryptoWorkbenchSpeedupUpgradeSlotDescription> <>9__6_1; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal int <BuildCryptoWorkbenchEfficiencyUpgradeSlotsEnum>b__5_0(CryptoWorkbenchDescription description) { }

		internal CryptoWorkbenchEfficiencyUpgradeSlotDescription <BuildCryptoWorkbenchEfficiencyUpgradeSlotsEnum>b__5_1(string id, int index) { }

		internal int <BuildCryptoWorkbenchSpeedupUpgradeSlotsEnum>b__6_0(CryptoWorkbenchDescription description) { }

		internal CryptoWorkbenchSpeedupUpgradeSlotDescription <BuildCryptoWorkbenchSpeedupUpgradeSlotsEnum>b__6_1(string id, int index) { }

		internal int <BuildCryptoWorkbenchVideoCardSlotsEnum>b__4_0(CryptoWorkbenchDescription description) { }

		internal CryptoWorkbenchVideoCardSlotDescription <BuildCryptoWorkbenchVideoCardSlotsEnum>b__4_1(string id, int index) { }

		internal int <BuildPlotBuildingCryptoWorkbenchSlotsEnum>b__3_0(OutbuildingDescription description) { }

		internal PlotBuildingCryptoWorkbenchSlotDescription <BuildPlotBuildingCryptoWorkbenchSlotsEnum>b__3_1(string id, int index) { }

	}


	public static ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeSlotDescription> BuildCryptoWorkbenchEfficiencyUpgradeSlotsEnum(ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions) { }

	public static ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeSlotDescription> BuildCryptoWorkbenchSpeedupUpgradeSlotsEnum(ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions) { }

	public static ReadOnlyEnum<CryptoWorkbenchVideoCardSlotDescription> BuildCryptoWorkbenchVideoCardSlotsEnum(ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions) { }

	public static CryptoWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationCryptoWorkbenchDescription BuildLocationDescription(CryptoWorkbenchDescription description, OrientedPoint orientedPoint, CryptoWorkbenchEntityIds entityIds) { }

	public static ReadOnlyEnum<PlotBuildingCryptoWorkbenchSlotDescription> BuildPlotBuildingCryptoWorkbenchSlotsEnum(ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions) { }

	[Extension]
	public static void UpdateFlags(CryptoWorkbenchPublicModel publicModel, CryptoWorkbenchPrivateModel privateModel) { }

}

