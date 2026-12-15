namespace Models.References.Builder;

public class LocationMainBuildingDescription : IEquatable<LocationMainBuildingDescription>
{
	[CompilerGenerated]
	private readonly Vector3 <SlotsInteractPosition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InteractDescription <FurnitureInteractDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly OrientedPoint <CollectionTablePoint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "WorkbenchType"})]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> <CargoWorkbenchPoints>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> <StoragePoints>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> <PlotContainers>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> <ShelvingPoints>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PlotLaptopDescription <Npc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Vector3 <PlanningBoard>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly LocationGarageDescription<PlotCarSlotDescription> <CarGarageDescription>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> <Doors>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> <WindowBlinds>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> <WindowBlindsAffections>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly LocationMoneyWorkbenchDescription <MoneyWorkbenchDescription>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly LocationDefenseBlockDescription <DefenseBlockDescription>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> <WaterZones>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "IsBuiltIn"})]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> <FirstAidCabinetPoints>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> <FirstAidCabinetSpawnPoints>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly LocationPlotLaunderingCableDescription <LocationPlotLaunderingCable>k__BackingField; //Field offset: 0xD0

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		 set { } //Length: 24
	}

	public LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "WorkbenchType"})]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OrientedPoint CollectionTablePoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationDefenseBlockDescription DefenseBlockDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "IsBuiltIn"})]
	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> FirstAidCabinetPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public InteractDescription FurnitureInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationPlotLaunderingCableDescription LocationPlotLaunderingCable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public LocationMoneyWorkbenchDescription MoneyWorkbenchDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public PlotLaptopDescription Npc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Vector3 PlanningBoard
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 SlotsInteractPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationMainBuildingDescription(Vector3 SlotsInteractPosition, InteractDescription FurnitureInteractDescription, OrientedPoint CollectionTablePoint, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints, IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers, IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, PlotLaptopDescription Npc, Vector3 PlanningBoard, LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription, IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections, LocationMoneyWorkbenchDescription MoneyWorkbenchDescription, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription, Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> FirstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, LocationPlotLaunderingCableDescription LocationPlotLaunderingCable) { }

	[CompilerGenerated]
	protected LocationMainBuildingDescription(LocationMainBuildingDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationMainBuildingDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 SlotsInteractPosition, out InteractDescription FurnitureInteractDescription, out OrientedPoint CollectionTablePoint, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>>& CargoWorkbenchPoints, out IReadOnlyDictionary<StorageSlotDescription, OrientedPoint>& StoragePoints, out IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription>& PlotContainers, out IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint>& ShelvingPoints, out PlotLaptopDescription Npc, out Vector3 PlanningBoard, out LocationGarageDescription<PlotCarSlotDescription>& CarGarageDescription, out IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription>& Doors, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription>& WindowBlinds, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>& WindowBlindsAffections, out LocationMoneyWorkbenchDescription MoneyWorkbenchDescription, out IReadOnlyList<OBB>& Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription, out Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription>& WaterZones, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>>& FirstAidCabinetPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint>& FirstAidCabinetSpawnPoints, out LocationPlotLaunderingCableDescription LocationPlotLaunderingCable) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationMainBuildingDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public LocationGarageDescription<PlotCarSlotDescription> get_CarGarageDescription() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> get_CargoWorkbenchPoints() { }

	[CompilerGenerated]
	public OrientedPoint get_CollectionTablePoint() { }

	[CompilerGenerated]
	public LocationDefenseBlockDescription get_DefenseBlockDescription() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> get_Doors() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> get_FirstAidCabinetPoints() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> get_FirstAidCabinetSpawnPoints() { }

	[CompilerGenerated]
	public InteractDescription get_FurnitureInteractDescription() { }

	[CompilerGenerated]
	public LocationPlotLaunderingCableDescription get_LocationPlotLaunderingCable() { }

	[CompilerGenerated]
	public LocationMoneyWorkbenchDescription get_MoneyWorkbenchDescription() { }

	[CompilerGenerated]
	public PlotLaptopDescription get_Npc() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_PlanningBoard() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> get_PlotContainers() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> get_ShelvingPoints() { }

	[CompilerGenerated]
	public Vector3 get_SlotsInteractPosition() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> get_StoragePoints() { }

	[CompilerGenerated]
	public Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> get_WaterZones() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> get_WindowBlinds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> get_WindowBlindsAffections() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationMainBuildingDescription left, LocationMainBuildingDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationMainBuildingDescription left, LocationMainBuildingDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_CarGarageDescription(LocationGarageDescription<PlotCarSlotDescription> value) { }

	[CompilerGenerated]
	public void set_CargoWorkbenchPoints(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> value) { }

	[CompilerGenerated]
	public void set_CollectionTablePoint(OrientedPoint value) { }

	[CompilerGenerated]
	public void set_DefenseBlockDescription(LocationDefenseBlockDescription value) { }

	[CompilerGenerated]
	public void set_Doors(IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetPoints(IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetSpawnPoints(IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_FurnitureInteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_LocationPlotLaunderingCable(LocationPlotLaunderingCableDescription value) { }

	[CompilerGenerated]
	public void set_MoneyWorkbenchDescription(LocationMoneyWorkbenchDescription value) { }

	[CompilerGenerated]
	public void set_Npc(PlotLaptopDescription value) { }

	[CompilerGenerated]
	public void set_Obbs(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_PlanningBoard(Vector3 value) { }

	[CompilerGenerated]
	public void set_PlotContainers(IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> value) { }

	[CompilerGenerated]
	public void set_ShelvingPoints(IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_SlotsInteractPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_StoragePoints(IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_WaterZones(Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> value) { }

	[CompilerGenerated]
	public void set_WindowBlinds(IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> value) { }

	[CompilerGenerated]
	public void set_WindowBlindsAffections(IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

