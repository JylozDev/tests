namespace Game.Battle.EntityModel;

public class LocationDescriptionEntitiesUpdaters
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x28
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x30
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x38
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x40
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x48
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x50
	private readonly WindowModels _windowModels; //Field offset: 0x58
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x60
	private readonly InputActions _inputActions; //Field offset: 0x68
	private readonly INow _now; //Field offset: 0x70
	private readonly UpdaterPool _updaterPool; //Field offset: 0x78
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modelUpdater", "viewUpdater"})]
	private readonly Dictionary<Int32, ValueTuple`2<IUpdater, IStoppedUpdater>> _updaters; //Field offset: 0x80

	public LocationDescriptionEntitiesUpdaters(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, PhysicsSceneModel physicsSceneModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, CrouchStandUpModel crouchStandUpModel, GlobalScreenContent globalScreenContent, WindowModels windowModels, IRoomConnection battleRoomConnection, InputActions inputActions, INow now, UpdaterPool updaterPool) { }

	private void CreateBreakableColliderSet(int entityId) { }

	private void CreateBuilding(int entityId) { }

	private void CreateContainer(int entityId) { }

	private void CreateDoor(int entityId) { }

	private void CreateHoldingCell(int entityId) { }

	private void CreateKinematicObjectsController(int entityId) { }

	private void CreateLocationLootNode(int entityId) { }

	private void CreateLocationRandomLootObject(int entityId) { }

	private void CreateLocationReplicationGroupUpdaters(LocationReplicationGroupData data) { }

	private void CreateLocationStaticLootObject(int entityId) { }

	private void CreatePointOfInterest(int entityId) { }

	public bool TryGetUpdaters(int entityId, out ValueTuple<IUpdater, IStoppedUpdater>& updaters) { }

}

