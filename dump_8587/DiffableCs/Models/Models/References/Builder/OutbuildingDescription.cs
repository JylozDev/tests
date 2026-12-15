namespace Models.References.Builder;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class OutbuildingDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BoxColliderDescription[] <BlockingColliders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <FurnitureSlotsInteractPosition>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <FurnitureInteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(2)]
	private readonly PlotConstructionSlotDescription <CollectionTableSlot>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly PlotGarageDescription<PlotCarSlotDescription> <CarGarage>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly PlotGarageDescription<PlotHelicopterSlotDescription> <HelicopterGarage>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly PlotDefenseBlockDescription <DefenseBlock>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> <StorageSlotsCollection>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> <ShelvingSlotsCollection>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<OutbuildingDoorSlotDescription, PlotDoorDescription>> <DoorsCollection>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> <KinematicObjectsControllersCollection>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> <WaterZonesCollection>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> <CargoWorkbenchSlotsCollection>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> <FirstAidCabinetSlotsCollection>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> <CryptoWorkbenchSlotsCollection>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> <CargoProductionWorkbenchSlotsCollection>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IReadOnlyList<TerrainCarveZoneDescription> <TerrainCarveZones>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CargoChargeWorkbenchPlotConstructionSlotDescription>> <CargoChargeWorkbenchSlotsCollection>k__BackingField; //Field offset: 0xC8

	public BoxColliderDescription[] BlockingColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public PlotGarageDescription<PlotCarSlotDescription> CarGarage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription> CargoChargeWorkbenchSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<CargoChargeWorkbenchPlotConstructionSlotDescription>> CargoChargeWorkbenchSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<PlotConstructionSlotDescription> CargoProductionWorkbenchSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> CargoProductionWorkbenchSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> CargoWorkbenchSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> CargoWorkbenchSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public PlotConstructionSlotDescription CollectionTableSlot
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<PlotConstructionSlotDescription> CryptoWorkbenchSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> CryptoWorkbenchSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotDefenseBlockDescription DefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotBuildingDefenseSettingsDescription DefenseSettings
	{
		 get { } //Length: 29
	}

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription> Doors
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<OutbuildingDoorSlotDescription, PlotDoorDescription>> DoorsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> FirstAidCabinetSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> FirstAidCabinetSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InteractDescription FurnitureInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 FurnitureSlotsInteractPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public bool HasCarGarage
	{
		 get { } //Length: 9
	}

	public bool HasCollectionTable
	{
		 get { } //Length: 9
	}

	public bool HasHelicopterGarage
	{
		 get { } //Length: 9
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public PlotGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> ShelvingSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> ShelvingSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> StorageSlots
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> StorageSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<TerrainCarveZoneDescription> TerrainCarveZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription> WaterZones
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> WaterZonesCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OutbuildingDescription(string id, int index, IReadOnlyList<OBB> obbs, BoxColliderDescription[] blockingColliders, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, PlotGarageDescription<PlotCarSlotDescription> carGarage, PlotGarageDescription<PlotHelicopterSlotDescription> helicopterGarage, Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> storageSlotsCollection, Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> shelvingSlotsCollection, Lazy<IReadOnlyDictionary`2<OutbuildingDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, Lazy<IReadOnlyDictionary`2<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> waterZonesCollection, Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> cargoWorkbenchSlotsCollection, Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> firstAidCabinetSlotsCollection, Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> cryptoWorkbenchSlotsCollection, Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> cargoProductionWorkbenchSlotsCollection, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, Lazy<IReadOnlyList`1<CargoChargeWorkbenchPlotConstructionSlotDescription>> cargoChargeWorkbenchSlotsCollection) { }

	[CompilerGenerated]
	public BoxColliderDescription[] get_BlockingColliders() { }

	[CompilerGenerated]
	public PlotGarageDescription<PlotCarSlotDescription> get_CarGarage() { }

	public IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription> get_CargoChargeWorkbenchSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CargoChargeWorkbenchPlotConstructionSlotDescription>> get_CargoChargeWorkbenchSlotsCollection() { }

	public IReadOnlyList<PlotConstructionSlotDescription> get_CargoProductionWorkbenchSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> get_CargoProductionWorkbenchSlotsCollection() { }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> get_CargoWorkbenchSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> get_CargoWorkbenchSlotsCollection() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public PlotConstructionSlotDescription get_CollectionTableSlot() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	public IReadOnlyList<PlotConstructionSlotDescription> get_CryptoWorkbenchSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<PlotConstructionSlotDescription>> get_CryptoWorkbenchSlotsCollection() { }

	[CompilerGenerated]
	public PlotDefenseBlockDescription get_DefenseBlock() { }

	public PlotBuildingDefenseSettingsDescription get_DefenseSettings() { }

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription> get_Doors() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<OutbuildingDoorSlotDescription, PlotDoorDescription>> get_DoorsCollection() { }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> get_FirstAidCabinetSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> get_FirstAidCabinetSlotsCollection() { }

	[CompilerGenerated]
	public InteractDescription get_FurnitureInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_FurnitureSlotsInteractPosition() { }

	public bool get_HasCarGarage() { }

	public bool get_HasCollectionTable() { }

	public bool get_HasHelicopterGarage() { }

	[CompilerGenerated]
	public PlotGarageDescription<PlotHelicopterSlotDescription> get_HelicopterGarage() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	public IReadOnlyList<KinematicObjectsControllerDescription> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> get_KinematicObjectsControllersCollection() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	public IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> get_ShelvingSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> get_ShelvingSlotsCollection() { }

	public IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> get_StorageSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> get_StorageSlotsCollection() { }

	[CompilerGenerated]
	public IReadOnlyList<TerrainCarveZoneDescription> get_TerrainCarveZones() { }

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription> get_WaterZones() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> get_WaterZonesCollection() { }

	public InventoryItemDescription GetInventoryItem() { }

}

