namespace Models.Models.StorageBoxInitialize;

public class StorageBoxInitializeModel
{
	private readonly StorageBoxModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public StorageBoxInitializeModel(StorageBoxModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, StorageDescription description, OrientedPoint orientedPoint, StorageEntityIds entityIds) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

