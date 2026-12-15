namespace Game.Battle;

[DefaultMember("Item")]
public interface IBattleEntitiesModel : IEnumerable<IEntityModel>, IEnumerable
{

	public ReadOnlyDictionaryNonAlloc<Int32, IEntityModel> EntityModels
	{
		 get { } //Length: 0
	}

	public ValueCollection<Int32, IEntityModel> EntityModelsValues
	{
		 get { } //Length: 0
	}

	public IEntityModel Item
	{
		 get { } //Length: 0
	}

	public PhysicsBodiesModel PhysicsBodiesModel
	{
		 get { } //Length: 0
	}

	public PhysicsSceneModel PhysicsScene
	{
		 get { } //Length: 0
	}

	public PlayerEntityModel Player
	{
		 get { } //Length: 0
	}

	public ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> SecurityAlarmByDescription
	{
		 get { } //Length: 0
	}

	public PlotEntityModel SelfPlot
	{
		 get { } //Length: 0
	}

	public WorldEntitiesModel WorldEntitiesModel
	{
		 get { } //Length: 0
	}

	public void CreateBattleCharacter(int id, BattleCharacterData data, BattleCharacterData simulatedData) { }

	public void CreateBreakableColliderSet(int id, BreakableColliderSetData data) { }

	public void CreateBuilderLootInventory(int id, BuilderLootEntityInventoryData data) { }

	public void CreateBuildingModel(int id, BuildingData data) { }

	public void CreateBuyer(int id, BuyerData data) { }

	public void CreateBuyerInventory(int id, BuyerEntityInventoryData data) { }

	public void CreateCar(int id, CarData data) { }

	public void CreateCargoExchanger(int id, CargoExchangerData data) { }

	public void CreateCargoModel(int id, CargoDroppedData data) { }

	public void CreateCargoOpenWorkbenchSlotInventory(int id, CargoOpenWorkbenchSlotPrivateData data) { }

	public void CreateCashLootNode(int id, CashLootNodeData data) { }

	public void CreateContainer(int id, ContainerData data) { }

	public void CreateCopRewardBox(int id, CopRewardBoxInventoryData copRewardBoxInventoryData) { }

	public void CreateCryptoWorkbench(int id, CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData) { }

	public void CreateDefenseBlockPrivate(int id, DefenseBlockPrivateData data) { }

	public void CreateFurnitureLoot(int id, FurnitureLootData data) { }

	public void CreateFurnitureLootInventory(int id, FurnitureLootEntityInventoryData data) { }

	public void CreateGrenade(int id, GrenadeData data) { }

	public void CreateHelicopter(int id, HelicopterData data) { }

	public void CreateHoldingCell(int id, HoldingCellData data) { }

	public void CreateInventoryContainer(int id, ContainerEntityInventoryData data) { }

	public void CreateKinematicObjectsController(int id, KinematicObjectsControllerData data) { }

	public void CreateLocationDefenseBlock(int id, DefenseBlockPublicData data) { }

	public void CreateLocationDoor(int id, LocationDoorData data) { }

	public void CreateLocationEventCargo(int id, LocationEventCargoData data) { }

	public void CreateLocationLootNode(int id, LootNodeData data) { }

	public void CreateLocationRandomLootObject(int id, RandomLootObjectData data) { }

	public void CreateLocationStaticLootObject(int id, IPrimitiveData<Boolean> data) { }

	public void CreateLoot(int id, LootData data) { }

	public void CreateLootInventory(int id, LootEntityInventoryData data) { }

	public void CreateMetalDetectorModel(int id, MetalDetectorData metalDetectorData) { }

	public void CreatePersonalRepository(int id, PersonalRepositoryData data) { }

	public PlayerEntityModel CreatePlayer(int id, BattleCharacterData data) { }

	public void CreatePlot(int id, PlotData plotData) { }

	public void CreatePlotCarTrunk(int id, PlotCarTrunkEntityData data) { }

	public void CreatePlotContainerInventory(int id, PlotContainerInventoryData data) { }

	public void CreatePlotHelicopterTrunk(int id, PlotHelicopterTrunkEntityData data) { }

	public void CreatePlotLoot(int id, PlotLootData data) { }

	public void CreatePointOfInterest(int id, PointOfInterestData data) { }

	public void CreatePoliceBadgeRepository(int id, PoliceBadgeRepositoryData data) { }

	public void CreateRoulette(int id, RouletteData data, IDataTickModel dataTickModel) { }

	public void CreateSettlementCash(int id, SettlementCashPublicData data) { }

	public void CreateStorageBoxInventory(int id, StorageBoxInventoryData data) { }

	public void CreateTrunkModel(int id, VehicleEntityTrunkData data) { }

	public void CreateVehicleLootInventoryModel(int id, VehicleLootEntityInventoryData data) { }

	public void CreateVehicleLootModel(int id, VehicleLootData vehicleLootData) { }

	public ReadOnlyDictionaryNonAlloc<Int32, IEntityModel> get_EntityModels() { }

	public ValueCollection<Int32, IEntityModel> get_EntityModelsValues() { }

	public IEntityModel get_Item(int id) { }

	public PhysicsBodiesModel get_PhysicsBodiesModel() { }

	public PhysicsSceneModel get_PhysicsScene() { }

	public PlayerEntityModel get_Player() { }

	public ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> get_SecurityAlarmByDescription() { }

	public PlotEntityModel get_SelfPlot() { }

	public WorldEntitiesModel get_WorldEntitiesModel() { }

	public void Remove(int id) { }

	public void SetSelfPlot(PlotEntityModel value) { }

	public bool TryGetPlotCarModel(int id, out IPlotCarModel data) { }

	public bool TryGetValue(int id, out IEntityModel entity) { }

}

