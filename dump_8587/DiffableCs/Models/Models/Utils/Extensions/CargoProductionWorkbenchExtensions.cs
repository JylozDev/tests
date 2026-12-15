namespace Models.Utils.Extensions;

public static class CargoProductionWorkbenchExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingDescription, Int32> <>9__2_0; //Field offset: 0x8
		public static Func<String, Int32, CargoProductionWorkbenchSlotDescription> <>9__2_1; //Field offset: 0x10
		public static Func<CargoProductionWorkbenchDescription, Int32> <>9__3_0; //Field offset: 0x18
		public static Func<String, Int32, CargoProductionWorkbenchResultCargoSlotDescription> <>9__3_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int <BuildCargoProductionWorkbenchOutbuildingSlotsEnum>b__2_0(OutbuildingDescription description) { }

		internal CargoProductionWorkbenchSlotDescription <BuildCargoProductionWorkbenchOutbuildingSlotsEnum>b__2_1(string id, int index) { }

		internal int <BuildCargoProductionWorkbenchResultCargoSlotsEnum>b__3_0(CargoProductionWorkbenchDescription description) { }

		internal CargoProductionWorkbenchResultCargoSlotDescription <BuildCargoProductionWorkbenchResultCargoSlotsEnum>b__3_1(string id, int index) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Vector3 position; //Field offset: 0x10
		public Quaternion orientation; //Field offset: 0x1C

		public <>c__DisplayClass5_0() { }

		internal Vector3 <BuildLocationDescription>b__0(Vector3 point) { }

	}


	public static ReadOnlyEnum<CargoProductionWorkbenchSlotDescription> BuildCargoProductionWorkbenchOutbuildingSlotsEnum(ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions) { }

	public static ReadOnlyEnum<CargoProductionWorkbenchResultCargoSlotDescription> BuildCargoProductionWorkbenchResultCargoSlotsEnum(ReadOnlyEnum<CargoProductionWorkbenchDescription> workbenchDescriptions) { }

	public static CargoProductionWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	private static LocationCargoProductionWorkbenchDescription BuildLocationDescription(CargoProductionWorkbenchDescription description, OrientedPoint orientedPoint, CargoProductionWorkbenchEntityIds entityIds) { }

	public static CargoProductionWorkbenchModel BuildModel(CargoProductionWorkbenchData data, CargoProductionWorkbenchSlotDescription slot, CargoProductionWorkbenchEntityIds entityIds, OrientedPoint orientedPoint) { }

	private static CargoProductionWorkbenchUpgradesEntityIds BuildUpgradesEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static bool CheckSpawnOrLostLootOnSwap(CargoProductionWorkbenchModel model, CargoProductionWorkbenchDescription newDescription) { }

	public static int GetAssetsValue(CargoProductionWorkbenchModel model) { }

	public static bool IsEmpty(CargoProductionWorkbenchRecipeDescription recipe, IEnumerable<CargoProductionWorkbenchResultCargoSlotModel> slots) { }

	public static bool IsEmpty(CargoProductionWorkbenchModel model) { }

	public static bool IsResultCargoSlotEmpty(CargoProductionWorkbenchResultCargoSlotModel model) { }

	public static bool IsResultCargoSlotsEmpty(IEnumerable<CargoProductionWorkbenchResultCargoSlotModel> slots) { }

	public static bool IsWorking(long endTs) { }

	public static bool IsWorking(CargoProductionWorkbenchModel model) { }

	public static bool TryGetEmptyResultCargoSlot(CargoProductionWorkbenchModel model, out CargoProductionWorkbenchResultCargoSlotModel result) { }

}

