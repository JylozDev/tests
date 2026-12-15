namespace Models.Models.CollectionTableInitialize;

public class CollectionTableInitializeModel
{
	private readonly ICollectionTableModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public CollectionTableInitializeModel(ICollectionTableModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, CollectionTableDescription description, OrientedPoint orientedPoint, CollectionTableEntityIds entityIds, OutbuildingSlotDescription outbuildingSlot) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlot) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

}

