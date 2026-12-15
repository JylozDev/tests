namespace Models.Utils.Extensions;

public static class CargoChargeWorkbenchExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingDescription, Int32> <>9__4_0; //Field offset: 0x8
		public static Func<String, Int32, PlotBuildingCargoChargeWorkbenchSlotDescription> <>9__4_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <BuildPlotBuildingSlotsEnum>b__4_0(OutbuildingDescription description) { }

		internal PlotBuildingCargoChargeWorkbenchSlotDescription <BuildPlotBuildingSlotsEnum>b__4_1(string id, int index) { }

	}


	public static CargoChargeWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	private static LocationCargoChargeWorkbenchDescription BuildLocationDescription(CargoChargeWorkbenchDescription description, OrientedPoint orientedPoint, CargoChargeWorkbenchEntityIds entityIds) { }

	public static CargoChargeWorkbenchModel BuildModel(CargoChargeWorkbenchData data, PlotSlotDescription plotSlotDescription, PlotBuildingCargoChargeWorkbenchSlotDescription plotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds cargoChargeWorkbenchEntityIds, OrientedPoint orientedPoint) { }

	public static ReadOnlyEnum<PlotBuildingCargoChargeWorkbenchSlotDescription> BuildPlotBuildingSlotsEnum(ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions) { }

	private static CargoChargeWorkbenchUpgradesEntityIds BuildUpgradesEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static bool CanCollectReward(CargoChargeWorkbenchModel cargoChargeWorkbenchModel) { }

	public static bool CanPutCargoInWorkbench(CargoDescription cargo, CargoChargeWorkbenchModel cargoChargeWorkbenchModel) { }

	public static bool CheckSpawnLootOnSwap(CargoChargeWorkbenchModel cargoChargeWorkbenchModel, CargoChargeWorkbenchDescription newDescription) { }

	public static int GetAssetsValue(CargoChargeWorkbenchModel model) { }

	public static bool HasChargedCargoCollectRewardBonus(SettlementBonusModel settlementBonusModel, CargoChargeWorkbenchTypeDescription workbenchTypeDescription, out float bonusRewardProbability) { }

	public static bool HasLootInside(CargoChargeWorkbenchModel cargoChargeWorkbenchModel) { }

	public static bool HasNotChargedCargo(CargoChargeWorkbenchModel cargoChargeWorkbenchModel) { }

	public static bool TryGetMaxPossibleCollectRewardFromCargo(CargoDescription cargo, CargoChargeWorkbenchTypeDescription workbenchType, SettlementBonusModel settlementBonusModel, out InventoryItemDescription item, out int amount) { }

}

