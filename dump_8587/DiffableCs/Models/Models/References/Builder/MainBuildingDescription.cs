namespace Models.References.Builder;

[BinarySerializable]
public class MainBuildingDescription : MyEnumItem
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
	private readonly PlotConstructionSlotDescription <CollectionTableSlot>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly PlotLaptopDescription <NpcSlot>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Vector3 <PlanningBoardPosition>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly PlotGarageDescription<PlotCarSlotDescription> <CarGarage>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly PlotMoneyWorkbenchDescription <MoneyWorkbench>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyList<TerrainCarveZoneDescription> <TerrainCarveZones>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly PlotDefenseBlockDescription <DefenseBlock>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly PlotLaunderingCableDescription <LaunderingCable>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> <CargoWorkbenchSlotsCollection>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> <StorageSlotsCollection>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> <ShelvingSlotsCollection>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<MainBuildingDoorSlotDescription, PlotDoorDescription>> <DoorsCollection>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> <WindowBlindsCollection>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> <WindowBlindsAffectionsCollection>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlotContainerDescription, PlotContainerSlotDescription>> <PlotContainersCollection>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> <KinematicObjectsControllersCollection>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> <WaterZonesCollection>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> <FirstAidCabinetSlotsCollection>k__BackingField; //Field offset: 0xE8

	public BoxColliderDescription[] BlockingColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotGarageDescription<PlotCarSlotDescription> CarGarage
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public PlotConstructionSlotDescription CollectionTableSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotDefenseBlockDescription DefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotBuildingDefenseSettingsDescription DefenseSettings
	{
		 get { } //Length: 32
	}

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription> Doors
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<MainBuildingDoorSlotDescription, PlotDoorDescription>> DoorsCollection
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

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public PlotLaunderingCableDescription LaunderingCable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotMoneyWorkbenchDescription MoneyWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotLaptopDescription NpcSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 PlanningBoardPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription> PlotContainers
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<PlotContainerDescription, PlotContainerSlotDescription>> PlotContainersCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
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
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> StorageSlotsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<TerrainCarveZoneDescription> TerrainCarveZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription> WaterZones
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> WaterZonesCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription> WindowBlinds
	{
		 get { } //Length: 71
	}

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> WindowBlindsAffectionsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> WindowBlindsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MainBuildingDescription(string id, int index, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> cargoWorkbenchSlotsCollection, Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> storageSlotsCollection, Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> shelvingSlotsCollection, PlotLaptopDescription npcSlot, Vector3 planningBoardPosition, PlotGarageDescription<PlotCarSlotDescription> carGarage, Lazy<IReadOnlyDictionary`2<MainBuildingDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> windowBlindsCollection, Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> windowBlindsAffectionsCollection, Lazy<IReadOnlyDictionary`2<PlotContainerDescription, PlotContainerSlotDescription>> plotContainersCollection, PlotMoneyWorkbenchDescription moneyWorkbench, Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, Lazy<IReadOnlyDictionary`2<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> waterZonesCollection, Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> firstAidCabinetSlotsCollection, PlotLaunderingCableDescription launderingCable) { }

	[CompilerGenerated]
	public BoxColliderDescription[] get_BlockingColliders() { }

	[CompilerGenerated]
	public PlotGarageDescription<PlotCarSlotDescription> get_CarGarage() { }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> get_CargoWorkbenchSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> get_CargoWorkbenchSlotsCollection() { }

	[CompilerGenerated]
	public PlotConstructionSlotDescription get_CollectionTableSlot() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public PlotDefenseBlockDescription get_DefenseBlock() { }

	public PlotBuildingDefenseSettingsDescription get_DefenseSettings() { }

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription> get_Doors() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<MainBuildingDoorSlotDescription, PlotDoorDescription>> get_DoorsCollection() { }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> get_FirstAidCabinetSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> get_FirstAidCabinetSlotsCollection() { }

	[CompilerGenerated]
	public InteractDescription get_FurnitureInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_FurnitureSlotsInteractPosition() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	public IReadOnlyList<KinematicObjectsControllerDescription> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> get_KinematicObjectsControllersCollection() { }

	[CompilerGenerated]
	public PlotLaunderingCableDescription get_LaunderingCable() { }

	[CompilerGenerated]
	public PlotMoneyWorkbenchDescription get_MoneyWorkbench() { }

	[CompilerGenerated]
	public PlotLaptopDescription get_NpcSlot() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_PlanningBoardPosition() { }

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription> get_PlotContainers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlotContainerDescription, PlotContainerSlotDescription>> get_PlotContainersCollection() { }

	public IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> get_ShelvingSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<ShelvingSlotDescription, PlotConstructionSlotDescription>> get_ShelvingSlotsCollection() { }

	public IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> get_StorageSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<StorageSlotDescription, PlotConstructionSlotDescription>> get_StorageSlotsCollection() { }

	[CompilerGenerated]
	public IReadOnlyList<TerrainCarveZoneDescription> get_TerrainCarveZones() { }

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription> get_WaterZones() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> get_WaterZonesCollection() { }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription> get_WindowBlinds() { }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> get_WindowBlindsAffections() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> get_WindowBlindsAffectionsCollection() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> get_WindowBlindsCollection() { }

	public InventoryItemDescription GetInventoryItem() { }

}

