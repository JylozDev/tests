namespace Models.Physics.Scene;

public class PhysicsScene : IPhysicsScene
{
	[BurstCompile]
	private struct SequentialImpulsesIterativeSolveJob : IJobParallelFor
	{
		public SequentialImpulsesIterativeSolverData SolverData; //Field offset: 0x0
		[ReadOnly]
		public int SolverIterationsCount; //Field offset: 0x300
		[ReadOnly]
		public float Dt; //Field offset: 0x304

		public override void Execute(int index) { }

	}

	private static readonly PhysicsManifoldInputData _manifoldInput; //Field offset: 0x0
	private static readonly PhysicsManifoldOutputData _manifoldOutput; //Field offset: 0x8
	private static readonly PhysicsListData<NarrowPhaseContactCache> _contactCachesPrevMock; //Field offset: 0x10
	private static readonly PhysicsListData<NarrowPhaseContactCache> _contactCachesMock; //Field offset: 0x18
	private static SequentialImpulsesIterativeSolveJob _solverJob; //Field offset: 0x20
	private static bool _solverDataInitialized; //Field offset: 0x328
	private readonly PhysicsSceneSettingsDescription _settings; //Field offset: 0x10
	private readonly IBVHTree _bvhTree; //Field offset: 0x18
	private readonly IPhysicsRegularGrid _regularGrid; //Field offset: 0x20
	private readonly IBroadPhaseContacts _broadPhaseContacts; //Field offset: 0x28
	private readonly IPhysicsInertiaTensorCalculator _inertiaTensorCalculator; //Field offset: 0x30
	private readonly BroadPhaseContactInfo _broadPhaseContactInfo; //Field offset: 0x38
	private readonly ManifoldSettings _manifoldSettings; //Field offset: 0x40
	private readonly float _dt; //Field offset: 0x4C
	private readonly float _allowedPenetration; //Field offset: 0x50
	private readonly List<Int32> _queryResult; //Field offset: 0x58
	private readonly List<Int32> _broadPhaseContactsForRemove; //Field offset: 0x60
	private PhysicsBodyId[] _islandBodiesQueue; //Field offset: 0x68

	private static PhysicsScene() { }

	public PhysicsScene(PhysicsSceneContext context) { }

	private void AddBodiesContactEvent(PhysicsData data, ref BroadPhaseContactData contact) { }

	private void AddBroadPhaseRuntimeBodiesContact(PhysicsData data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int contactFlags) { }

	private void AddBroadPhaseRuntimeVsBakedBodiesContact(PhysicsData data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int contactFlags) { }

	private void AddConstraints(PhysicsData data, ref SequentialImpulsesIterativeSolverData solverData, in Span<PhysicsBodyId>& bodies, PhysicsLinkedListData<ConstraintPointersData> constraintPointersData, PhysicsConstraintsData constraintsData) { }

	private static void AddRuntimeBodiesContactToSolver(ref SequentialImpulsesIterativeSolverData solverData, ref RigidBodyData contactBody1, ref RigidBodyData contactBody2, ref ManifoldPoint manifoldPoint, float restitution, float friction, float errorCorrection) { }

	private static void AddRuntimeVsBakedBodiesContactToSolver(ref SequentialImpulsesIterativeSolverData solverData, ref RigidBodyData contactBody1, ref ManifoldPoint manifoldPoint, float restitution, float friction, float errorCorrection) { }

	private void AddToAwakeGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void AddToChangedGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void AddToConstraintPointersGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void AddToIslandSourcesGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void AddToTerrainGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	public void ApplyCentralLocalForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force) { }

	public void ApplyCentralLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	private void ApplyCentralWorldForce(ref RigidBodyData body, in Vector3 force) { }

	public void ApplyCentralWorldForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force) { }

	private void ApplyCentralWorldForceWithAccelerationMode(ref RigidBodyData body, in Vector3 acceleration) { }

	public void ApplyCentralWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public void ApplyLocalForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force, in Vector3 localOffset) { }

	public void ApplyLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration, in Vector3 localOffset) { }

	public void ApplyLocalTorque(PhysicsData data, PhysicsBodyId bodyId, in Vector3 torque) { }

	public void ApplyLocalTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public void ApplyWorldForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force, in Vector3 worldOffset) { }

	public void ApplyWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration, in Vector3 worldOffset) { }

	private void ApplyWorldTorque(ref RigidBodyData body, in Vector3 torque) { }

	public void ApplyWorldTorque(PhysicsData data, PhysicsBodyId bodyId, in Vector3 torque) { }

	private void ApplyWorldTorqueWithAccelerationMode(ref RigidBodyData body, in Vector3 acceleration) { }

	public void ApplyWorldTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	public override void Awake(PhysicsData data, PhysicsBodyId bodyId) { }

	private void AwakeBody(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body) { }

	private void AwakeBodyUnsafe(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body) { }

	public override void AwakeRuntimeBodyAllNotStaticContacts(PhysicsData data, PhysicsBodyId bodyId) { }

	private void BroadPhaseFindNewContacts(PhysicsData data, IBroadPhaseCallback broadPhaseCallback) { }

	private void BroadPhaseRemoveOldContacts(PhysicsData data, IBroadPhaseCallback broadPhaseCallback) { }

	private void BroadPhaseStep(PhysicsData data, IBroadPhaseCallback broadPhaseCallback) { }

	public int CalculateRuntimeShapesContact(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, in Vector3 shapePosition2, in Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	public int CalculateRuntimeVsBakedShapesContact(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	public override void CalculateWorldInvInertiaTensorMatrix(PhysicsData data, PhysicsBodyId bodyId, Span<Single> worldInvInertiaTensorMatrix) { }

	private void ClearChangedBodies(PhysicsData data) { }

	public override void ClearContactEvents(PhysicsData data) { }

	private void CollectIslandsStep(PhysicsData data) { }

	public override void CreateBakedStaticTreeInternalNodeUnsafe(PhysicsData data, int treeId, int parent, int child1, int child2) { }

	public override void CreateBakedStaticTreeLeafNodeUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId, int treeId, int parent) { }

	public override PhysicsBodyId CreateBakedStaticUnsafe(PhysicsData data, int userType, StaticShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass) { }

	public PhysicsBodyId CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, in Vector3 localInvICol0, in Vector3 localInvICol1, in Vector3 localInvICol2) { }

	private PhysicsBodyId CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateKinematic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreatePlayer(PhysicsData data, in Vector3 position, int shapeId, float invMass) { }

	public PhysicsBodyId CreateStatic(PhysicsData data, int userType, in Vector3 position, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateStatic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public override void ForceSleep(PhysicsData data, PhysicsBodyId bodyId) { }

	private void ForceSleepBody(PhysicsData data, ref RigidBodyData body) { }

	public override void Free(PhysicsData data, PhysicsBodyId bodyId) { }

	public override void FreeBakedStaticUnsafe(PhysicsData data, PhysicsBodyId bodyId) { }

	private float GetErrorCorrectionForRuntimeBodies(ref RigidBodyData contactBody1, ref RigidBodyData contactBody2) { }

	private float GetErrorCorrectionForRuntimeVsBakedBodies(ref RigidBodyData contactBody1, ref StaticBodyData contactBody2) { }

	public Vector3 GetLinearVelocityAtPointByWorldOffset(PhysicsData data, PhysicsBodyId bodyId, in Vector3 worldOffset) { }

	public override int GetSleepCounter(PhysicsData data, PhysicsBodyId bodyId) { }

	public override void InitializeBakedStaticTreeUnsafe(PhysicsData data, int nodesCount) { }

	private void IntegratePositionsStep(PhysicsData data) { }

	public override bool IsEnabled(PhysicsData data, PhysicsBodyId bodyId) { }

	public override bool IsHaveChangedBodiesForNextTick(PhysicsData data) { }

	private bool IsRuntimeBodiesOverlapsAABB(PhysicsData data, PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2) { }

	private bool IsRuntimeBodyVsBakedBodyOverlapsAABB(PhysicsData data, PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref StaticBodyData body2) { }

	public override bool IsSleeping(PhysicsData data, PhysicsBodyId bodyId) { }

	private bool IsSleepingBody(ref RigidBodyData body) { }

	public bool IsSphereIntersectBakedBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	public bool IsSphereIntersectRuntimeBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	public override void MarkChanged(PhysicsData data, PhysicsBodyId bodyId) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyCentralLocalForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyCentralLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyCentralWorldForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyCentralWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyLocalForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force, in Vector3 localOffset) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyLocalForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration, in Vector3 localOffset) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyLocalTorque(PhysicsData data, PhysicsBodyId bodyId, in Vector3 torque) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyLocalTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyWorldForce(PhysicsData data, PhysicsBodyId bodyId, in Vector3 force, in Vector3 worldOffset) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyWorldForceWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration, in Vector3 worldOffset) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyWorldTorque(PhysicsData data, PhysicsBodyId bodyId, in Vector3 torque) { }

	private override void Models.Physics.Scene.IPhysicsScene.ApplyWorldTorqueWithAccelerationMode(PhysicsData data, PhysicsBodyId bodyId, in Vector3 acceleration) { }

	private override int Models.Physics.Scene.IPhysicsScene.CalculateRuntimeShapesContact(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, in Vector3 shapePosition2, in Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	private override int Models.Physics.Scene.IPhysicsScene.CalculateRuntimeVsBakedShapesContact(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	private override PhysicsBodyId Models.Physics.Scene.IPhysicsScene.CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass) { }

	private override PhysicsBodyId Models.Physics.Scene.IPhysicsScene.CreateDynamic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, in Vector3 localInvICol0, in Vector3 localInvICol1, in Vector3 localInvICol2) { }

	private override PhysicsBodyId Models.Physics.Scene.IPhysicsScene.CreateKinematic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	private override PhysicsBodyId Models.Physics.Scene.IPhysicsScene.CreatePlayer(PhysicsData data, in Vector3 position, int shapeId, float invMass) { }

	private override PhysicsBodyId Models.Physics.Scene.IPhysicsScene.CreateStatic(PhysicsData data, int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	private override PhysicsBodyId Models.Physics.Scene.IPhysicsScene.CreateStatic(PhysicsData data, int userType, in Vector3 position, ShapeType shapeType, int shapeId) { }

	private override Vector3 Models.Physics.Scene.IPhysicsScene.GetLinearVelocityAtPointByWorldOffset(PhysicsData data, PhysicsBodyId bodyId, in Vector3 worldOffset) { }

	private override bool Models.Physics.Scene.IPhysicsScene.IsSphereIntersectBakedBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	private override bool Models.Physics.Scene.IPhysicsScene.IsSphereIntersectRuntimeBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	private override void Models.Physics.Scene.IPhysicsScene.SetAngularVelocity(PhysicsData data, PhysicsBodyId bodyId, in Vector3 angularVelocity) { }

	private override void Models.Physics.Scene.IPhysicsScene.SetLinearVelocity(PhysicsData data, PhysicsBodyId bodyId, in Vector3 linearVelocity) { }

	private override void Models.Physics.Scene.IPhysicsScene.Warp(PhysicsData data, PhysicsBodyId bodyId, in Vector3 position, in Quaternion orientation) { }

	private void NarrowPhaseGetContactFromPrevData(ref BroadPhaseContactData broadPhaseContact, int newContactPointsStartPointer, PhysicsListData<ManifoldPoint> narrowPhaseContactPointsManifoldsPrev, PhysicsListData<NarrowPhaseContactPointInfo> narrowPhaseContactPointsInfoPrev, PhysicsListData<ManifoldPoint> narrowPhaseContactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> narrowPhaseContactPointsInfo, int newContactCachesStartPointer, PhysicsListData<NarrowPhaseContactCache> narrowPhaseContactCachesPrev, PhysicsListData<NarrowPhaseContactCache> narrowPhaseContactCaches) { }

	private void NarrowPhaseStep(PhysicsData data, INarrowPhaseCallback narrowPhaseCallback) { }

	private void PrepareStep(PhysicsData data) { }

	private void RecalculateAABBInSpatialStructForBody(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body) { }

	private void RemoveBroadPhaseContact(PhysicsData data, int contactId) { }

	private void RemoveFromAwakeGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void RemoveFromAwakeGroupUnsafe(PhysicsData data, ref RigidBodyData body) { }

	private void RemoveFromChangedGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void RemoveFromChangedGroupUnsafe(PhysicsData data, ref RigidBodyData body) { }

	private void RemoveFromConstraintPointersGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void RemoveFromIslandSourcesGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	private void RemoveFromTerrainGroup(PhysicsData data, PhysicsBodyId bodyId) { }

	public void SetAngularVelocity(PhysicsData data, PhysicsBodyId bodyId, in Vector3 angularVelocity) { }

	public override void SetChangedBodiesForNextTick(PhysicsData data, ReadOnlySpan<PhysicsBodyId> changedBodies) { }

	public override void SetEnabled(PhysicsData data, PhysicsBodyId bodyId, bool value) { }

	public void SetLinearVelocity(PhysicsData data, PhysicsBodyId bodyId, in Vector3 linearVelocity) { }

	private void SetMassAndInertia(PhysicsData data, PhysicsBodyId bodyId, float invMass, in Vector3 localInvICol0, in Vector3 localInvICol1, in Vector3 localInvICol2) { }

	public override void SetSleepCounter(PhysicsData data, PhysicsBodyId bodyId, int value) { }

	private void SleepBodyUnsafe(PhysicsData data, ref RigidBodyData body) { }

	private void SleepStep(PhysicsData data) { }

	private void SolveIslandsStep(PhysicsData data) { }

	private void SolveStep(PhysicsData data) { }

	public override void TickContactsSolve(PhysicsData data) { }

	public override void TickContactsUpdate(PhysicsData data, IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback) { }

	public override void TickPrepare(PhysicsData data) { }

	private void TryAwakeContact(PhysicsData data, int contactId, bool isContactRemoved) { }

	private void TryRecalculateWorldInvInertiaTensorForBody(ref RigidBodyData body) { }

	private void TrySleepBodyUnsafe(PhysicsData data, ref RigidBodyData body) { }

	public override void UpdateMassAndInertia(PhysicsData data, PhysicsBodyId bodyId, float invMass) { }

	public void Warp(PhysicsData data, PhysicsBodyId bodyId, in Vector3 position, in Quaternion orientation) { }

}

