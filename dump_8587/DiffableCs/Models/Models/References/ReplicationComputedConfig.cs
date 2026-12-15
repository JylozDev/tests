namespace Models.References;

public class ReplicationComputedConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettlementDatabaseEntitiesDescription, Int32> <>9__0_0; //Field offset: 0x8
		public static Func<SettlementDatabaseEntitiesDescription, Int32> <>9__0_1; //Field offset: 0x10
		public static Func<CargoProductionWorkbenchDescription, Int32> <>9__24_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__0_0(SettlementDatabaseEntitiesDescription description) { }

		internal int <.ctor>b__0_1(SettlementDatabaseEntitiesDescription description) { }

		internal int <CalculateCargoProductionWorkbenchMaxResultCount>b__24_0(CargoProductionWorkbenchDescription description) { }

	}

	[CompilerGenerated]
	private readonly int <MaxDefensePoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxPoliceBadgesCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <MaxVideoCardResourcePoints>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <CargoProductionWorkbenchMaxResultCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <MaxSettlementDatabaseKinematicObjectsControllersCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxSettlementDatabaseDefenseBlocksCount>k__BackingField; //Field offset: 0x24

	public int CargoProductionWorkbenchMaxResultCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxDefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxPoliceBadgesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxSettlementDatabaseDefenseBlocksCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxSettlementDatabaseKinematicObjectsControllersCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxVideoCardResourcePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ReplicationComputedConfig(References references, ReadOnlyEnum<DefenseBlockModuleSlotDescription> defenseModuleSlots) { }

	private static int CalculateCargoProductionWorkbenchMaxResultCount(ReadOnlyEnum<CargoProductionWorkbenchDescription> workbenches) { }

	private int CalculateMaxDefensePoints(References references, ReadOnlyEnum<DefenseBlockModuleSlotDescription> defenseModuleSlots) { }

	private int CalculateMaxPlotBuildingDefenseBlockBaseDefensePoints(ReadOnlyEnum<DefenseBlockDescription> descriptions) { }

	private int CalculateMaxPoliceBadgesCount(ReadOnlyEnum<InventoryItemDescription> items, InventoryCellsSizeDescription characterInventoryCellsSize) { }

	private int CalculateMaxSettlementBuildingBonusDefensePoints(RealmVersionedDescriptionValues realmVersions) { }

	private static int CalculateMaxSettlementDatabaseEntitiesCount(Func<SettlementDatabaseEntitiesDescription, Int32> getEntitiesCountFunc) { }

	private int CalculateMaxVideoCardResourcePoints(ReadOnlyEnum<InventoryItemDescription> items) { }

	[CompilerGenerated]
	public int get_CargoProductionWorkbenchMaxResultCount() { }

	[CompilerGenerated]
	public int get_MaxDefensePoints() { }

	[CompilerGenerated]
	public int get_MaxPoliceBadgesCount() { }

	[CompilerGenerated]
	public int get_MaxSettlementDatabaseDefenseBlocksCount() { }

	[CompilerGenerated]
	public int get_MaxSettlementDatabaseKinematicObjectsControllersCount() { }

	[CompilerGenerated]
	public int get_MaxVideoCardResourcePoints() { }

}

