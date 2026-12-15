namespace Models.Models.WorldEntities;

public class WorldEntitiesModel
{
	private readonly Dictionary<Int32, BattleCharacterModel> _notSpawnedBattleCharacters; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x18
	private readonly Dictionary<Int32, ContainerModel> _containers; //Field offset: 0x20
	private readonly Dictionary<Int32, AccessEntityModel> _accessEntities; //Field offset: 0x28
	private readonly Dictionary<Int32, SecurityAlarmModel> _securityAlarms; //Field offset: 0x30
	private readonly Dictionary<Int32, ILootModel> _loots; //Field offset: 0x38
	private readonly Dictionary<Int32, IVehicleLootModel> _vehicleLoots; //Field offset: 0x40
	private readonly Dictionary<Int32, DoorModel> _doors; //Field offset: 0x48
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x50
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x58
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x60
	private readonly Dictionary<Int32, HelicopterModel> _helicopters; //Field offset: 0x68
	private readonly Dictionary<Int32, BreakableColliderSetModel> _breakableColliderSets; //Field offset: 0x70
	private readonly Dictionary<Int32, OpenCloseRequestModel> _openCloseRequests; //Field offset: 0x78
	private readonly Dictionary<Int32, UnlockEntityModel> _unlockEntities; //Field offset: 0x80
	private readonly Dictionary<Int32, BreachEntityModel> _breachEntities; //Field offset: 0x88
	private readonly Dictionary<Int32, MetalDetectorModel> _metalDetectors; //Field offset: 0x90
	private readonly Dictionary<Int32, StaticLootObjectModel> _staticLootObjects; //Field offset: 0x98
	private readonly Dictionary<Int32, RandomLootObjectModel> _randomLootObjects; //Field offset: 0xA0
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0xA8
	private readonly Dictionary<Int32, LootNodeModel> _lootNodes; //Field offset: 0xB0
	private readonly Dictionary<Int32, SecurityPanelModel> _securityPanels; //Field offset: 0xB8
	private readonly Dictionary<Int32, VehicleTrunkModel> _vehicleTrunks; //Field offset: 0xC0
	private readonly Dictionary<Int32, CargoModel> _cargos; //Field offset: 0xC8
	private readonly Dictionary<Int32, CollectionTableRewardModel> _collectionCargos; //Field offset: 0xD0
	private readonly Dictionary<Int32, ICollectionTableModel> _collections; //Field offset: 0xD8
	private readonly Dictionary<Int32, CargoOpenWorkbenchModel> _cargoOpenWorkbenches; //Field offset: 0xE0
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotModel> _cargoOpenWorkbenchSlots; //Field offset: 0xE8
	private readonly Dictionary<Int32, CargoExchangeWorkbenchModel> _cargoExchangeWorkbenches; //Field offset: 0xF0
	private readonly Dictionary<Int32, CargoExchangeWorkbenchSlotModel> _cargoExchangeWorkbenchSlots; //Field offset: 0xF8
	private readonly Dictionary<Int32, IBuildingCargoModel> _buildingCargos; //Field offset: 0x100
	private readonly Dictionary<Int32, SubscribeEntityModel> _subscribeEntities; //Field offset: 0x108
	private readonly Dictionary<Int32, SafeDoorModel> _safeDoors; //Field offset: 0x110
	private readonly Dictionary<Int32, SafeClosePanelModel> _safeClosePanels; //Field offset: 0x118
	private readonly Dictionary<Int32, VigilantNpcModel> _vigilantNpc; //Field offset: 0x120
	private readonly Dictionary<Int32, StorageBoxModel> _storages; //Field offset: 0x128
	private readonly Dictionary<Int32, StorageBoxInventoryModel> _storageInventories; //Field offset: 0x130
	private readonly Dictionary<Int32, PlotContainerInventoryModel> _plotContainerInventories; //Field offset: 0x138
	private readonly Dictionary<Int32, PlotContainerModel> _plotContainers; //Field offset: 0x140
	private readonly Dictionary<Int32, ShelvingModel> _shelvings; //Field offset: 0x148
	private readonly Dictionary<Int32, PlotModel> _plots; //Field offset: 0x150
	private readonly Dictionary<Int32, IMoneyWorkbenchModel> _moneyWorkbenches; //Field offset: 0x158
	private readonly Dictionary<Int32, LootEntityInventoryModel> _lootInventories; //Field offset: 0x160
	private readonly Dictionary<Int32, ContainerEntityInventoryModel> _containerInventories; //Field offset: 0x168
	private readonly Dictionary<Int32, VehicleLootEntityInventoryModel> _vehicleLootInventories; //Field offset: 0x170
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotEntityInventoryModel> _cargoOpenWorkbenchSlotInventories; //Field offset: 0x178
	private readonly Dictionary<Int32, BollardModel> _bollards; //Field offset: 0x180
	private readonly Dictionary<Int32, VehicleSpawnerModel> _vehicleSpawnerModel; //Field offset: 0x188
	private readonly Dictionary<Int32, IBuildingModel> _buildings; //Field offset: 0x190
	private readonly Dictionary<Int32, EnterLeaveVehicleRequestModel> _enterLeaveVehicleRequests; //Field offset: 0x198
	private readonly Dictionary<Int32, GrenadeModel> _grenades; //Field offset: 0x1A0
	private readonly Dictionary<Int32, CargoInventorySlotModel> _cargoInventorySlots; //Field offset: 0x1A8
	private readonly Dictionary<Int32, HideObjectModel> _hideObjects; //Field offset: 0x1B0
	private readonly Dictionary<Int32, CargoExchangerModel> _cargoExchangers; //Field offset: 0x1B8
	private readonly Dictionary<Int32, PlayerObserverModel> _playerObservers; //Field offset: 0x1C0
	private readonly Dictionary<Int32, SettlementCashModel> _settlementCashModels; //Field offset: 0x1C8
	private readonly Dictionary<Int32, IPlotVehicleModel> _plotVehicles; //Field offset: 0x1D0
	private readonly Dictionary<Int32, IPlotCarModel> _plotCars; //Field offset: 0x1D8
	private readonly Dictionary<Int32, PlotHelicopterModel> _plotHelicopters; //Field offset: 0x1E0
	private readonly Dictionary<Int32, PlotVehicleTrunkModel> _plotVehicleTrunks; //Field offset: 0x1E8
	private readonly Dictionary<Int32, VehicleTrunkInventoriesModel> _vehicleTrunkInventories; //Field offset: 0x1F0
	private readonly Dictionary<Int32, PlotBuilderSlotModel> _plotBuilderSlots; //Field offset: 0x1F8
	private readonly Dictionary<Int32, PlotCarGarageModel> _carGarages; //Field offset: 0x200
	private readonly Dictionary<Int32, PlotHelicopterGarageModel> _helicopterGarages; //Field offset: 0x208
	private readonly Dictionary<Int32, LocationDoorModel> _locationDoors; //Field offset: 0x210
	private readonly Dictionary<Int32, BuilderDoorModel> _builderDoors; //Field offset: 0x218
	private readonly Dictionary<Int32, FurnitureLootModel> _furnitureLoots; //Field offset: 0x220
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> _furnitureLootEntityInventories; //Field offset: 0x228
	private readonly Dictionary<Int32, IInventoryModel> _furnitureLootInventories; //Field offset: 0x230
	private readonly Dictionary<Int32, BuildingLootModel> _buildingLoots; //Field offset: 0x238
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> _builderLootEntityInventories; //Field offset: 0x240
	private readonly Dictionary<Int32, IInventoryModel> _builderLootInventories; //Field offset: 0x248
	private readonly Dictionary<Int32, WindowBlindsModel> _windowBlindsModel; //Field offset: 0x250
	private readonly Dictionary<Int32, CumulativeChargerModel> _cumulativeChargersModel; //Field offset: 0x258
	private readonly Dictionary<Int32, LocationEventCargoSpawnPointModel> _locationEventCargoSpawnPoints; //Field offset: 0x260
	private readonly Dictionary<Int32, CashLootNodeModel> _cashLootNodes; //Field offset: 0x268
	private readonly Dictionary<Int32, PointOfInterestModel> _pointsOfInterest; //Field offset: 0x270
	private readonly Dictionary<Int32, DefenseBlockPublicModel> _defenseBlockPublicModels; //Field offset: 0x278
	private readonly Dictionary<Int32, DefenseBlockPrivateModel> _defenseBlockPrivateModels; //Field offset: 0x280
	private readonly Dictionary<Int32, WaterZoneModel> _waterZones; //Field offset: 0x288
	private readonly Dictionary<Int32, FirstAidCabinetModel> _firstAidCabinetModels; //Field offset: 0x290
	private readonly Dictionary<Int32, HoldingCellModel> _holdingCells; //Field offset: 0x298
	private readonly Dictionary<Int32, BuyerModel> _buyers; //Field offset: 0x2A0
	private readonly Dictionary<Int32, BuyerEntityInventoryModel> _buyerInventories; //Field offset: 0x2A8
	private readonly Dictionary<Int32, CopEquipBoxModel> _copEquipBoxes; //Field offset: 0x2B0
	private readonly Dictionary<Int32, CopRewardBoxModel> _copRewardBoxes; //Field offset: 0x2B8
	private readonly Dictionary<Int32, CargoProductionWorkbenchModel> _cargoProductionWorkbenches; //Field offset: 0x2C0
	private readonly Dictionary<Int32, CargoProductionWorkbenchResultCargoSlotModel> _cargoProductionWorkbenchResultCargoSlots; //Field offset: 0x2C8
	private readonly Dictionary<Int32, CargoChargeWorkbenchModel> _cargoChargeWorkbenches; //Field offset: 0x2D0
	private readonly Dictionary<Int32, CryptoWorkbenchPublicModel> _cryptoWorkbenchPublicModels; //Field offset: 0x2D8
	private readonly Dictionary<Int32, CryptoWorkbenchPrivateModel> _cryptoWorkbenchPrivateModels; //Field offset: 0x2E0
	private readonly Dictionary<Int32, ArchitectTableModel> _architectTables; //Field offset: 0x2E8
	private readonly Dictionary<Int32, PlotLootModel> _plotLoots; //Field offset: 0x2F0
	private readonly Dictionary<Int32, LaunderingCableModel> _plotLaunderingCables; //Field offset: 0x2F8
	private readonly Dictionary<Int32, PersonalRepositoryModel> _personalRepositoryModels; //Field offset: 0x300
	private readonly Dictionary<Int32, PoliceBadgeRepositoryModel> _policeBadgeRepositoryModels; //Field offset: 0x308
	private readonly Dictionary<Int32, LootableObjectGroupModel> _lootableObjectGroups; //Field offset: 0x310
	private readonly WorldEntitiesSetModel _bots; //Field offset: 0x318
	private readonly Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> _alarmLocationDescription; //Field offset: 0x320
	private readonly Dictionary<LocationContainerDescription, ContainerModel> _locationContainers; //Field offset: 0x328
	private readonly Dictionary<BreakableColliderSetDescription, BreakableColliderSetModel> _locationBreakableColliderSets; //Field offset: 0x330
	private readonly Dictionary<Int32, BreakableColliderModel> _breakableColliderModels; //Field offset: 0x338
	private readonly Dictionary<LocationVigilantNpcDescription, IBuildingModel> _vigilantNpcBuildings; //Field offset: 0x340
	private readonly Dictionary<Int32, IBuildingModel> _buildingsByLootNodes; //Field offset: 0x348
	private readonly Dictionary<Int32, IBuildingModel> _buildingsByCumulativeChargers; //Field offset: 0x350
	private readonly Dictionary<Int32, IBuildingModel> _lootObjectsBuildings; //Field offset: 0x358
	private readonly Dictionary<Int32, IBuildingModel> _cargoBuildings; //Field offset: 0x360
	private readonly Dictionary<Int32, IBuildingModel> _safeDoorBuildings; //Field offset: 0x368
	private readonly Dictionary<Int32, IBuildingModel> _securityAlarmBuildings; //Field offset: 0x370
	private readonly Dictionary<LocationBuildingDescription, IBuildingModel> _locationBuildings; //Field offset: 0x378
	private readonly Dictionary<PlotSlotDescription, PlotModel> _slotPlotModels; //Field offset: 0x380
	private readonly Dictionary<Int32, PlotSlotDescription> _plotSlotByEntity; //Field offset: 0x388
	private readonly Dictionary<Int32, ContainerModel> _containerByInventory; //Field offset: 0x390
	private readonly Dictionary<Int32, BuyerModel> _buyerByInventory; //Field offset: 0x398
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotModel> _cargoOpenWorkbenchSlotByInventory; //Field offset: 0x3A0
	private readonly Dictionary<Int32, StorageBoxModel> _storageByInventory; //Field offset: 0x3A8
	private readonly Dictionary<Int32, PlotContainerModel> _plotContainerByInventory; //Field offset: 0x3B0
	private readonly Dictionary<Int32, CargoOpenWorkbenchModel> _cargoOpenWorkbenchBySlot; //Field offset: 0x3B8
	private readonly Dictionary<Int32, LocationNpcDescription> _npcDescriptions; //Field offset: 0x3C0
	private readonly Dictionary<CargoInventorySlotModel, Int32> _cargoInventorySlotIds; //Field offset: 0x3C8
	private readonly Dictionary<Int32, VehicleTrunkInventoriesModel> _vehicleTrunkInventoriesModelByCargoInventorySlot; //Field offset: 0x3D0
	private readonly Dictionary<Int32, VehicleLootEntityInventoryModel> _vehicleLootInventoryByCargoInventorySlot; //Field offset: 0x3D8
	private readonly Dictionary<Int32, LocationCargoSellerDescription> _cargoSellers; //Field offset: 0x3E0
	private readonly Dictionary<Int32, LocationPlanningBoardDescription> _planningBoardDescriptions; //Field offset: 0x3E8
	private readonly Dictionary<Int32, OutbuildingSlotDescription> _outbuildingByPlotCar; //Field offset: 0x3F0
	private readonly Dictionary<Int32, OutbuildingSlotDescription> _outbuildingByPlotHelicopter; //Field offset: 0x3F8
	private readonly Dictionary<Int32, OutbuildingSlotDescription> _outbuildingByCargoProductionWorkbench; //Field offset: 0x400
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> _furnitureLootInventoryByPageInventory; //Field offset: 0x408
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> _furnitureLootInventoryByCargoInventorySlot; //Field offset: 0x410
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> _builderLootInventoryByPageInventory; //Field offset: 0x418
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> _builderLootInventoryByCargoInventorySlot; //Field offset: 0x420
	private readonly Dictionary<Int32, BuildingLootModel> _buildingLootByInventory; //Field offset: 0x428
	private readonly Dictionary<Int32, IPositionModel> _builderLootInventoryOwnerPositions; //Field offset: 0x430
	private readonly Dictionary<Int32, Int32> _plotBuilderSlotsEntityIdToParentSlotsEntityId; //Field offset: 0x438
	private readonly Dictionary<Int32, ShelvingModel> _shelvingByCargoInventorySlot; //Field offset: 0x440
	private readonly Dictionary<Int32, DefenseBlockPublicModel> _defenseBlockPublicModelsByEntity; //Field offset: 0x448
	private readonly Dictionary<Int32, LocationBarterTraderDescription> _barterTraders; //Field offset: 0x450
	private readonly Dictionary<Int32, LocationCharacterLaunderingDescription> _characterLaunderers; //Field offset: 0x458
	private readonly Dictionary<Int32, LocationCashWithdrawalDescription> _cashWithdrawal; //Field offset: 0x460
	private readonly Dictionary<Int32, LocationBankManagerDescription> _bankManagers; //Field offset: 0x468
	private readonly Dictionary<Int32, CargoProductionWorkbenchModel> _cargoProductionWorkbenchByResultCargoSlot; //Field offset: 0x470
	private readonly Dictionary<Int32, RouletteModel> _rouletteModels; //Field offset: 0x478
	[CompilerGenerated]
	private readonly Dictionary<Int32, BattleCharacterModel> <NotSpawnedBattleCharacters>k__BackingField; //Field offset: 0x480
	[CompilerGenerated]
	private readonly Dictionary<Int32, BattleCharacterModel> <BattleCharacters>k__BackingField; //Field offset: 0x488
	[CompilerGenerated]
	private readonly Dictionary<Int32, ContainerModel> <Containers>k__BackingField; //Field offset: 0x490
	[CompilerGenerated]
	private readonly Dictionary<Int32, AccessEntityModel> <AccessEntities>k__BackingField; //Field offset: 0x498
	[CompilerGenerated]
	private readonly Dictionary<Int32, ILootModel> <Loots>k__BackingField; //Field offset: 0x4A0
	[CompilerGenerated]
	private readonly Dictionary<Int32, IVehicleLootModel> <VehicleLoots>k__BackingField; //Field offset: 0x4A8
	[CompilerGenerated]
	private readonly Dictionary<Int32, DoorModel> <Doors>k__BackingField; //Field offset: 0x4B0
	[CompilerGenerated]
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> <KinematicObjectsControllers>k__BackingField; //Field offset: 0x4B8
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleModel> <Vehicles>k__BackingField; //Field offset: 0x4C0
	[CompilerGenerated]
	private readonly Dictionary<Int32, CarModel> <Cars>k__BackingField; //Field offset: 0x4C8
	[CompilerGenerated]
	private readonly Dictionary<Int32, HelicopterModel> <Helicopters>k__BackingField; //Field offset: 0x4D0
	[CompilerGenerated]
	private readonly Dictionary<Int32, BreakableColliderSetModel> <BreakableColliderSets>k__BackingField; //Field offset: 0x4D8
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <Buildings>k__BackingField; //Field offset: 0x4E0
	[CompilerGenerated]
	private readonly Dictionary<Int32, MetalDetectorModel> <MetalDetectors>k__BackingField; //Field offset: 0x4E8
	[CompilerGenerated]
	private readonly Dictionary<Int32, StaticLootObjectModel> <StaticLootObjects>k__BackingField; //Field offset: 0x4F0
	[CompilerGenerated]
	private readonly Dictionary<Int32, RandomLootObjectModel> <RandomLootObjects>k__BackingField; //Field offset: 0x4F8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LootNodeModel> <LootNodes>k__BackingField; //Field offset: 0x500
	[CompilerGenerated]
	private readonly Dictionary<Int32, SecurityPanelModel> <SecurityPanels>k__BackingField; //Field offset: 0x508
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleTrunkModel> <VehicleTrunks>k__BackingField; //Field offset: 0x510
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoModel> <Cargos>k__BackingField; //Field offset: 0x518
	[CompilerGenerated]
	private readonly Dictionary<Int32, CollectionTableRewardModel> <CollectionCargos>k__BackingField; //Field offset: 0x520
	[CompilerGenerated]
	private readonly Dictionary<Int32, ICollectionTableModel> <Collections>k__BackingField; //Field offset: 0x528
	[CompilerGenerated]
	private readonly Dictionary<Int32, IMoneyWorkbenchModel> <MoneyWorkbenches>k__BackingField; //Field offset: 0x530
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoOpenWorkbenchModel> <CargoOpenWorkbenches>k__BackingField; //Field offset: 0x538
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotModel> <CargoOpenWorkbenchSlots>k__BackingField; //Field offset: 0x540
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoExchangeWorkbenchModel> <CargoExchangeWorkbenches>k__BackingField; //Field offset: 0x548
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoExchangeWorkbenchSlotModel> <CargoExchangeWorkbenchSlots>k__BackingField; //Field offset: 0x550
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingCargoModel> <BuildingCargos>k__BackingField; //Field offset: 0x558
	[CompilerGenerated]
	private readonly Dictionary<Int32, StorageBoxModel> <Storages>k__BackingField; //Field offset: 0x560
	[CompilerGenerated]
	private readonly Dictionary<Int32, StorageBoxInventoryModel> <StorageInventories>k__BackingField; //Field offset: 0x568
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotContainerInventoryModel> <PlotContainerInventories>k__BackingField; //Field offset: 0x570
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotContainerModel> <PlotContainers>k__BackingField; //Field offset: 0x578
	[CompilerGenerated]
	private readonly Dictionary<Int32, ShelvingModel> <Shelvings>k__BackingField; //Field offset: 0x580
	[CompilerGenerated]
	private readonly Dictionary<Int32, HideObjectModel> <HideObjects>k__BackingField; //Field offset: 0x588
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlayerObserverModel> <PlayerObservers>k__BackingField; //Field offset: 0x590
	[CompilerGenerated]
	private readonly Dictionary<Int32, OpenCloseRequestModel> <OpenCloseRequests>k__BackingField; //Field offset: 0x598
	[CompilerGenerated]
	private readonly Dictionary<Int32, UnlockEntityModel> <UnlockEntities>k__BackingField; //Field offset: 0x5A0
	[CompilerGenerated]
	private readonly Dictionary<Int32, BreachEntityModel> <BreachEntities>k__BackingField; //Field offset: 0x5A8
	[CompilerGenerated]
	private readonly Dictionary<Int32, EnterLeaveVehicleRequestModel> <EnterLeaveVehicleRequests>k__BackingField; //Field offset: 0x5B0
	[CompilerGenerated]
	private readonly Dictionary<Int32, IInteractEntityModel> <InteractEntities>k__BackingField; //Field offset: 0x5B8
	[CompilerGenerated]
	private readonly Dictionary<Int32, SubscribeEntityModel> <SubscribeEntities>k__BackingField; //Field offset: 0x5C0
	[CompilerGenerated]
	private readonly Dictionary<Int32, SafeDoorModel> <SafeDoors>k__BackingField; //Field offset: 0x5C8
	[CompilerGenerated]
	private readonly Dictionary<Int32, SafeClosePanelModel> <SafeClosePanels>k__BackingField; //Field offset: 0x5D0
	[CompilerGenerated]
	private readonly Dictionary<Int32, VigilantNpcModel> <VigilantNpc>k__BackingField; //Field offset: 0x5D8
	[CompilerGenerated]
	private readonly Dictionary<Int32, SecurityAlarmModel> <SecurityAlarms>k__BackingField; //Field offset: 0x5E0
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotModel> <Plots>k__BackingField; //Field offset: 0x5E8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LootEntityInventoryModel> <LootInventories>k__BackingField; //Field offset: 0x5F0
	[CompilerGenerated]
	private readonly Dictionary<Int32, ContainerEntityInventoryModel> <ContainerInventories>k__BackingField; //Field offset: 0x5F8
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleLootEntityInventoryModel> <VehicleLootInventories>k__BackingField; //Field offset: 0x600
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotEntityInventoryModel> <CargoOpenWorkbenchSlotInventories>k__BackingField; //Field offset: 0x608
	[CompilerGenerated]
	private readonly Dictionary<Int32, BollardModel> <Bollards>k__BackingField; //Field offset: 0x610
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleSpawnerModel> <VehicleSpawners>k__BackingField; //Field offset: 0x618
	[CompilerGenerated]
	private readonly Dictionary<Int32, GrenadeModel> <Grenades>k__BackingField; //Field offset: 0x620
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoInventorySlotModel> <CargoInventorySlots>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoExchangerModel> <CargoExchangers>k__BackingField; //Field offset: 0x630
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotBuilderSlotModel> <PlotBuilderSlots>k__BackingField; //Field offset: 0x638
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuildingLootModel> <BuildingLootByInventory>k__BackingField; //Field offset: 0x640
	[CompilerGenerated]
	private readonly Dictionary<Int32, Int32> <PlotBuilderSlotsEntityIdToParentSlotsEntityId>k__BackingField; //Field offset: 0x648
	[CompilerGenerated]
	private readonly Dictionary<Int32, SettlementCashModel> <SettlementCashModels>k__BackingField; //Field offset: 0x650
	[CompilerGenerated]
	private readonly Dictionary<Int32, IPlotVehicleModel> <PlotVehicles>k__BackingField; //Field offset: 0x658
	[CompilerGenerated]
	private readonly Dictionary<Int32, IPlotCarModel> <PlotCars>k__BackingField; //Field offset: 0x660
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotHelicopterModel> <PlotHelicopters>k__BackingField; //Field offset: 0x668
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotVehicleTrunkModel> <PlotVehicleTrunks>k__BackingField; //Field offset: 0x670
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleTrunkInventoriesModel> <VehicleTrunkInventories>k__BackingField; //Field offset: 0x678
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotCarGarageModel> <CarGarages>k__BackingField; //Field offset: 0x680
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotHelicopterGarageModel> <HelicopterGarages>k__BackingField; //Field offset: 0x688
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationDoorModel> <LocationDoors>k__BackingField; //Field offset: 0x690
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuilderDoorModel> <BuilderDoors>k__BackingField; //Field offset: 0x698
	[CompilerGenerated]
	private readonly Dictionary<Int32, FurnitureLootModel> <FurnitureLoots>k__BackingField; //Field offset: 0x6A0
	[CompilerGenerated]
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> <FurnitureLootEntityInventories>k__BackingField; //Field offset: 0x6A8
	[CompilerGenerated]
	private readonly Dictionary<Int32, IInventoryModel> <FurnitureLootInventories>k__BackingField; //Field offset: 0x6B0
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuildingLootModel> <BuildingLoots>k__BackingField; //Field offset: 0x6B8
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> <BuilderLootEntityInventories>k__BackingField; //Field offset: 0x6C0
	[CompilerGenerated]
	private readonly Dictionary<Int32, IInventoryModel> <BuilderLootInventories>k__BackingField; //Field offset: 0x6C8
	[CompilerGenerated]
	private readonly Dictionary<Int32, CumulativeChargerModel> <CumulativeChargers>k__BackingField; //Field offset: 0x6D0
	[CompilerGenerated]
	private readonly Dictionary<Int32, WaterZoneModel> <WaterZones>k__BackingField; //Field offset: 0x6D8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationEventCargoSpawnPointModel> <LocationEventCargoSpawnPoints>k__BackingField; //Field offset: 0x6E0
	[CompilerGenerated]
	private readonly Dictionary<Int32, CashLootNodeModel> <CashLootNodes>k__BackingField; //Field offset: 0x6E8
	[CompilerGenerated]
	private readonly Dictionary<Int32, PointOfInterestModel> <PointsOfInterest>k__BackingField; //Field offset: 0x6F0
	[CompilerGenerated]
	private readonly Dictionary<Int32, DefenseBlockPublicModel> <DefenseBlockPublicModels>k__BackingField; //Field offset: 0x6F8
	[CompilerGenerated]
	private readonly Dictionary<Int32, DefenseBlockPrivateModel> <DefenseBlockPrivateModels>k__BackingField; //Field offset: 0x700
	[CompilerGenerated]
	private readonly Dictionary<Int32, DefenseBlockPublicModel> <DefenseBlockPublicModelsByEntity>k__BackingField; //Field offset: 0x708
	[CompilerGenerated]
	private readonly Dictionary<Int32, FirstAidCabinetModel> <FirstAidCabinetModels>k__BackingField; //Field offset: 0x710
	[CompilerGenerated]
	private readonly Dictionary<Int32, HoldingCellModel> <HoldingCells>k__BackingField; //Field offset: 0x718
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuyerModel> <Buyers>k__BackingField; //Field offset: 0x720
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuyerEntityInventoryModel> <BuyerInventories>k__BackingField; //Field offset: 0x728
	[CompilerGenerated]
	private readonly Dictionary<Int32, CopEquipBoxModel> <CopEquipBoxes>k__BackingField; //Field offset: 0x730
	[CompilerGenerated]
	private readonly Dictionary<Int32, CopRewardBoxModel> <CopRewardBoxes>k__BackingField; //Field offset: 0x738
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoProductionWorkbenchModel> <CargoProductionWorkbenches>k__BackingField; //Field offset: 0x740
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoProductionWorkbenchResultCargoSlotModel> <CargoProductionWorkbenchResultCargoSlots>k__BackingField; //Field offset: 0x748
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoChargeWorkbenchModel> <CargoChargeWorkbenches>k__BackingField; //Field offset: 0x750
	[CompilerGenerated]
	private readonly Dictionary<Int32, CryptoWorkbenchPublicModel> <CryptoWorkbenchPublicModels>k__BackingField; //Field offset: 0x758
	[CompilerGenerated]
	private readonly Dictionary<Int32, CryptoWorkbenchPrivateModel> <CryptoWorkbenchPrivateModels>k__BackingField; //Field offset: 0x760
	[CompilerGenerated]
	private readonly Dictionary<Int32, ArchitectTableModel> <ArchitectTables>k__BackingField; //Field offset: 0x768
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotLootModel> <PlotLoots>k__BackingField; //Field offset: 0x770
	[CompilerGenerated]
	private readonly Dictionary<Int32, LaunderingCableModel> <PlotLaunderingCables>k__BackingField; //Field offset: 0x778
	[CompilerGenerated]
	private readonly Dictionary<Int32, PersonalRepositoryModel> <PersonalRepositories>k__BackingField; //Field offset: 0x780
	[CompilerGenerated]
	private readonly Dictionary<Int32, PoliceBadgeRepositoryModel> <PoliceBadgeRepositories>k__BackingField; //Field offset: 0x788
	[CompilerGenerated]
	private readonly Dictionary<Int32, LootableObjectGroupModel> <LootableObjectGroups>k__BackingField; //Field offset: 0x790
	[CompilerGenerated]
	private readonly Dictionary<LocationContainerDescription, ContainerModel> <LocationContainers>k__BackingField; //Field offset: 0x798
	[CompilerGenerated]
	private readonly Dictionary<BreakableColliderSetDescription, BreakableColliderSetModel> <LocationBreakableColliderSets>k__BackingField; //Field offset: 0x7A0
	[CompilerGenerated]
	private readonly Dictionary<Int32, BreakableColliderModel> <BreakableColliderModels>k__BackingField; //Field offset: 0x7A8
	[CompilerGenerated]
	private readonly Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> <LocationSecurityAlarms>k__BackingField; //Field offset: 0x7B0
	[CompilerGenerated]
	private readonly Dictionary<LocationVigilantNpcDescription, IBuildingModel> <VigilantNpcBuildings>k__BackingField; //Field offset: 0x7B8
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <BuildingsByLootNodes>k__BackingField; //Field offset: 0x7C0
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <BuildingsByCumulativeChargers>k__BackingField; //Field offset: 0x7C8
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <LootObjectsBuildings>k__BackingField; //Field offset: 0x7D0
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <CargoBuildings>k__BackingField; //Field offset: 0x7D8
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <SafeDoorBuildings>k__BackingField; //Field offset: 0x7E0
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <SecurityAlarmBuildings>k__BackingField; //Field offset: 0x7E8
	[CompilerGenerated]
	private readonly Dictionary<LocationBuildingDescription, IBuildingModel> <LocationBuildings>k__BackingField; //Field offset: 0x7F0
	[CompilerGenerated]
	private readonly Dictionary<PlotSlotDescription, PlotModel> <SlotPlotModels>k__BackingField; //Field offset: 0x7F8
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotSlotDescription> <PlotSlotByEntity>k__BackingField; //Field offset: 0x800
	[CompilerGenerated]
	private readonly Dictionary<Int32, ContainerModel> <ContainerByInventory>k__BackingField; //Field offset: 0x808
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuyerModel> <BuyerByInventory>k__BackingField; //Field offset: 0x810
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotModel> <CargoOpenWorkbenchSlotByInventory>k__BackingField; //Field offset: 0x818
	[CompilerGenerated]
	private readonly Dictionary<Int32, StorageBoxModel> <StorageByInventory>k__BackingField; //Field offset: 0x820
	[CompilerGenerated]
	private readonly Dictionary<Int32, PlotContainerModel> <PlotContainerByInventory>k__BackingField; //Field offset: 0x828
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoOpenWorkbenchModel> <CargoOpenWorkbenchBySlot>k__BackingField; //Field offset: 0x830
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationNpcDescription> <NpcDescriptions>k__BackingField; //Field offset: 0x838
	[CompilerGenerated]
	private readonly Dictionary<CargoInventorySlotModel, Int32> <CargoInventorySlotIds>k__BackingField; //Field offset: 0x840
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleTrunkInventoriesModel> <VehicleTrunkInventoriesModelByCargoInventorySlot>k__BackingField; //Field offset: 0x848
	[CompilerGenerated]
	private readonly Dictionary<Int32, VehicleLootEntityInventoryModel> <VehicleLootInventoryByCargoInventorySlot>k__BackingField; //Field offset: 0x850
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationCargoSellerDescription> <CargoSellers>k__BackingField; //Field offset: 0x858
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationPlanningBoardDescription> <PlanningBoardDescriptions>k__BackingField; //Field offset: 0x860
	[CompilerGenerated]
	private readonly Dictionary<Int32, OutbuildingSlotDescription> <OutbuildingByPlotCar>k__BackingField; //Field offset: 0x868
	[CompilerGenerated]
	private readonly Dictionary<Int32, OutbuildingSlotDescription> <OutbuildingByPlotHelicopter>k__BackingField; //Field offset: 0x870
	[CompilerGenerated]
	private readonly Dictionary<Int32, OutbuildingSlotDescription> <OutbuildingByCargoProductionWorkbench>k__BackingField; //Field offset: 0x878
	[CompilerGenerated]
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> <FurnitureLootInventoryByPageInventory>k__BackingField; //Field offset: 0x880
	[CompilerGenerated]
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> <FurnitureLootInventoryByCargoInventorySlot>k__BackingField; //Field offset: 0x888
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> <BuilderLootInventoryByPageInventory>k__BackingField; //Field offset: 0x890
	[CompilerGenerated]
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> <BuilderLootInventoryByCargoInventorySlot>k__BackingField; //Field offset: 0x898
	[CompilerGenerated]
	private readonly Dictionary<Int32, ShelvingModel> <ShelvingByCargoInventorySlot>k__BackingField; //Field offset: 0x8A0
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBarterTraderDescription> <BarterTraders>k__BackingField; //Field offset: 0x8A8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationCharacterLaunderingDescription> <CharacterLaunderers>k__BackingField; //Field offset: 0x8B0
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationCashWithdrawalDescription> <CashWithdrawal>k__BackingField; //Field offset: 0x8B8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBankManagerDescription> <BankManagers>k__BackingField; //Field offset: 0x8C0
	[CompilerGenerated]
	private readonly Dictionary<Int32, CargoProductionWorkbenchModel> <CargoProductionWorkbenchByResultCargoSlot>k__BackingField; //Field offset: 0x8C8
	[CompilerGenerated]
	private readonly Dictionary<Int32, RouletteModel> <RouletteModels>k__BackingField; //Field offset: 0x8D0

	public Dictionary<Int32, AccessEntityModel> AccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ArchitectTableModel> ArchitectTables
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationBankManagerDescription> BankManagers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationBarterTraderDescription> BarterTraders
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BattleCharacterModel> BattleCharacters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BollardModel> Bollards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IWorldEntitiesSetModel Bots
	{
		 get { } //Length: 8
	}

	public Dictionary<Int32, BreachEntityModel> BreachEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BreakableColliderModel> BreakableColliderModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BreakableColliderSetModel> BreakableColliderSets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuilderDoorModel> BuilderDoors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuilderLootEntityInventoryModel> BuilderLootEntityInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IInventoryModel> BuilderLootInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuilderLootEntityInventoryModel> BuilderLootInventoryByCargoInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuilderLootEntityInventoryModel> BuilderLootInventoryByPageInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingCargoModel> BuildingCargos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuildingLootModel> BuildingLootByInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuildingLootModel> BuildingLoots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> Buildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> BuildingsByCumulativeChargers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> BuildingsByLootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuyerModel> BuyerByInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuyerEntityInventoryModel> BuyerInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BuyerModel> Buyers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotCarGarageModel> CarGarages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> CargoBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoChargeWorkbenchModel> CargoChargeWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoExchangerModel> CargoExchangers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoExchangeWorkbenchModel> CargoExchangeWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<CargoInventorySlotModel, Int32> CargoInventorySlotIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoInventorySlotModel> CargoInventorySlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoOpenWorkbenchModel> CargoOpenWorkbenchBySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoOpenWorkbenchModel> CargoOpenWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoOpenWorkbenchSlotModel> CargoOpenWorkbenchSlotByInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoOpenWorkbenchSlotEntityInventoryModel> CargoOpenWorkbenchSlotInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoOpenWorkbenchSlotModel> CargoOpenWorkbenchSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoProductionWorkbenchModel> CargoProductionWorkbenchByResultCargoSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoProductionWorkbenchModel> CargoProductionWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoProductionWorkbenchResultCargoSlotModel> CargoProductionWorkbenchResultCargoSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CargoModel> Cargos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationCargoSellerDescription> CargoSellers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CarModel> Cars
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CashLootNodeModel> CashLootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationCashWithdrawalDescription> CashWithdrawal
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationCharacterLaunderingDescription> CharacterLaunderers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CollectionTableRewardModel> CollectionCargos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ICollectionTableModel> Collections
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ContainerModel> ContainerByInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ContainerEntityInventoryModel> ContainerInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ContainerModel> Containers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CopEquipBoxModel> CopEquipBoxes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CopRewardBoxModel> CopRewardBoxes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CryptoWorkbenchPrivateModel> CryptoWorkbenchPrivateModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CryptoWorkbenchPublicModel> CryptoWorkbenchPublicModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, CumulativeChargerModel> CumulativeChargers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, DefenseBlockPrivateModel> DefenseBlockPrivateModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, DefenseBlockPublicModel> DefenseBlockPublicModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, DefenseBlockPublicModel> DefenseBlockPublicModelsByEntity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, DoorModel> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, EnterLeaveVehicleRequestModel> EnterLeaveVehicleRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, FirstAidCabinetModel> FirstAidCabinetModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, FurnitureLootEntityInventoryModel> FurnitureLootEntityInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IInventoryModel> FurnitureLootInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, FurnitureLootEntityInventoryModel> FurnitureLootInventoryByCargoInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, FurnitureLootEntityInventoryModel> FurnitureLootInventoryByPageInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, FurnitureLootModel> FurnitureLoots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, GrenadeModel> Grenades
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotHelicopterGarageModel> HelicopterGarages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, HelicopterModel> Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, HideObjectModel> HideObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, HoldingCellModel> HoldingCells
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IInteractEntityModel> InteractEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, KinematicObjectsControllerModel> KinematicObjectsControllers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<BreakableColliderSetDescription, BreakableColliderSetModel> LocationBreakableColliderSets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<LocationBuildingDescription, IBuildingModel> LocationBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<LocationContainerDescription, ContainerModel> LocationContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationDoorModel> LocationDoors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationEventCargoSpawnPointModel> LocationEventCargoSpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> LocationSecurityAlarms
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LootableObjectGroupModel> LootableObjectGroups
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LootEntityInventoryModel> LootInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LootNodeModel> LootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> LootObjectsBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ILootModel> Loots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, MetalDetectorModel> MetalDetectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IMoneyWorkbenchModel> MoneyWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, BattleCharacterModel> NotSpawnedBattleCharacters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationNpcDescription> NpcDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, OpenCloseRequestModel> OpenCloseRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, OutbuildingSlotDescription> OutbuildingByCargoProductionWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, OutbuildingSlotDescription> OutbuildingByPlotCar
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, OutbuildingSlotDescription> OutbuildingByPlotHelicopter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PersonalRepositoryModel> PersonalRepositories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationPlanningBoardDescription> PlanningBoardDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlayerObserverModel> PlayerObservers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotBuilderSlotModel> PlotBuilderSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, Int32> PlotBuilderSlotsEntityIdToParentSlotsEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IPlotCarModel> PlotCars
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotContainerModel> PlotContainerByInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotContainerInventoryModel> PlotContainerInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotContainerModel> PlotContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotHelicopterModel> PlotHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LaunderingCableModel> PlotLaunderingCables
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotLootModel> PlotLoots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotModel> Plots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotSlotDescription> PlotSlotByEntity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IPlotVehicleModel> PlotVehicles
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PlotVehicleTrunkModel> PlotVehicleTrunks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PointOfInterestModel> PointsOfInterest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, PoliceBadgeRepositoryModel> PoliceBadgeRepositories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, RandomLootObjectModel> RandomLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, RouletteModel> RouletteModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, SafeClosePanelModel> SafeClosePanels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> SafeDoorBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, SafeDoorModel> SafeDoors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IBuildingModel> SecurityAlarmBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, SecurityAlarmModel> SecurityAlarms
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, SecurityPanelModel> SecurityPanels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, SettlementCashModel> SettlementCashModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ShelvingModel> ShelvingByCargoInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, ShelvingModel> Shelvings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<PlotSlotDescription, PlotModel> SlotPlotModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, StaticLootObjectModel> StaticLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, StorageBoxModel> StorageByInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, StorageBoxInventoryModel> StorageInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, StorageBoxModel> Storages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, SubscribeEntityModel> SubscribeEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, UnlockEntityModel> UnlockEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleLootEntityInventoryModel> VehicleLootInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleLootEntityInventoryModel> VehicleLootInventoryByCargoInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, IVehicleLootModel> VehicleLoots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleModel> Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleSpawnerModel> VehicleSpawners
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleTrunkInventoriesModel> VehicleTrunkInventories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleTrunkInventoriesModel> VehicleTrunkInventoriesModelByCargoInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VehicleTrunkModel> VehicleTrunks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, VigilantNpcModel> VigilantNpc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<LocationVigilantNpcDescription, IBuildingModel> VigilantNpcBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, WaterZoneModel> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WorldEntitiesModel() { }

	private void AddAccessEntity(int id, AccessEntityModel accessEntityModel) { }

	public void AddArchitectTable(ArchitectTableModel model) { }

	public void AddBankManager(int id, LocationBankManagerDescription bankManager) { }

	public void AddBarterTrader(int id, LocationBarterTraderDescription barterTraderDescription) { }

	public void AddBattleCharacter(int id, BattleCharacterModel battleCharacterModel) { }

	public void AddBollard(int id, BollardModel bollardModel) { }

	public void AddBot(int id) { }

	public void AddBreakableColliderSet(int id, BreakableColliderSetModel breakableColliderSetModel) { }

	public void AddBuilderDoor(BuilderDoorModel model) { }

	public void AddBuilderLootCargoInventorySlot(int id, CargoInventorySlotModel slotModel, BuilderLootEntityInventoryModel entityInventoryModel) { }

	public void AddBuilderLootInventory(BuilderLootEntityInventoryModel model) { }

	public void AddBuilderLootInventoryPage(int id, IInventoryModel pageInventoryModel, BuilderLootEntityInventoryModel entityInventoryModel) { }

	public void AddBuilding(int id, IBuildingModel buildingModel) { }

	public void AddBuildingLoot(BuildingLootModel model, PlotSlotDescription plotSlotDescription) { }

	public void AddBuyer(int id, BuyerModel buyerModel) { }

	public void AddBuyerInventory(int id, BuyerEntityInventoryModel buyerEntityInventoryModel) { }

	public void AddCar(int id, CarModel carModel) { }

	public void AddCarGarage(int id, PlotCarGarageModel model) { }

	public void AddCargo(int id, CargoModel cargoModel) { }

	public void AddCargoChargeWorkbench(CargoChargeWorkbenchModel model, PlotSlotDescription plotSlotDescription, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public void AddCargoExchanger(int id, CargoExchangerModel cargoExchangerModel) { }

	public void AddCargoExchangeWorkbench(CargoExchangeWorkbenchModel model, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public void AddCargoOpenWorkbench(CargoOpenWorkbenchModel model, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public void AddCargoOpenWorkbenchSlotInventory(int id, CargoOpenWorkbenchSlotEntityInventoryModel cargoOpenWorkbenchSlotEntityInventoryModel) { }

	public void AddCargoSeller(int id, LocationCargoSellerDescription description) { }

	public void AddCashLootNode(int id, CashLootNodeModel cashLootNodeModel) { }

	public void AddCashWithdrawal(int id, LocationCashWithdrawalDescription cashWithdrawal) { }

	public void AddCharacterLaundering(int id, LocationCharacterLaunderingDescription characterLaundering) { }

	public void AddClanBattleConquestObject(int id, LocationClanBattleConquestObjectDescription conquestObjectDescription) { }

	public void AddCollectionTable(ICollectionTableModel model, OutbuildingSlotDescription outbuildingSlot) { }

	public void AddCompoundWall(PlotModel plotModel) { }

	public void AddContainer(int id, ContainerModel containerModel) { }

	public void AddContainerInventory(int id, ContainerEntityInventoryModel containerEntityInventoryModel) { }

	public void AddCopPoint(int id, LocationCopPointDescription copPointDescription) { }

	public void AddCopRewardBox(int id, CopRewardBoxModel copRewardBoxModel, LocationCopRewardBoxDescription copRewardBox) { }

	public void AddCryptoWorkbenchPrivateModel(CryptoWorkbenchPrivateModel model) { }

	public void AddCryptoWorkbenchPublicModel(int id, CryptoWorkbenchPublicModel model, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public void AddDefenseBlockPrivateModel(int id, DefenseBlockPrivateModel defenseBlockPrivateModel) { }

	public void AddDefenseBlockPublicModel(int id, DefenseBlockPublicModel defenseBlockPublicModel, IReadOnlyCollection<Int32> connectedEntityIds) { }

	private void AddDoor(int id, DoorModel doorModel, IInteractEntityModel interactModel) { }

	public void AddFirstAidCabinet(FirstAidCabinetModel model) { }

	public void AddFurnitureLoot(FurnitureLootModel model) { }

	public void AddFurnitureLootCargoInventorySlot(int id, CargoInventorySlotModel slotModel, FurnitureLootEntityInventoryModel entityInventoryModel) { }

	public void AddFurnitureLootInventory(FurnitureLootEntityInventoryModel model) { }

	public void AddFurnitureLootInventoryPage(int id, IInventoryModel pageInventoryModel, FurnitureLootEntityInventoryModel entityInventoryModel) { }

	public void AddGrenade(int id, GrenadeModel grenadeModel) { }

	public void AddHelicopter(int id, HelicopterModel helicopterModel) { }

	public void AddHelicopterGarage(int id, PlotHelicopterGarageModel model) { }

	public void AddHideObject(int id, HideObjectModel hideObjectModel) { }

	public void AddHoldingCell(int id, HoldingCellModel holdingCell) { }

	public void AddKinematicObjectsController(int id, KinematicObjectsControllerModel kinematicObjectsControllerModel) { }

	public void AddLaunderingCable(int entityId, LaunderingCableModel model) { }

	public void AddLocationDoor(LocationDoorModel model) { }

	public void AddLocationEventCargoSpawnPoint(int id, LocationEventCargoSpawnPointModel locationEventCargoSpawnPointModel) { }

	public void AddLocationLootNode(int id, LocationLootNodeDescription description, LootNodeData data) { }

	public void AddLocationRandomLootObject(int id, RandomLootObjectDescription description, RandomLootObjectData data) { }

	public void AddLocationStaticLootObject(int id, StaticLootObjectDescription description, IPrimitiveData<Boolean> data) { }

	public void AddLoot(int id, ILootModel lootModel) { }

	public void AddLootableObjectGroup(int id, LootableObjectGroupModel lootableObjectGroupModel) { }

	public void AddLootInventory(int id, LootEntityInventoryModel lootEntityInventoryModel) { }

	private void AddLootNodeEntity(LocationLootNodeDescription lootNodeDescription, LootNodeModel lootNodeModel) { }

	public void AddMainBuilding(PlotModel plotModel) { }

	public void AddMetalDetector(int id, MetalDetectorModel metalDetectorModel) { }

	public void AddMoneyWorkbench(IMoneyWorkbenchModel model) { }

	public void AddNotSpawnedBattleCharacter(BattleCharacterModel battleCharacterModel) { }

	public void AddNpc(int id, LocationNpcDescription locationNpcDescription) { }

	public void AddOutbuilding(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public void AddPersonalRepository(int id, PersonalRepositoryModel model, LocationPersonalRepositoryDescription locationDescription) { }

	public void AddPlayerObserver(int id, PlayerObserverModel model) { }

	public void AddPlot(int id, PlotModel plotModel) { }

	private void AddPlotBuilderSlot(int entityId, PlotBuilderSlotModel slotModel, IInteractEntityModel interactEntityModel) { }

	public void AddPlotCar(int id, IPlotCarModel model) { }

	public void AddPlotCargoProductionWorkbench(CargoProductionWorkbenchModel model, PlotSlotDescription plotSlot, OutbuildingSlotDescription outbuildingSlot) { }

	public void AddPlotCarUpgradeHolders(IPlotCarModel plotCarModel) { }

	public void AddPlotContainer(PlotContainerModel plotContainerModel) { }

	public void AddPlotContainerInventory(int id, PlotContainerInventoryModel plotContainerInventory) { }

	public void AddPlotHelicopter(int id, PlotHelicopterModel model) { }

	public void AddPlotKinematicObjectsController(int id, KinematicObjectsControllerModel kinematicObjectsControllerModel, PlotSlotDescription plotSlotDescription) { }

	public void AddPlotLoot(PlotLootModel model) { }

	private void AddPlotVehicleSlotInteraction(int id, IPlotVehicleModel plotVehicleModel) { }

	public void AddPlotVehicleTrunk(PlotVehicleTrunkModel plotVehicleTrunkModel, VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel) { }

	public void AddPlotVehicleTrunkInteraction(IPlotVehicleModel plotVehicleModel) { }

	public void AddPointOfInterest(int id, PointOfInterestModel pointOfInterestModel) { }

	public void AddPoliceBadgeRepository(int id, PoliceBadgeRepositoryModel model, LocationPoliceBadgeRepositoryDescription locationDescription) { }

	public void AddPrisonEscape(int id, LocationPrisonEscapeDescription prisonEscapeDescription) { }

	private void AddRandomLootObjectEntity(RandomLootObjectModel randomLootObjectModel) { }

	public void AddRoulette(int id, RouletteModel roulette) { }

	public void AddSettlementCash(int id, SettlementCashModel settlementCashModel) { }

	public void AddShelving(ShelvingModel model) { }

	private void AddStaticLootObjectEntity(StaticLootObjectModel staticLootObjectModel) { }

	public void AddStorageBox(StorageBoxModel storageBoxModel) { }

	public void AddStorageBoxInventory(int id, StorageBoxInventoryModel storageBoxInventoryModel) { }

	public void AddSubscribeEntity(int id, SubscribeEntityModel subscribeEntityModel) { }

	public void AddTattooMaster(int id, LocationTattooUnlockDescription tattooUnlockDescription) { }

	private void AddToDefenseBlockPublicModelsByEntity(IEnumerable<Int32> doorIds, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public void AddUnlockBuilderPanel(int entityId, Vector3 position) { }

	public void AddVehicle(int id, VehicleModel vehicleModel) { }

	private void AddVehicleCargoInventorySlotsInteractEntity(CargoInventoryDescription inventoryDescription, int carTrunkId, IInteractEntityModel interactEntityModel) { }

	public void AddVehicleLoot(int id, IVehicleLootModel vehicleLootModel) { }

	public void AddVehicleLootCargoInventorySlot(int id, CargoInventorySlotModel slotModel, VehicleLootEntityInventoryModel vehicleLootEntityInventoryModel) { }

	public void AddVehicleLootInventory(int id, VehicleLootEntityInventoryModel vehicleLootEntityInventoryModel) { }

	public void AddVehicleSpawner(int id, VehicleTypeDescription vehicleType, Vector3 position, IReadOnlyList<OrientedPoint> pointsTransforms, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	public void AddVehicleTrunk(int id, VehicleTrunkModel vehicleTrunkModel, VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel) { }

	public void AddVehicleTrunkCargoSlot(int id, CargoInventorySlotModel slotModel, VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel) { }

	public void AddWaterZone(WaterZoneModel waterZone) { }

	public void AddWindowBlinds(WindowBlindsModel model) { }

	public void Clear() { }

	[CompilerGenerated]
	public Dictionary<Int32, AccessEntityModel> get_AccessEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, ArchitectTableModel> get_ArchitectTables() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBankManagerDescription> get_BankManagers() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBarterTraderDescription> get_BarterTraders() { }

	[CompilerGenerated]
	public Dictionary<Int32, BattleCharacterModel> get_BattleCharacters() { }

	[CompilerGenerated]
	public Dictionary<Int32, BollardModel> get_Bollards() { }

	public IWorldEntitiesSetModel get_Bots() { }

	[CompilerGenerated]
	public Dictionary<Int32, BreachEntityModel> get_BreachEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, BreakableColliderModel> get_BreakableColliderModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, BreakableColliderSetModel> get_BreakableColliderSets() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuilderDoorModel> get_BuilderDoors() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuilderLootEntityInventoryModel> get_BuilderLootEntityInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, IInventoryModel> get_BuilderLootInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuilderLootEntityInventoryModel> get_BuilderLootInventoryByCargoInventorySlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuilderLootEntityInventoryModel> get_BuilderLootInventoryByPageInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingCargoModel> get_BuildingCargos() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuildingLootModel> get_BuildingLootByInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuildingLootModel> get_BuildingLoots() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_Buildings() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_BuildingsByCumulativeChargers() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_BuildingsByLootNodes() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuyerModel> get_BuyerByInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuyerEntityInventoryModel> get_BuyerInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, BuyerModel> get_Buyers() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotCarGarageModel> get_CarGarages() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_CargoBuildings() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoChargeWorkbenchModel> get_CargoChargeWorkbenches() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoExchangerModel> get_CargoExchangers() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoExchangeWorkbenchModel> get_CargoExchangeWorkbenches() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoExchangeWorkbenchSlotModel> get_CargoExchangeWorkbenchSlots() { }

	[CompilerGenerated]
	public Dictionary<CargoInventorySlotModel, Int32> get_CargoInventorySlotIds() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoInventorySlotModel> get_CargoInventorySlots() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoOpenWorkbenchModel> get_CargoOpenWorkbenchBySlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoOpenWorkbenchModel> get_CargoOpenWorkbenches() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoOpenWorkbenchSlotModel> get_CargoOpenWorkbenchSlotByInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoOpenWorkbenchSlotEntityInventoryModel> get_CargoOpenWorkbenchSlotInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoOpenWorkbenchSlotModel> get_CargoOpenWorkbenchSlots() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoProductionWorkbenchModel> get_CargoProductionWorkbenchByResultCargoSlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoProductionWorkbenchModel> get_CargoProductionWorkbenches() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoProductionWorkbenchResultCargoSlotModel> get_CargoProductionWorkbenchResultCargoSlots() { }

	[CompilerGenerated]
	public Dictionary<Int32, CargoModel> get_Cargos() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationCargoSellerDescription> get_CargoSellers() { }

	[CompilerGenerated]
	public Dictionary<Int32, CarModel> get_Cars() { }

	[CompilerGenerated]
	public Dictionary<Int32, CashLootNodeModel> get_CashLootNodes() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationCashWithdrawalDescription> get_CashWithdrawal() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationCharacterLaunderingDescription> get_CharacterLaunderers() { }

	[CompilerGenerated]
	public Dictionary<Int32, CollectionTableRewardModel> get_CollectionCargos() { }

	[CompilerGenerated]
	public Dictionary<Int32, ICollectionTableModel> get_Collections() { }

	[CompilerGenerated]
	public Dictionary<Int32, ContainerModel> get_ContainerByInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, ContainerEntityInventoryModel> get_ContainerInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, ContainerModel> get_Containers() { }

	[CompilerGenerated]
	public Dictionary<Int32, CopEquipBoxModel> get_CopEquipBoxes() { }

	[CompilerGenerated]
	public Dictionary<Int32, CopRewardBoxModel> get_CopRewardBoxes() { }

	[CompilerGenerated]
	public Dictionary<Int32, CryptoWorkbenchPrivateModel> get_CryptoWorkbenchPrivateModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, CryptoWorkbenchPublicModel> get_CryptoWorkbenchPublicModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, CumulativeChargerModel> get_CumulativeChargers() { }

	[CompilerGenerated]
	public Dictionary<Int32, DefenseBlockPrivateModel> get_DefenseBlockPrivateModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, DefenseBlockPublicModel> get_DefenseBlockPublicModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, DefenseBlockPublicModel> get_DefenseBlockPublicModelsByEntity() { }

	[CompilerGenerated]
	public Dictionary<Int32, DoorModel> get_Doors() { }

	[CompilerGenerated]
	public Dictionary<Int32, EnterLeaveVehicleRequestModel> get_EnterLeaveVehicleRequests() { }

	[CompilerGenerated]
	public Dictionary<Int32, FirstAidCabinetModel> get_FirstAidCabinetModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, FurnitureLootEntityInventoryModel> get_FurnitureLootEntityInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, IInventoryModel> get_FurnitureLootInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, FurnitureLootEntityInventoryModel> get_FurnitureLootInventoryByCargoInventorySlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, FurnitureLootEntityInventoryModel> get_FurnitureLootInventoryByPageInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, FurnitureLootModel> get_FurnitureLoots() { }

	[CompilerGenerated]
	public Dictionary<Int32, GrenadeModel> get_Grenades() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotHelicopterGarageModel> get_HelicopterGarages() { }

	[CompilerGenerated]
	public Dictionary<Int32, HelicopterModel> get_Helicopters() { }

	[CompilerGenerated]
	public Dictionary<Int32, HideObjectModel> get_HideObjects() { }

	[CompilerGenerated]
	public Dictionary<Int32, HoldingCellModel> get_HoldingCells() { }

	[CompilerGenerated]
	public Dictionary<Int32, IInteractEntityModel> get_InteractEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, KinematicObjectsControllerModel> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public Dictionary<BreakableColliderSetDescription, BreakableColliderSetModel> get_LocationBreakableColliderSets() { }

	[CompilerGenerated]
	public Dictionary<LocationBuildingDescription, IBuildingModel> get_LocationBuildings() { }

	[CompilerGenerated]
	public Dictionary<LocationContainerDescription, ContainerModel> get_LocationContainers() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationDoorModel> get_LocationDoors() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationEventCargoSpawnPointModel> get_LocationEventCargoSpawnPoints() { }

	[CompilerGenerated]
	public Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> get_LocationSecurityAlarms() { }

	[CompilerGenerated]
	public Dictionary<Int32, LootableObjectGroupModel> get_LootableObjectGroups() { }

	[CompilerGenerated]
	public Dictionary<Int32, LootEntityInventoryModel> get_LootInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, LootNodeModel> get_LootNodes() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_LootObjectsBuildings() { }

	[CompilerGenerated]
	public Dictionary<Int32, ILootModel> get_Loots() { }

	[CompilerGenerated]
	public Dictionary<Int32, MetalDetectorModel> get_MetalDetectors() { }

	[CompilerGenerated]
	public Dictionary<Int32, IMoneyWorkbenchModel> get_MoneyWorkbenches() { }

	[CompilerGenerated]
	public Dictionary<Int32, BattleCharacterModel> get_NotSpawnedBattleCharacters() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationNpcDescription> get_NpcDescriptions() { }

	[CompilerGenerated]
	public Dictionary<Int32, OpenCloseRequestModel> get_OpenCloseRequests() { }

	[CompilerGenerated]
	public Dictionary<Int32, OutbuildingSlotDescription> get_OutbuildingByCargoProductionWorkbench() { }

	[CompilerGenerated]
	public Dictionary<Int32, OutbuildingSlotDescription> get_OutbuildingByPlotCar() { }

	[CompilerGenerated]
	public Dictionary<Int32, OutbuildingSlotDescription> get_OutbuildingByPlotHelicopter() { }

	[CompilerGenerated]
	public Dictionary<Int32, PersonalRepositoryModel> get_PersonalRepositories() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationPlanningBoardDescription> get_PlanningBoardDescriptions() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlayerObserverModel> get_PlayerObservers() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotBuilderSlotModel> get_PlotBuilderSlots() { }

	[CompilerGenerated]
	public Dictionary<Int32, Int32> get_PlotBuilderSlotsEntityIdToParentSlotsEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, IPlotCarModel> get_PlotCars() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotContainerModel> get_PlotContainerByInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotContainerInventoryModel> get_PlotContainerInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotContainerModel> get_PlotContainers() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotHelicopterModel> get_PlotHelicopters() { }

	[CompilerGenerated]
	public Dictionary<Int32, LaunderingCableModel> get_PlotLaunderingCables() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotLootModel> get_PlotLoots() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotModel> get_Plots() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotSlotDescription> get_PlotSlotByEntity() { }

	[CompilerGenerated]
	public Dictionary<Int32, IPlotVehicleModel> get_PlotVehicles() { }

	[CompilerGenerated]
	public Dictionary<Int32, PlotVehicleTrunkModel> get_PlotVehicleTrunks() { }

	[CompilerGenerated]
	public Dictionary<Int32, PointOfInterestModel> get_PointsOfInterest() { }

	[CompilerGenerated]
	public Dictionary<Int32, PoliceBadgeRepositoryModel> get_PoliceBadgeRepositories() { }

	[CompilerGenerated]
	public Dictionary<Int32, RandomLootObjectModel> get_RandomLootObjects() { }

	[CompilerGenerated]
	public Dictionary<Int32, RouletteModel> get_RouletteModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, SafeClosePanelModel> get_SafeClosePanels() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_SafeDoorBuildings() { }

	[CompilerGenerated]
	public Dictionary<Int32, SafeDoorModel> get_SafeDoors() { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_SecurityAlarmBuildings() { }

	[CompilerGenerated]
	public Dictionary<Int32, SecurityAlarmModel> get_SecurityAlarms() { }

	[CompilerGenerated]
	public Dictionary<Int32, SecurityPanelModel> get_SecurityPanels() { }

	[CompilerGenerated]
	public Dictionary<Int32, SettlementCashModel> get_SettlementCashModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, ShelvingModel> get_ShelvingByCargoInventorySlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, ShelvingModel> get_Shelvings() { }

	[CompilerGenerated]
	public Dictionary<PlotSlotDescription, PlotModel> get_SlotPlotModels() { }

	[CompilerGenerated]
	public Dictionary<Int32, StaticLootObjectModel> get_StaticLootObjects() { }

	[CompilerGenerated]
	public Dictionary<Int32, StorageBoxModel> get_StorageByInventory() { }

	[CompilerGenerated]
	public Dictionary<Int32, StorageBoxInventoryModel> get_StorageInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, StorageBoxModel> get_Storages() { }

	[CompilerGenerated]
	public Dictionary<Int32, SubscribeEntityModel> get_SubscribeEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, UnlockEntityModel> get_UnlockEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleLootEntityInventoryModel> get_VehicleLootInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleLootEntityInventoryModel> get_VehicleLootInventoryByCargoInventorySlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, IVehicleLootModel> get_VehicleLoots() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleModel> get_Vehicles() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleSpawnerModel> get_VehicleSpawners() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleTrunkInventoriesModel> get_VehicleTrunkInventories() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleTrunkInventoriesModel> get_VehicleTrunkInventoriesModelByCargoInventorySlot() { }

	[CompilerGenerated]
	public Dictionary<Int32, VehicleTrunkModel> get_VehicleTrunks() { }

	[CompilerGenerated]
	public Dictionary<Int32, VigilantNpcModel> get_VigilantNpc() { }

	[CompilerGenerated]
	public Dictionary<LocationVigilantNpcDescription, IBuildingModel> get_VigilantNpcBuildings() { }

	[CompilerGenerated]
	public Dictionary<Int32, WaterZoneModel> get_WaterZones() { }

	private void RemoveAccessEntity(int id) { }

	public void RemoveArchitectTable(int id) { }

	public void RemoveBankManager(int id) { }

	public void RemoveBarterTrader(int id) { }

	public void RemoveBattleCharacter(int id) { }

	public void RemoveBollard(int id) { }

	public void RemoveBot(int id) { }

	public void RemoveBreakableColliderSet(int id) { }

	public void RemoveBuilderDoor(BuilderDoorModel model) { }

	public void RemoveBuilderLootCargoInventorySlot(int id) { }

	public void RemoveBuilderLootInventory(int id) { }

	public void RemoveBuilderLootInventoryPage(int id) { }

	public void RemoveBuilding(int id) { }

	public void RemoveBuildingLoot(int id) { }

	public void RemoveBuyer(int id) { }

	public void RemoveBuyerInventory(int id) { }

	public void RemoveCar(int id) { }

	public void RemoveCarGarage(int id) { }

	public void RemoveCargo(int id) { }

	public void RemoveCargoChargeWorkbench(CargoChargeWorkbenchModel model) { }

	public void RemoveCargoExchanger(int id) { }

	public void RemoveCargoExchangeWorkbench(CargoExchangeWorkbenchModel model) { }

	public void RemoveCargoOpenWorkbench(CargoOpenWorkbenchModel model) { }

	public void RemoveCargoOpenWorkbenchSlotInventory(int id) { }

	public void RemoveCargoSeller(int id) { }

	public void RemoveCashLootNode(int id) { }

	public void RemoveCashWithdrawal(int id) { }

	public void RemoveCharacterLaundering(int id) { }

	public void RemoveCollectionTable(ICollectionTableModel model) { }

	public void RemoveCompoundWall(PlotModel plotModel) { }

	public void RemoveContainer(int id) { }

	public void RemoveContainerInventory(int id) { }

	public void RemoveCopRewardBox(int id) { }

	public void RemoveCryptoWorkbenchPrivateModel(int id) { }

	public void RemoveCryptoWorkbenchPublicModel(int id) { }

	public void RemoveDefenseBlockPrivateModel(int id) { }

	public void RemoveDefenseBlockPublicModel(int id, IReadOnlyCollection<Int32> connectedEntityIds) { }

	private void RemoveDoor(int id) { }

	public void RemoveFirstAidCabinet(FirstAidCabinetModel model) { }

	private void RemoveFromDefenseBlockPublicModelsByEntity(IEnumerable<Int32> doorIds) { }

	public void RemoveFurnitureLoot(int id) { }

	public void RemoveFurnitureLootCargoInventorySlot(int id) { }

	public void RemoveFurnitureLootInventory(int id) { }

	public void RemoveFurnitureLootInventoryPage(int id) { }

	public void RemoveGrenade(int id) { }

	public void RemoveHelicopter(int id) { }

	public void RemoveHelicopterGarage(int id) { }

	public void RemoveHideObject(int id) { }

	public void RemoveHoldingCell(int id) { }

	public void RemoveKinematicObjectsController(int id) { }

	public void RemoveLaunderingCable(int id) { }

	public void RemoveLocationDoor(LocationDoorModel model) { }

	public void RemoveLocationEventCargoSpawnPoint(int id) { }

	public void RemoveLocationLootNode(int id) { }

	public void RemoveLocationRandomLootObject(int id) { }

	public void RemoveLocationStaticLootObject(int id) { }

	public void RemoveLoot(int id) { }

	public void RemoveLootableObjectGroup(int id) { }

	public void RemoveLootInventory(int id) { }

	private void RemoveLootNodeEntity(int entityId) { }

	public void RemoveMainBuilding(PlotModel plotModel) { }

	public void RemoveMetalDetector(int id) { }

	public void RemoveMoneyWorkbench(IMoneyWorkbenchModel model) { }

	public void RemoveNotSpawnedBattleCharacter(int id) { }

	public void RemoveNpc(int id) { }

	public void RemoveOutbuilding(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public void RemovePersonalRepository(int id) { }

	public void RemovePlayerObserver(int id) { }

	public void RemovePlot(int id) { }

	private void RemovePlotBuilderSlot(int entityId) { }

	public void RemovePlotCar(int id) { }

	public void RemovePlotCargoProductionWorkbench(CargoProductionWorkbenchModel model) { }

	public void RemovePlotCarUpgradeHolders(int plotCarEntityId) { }

	public void RemovePlotContainer(PlotContainerModel plotContainerModel) { }

	public void RemovePlotContainerInventory(int id) { }

	public void RemovePlotHelicopter(int id) { }

	public void RemovePlotKinematicObjectsController(int id) { }

	public void RemovePlotLoot(int id) { }

	public void RemovePlotVehicleTrunk(int id) { }

	public void RemovePlotVehicleTrunkInteraction(int id) { }

	public void RemovePointOfInterest(int id) { }

	public void RemovePoliceBadgeRepository(int id) { }

	public void RemoveRoulette(int id) { }

	public void RemoveSettlementCash(int id) { }

	public void RemoveShelving(ShelvingModel model) { }

	public void RemoveStorageBox(StorageBoxModel storageBoxModel) { }

	public void RemoveStorageBoxInventory(int id) { }

	public void RemoveSubscribeEntity(int id) { }

	public void RemoveUnlockBuilderPanel(int entityId) { }

	public void RemoveVehicle(int id) { }

	private void RemoveVehicleCargoInventorySlotsInteractEntity(CargoInventoryDescription inventoryDescription, int carTrunkId) { }

	public void RemoveVehicleLoot(int id) { }

	public void RemoveVehicleLootCargoInventorySlot(int id) { }

	public void RemoveVehicleLootInventory(int id) { }

	public void RemoveVehicleSpawner(int id) { }

	public void RemoveVehicleTrunk(int id) { }

	public void RemoveVehicleTrunkCargoSlot(int id) { }

	public void RemoveWaterZone(WaterZoneModel waterZone) { }

	public void RemoveWindowBlinds(WindowBlindsModel model) { }

}

