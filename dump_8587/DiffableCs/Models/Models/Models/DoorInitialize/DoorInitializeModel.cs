namespace Models.Models.DoorInitialize;

public class DoorInitializeModel
{
	private readonly DoorModel _model; //Field offset: 0x10
	private readonly ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> _breakableCollidersBrokenData; //Field offset: 0x18
	private readonly List<PhysicsBodyId> _colliderBodies; //Field offset: 0x20
	private readonly Dictionary<DoorColliderDescription, PhysicsBodyId> _colliderToBody; //Field offset: 0x28
	private readonly Dictionary<PhysicsBodyId, Int32> _breakableColliderBodyToIndex; //Field offset: 0x30
	private readonly Dictionary<Int32, PhysicsBodyId> _breakableColliderIndexToBody; //Field offset: 0x38
	private readonly Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> _breakableColliderToBody; //Field offset: 0x40
	private readonly Dictionary<DoorBreakableColliderDescription, Int32> _breakableColliderToIndex; //Field offset: 0x48
	private readonly HashSet<PhysicsBodyId> _interactIgnoreRigidBodies; //Field offset: 0x50
	private readonly Dictionary<Int32, Vector3> _breakableColliderIndexToPosition; //Field offset: 0x58
	private readonly List<DoorBreakableColliderModel> _breakableColliders; //Field offset: 0x60

	public DoorInitializeModel(DoorModel model, ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> breakableCollidersBrokenData, List<PhysicsBodyId> colliderBodies, Dictionary<DoorColliderDescription, PhysicsBodyId> colliderToBody, Dictionary<PhysicsBodyId, Int32> breakableColliderBodyToIndex, Dictionary<Int32, PhysicsBodyId> breakableColliderIndexToBody, Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> breakableColliderToBody, Dictionary<DoorBreakableColliderDescription, Int32> breakableColliderToIndex, HashSet<PhysicsBodyId> interactIgnoreRigidBodies, Dictionary<Int32, Vector3> breakableColliderIndexToPosition, List<DoorBreakableColliderModel> breakableColliders) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DoorStateDescription state, LocationDoorBaseDescription description) { }

	private PhysicsBodyId InitializeCollider(PhysicsSceneModel physicsSceneModel, int userType, in Vector3 worldPosition, in Quaternion worldOrientation, float width, float height, float length, byte surfaceType, int hitType, Vector3 localPosition, in Quaternion localRotation, out Vector3 colliderPosition) { }

	private PhysicsBodyId InitializeDoorBreakableCollider(PhysicsSceneModel physicsSceneModel, DoorBreakableColliderDescription collider, in Vector3 worldPosition, in Quaternion worldOrientation, out Vector3 colliderPosition) { }

	private PhysicsBodyId InitializeDoorCollider(PhysicsSceneModel physicsSceneModel, DoorColliderDescription collider, in Vector3 worldPosition, in Quaternion worldOrientation) { }

	private void InitializeModels() { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

