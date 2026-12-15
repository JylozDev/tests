namespace Models.References.Builder;

public class MainBuildingEntityIds : IEquatable<MainBuildingEntityIds>
{
	[CompilerGenerated]
	private readonly int <CollectionTableSlot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CollectionTableEntityIds <CollectionTable>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> <CargoWorkbenchSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> <CargoOpenWorkbenchEntityIds>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> <CargoExchangeWorkbenchEntityIds>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, Int32> <StorageSlots>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> <Storages>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Int32, StorageSlotDescription> <StorageSlotById>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Int32, PlotContainerDescription> <PlotContainerById>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> <PlotContainerIds>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, Int32> <ShelvingSlots>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> <Shelvings>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <Npc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly int <PlanningBoard>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly GarageEntityIds<PlotCarSlotDescription> <CarGarageEntityIds>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingDoorSlotDescription, Int32> <DoorIds>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, Int32> <WindowBlindsIds>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly MoneyWorkbenchEntityIds <MoneyWorkbench>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly DefenseBlockEntityIds <DefenseBlockEntityIds>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, Int32> <WaterZones>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> <FirstAidCabinetSlots>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> <FirstAidCabinets>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly int <LaunderingCableEntityId>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly int <FurnitureSlotEntityId>k__BackingField; //Field offset: 0xBC

	public GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> CargoWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CollectionTableEntityIds CollectionTable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int CollectionTableSlot
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DefenseBlockEntityIds DefenseBlockEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, Int32> DoorIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> FirstAidCabinets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> FirstAidCabinetSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public int FurnitureSlotEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int LaunderingCableEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public MoneyWorkbenchEntityIds MoneyWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public int Npc
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int PlanningBoard
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IReadOnlyDictionary<Int32, PlotContainerDescription> PlotContainerById
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> PlotContainerIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<ShelvingSlotDescription, Int32> ShelvingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<Int32, StorageSlotDescription> StorageSlotById
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<StorageSlotDescription, Int32> StorageSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, Int32> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, Int32> WindowBlindsIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public MainBuildingEntityIds(int CollectionTableSlot, CollectionTableEntityIds CollectionTable, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> CargoWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds, IReadOnlyDictionary<StorageSlotDescription, Int32> StorageSlots, IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages, IReadOnlyDictionary<Int32, StorageSlotDescription> StorageSlotById, IReadOnlyDictionary<Int32, PlotContainerDescription> PlotContainerById, IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> PlotContainerIds, IReadOnlyDictionary<ShelvingSlotDescription, Int32> ShelvingSlots, IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings, int Npc, int PlanningBoard, GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds, IReadOnlyDictionary<MainBuildingDoorSlotDescription, Int32> DoorIds, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, Int32> WindowBlindsIds, MoneyWorkbenchEntityIds MoneyWorkbench, DefenseBlockEntityIds DefenseBlockEntityIds, IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, Int32> WaterZones, IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> FirstAidCabinetSlots, IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> FirstAidCabinets, int LaunderingCableEntityId, int FurnitureSlotEntityId) { }

	[CompilerGenerated]
	protected MainBuildingEntityIds(MainBuildingEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override MainBuildingEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int CollectionTableSlot, out CollectionTableEntityIds CollectionTable, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32>& CargoWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds>& CargoOpenWorkbenchEntityIds, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds>& CargoExchangeWorkbenchEntityIds, out IReadOnlyDictionary<StorageSlotDescription, Int32>& StorageSlots, out IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds>& Storages, out IReadOnlyDictionary<Int32, StorageSlotDescription>& StorageSlotById, out IReadOnlyDictionary<Int32, PlotContainerDescription>& PlotContainerById, out IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds>& PlotContainerIds, out IReadOnlyDictionary<ShelvingSlotDescription, Int32>& ShelvingSlots, out IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds>& Shelvings, out int Npc, out int PlanningBoard, out GarageEntityIds<PlotCarSlotDescription>& CarGarageEntityIds, out IReadOnlyDictionary<MainBuildingDoorSlotDescription, Int32>& DoorIds, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, Int32>& WindowBlindsIds, out MoneyWorkbenchEntityIds MoneyWorkbench, out DefenseBlockEntityIds DefenseBlockEntityIds, out IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, Int32>& WaterZones, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32>& FirstAidCabinetSlots, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32>& FirstAidCabinets, out int LaunderingCableEntityId, out int FurnitureSlotEntityId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MainBuildingEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public GarageEntityIds<PlotCarSlotDescription> get_CarGarageEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> get_CargoExchangeWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> get_CargoOpenWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> get_CargoWorkbenchSlots() { }

	[CompilerGenerated]
	public CollectionTableEntityIds get_CollectionTable() { }

	[CompilerGenerated]
	public int get_CollectionTableSlot() { }

	[CompilerGenerated]
	public DefenseBlockEntityIds get_DefenseBlockEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, Int32> get_DoorIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> get_FirstAidCabinets() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> get_FirstAidCabinetSlots() { }

	[CompilerGenerated]
	public int get_FurnitureSlotEntityId() { }

	[CompilerGenerated]
	public int get_LaunderingCableEntityId() { }

	[CompilerGenerated]
	public MoneyWorkbenchEntityIds get_MoneyWorkbench() { }

	[CompilerGenerated]
	public int get_Npc() { }

	[CompilerGenerated]
	public int get_PlanningBoard() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Int32, PlotContainerDescription> get_PlotContainerById() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> get_PlotContainerIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> get_Shelvings() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<ShelvingSlotDescription, Int32> get_ShelvingSlots() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> get_Storages() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Int32, StorageSlotDescription> get_StorageSlotById() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<StorageSlotDescription, Int32> get_StorageSlots() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, Int32> get_WaterZones() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, Int32> get_WindowBlindsIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MainBuildingEntityIds left, MainBuildingEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MainBuildingEntityIds left, MainBuildingEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CarGarageEntityIds(GarageEntityIds<PlotCarSlotDescription> value) { }

	[CompilerGenerated]
	public void set_CargoExchangeWorkbenchEntityIds(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CargoOpenWorkbenchEntityIds(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CargoWorkbenchSlots(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_CollectionTable(CollectionTableEntityIds value) { }

	[CompilerGenerated]
	public void set_CollectionTableSlot(int value) { }

	[CompilerGenerated]
	public void set_DefenseBlockEntityIds(DefenseBlockEntityIds value) { }

	[CompilerGenerated]
	public void set_DoorIds(IReadOnlyDictionary<MainBuildingDoorSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinets(IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetSlots(IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_FurnitureSlotEntityId(int value) { }

	[CompilerGenerated]
	public void set_LaunderingCableEntityId(int value) { }

	[CompilerGenerated]
	public void set_MoneyWorkbench(MoneyWorkbenchEntityIds value) { }

	[CompilerGenerated]
	public void set_Npc(int value) { }

	[CompilerGenerated]
	public void set_PlanningBoard(int value) { }

	[CompilerGenerated]
	public void set_PlotContainerById(IReadOnlyDictionary<Int32, PlotContainerDescription> value) { }

	[CompilerGenerated]
	public void set_PlotContainerIds(IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> value) { }

	[CompilerGenerated]
	public void set_Shelvings(IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> value) { }

	[CompilerGenerated]
	public void set_ShelvingSlots(IReadOnlyDictionary<ShelvingSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_Storages(IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> value) { }

	[CompilerGenerated]
	public void set_StorageSlotById(IReadOnlyDictionary<Int32, StorageSlotDescription> value) { }

	[CompilerGenerated]
	public void set_StorageSlots(IReadOnlyDictionary<StorageSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_WaterZones(IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_WindowBlindsIds(IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

