namespace Models.Utils.Extensions;

[Extension]
public static class CargoExchangeWorkbenchExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription, Int32> <>9__8_0; //Field offset: 0x8
		public static Func<String, Int32, CargoExchangeWorkbenchSlotDescription> <>9__9_1; //Field offset: 0x10
		public static Func<CargoExchangeWorkbenchDescription, Int32> <>9__10_0; //Field offset: 0x18
		public static Func<String, Int32, CargoExchangeWorkbenchSpeedupUpgradeSlotDescription> <>9__10_1; //Field offset: 0x20
		public static Func<CargoExchangeWorkbenchDescription, Int32> <>9__11_0; //Field offset: 0x28
		public static Func<String, Int32, CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription> <>9__11_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal int <BuildAdditionalSlotUpgradeSlotsEnum>b__11_0(CargoExchangeWorkbenchDescription description) { }

		internal CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription <BuildAdditionalSlotUpgradeSlotsEnum>b__11_1(string id, int index) { }

		internal CargoExchangeWorkbenchSlotDescription <BuildSlotsEnum>b__9_1(string id, int index) { }

		internal int <BuildSpeedupUpgradeSlotsEnum>b__10_0(CargoExchangeWorkbenchDescription description) { }

		internal CargoExchangeWorkbenchSpeedupUpgradeSlotDescription <BuildSpeedupUpgradeSlotsEnum>b__10_1(string id, int index) { }

		internal int <GetMaxAdditionalSlotsPerUpgrade>b__8_0(CargoExchangeWorkbenchAdditionalSlotUpgradeDescription description) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public int maxAdditionalSlots; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal int <BuildSlotsEnum>b__0(CargoExchangeWorkbenchDescription description) { }

	}


	public static bool AnyWorking(CargoExchangeWorkbenchModel model, long time) { }

	public static ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription> BuildAdditionalSlotUpgradeSlotsEnum(ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptions) { }

	public static CargoExchangeWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	private static LocationCargoExchangeWorkbenchDescription BuildLocationDescription(CargoExchangeWorkbenchDescription description, OrientedPoint orientedPoint, CargoExchangeWorkbenchEntityIds entityIds) { }

	public static CargoExchangeWorkbenchModel BuildModel(CargoExchangeWorkbenchData data, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchDescription cargoExchangeWorkbenchDescription, CargoExchangeWorkbenchEntityIds cargoExchangeWorkbenchEntityIds, OrientedPoint orientedPoint) { }

	public static ReadOnlyEnum<CargoExchangeWorkbenchSlotDescription> BuildSlotsEnum(ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptions, int maxAdditionalSlots) { }

	public static ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription> BuildSpeedupUpgradeSlotsEnum(ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptions) { }

	public static bool CheckSpawnLootOnAdditionalSlotUpgradeSwap(IReadOnlyList<CargoExchangeWorkbenchSlotModel> slots, CargoExchangeWorkbenchAdditionalSlotUpgradeDescription newDescription) { }

	public static bool CheckSpawnLootOnSwap(CargoExchangeWorkbenchModel model, CargoExchangeWorkbenchDescription newDescription) { }

	public static int GetAssetsValue(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel) { }

	public static List<CargoExchangeWorkbenchSlotModel> GetCargoSlotModelsByUpgradeSlot(CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription upgradeSlotDescription, CargoExchangeWorkbenchDescription workbenchDescription, Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> modelSlots) { }

	public static int GetMaxAdditionalSlotsPerUpgrade(ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> cargoExchangeWorkbenchAdditionalSlotUpgradeDescriptions) { }

	[Extension]
	public static int GetMaxSlots(CargoExchangeWorkbenchDescription description) { }

	public static bool HasLootInside(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel) { }

}

