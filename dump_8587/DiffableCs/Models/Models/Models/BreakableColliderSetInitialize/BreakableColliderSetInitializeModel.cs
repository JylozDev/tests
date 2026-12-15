namespace Models.Models.BreakableColliderSetInitialize;

public class BreakableColliderSetInitializeModel
{
	private readonly BreakableColliderSetData _data; //Field offset: 0x10
	private readonly BreakableColliderSetModel _model; //Field offset: 0x18
	private readonly List<BreakableColliderModel> _breakableColliders; //Field offset: 0x20
	private readonly Dictionary<LocationBreakableColliderDescription, Int32> _breakableColliderToIndex; //Field offset: 0x28

	public BreakableColliderSetInitializeModel(BreakableColliderSetData data, BreakableColliderSetModel model, List<BreakableColliderModel> breakableColliders, Dictionary<LocationBreakableColliderDescription, Int32> breakableColliderToIndex) { }

	public void InitializeClient(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

	private PhysicsBodyId InitializeCollider(PhysicsSceneModel physicsSceneModel, LocationBreakableColliderDescription locationBreakableCollider) { }

	public void InitializeServer(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

}

