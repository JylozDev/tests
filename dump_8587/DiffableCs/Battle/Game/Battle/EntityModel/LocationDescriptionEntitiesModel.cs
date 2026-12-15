namespace Game.Battle.EntityModel;

public class LocationDescriptionEntitiesModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public int entityId; //Field offset: 0x10
		public Func<LocationContainerDescription, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <CreateContainer>b__0(LocationBuildingDescription x) { }

		internal bool <CreateContainer>b__1(LocationContainerDescription y) { }

	}

	private readonly LocationDescription _locationDescription; //Field offset: 0x10
	private readonly SectorDescription _sectorDescription; //Field offset: 0x18
	private readonly BattleModeDescription _battleMode; //Field offset: 0x20
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x28
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x30
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x38
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x40
	private readonly Dictionary<Int32, IEntityModel> _models; //Field offset: 0x48

	public LocationDescriptionEntitiesModel(ILocationDescriptionEntitiesDataModel dataModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, RegionUserSettlementModel settlementModel) { }

	private void CreateBreakableColliderSet(int entityId, BreakableColliderSetData data) { }

	private void CreateBuilding(int entityId, BuildingData data) { }

	private void CreateContainer(int entityId, ContainerData data) { }

	private void CreateDoor(int entityId, LocationDoorData data) { }

	private void CreateHoldingCell(int entityId, HoldingCellData data) { }

	private void CreateLocationKinematicObjectsController(int entityId, KinematicObjectsControllerData data) { }

	private void CreateLocationLootNode(int entityId, LootNodeData data) { }

	private void CreateLocationRandomLootObject(int entityId, RandomLootObjectData data) { }

	private void CreateLocationReplicationGroup(LocationReplicationGroupData data) { }

	private void CreateLocationStaticLootObject(int entityId, IPrimitiveData<Boolean> data) { }

	private void CreatePointOfInterest(int entityId, PointOfInterestData data) { }

	public bool TryGet(int entityId, out IEntityModel model) { }

}

