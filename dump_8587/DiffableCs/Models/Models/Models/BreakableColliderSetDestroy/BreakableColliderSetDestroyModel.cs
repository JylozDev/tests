namespace Models.Models.BreakableColliderSetDestroy;

public class BreakableColliderSetDestroyModel
{
	private readonly BreakableColliderSetData _data; //Field offset: 0x10
	private readonly BreakableColliderSetModel _model; //Field offset: 0x18
	private readonly List<BreakableColliderModel> _breakableColliders; //Field offset: 0x20
	private readonly Dictionary<LocationBreakableColliderDescription, Int32> _breakableColliderToIndex; //Field offset: 0x28

	public BreakableColliderSetDestroyModel(BreakableColliderSetData data, BreakableColliderSetModel model, List<BreakableColliderModel> breakableColliders, Dictionary<LocationBreakableColliderDescription, Int32> breakableColliderToIndex) { }

	public void DestroyClient(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

	public void DestroyServer(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

}

