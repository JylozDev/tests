namespace Models.References.Builder;

public class OutbuildingEntityIds : IEquatable<OutbuildingEntityIds>
{
	[CompilerGenerated]
	private readonly int <CollectionTableSlot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CollectionTableEntityIds <CollectionTableEntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly GarageEntityIds<PlotCarSlotDescription> <CarGarageEntityIds>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly GarageEntityIds<PlotHelicopterSlotDescription> <HelicopterGarageEntityIds>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, Int32> <StorageSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> <Storages>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Int32, StorageSlotDescription> <StorageSlotById>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, Int32> <ShelvingSlots>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> <Shelvings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingDoorSlotDescription, Int32> <DoorIds>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly DefenseBlockEntityIds <DefenseBlockEntityIds>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, Int32> <WaterZones>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> <CargoWorkbenchSlots>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> <CargoOpenWorkbenchEntityIds>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> <CargoExchangeWorkbenchEntityIds>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> <FirstAidCabinetSlots>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> <FirstAidCabinets>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, Int32> <CryptoWorkbenchSlots>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> <CryptoWorkbenchEntityIds>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32> <CargoProductionWorkbenchSlots>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> <CargoProductionWorkbenchEntityIds>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32> <CargoChargeWorkbenchSlots>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> <CargoChargeWorkbenchEntityIds>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly int <FurnitureSlotEntityId>k__BackingField; //Field offset: 0xC8

	public GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> CargoChargeWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32> CargoChargeWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> CargoProductionWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32> CargoProductionWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> CargoWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CollectionTableEntityIds CollectionTableEntityIds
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

	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> CryptoWorkbenchEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, Int32> CryptoWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public DefenseBlockEntityIds DefenseBlockEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, Int32> DoorIds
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

	public GarageEntityIds<PlotHelicopterSlotDescription> HelicopterGarageEntityIds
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

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, Int32> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OutbuildingEntityIds(int CollectionTableSlot, CollectionTableEntityIds CollectionTableEntityIds, GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds, GarageEntityIds<PlotHelicopterSlotDescription> HelicopterGarageEntityIds, IReadOnlyDictionary<StorageSlotDescription, Int32> StorageSlots, IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages, IReadOnlyDictionary<Int32, StorageSlotDescription> StorageSlotById, IReadOnlyDictionary<ShelvingSlotDescription, Int32> ShelvingSlots, IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings, IReadOnlyDictionary<OutbuildingDoorSlotDescription, Int32> DoorIds, DefenseBlockEntityIds DefenseBlockEntityIds, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, Int32> WaterZones, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> CargoWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds, IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> FirstAidCabinetSlots, IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> FirstAidCabinets, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, Int32> CryptoWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> CryptoWorkbenchEntityIds, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32> CargoProductionWorkbenchSlots, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> CargoProductionWorkbenchEntityIds, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32> CargoChargeWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> CargoChargeWorkbenchEntityIds, int FurnitureSlotEntityId) { }

	[CompilerGenerated]
	protected OutbuildingEntityIds(OutbuildingEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override OutbuildingEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int CollectionTableSlot, out CollectionTableEntityIds CollectionTableEntityIds, out GarageEntityIds<PlotCarSlotDescription>& CarGarageEntityIds, out GarageEntityIds<PlotHelicopterSlotDescription>& HelicopterGarageEntityIds, out IReadOnlyDictionary<StorageSlotDescription, Int32>& StorageSlots, out IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds>& Storages, out IReadOnlyDictionary<Int32, StorageSlotDescription>& StorageSlotById, out IReadOnlyDictionary<ShelvingSlotDescription, Int32>& ShelvingSlots, out IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds>& Shelvings, out IReadOnlyDictionary<OutbuildingDoorSlotDescription, Int32>& DoorIds, out DefenseBlockEntityIds DefenseBlockEntityIds, out IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, Int32>& WaterZones, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32>& CargoWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds>& CargoOpenWorkbenchEntityIds, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds>& CargoExchangeWorkbenchEntityIds, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32>& FirstAidCabinetSlots, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32>& FirstAidCabinets, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, Int32>& CryptoWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds>& CryptoWorkbenchEntityIds, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32>& CargoProductionWorkbenchSlots, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds>& CargoProductionWorkbenchEntityIds, out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32>& CargoChargeWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds>& CargoChargeWorkbenchEntityIds, out int FurnitureSlotEntityId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(OutbuildingEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public GarageEntityIds<PlotCarSlotDescription> get_CarGarageEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> get_CargoChargeWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32> get_CargoChargeWorkbenchSlots() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> get_CargoExchangeWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> get_CargoOpenWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> get_CargoProductionWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32> get_CargoProductionWorkbenchSlots() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> get_CargoWorkbenchSlots() { }

	[CompilerGenerated]
	public CollectionTableEntityIds get_CollectionTableEntityIds() { }

	[CompilerGenerated]
	public int get_CollectionTableSlot() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> get_CryptoWorkbenchEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, Int32> get_CryptoWorkbenchSlots() { }

	[CompilerGenerated]
	public DefenseBlockEntityIds get_DefenseBlockEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, Int32> get_DoorIds() { }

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
	public GarageEntityIds<PlotHelicopterSlotDescription> get_HelicopterGarageEntityIds() { }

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
	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, Int32> get_WaterZones() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(OutbuildingEntityIds left, OutbuildingEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(OutbuildingEntityIds left, OutbuildingEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CarGarageEntityIds(GarageEntityIds<PlotCarSlotDescription> value) { }

	[CompilerGenerated]
	public void set_CargoChargeWorkbenchEntityIds(IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CargoChargeWorkbenchSlots(IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_CargoExchangeWorkbenchEntityIds(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CargoOpenWorkbenchEntityIds(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CargoProductionWorkbenchEntityIds(IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CargoProductionWorkbenchSlots(IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_CargoWorkbenchSlots(IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_CollectionTableEntityIds(CollectionTableEntityIds value) { }

	[CompilerGenerated]
	public void set_CollectionTableSlot(int value) { }

	[CompilerGenerated]
	public void set_CryptoWorkbenchEntityIds(IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> value) { }

	[CompilerGenerated]
	public void set_CryptoWorkbenchSlots(IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_DefenseBlockEntityIds(DefenseBlockEntityIds value) { }

	[CompilerGenerated]
	public void set_DoorIds(IReadOnlyDictionary<OutbuildingDoorSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinets(IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetSlots(IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_FurnitureSlotEntityId(int value) { }

	[CompilerGenerated]
	public void set_HelicopterGarageEntityIds(GarageEntityIds<PlotHelicopterSlotDescription> value) { }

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
	public void set_WaterZones(IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

