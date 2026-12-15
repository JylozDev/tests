namespace Models.Models.DoorDestroy;

public class DoorDestroyModel
{
	private readonly DoorModel _model; //Field offset: 0x10
	private readonly List<PhysicsBodyId> _colliderBodies; //Field offset: 0x18
	private readonly Dictionary<DoorColliderDescription, PhysicsBodyId> _colliderToBody; //Field offset: 0x20
	private readonly Dictionary<PhysicsBodyId, Int32> _breakableColliderBodyToIndex; //Field offset: 0x28
	private readonly Dictionary<Int32, PhysicsBodyId> _breakableColliderIndexToBody; //Field offset: 0x30
	private readonly Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> _breakableColliderToBody; //Field offset: 0x38
	private readonly Dictionary<DoorBreakableColliderDescription, Int32> _breakableColliderToIndex; //Field offset: 0x40
	private readonly HashSet<PhysicsBodyId> _interactIgnoreRigidBodies; //Field offset: 0x48
	private readonly Dictionary<Int32, Vector3> _breakableColliderIndexToPosition; //Field offset: 0x50
	private readonly List<DoorBreakableColliderModel> _breakableColliders; //Field offset: 0x58

	public DoorDestroyModel(DoorModel model, List<PhysicsBodyId> colliderBodies, Dictionary<DoorColliderDescription, PhysicsBodyId> colliderToBody, Dictionary<PhysicsBodyId, Int32> breakableColliderBodyToIndex, Dictionary<Int32, PhysicsBodyId> breakableColliderIndexToBody, Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> breakableColliderToBody, Dictionary<DoorBreakableColliderDescription, Int32> breakableColliderToIndex, HashSet<PhysicsBodyId> interactIgnoreRigidBodies, Dictionary<Int32, Vector3> breakableColliderIndexToPosition, List<DoorBreakableColliderModel> breakableColliders) { }

	public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyPhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

