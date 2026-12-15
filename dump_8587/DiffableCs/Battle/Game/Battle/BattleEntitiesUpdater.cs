namespace Game.Battle;

public class BattleEntitiesUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public IDisposableContent<LootEntityView> view; //Field offset: 0x10

		public <>c__DisplayClass55_0() { }

		internal void <CreateLoot>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		public BattleEntitiesUpdater <>4__this; //Field offset: 0x10
		public long ownerPublicId; //Field offset: 0x18

		public <>c__DisplayClass59_0() { }

		internal void <CreateCar>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		public BattleEntitiesUpdater <>4__this; //Field offset: 0x10
		public long ownerPublicId; //Field offset: 0x18

		public <>c__DisplayClass60_0() { }

		internal void <CreateHelicopter>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		public IDisposableContent<GrenadeView> disposableContent; //Field offset: 0x10

		public <>c__DisplayClass72_0() { }

		internal void <CreateGrenade>b__0() { }

	}

	private readonly IDictionary<Int32, IDisposable> _entitiesDisposables; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x20
	private readonly int _playerEntityId; //Field offset: 0x28
	private readonly Dictionary<Int32, IUpdater> _entitiesModelsUpdaters; //Field offset: 0x30
	private readonly Dictionary<Int32, IUpdater> _entitiesViewsUpdaters; //Field offset: 0x38
	private readonly Dictionary<Int32, IStoppedUpdater> _entitiesViewsStoppedUpdaters; //Field offset: 0x40
	private readonly IDataModels _dataModels; //Field offset: 0x48
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x50
	private readonly UpdaterPool _updaterPool; //Field offset: 0x58
	private readonly TimeModel _time; //Field offset: 0x60
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x68
	private readonly BattleModel _battleModel; //Field offset: 0x70
	private readonly GlobalModel _globalModel; //Field offset: 0x78
	private readonly GameObject _mainEventObject; //Field offset: 0x80
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x88
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x90
	private readonly RaycastModel _raycastModel; //Field offset: 0x98
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0xA0
	private readonly IBattleUiView _battleUi; //Field offset: 0xA8
	private readonly InputActions _inputActions; //Field offset: 0xB0
	private readonly ITopBattleUIView _topBattleUIView; //Field offset: 0xB8
	private readonly AimPointerView _aimPointerView; //Field offset: 0xC0
	private readonly DepthOfField _depthOfField; //Field offset: 0xC8
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0xD0
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0xD8
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0xE0
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0xE8
	private readonly AimSightsUiView _aimSightsUiView; //Field offset: 0xF0
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0xF8
	private readonly MixingCameraBlendUpdater _mixingCameraBlendUpdater; //Field offset: 0x100
	private readonly ParticleCollection _particleCollection; //Field offset: 0x108
	private readonly Dictionary<Int32, BattleCharacterEntityView> _characterEntityViews; //Field offset: 0x110
	private readonly Dictionary<Int32, CarEntityView> _carEntityViews; //Field offset: 0x118
	private readonly Dictionary<Int32, HelicopterEntityView> _helicopterEntityViews; //Field offset: 0x120
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleCollidersViews; //Field offset: 0x128
	private readonly LocationDescriptionEntitiesUpdaters _locationDescriptionEntitiesUpdaters; //Field offset: 0x130
	private readonly Dictionary<Int32, IClientUpdater> _plotColliderUpdaters; //Field offset: 0x138
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x140
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x148
	private readonly UnityCastTargetSubsystemChecker _checker; //Field offset: 0x150
	private readonly Vignette _vignette; //Field offset: 0x158
	private readonly UiContainersView _uiContainersView; //Field offset: 0x160
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x168
	private readonly CharacterAnimatorControllersPools _animatorControllersPools; //Field offset: 0x170

	public BattleEntitiesUpdater(int playerEntityId, Dictionary<Int32, IUpdater> entitiesModelsUpdaters, Dictionary<Int32, IUpdater> entitiesViewsUpdaters, Dictionary<Int32, IStoppedUpdater> entitiesViewsStoppedUpdaters, IBattleEntitiesModel battleEntitiesModel, IUpdatedEntitiesModel updatedEntitiesModel, IDataModels dataModels, IDataTickModel dataTickModel, UpdaterPool updaterPool, TimeModel time, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, GameObject mainEventObject, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, IBattleUiView battleUi, InputActions inputActions, ITopBattleUIView topBattleUIView, AimPointerView aimPointerView, DepthOfField depthOfField, ITargetSubsystem targetSubsystem, IRoomConnection roomConnectionsBattle, LocationScreenViewModel locationScreenViewModel, CrouchStandUpModel crouchStandUpModel, AimSightsUiView aimSightsUiView, Dictionary<Int32, VehicleEntityView> vehicleCollidersViews, Dictionary<Int32, BattleCharacterEntityView> characterEntityViews, LocationDescriptionEntitiesUpdaters locationDescriptionEntitiesUpdaters, Dictionary<Int32, IClientUpdater> plotColliderUpdaters, PredictionSimulationModel predictionSimulationModel, UnityCastTargetSubsystemChecker checker, Vignette vignette, UiContainersView uiContainersView, InteractRaycastModel interactRaycastModel, IRegisterDisposable battleRegisterDisposable) { }

	private void CreateBattleCharacter(BattleCharacterEntityModel battleCharacterEntityModel) { }

	private void CreateBreakableColliderSet(BreakableColliderSetEntityModel entityModel) { }

	private void CreateBuilding(BuildingEntityModel entityModel) { }

	private void CreateBuildingLootInventory(BuilderLootInventoryEntityModel entityModel) { }

	private void CreateBuyer(BuyerPrivateEntityModel entityModel) { }

	private void CreateBuyerCashLootNode(BuyerCashLootNodeEntityModel entityModel) { }

	private void CreateBuyerInventory(BuyerInventoryEntityModel entityModel) { }

	private void CreateCar(CarEntityModel entityModel) { }

	private void CreateCargo(CargoEntityModel entityModel) { }

	private void CreateCargoExchanger(CargoExchangerEntityModel exchangerEntityModel) { }

	private void CreateCargoOpenWorkbenchSlotInventory(CargoOpenWorkbenchSlotInventoryEntityModel entityModel) { }

	private void CreateCarTrunk(VehicleTrunkEntityModel entityModel) { }

	private void CreateContainer(ContainerEntityModel entityModel) { }

	private void CreateContainerInventory(ContainerInventoryEntityModel entityModel) { }

	private void CreateDoor(LocationDoorEntityModel entityModel) { }

	private void CreateFurnitureLoot(FurnitureLootEntityModel entityModel) { }

	private void CreateFurnitureLootInventory(FurnitureLootInventoryEntityModel entityModel) { }

	private void CreateGrenade(GrenadeEntityModel entityModel) { }

	private void CreateHelicopter(HelicopterEntityModel entityModel) { }

	private void CreateHoldingCell(HoldingCellEntityModel entityModel) { }

	private void CreateKinematicObjectsController(KinematicObjectsControllerEntityModel entityModel) { }

	private void CreateLocationDefenseBlock(LocationDefenseBlockEntityModel entityModel) { }

	private void CreateLocationEventCargo(LocationEventCargoSpawnPointEntityModel entityModel) { }

	private void CreateLocationLootNode(LootNodeEntityModel entityModel) { }

	private void CreateLocationRandomLootObject(RandomLootEntityModel entityModel) { }

	private void CreateLocationStaticLootObject(StaticLootEntityModel entityModel) { }

	private void CreateLoot(LootEntityModel entityModel) { }

	private void CreateLootInventory(LootInventoryEntityModel entityModel) { }

	private void CreateMetalDetector(MetalDetectorEntityModel entityModel) { }

	private void CreatePlayer(PlayerEntityModel playerEntityModel) { }

	private void CreatePlot(PlotEntityModel entityModel) { }

	private void CreatePlotBuildingDefenseBlock(PlotBuildingDefenseBlockPrivateEntityModel entityModel) { }

	private void CreatePlotContainerInventory(PlotContainerInventoryEntityModel entityModel) { }

	private void CreatePlotLoot(PlotLootEntityModel entityModel) { }

	private void CreatePlotVehicleTrunk(PlotVehicleTrunkEntityModel entityModel) { }

	private void CreatePointOfInterest(PointOfInterestEntityModel entityModel) { }

	private void CreateRoulette(RouletteEntityModel entityModel) { }

	private void CreateSettlementCash(SettlementCashEntityModel model) { }

	private void CreateStorageInventory(StorageBoxInventoryEntityModel entityModel) { }

	private void CreateUpdaters(int id) { }

	private void CreateVehicleLoot(VehicleLootEntityModel entityModel) { }

	private void CreateVehicleLootInventory(VehicleLootInventoryEntityModel entityModel) { }

	private void Dispose() { }

	private void RemoveUpdaters(int id) { }

	private void TryCreatePlayerUpdaters() { }

	public override void Update() { }

}

