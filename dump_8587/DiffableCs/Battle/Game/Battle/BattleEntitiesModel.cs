namespace Game.Battle;

[DefaultMember("Item")]
public class BattleEntitiesModel : IBattleEntitiesModel, IEnumerable<IEntityModel>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TimelineSnapshotsData<GrenadeTimelineData> <.cctor>b__107_0() { }

		internal TimelineExtrapolationsData<GrenadeTimelineData> <.cctor>b__107_1() { }

	}

	private static Pool<TimelineSnapshotsData`1<GrenadeTimelineData>> _grenadeSnapshots; //Field offset: 0x0
	private static Pool<TimelineExtrapolationsData`1<GrenadeTimelineData>> _grenadeExtrapolations; //Field offset: 0x8
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PlayerBattleModel _playerBattleModel; //Field offset: 0x18
	private readonly InventoryModels _inventoryModels; //Field offset: 0x20
	private readonly WorldSettingsOverrideModel _worldSettingsOverrideModel; //Field offset: 0x28
	private readonly EntitiesParamsModel _entitiesParamsModel; //Field offset: 0x30
	private readonly SettlementModel _settlementModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly LocationDescriptionEntitiesModel _locationDescriptionEntitiesModel; //Field offset: 0x48
	private readonly Dictionary<Int32, IEntityModel> _models; //Field offset: 0x50
	private readonly Dictionary<Int32, PlotModel> _plotsModels; //Field offset: 0x58
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x60
	private readonly IReplicationGridLayers _replicationGridLayers; //Field offset: 0x68
	private readonly Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> _securityAlarmByDescription; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> <SecurityAlarmByDescription>k__BackingField; //Field offset: 0x78
	private readonly ClientCharacterSlotsModel _characterSlotModel; //Field offset: 0x80
	private readonly VehiclesClientModel _vehiclesModel; //Field offset: 0x88
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x90
	private readonly LocationDescription _location; //Field offset: 0x98
	private readonly SectorDescription _sector; //Field offset: 0xA0
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0xA8
	private readonly GlobalModel _globalModel; //Field offset: 0xB0
	private readonly TimeModel _timeModel; //Field offset: 0xB8
	private readonly DirtyCashModel _laptopDirtyCashModel; //Field offset: 0xC0
	private readonly PlotGradeDescription _plotGrade; //Field offset: 0xC8
	[CompilerGenerated]
	private PlayerEntityModel <Player>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private PlotEntityModel <SelfPlot>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<Int32, IEntityModel> <EntityModels>k__BackingField; //Field offset: 0xE0

	public override ReadOnlyDictionaryNonAlloc<Int32, IEntityModel> EntityModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ValueCollection<Int32, IEntityModel> EntityModelsValues
	{
		 get { } //Length: 68
	}

	public override IEntityModel Item
	{
		 get { } //Length: 81
	}

	public override PhysicsBodiesModel PhysicsBodiesModel
	{
		 get { } //Length: 5
	}

	public override PhysicsSceneModel PhysicsScene
	{
		 get { } //Length: 5
	}

	public private override PlayerEntityModel Player
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public override ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> SecurityAlarmByDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private override PlotEntityModel SelfPlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public override WorldEntitiesModel WorldEntitiesModel
	{
		 get { } //Length: 5
	}

	private static BattleEntitiesModel() { }

	public BattleEntitiesModel(PhysicsSceneModel physicsSceneModel, ClientCharacterSlotsModel characterSlotsModel, VehiclesClientModel vehiclesClientModel, LocationPlotSpotsModel locationPlotSpotsModel, LocationDescription location, SettlementBonusModel settlementBonusModel, PlayerBattleModel playerBattleModel, InventoryModels inventoryModels, WorldSettingsOverrideModel worldSettingsOverrideModel, EntitiesParamsModel entitiesParamsModel, SettlementModel settlementModel, PhysicsBodiesModel physicsBodiesModel, LocationDescriptionEntitiesModel locationDescriptionEntitiesModel, WorldEntitiesModel worldEntitiesModel, IReplicationGridLayers replicationGridLayers, SectorDescription sector, GlobalModel globalModel, TimeModel timeModel, DirtyCashModel laptopDirtyCashModel) { }

	private BattleCharacterModel AddBattleCharacter(int id, BattleCharacterConfig config, PhysicsBodyId bodyId, BattleCharacterData battleCharacterData, PlayerBattleModel playerBattleModel) { }

	private PhysicsBodyId AddPhysicsCharacter(BattleCharacterData data, PhysicsCharacterConfig physicsConfig, bool isCrouch) { }

	public override void CreateBattleCharacter(int id, BattleCharacterData data, BattleCharacterData simulatedData) { }

	public override void CreateBreakableColliderSet(int id, BreakableColliderSetData data) { }

	public override void CreateBuilderLootInventory(int id, BuilderLootEntityInventoryData data) { }

	public override void CreateBuildingModel(int id, BuildingData data) { }

	public override void CreateBuyer(int id, BuyerData data) { }

	public override void CreateBuyerInventory(int id, BuyerEntityInventoryData data) { }

	public override void CreateCar(int id, CarData data) { }

	public override void CreateCargoExchanger(int id, CargoExchangerData data) { }

	public override void CreateCargoModel(int id, CargoDroppedData data) { }

	public override void CreateCargoOpenWorkbenchSlotInventory(int id, CargoOpenWorkbenchSlotPrivateData data) { }

	public override void CreateCashLootNode(int id, CashLootNodeData data) { }

	public override void CreateContainer(int id, ContainerData data) { }

	public override void CreateCopRewardBox(int id, CopRewardBoxInventoryData copRewardBoxInventoryData) { }

	public override void CreateCryptoWorkbench(int id, CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData) { }

	public override void CreateDefenseBlockPrivate(int id, DefenseBlockPrivateData data) { }

	public override void CreateFurnitureLoot(int id, FurnitureLootData data) { }

	public override void CreateFurnitureLootInventory(int id, FurnitureLootEntityInventoryData data) { }

	public override void CreateGrenade(int id, GrenadeData data) { }

	public override void CreateHelicopter(int id, HelicopterData data) { }

	public override void CreateHoldingCell(int id, HoldingCellData data) { }

	public override void CreateInventoryContainer(int id, ContainerEntityInventoryData data) { }

	public override void CreateKinematicObjectsController(int id, KinematicObjectsControllerData data) { }

	public override void CreateLocationDefenseBlock(int id, DefenseBlockPublicData data) { }

	public override void CreateLocationDoor(int id, LocationDoorData data) { }

	public override void CreateLocationEventCargo(int id, LocationEventCargoData data) { }

	public override void CreateLocationLootNode(int id, LootNodeData data) { }

	public override void CreateLocationRandomLootObject(int id, RandomLootObjectData data) { }

	public override void CreateLocationStaticLootObject(int id, IPrimitiveData<Boolean> data) { }

	public override void CreateLoot(int id, LootData data) { }

	public override void CreateLootInventory(int id, LootEntityInventoryData data) { }

	public override void CreateMetalDetectorModel(int id, MetalDetectorData data) { }

	public override void CreatePersonalRepository(int id, PersonalRepositoryData data) { }

	public override PlayerEntityModel CreatePlayer(int id, BattleCharacterData data) { }

	public override void CreatePlot(int id, PlotData data) { }

	public override void CreatePlotCarTrunk(int id, PlotCarTrunkEntityData data) { }

	public override void CreatePlotContainerInventory(int id, PlotContainerInventoryData data) { }

	public override void CreatePlotHelicopterTrunk(int id, PlotHelicopterTrunkEntityData data) { }

	private KinematicObjectsControllerModel CreatePlotKinematicObjectsControllerModel(int id, KinematicObjectsControllerData data) { }

	public override void CreatePlotLoot(int id, PlotLootData data) { }

	private void CreatePlotVehicleTrunk(int id, PlotVehicleTrunkEntityData data) { }

	public override void CreatePointOfInterest(int id, PointOfInterestData data) { }

	public override void CreatePoliceBadgeRepository(int id, PoliceBadgeRepositoryData data) { }

	public override void CreateRoulette(int id, RouletteData data, IDataTickModel dataTickModel) { }

	public override void CreateSettlementCash(int id, SettlementCashPublicData data) { }

	public override void CreateStorageBoxInventory(int id, StorageBoxInventoryData data) { }

	public override void CreateTrunkModel(int id, VehicleEntityTrunkData data) { }

	public override void CreateVehicleLootInventoryModel(int id, VehicleLootEntityInventoryData data) { }

	public override void CreateVehicleLootModel(int id, VehicleLootData data) { }

	[CompilerGenerated]
	public override ReadOnlyDictionaryNonAlloc<Int32, IEntityModel> get_EntityModels() { }

	public override ValueCollection<Int32, IEntityModel> get_EntityModelsValues() { }

	public override IEntityModel get_Item(int id) { }

	public override PhysicsBodiesModel get_PhysicsBodiesModel() { }

	public override PhysicsSceneModel get_PhysicsScene() { }

	[CompilerGenerated]
	public override PlayerEntityModel get_Player() { }

	[CompilerGenerated]
	public override ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> get_SecurityAlarmByDescription() { }

	[CompilerGenerated]
	public override PlotEntityModel get_SelfPlot() { }

	public override WorldEntitiesModel get_WorldEntitiesModel() { }

	public override IEnumerator<IEntityModel> GetEnumerator() { }

	public override void Remove(int id) { }

	private void RemovePhysicsCharacter(PhysicsBodyId bodyId) { }

	[CompilerGenerated]
	private void set_Player(PlayerEntityModel value) { }

	[CompilerGenerated]
	private void set_SelfPlot(PlotEntityModel value) { }

	public override void SetSelfPlot(PlotEntityModel value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetPlotCarModel(int id, out IPlotCarModel model) { }

	public override bool TryGetValue(int id, out IEntityModel entity) { }

}

