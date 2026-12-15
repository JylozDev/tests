namespace Models.Models.ShelvingInitialize;

public class ShelvingInitializeModel
{
	private readonly ShelvingModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public ShelvingInitializeModel(ShelvingModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, ShelvingDescription description, OrientedPoint orientedPoint, ShelvingEntityIds entityIds) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

}

