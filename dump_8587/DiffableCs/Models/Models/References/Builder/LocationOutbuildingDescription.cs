namespace Models.References.Builder;

public class LocationOutbuildingDescription : IEquatable<LocationOutbuildingDescription>
{
	[CompilerGenerated]
	private readonly Vector3 <SlotsInteractPosition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InteractDescription <FurnitureInteractDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly OrientedPoint <CollectionTablePoint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LocationGarageDescription<PlotCarSlotDescription> <CarGarage>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly LocationGarageDescription<PlotHelicopterSlotDescription> <HelicopterGarage>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> <StoragePoints>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> <ShelvingPoints>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> <Doors>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly LocationDefenseBlockDescription <DefenseBlockDescription>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> <WaterZones>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "WorkbenchType"})]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> <CargoWorkbenchPoints>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "IsBuiltIn"})]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> <FirstAidCabinetPoints>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> <FirstAidCabinetSpawnPoints>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> <CryptoWorkbenchPoints>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> <CargoProductionWorkbenchPoints>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "WorkbenchType"})]
	private readonly IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>> <CargoChargeWorkbenchPoints>k__BackingField; //Field offset: 0xB0

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public LocationGarageDescription<PlotCarSlotDescription> CarGarage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "WorkbenchType"})]
	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>> CargoChargeWorkbenchPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "WorkbenchType"})]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public OrientedPoint CollectionTablePoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public LocationDefenseBlockDescription DefenseBlockDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors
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

	public LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyList<OBB> Obbs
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

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationOutbuildingDescription(Vector3 SlotsInteractPosition, InteractDescription FurnitureInteractDescription, OrientedPoint CollectionTablePoint, LocationGarageDescription<PlotCarSlotDescription> CarGarage, LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage, IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> FirstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>> CargoChargeWorkbenchPoints) { }

	[CompilerGenerated]
	protected LocationOutbuildingDescription(LocationOutbuildingDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationOutbuildingDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 SlotsInteractPosition, out InteractDescription FurnitureInteractDescription, out OrientedPoint CollectionTablePoint, out LocationGarageDescription<PlotCarSlotDescription>& CarGarage, out LocationGarageDescription<PlotHelicopterSlotDescription>& HelicopterGarage, out IReadOnlyDictionary<StorageSlotDescription, OrientedPoint>& StoragePoints, out IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint>& ShelvingPoints, out IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription>& Doors, out IReadOnlyList<OBB>& Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription, out IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription>& WaterZones, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>>& CargoWorkbenchPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>>& FirstAidCabinetPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint>& FirstAidCabinetSpawnPoints, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint>& CryptoWorkbenchPoints, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint>& CargoProductionWorkbenchPoints, out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>>& CargoChargeWorkbenchPoints) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationOutbuildingDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public LocationGarageDescription<PlotCarSlotDescription> get_CarGarage() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>> get_CargoChargeWorkbenchPoints() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> get_CargoProductionWorkbenchPoints() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> get_CargoWorkbenchPoints() { }

	[CompilerGenerated]
	public OrientedPoint get_CollectionTablePoint() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> get_CryptoWorkbenchPoints() { }

	[CompilerGenerated]
	public LocationDefenseBlockDescription get_DefenseBlockDescription() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> get_Doors() { }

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
	public LocationGarageDescription<PlotHelicopterSlotDescription> get_HelicopterGarage() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> get_ShelvingPoints() { }

	[CompilerGenerated]
	public Vector3 get_SlotsInteractPosition() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> get_StoragePoints() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> get_WaterZones() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationOutbuildingDescription left, LocationOutbuildingDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationOutbuildingDescription left, LocationOutbuildingDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_CarGarage(LocationGarageDescription<PlotCarSlotDescription> value) { }

	[CompilerGenerated]
	public void set_CargoChargeWorkbenchPoints(IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>> value) { }

	[CompilerGenerated]
	public void set_CargoProductionWorkbenchPoints(IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_CargoWorkbenchPoints(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> value) { }

	[CompilerGenerated]
	public void set_CollectionTablePoint(OrientedPoint value) { }

	[CompilerGenerated]
	public void set_CryptoWorkbenchPoints(IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_DefenseBlockDescription(LocationDefenseBlockDescription value) { }

	[CompilerGenerated]
	public void set_Doors(IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetPoints(IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetSpawnPoints(IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_FurnitureInteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_HelicopterGarage(LocationGarageDescription<PlotHelicopterSlotDescription> value) { }

	[CompilerGenerated]
	public void set_Obbs(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_ShelvingPoints(IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_SlotsInteractPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_StoragePoints(IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_WaterZones(IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

