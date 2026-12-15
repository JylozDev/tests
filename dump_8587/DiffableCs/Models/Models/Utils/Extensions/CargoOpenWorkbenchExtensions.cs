namespace Models.Utils.Extensions;

[Extension]
public static class CargoOpenWorkbenchExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoOpenWorkbenchDescription, Int32> <>9__10_0; //Field offset: 0x8
		public static Func<String, Int32, CargoOpenWorkbenchSlotDescription> <>9__10_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <BuildCargoOpenWorkbenchSlotsEnum>b__10_0(CargoOpenWorkbenchDescription description) { }

		internal CargoOpenWorkbenchSlotDescription <BuildCargoOpenWorkbenchSlotsEnum>b__10_1(string id, int index) { }

	}


	public static ReadOnlyEnum<CargoOpenWorkbenchSlotDescription> BuildCargoOpenWorkbenchSlotsEnum(ReadOnlyEnum<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptions) { }

	public static CargoOpenWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationCargoOpenWorkbenchDescription BuildLocationDescription(CargoOpenWorkbenchDescription description, OrientedPoint orientedPoint, CargoOpenWorkbenchEntityIds entityIds) { }

	public static CargoOpenWorkbenchModel BuildModel(CargoOpenWorkbenchData data, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDescription cargoOpenWorkbenchDescription, CargoOpenWorkbenchEntityIds cargoOpenWorkbenchEntityIds, OrientedPoint orientedPoint) { }

	public static ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> BuildSlotsEnum(ReadOnlyEnum<T> buildingDescriptions, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> plotBuildingCargoWorkbenchSlots, Func<T, Int32> getBuildingSlotsCount) { }

	private static CargoOpenWorkbenchUpgradeSlotsEntityIds BuildUpgradesEntityIds(IEntityIdGenerator entityIdGenerator) { }

	[Extension]
	public static bool CanBeOpened(CargoDescription cargoDescription, CargoOpenWorkbenchDescription workbenchDescription) { }

	public static bool CheckSpawnLootOnSwap(CargoOpenWorkbenchModel model, CargoOpenWorkbenchDescription newDescription, long now) { }

	public static int GetAssetsValue(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, WorldEntitiesModel worldEntitiesModel) { }

	public static CargoOpenWorkbenchSlotDescription GetCargoSlotByUpgradeSlot(CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription slot) { }

	private static Vector3 GetInteractPoint(Vector3 position, Quaternion orientation, Vector3 localCenterPoint) { }

	public static int GetSlotsAssetsValue(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, WorldEntitiesModel worldEntitiesModel) { }

	public static CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription GetUpgradeSlotByCargoSlot(CargoOpenWorkbenchSlotDescription slot) { }

	public static bool HasLootInside(CargoOpenWorkbenchModel cargoOpenWorkbenchModel) { }

	public static bool IsCollectionCargo(CargoDescription cargo, out CollectionDescription collectionDescription) { }

	public static bool IsCollectionCargo(ComputedReferences computedReferences, CargoDescription cargo, out CollectionDescription collectionDescription) { }

}

