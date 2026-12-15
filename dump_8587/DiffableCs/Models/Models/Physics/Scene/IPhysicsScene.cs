namespace Models.Physics.Scene;

public interface IPhysicsScene
{

	public void ApplyCentralLocalForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force) { }

	public void ApplyCentralLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public void ApplyCentralWorldForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force) { }

	public void ApplyCentralWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public void ApplyLocalForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force, in Vector3 localOffset) { }

	public void ApplyLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration, in Vector3 localOffset) { }

	public void ApplyLocalTorque(PhysicsData data, PhysicsBodyId bodyId, in Vector3 torque) { }

	public void ApplyLocalTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public void ApplyWorldForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force, in Vector3 worldOffset) { }

	public void ApplyWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration, in Vector3 worldOffset) { }

	public void ApplyWorldTorque(PhysicsData data, PhysicsBodyId bodyId, in Vector3 torque) { }

	public void ApplyWorldTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public void Awake(PhysicsData data, PhysicsBodyId bodyId) { }

	public void AwakeRuntimeBodyAllNotStaticContacts(PhysicsData data, PhysicsBodyId bodyId) { }

	public int CalculateRuntimeShapesContact(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, in Vector3 shapePosition2, in Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	public int CalculateRuntimeVsBakedShapesContact(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	public void CalculateWorldInvInertiaTensorMatrix(PhysicsData data, PhysicsBodyId bodyId, Span<Single> worldInvInertiaTensorMatrix) { }

	public void ClearContactEvents(PhysicsData data) { }

	public void CreateBakedStaticTreeInternalNodeUnsafe(PhysicsData data, int treeId, int parent, int child1, int child2) { }

	public void CreateBakedStaticTreeLeafNodeUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId, int treeId, int parent) { }

	public PhysicsBodyId CreateBakedStaticUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, in Vector3 localInvICol0, in Vector3 localInvICol1, in Vector3 localInvICol2) { }

	public PhysicsBodyId CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass) { }

	public PhysicsBodyId CreateKinematic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreatePlayer(PhysicsData data, in Vector3 position, int shapeId, float invMass) { }

	public PhysicsBodyId CreateStatic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateStatic(PhysicsData data, int userType, in Vector3 position, ShapeType shapeType, int shapeId) { }

	public void ForceSleep(PhysicsData data, PhysicsBodyId bodyId) { }

	public void Free(PhysicsData data, PhysicsBodyId bodyId) { }

	public void FreeBakedStaticUnsafe(PhysicsData data, PhysicsBodyId bodyId) { }

	public Vector3 GetLinearVelocityAtPointByWorldOffset(PhysicsData data, PhysicsBodyId bodyId, in Vector3 worldOffset) { }

	public int GetSleepCounter(PhysicsData data, PhysicsBodyId bodyId) { }

	public void InitializeBakedStaticTreeUnsafe(PhysicsData data, int nodesCount) { }

	public bool IsEnabled(PhysicsData data, PhysicsBodyId bodyId) { }

	public bool IsHaveChangedBodiesForNextTick(PhysicsData data) { }

	public bool IsSleeping(PhysicsData data, PhysicsBodyId bodyId) { }

	public bool IsSphereIntersectBakedBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	public bool IsSphereIntersectRuntimeBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	public void MarkChanged(PhysicsData data, PhysicsBodyId bodyId) { }

	public void SetAngularVelocity(PhysicsData data, PhysicsBodyId bodyId, in Vector3 angularVelocity) { }

	public void SetChangedBodiesForNextTick(PhysicsData data, ReadOnlySpan<PhysicsBodyId> changedBodies) { }

	public void SetEnabled(PhysicsData data, PhysicsBodyId bodyId, bool value) { }

	public void SetLinearVelocity(PhysicsData data, PhysicsBodyId bodyId, in Vector3 linearVelocity) { }

	public void SetSleepCounter(PhysicsData data, PhysicsBodyId bodyId, int value) { }

	public void TickContactsSolve(PhysicsData data) { }

	public void TickContactsUpdate(PhysicsData data, IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback) { }

	public void TickPrepare(PhysicsData data) { }

	public void UpdateMassAndInertia(PhysicsData data, PhysicsBodyId bodyId, float invMass) { }

	public void Warp(PhysicsData data, PhysicsBodyId bodyId, in Vector3 position, in Quaternion orientation) { }

}

