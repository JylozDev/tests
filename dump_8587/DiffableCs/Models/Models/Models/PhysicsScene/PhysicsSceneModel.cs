namespace Models.Models.PhysicsScene;

public class PhysicsSceneModel
{
	private PhysicsData _data; //Field offset: 0x10
	private PhysicsSceneSettingsDescription _settings; //Field offset: 0x18
	private IPhysicsScene _scene; //Field offset: 0x20
	private IPhysicsRaycaster _raycaster; //Field offset: 0x28
	private IPhysicsOverlaps _overlaps; //Field offset: 0x30
	private PhysicsStaticShapesData _bakedStaticShapesData; //Field offset: 0x38
	private PhysicsShapesData _runtimeStaticShapesData; //Field offset: 0x40
	private PhysicsShapesData _runtimeDynamicShapesData; //Field offset: 0x48
	private int _physicsTicksCountPerGameTick; //Field offset: 0x50

	public PhysicsData Data
	{
		 get { } //Length: 5
	}

	public PhysicsSceneSettingsDescription Settings
	{
		 get { } //Length: 5
	}

	public PhysicsSceneModel() { }

	public int AddBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddCapsuleShape(PhysicsRuntimeLayerType layerType, float length, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddCapsuleShape(PhysicsRuntimeLayerType layerType, float length, float radius, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddCompoundShape(PhysicsRuntimeLayerType layerType, CompoundShape compoundShape) { }

	public int AddDistanceNormalConstraint(PhysicsBodyId bodyId, in Vector3 positionOffset, in Vector3 planePoint, in Vector3 planeNormal, float distance, float errorCorrection) { }

	public int AddHullData(PhysicsRuntimeLayerType layerType, in HullShapeData hullData) { }

	public int AddHullShape(PhysicsRuntimeLayerType layerType, int hullDataId, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddHullShape(PhysicsRuntimeLayerType layerType, int hullDataId, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddLinearVelocityLimitationConstraint(PhysicsBodyId bodyId, in Vector3 normal) { }

	public int AddPlayerShape(PhysicsRuntimeLayerType layerType, float length, float radius, in Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddPlayerShape(PhysicsRuntimeLayerType layerType, float length, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddRoundedBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddRoundedBoxShape(PhysicsRuntimeLayerType layerType, float width, float height, float length, float radius, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddSphereShape(PhysicsRuntimeLayerType layerType, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddSphereShape(PhysicsRuntimeLayerType layerType, float radius, in Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddStaticBoxShape(float width, float height, float length, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddStaticCapsuleShape(float length, float radius, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddStaticContactConstraint(PhysicsBodyId bodyId, in Vector3 worldOffsetA, in Vector3 worldNormalOnB, float error, float errorCorrection, float restitution) { }

	public int AddStaticHullData(in HullShapeData hullData) { }

	public int AddStaticHullShape(int hullDataId, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddStaticTriangleShape(in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction) { }

	public int AddTerrainShape(PhysicsRuntimeLayerType layerType, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float thickness, float restitution, float friction, Single[] heightData, Single[] spatialTreeData, Byte[] surfaceTypeData, Byte[] runtimeSurfaceTypeData, Single[] edgeAnglesData) { }

	public int AddTriangleShape(PhysicsRuntimeLayerType layerType, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction) { }

	public void ApplyCentralLocalForce(PhysicsBodyId bodyId, in Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType) { }

	public void ApplyCentralWorldForce(PhysicsBodyId bodyId, in Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType) { }

	public void ApplyLocalForce(PhysicsBodyId bodyId, in Vector3 force, in Vector3 localOffset, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType) { }

	public void ApplyLocalTorque(PhysicsBodyId bodyId, in Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType) { }

	public void ApplyWorldForce(PhysicsBodyId bodyId, in Vector3 force, in Vector3 worldOffset, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType) { }

	public void ApplyWorldTorque(PhysicsBodyId bodyId, in Vector3 value, PhysicsForceType forceType, PhysicsForceDurationType forceDurationType) { }

	public void Awake(PhysicsBodyId bodyId) { }

	public void AwakeRuntimeBodyAllNotStaticContacts(PhysicsBodyId bodyId) { }

	public int CalculateRuntimeShapesContact(PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, in Vector3 shapePosition2, in Quaternion shapeOrientation2, ShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	public int CalculateRuntimeVsBakedShapesContact(PhysicsBodyId bodyId1, in Vector3 shapePosition1, in Quaternion shapeOrientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, in ManifoldSettings manifoldSettings, in Span<ManifoldPoint>& manifolds) { }

	public void CalculateWorldInvInertiaTensorMatrix(PhysicsBodyId bodyId, Span<Single> worldInvInertiaTensorMatrix) { }

	public void ChangeBoxShape(ref BoxShapeData boxShape, float width, float height, float length) { }

	public void ChangeCapsuleShape(ref CapsuleShapeData capsuleShape, float length, float radius) { }

	public void ChangePlayerShape(ref PlayerShapeData playerShape, float length, float radius) { }

	public void ChangeRoundedBoxShape(ref RoundedBoxShapeData roundedBoxShape, float width, float height, float length, float radius) { }

	public void ChangeSphereShape(ref SphereShapeData sphereShape, float radius) { }

	public void ChangeTriangleShape(ref TriangleShapeData triangleShape, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC) { }

	public void ClearContactEvents() { }

	public bool ContainsBody(PhysicsBodyId bodyId) { }

	public void CreateBakedStaticTreeInternalNodeUnsafe(int treeId, int parent, int child1, int child2) { }

	public void CreateBakedStaticTreeLeafNodeUnsafe(int userType, StaticShapeType shapeType, int shapeId, int treeId, int parent) { }

	public PhysicsBodyId CreateBakedStaticUnsafe(int userType, StaticShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateDynamic(int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass) { }

	public PhysicsBodyId CreateDynamic(int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, float invMass, in Vector3 localInvICol0, in Vector3 localInvICol1, in Vector3 localInvICol2) { }

	public PhysicsBodyId CreateKinematic(int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreatePlayer(in Vector3 position, int shapeId, float invMass) { }

	public PhysicsBodyId CreateStatic(int userType, in Vector3 position, ShapeType shapeType, int shapeId) { }

	public PhysicsBodyId CreateStatic(int userType, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId) { }

	public int FindContactIdForBodies(PhysicsBodyId bodyId1, PhysicsBodyId bodyId2) { }

	public void ForceSleep(PhysicsBodyId bodyId) { }

	public void Free(PhysicsBodyId bodyId) { }

	public void FreeBakedStaticUnsafe(PhysicsBodyId bodyId) { }

	public void FreeScene() { }

	public PhysicsData get_Data() { }

	public PhysicsSceneSettingsDescription get_Settings() { }

	public AABB GetAABB(PhysicsRuntimeLayerType layerType, ShapeType type, int id, in Vector3 position, in Quaternion orientation) { }

	public AABB GetBodyAABB(PhysicsBodyId bodyId) { }

	public Vector3 GetBodyAngularVelocity(PhysicsBodyId bodyId) { }

	public Vector3 GetBodyLinearVelocity(PhysicsBodyId bodyId) { }

	public Vector3 GetBodyLocalAngularVelocity(PhysicsBodyId bodyId) { }

	public Vector3 GetBodyLocalLinearVelocity(PhysicsBodyId bodyId) { }

	public OBB GetBodyOBB(PhysicsBodyId bodyId) { }

	public Quaternion GetBodyOrientation(PhysicsBodyId bodyId) { }

	public Vector3 GetBodyPosition(PhysicsBodyId bodyId) { }

	public void GetBodyTransformMatrix(PhysicsBodyId bodyId, in Span<Single>& transformMatrix) { }

	public int GetBodyType(PhysicsBodyId bodyId) { }

	private Vector3 GetForceValue(in Vector3 value, PhysicsForceDurationType forceDurationType) { }

	public Vector3 GetLinearVelocityAtPointByWorldOffset(PhysicsBodyId bodyId, in Vector3 worldOffset) { }

	private PhysicsShapesData GetRuntimeShapesByLayerType(PhysicsRuntimeLayerType layerType) { }

	public PhysicsShapesData GetRuntimeShapesData(PhysicsRuntimeLayerType layerType) { }

	public int GetShapeId(PhysicsBodyId bodyId) { }

	public ShapeType GetShapeType(PhysicsBodyId bodyId) { }

	public int GetSleepCounter(PhysicsBodyId bodyId) { }

	public int GetStaticShapeId(PhysicsBodyId bodyId) { }

	public StaticShapeType GetStaticShapeType(PhysicsBodyId bodyId) { }

	public void GetTouchingBodies(PhysicsBodyId bodyId, List<PhysicsBodyId> result) { }

	public float GetVolume(PhysicsRuntimeLayerType layerType, ShapeType type, int id) { }

	public void InitializeBakedStaticTreeUnsafe(int nodesCount) { }

	public void InitializeScene(PhysicsData data, PhysicsSceneContext context, PhysicsSceneSettingsDescription settings, int physicsTicksCountPerGameTick) { }

	public bool IsBodiesTouching(PhysicsBodyId bodyId1, PhysicsBodyId bodyId2) { }

	public bool IsBodyTouchAny(PhysicsBodyId bodyId) { }

	public bool IsBodyTouchAnyWithSameDirectionNormal(PhysicsBodyId bodyId, in Vector3 direction, float dotEps) { }

	public bool IsBodyTouchBodiesSet(PhysicsBodyId bodyId, HashSet<PhysicsBodyId> bodiesSet) { }

	public bool IsEnabled(PhysicsBodyId bodyId) { }

	public bool IsHaveChangedBodiesForNextTick() { }

	public bool IsSleeping(PhysicsBodyId bodyId) { }

	public bool IsSphereIntersectBakedBody(in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	public bool IsSphereIntersectRuntimeBody(in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	public void MarkChanged(PhysicsBodyId bodyId) { }

	public void Overlaps(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void Overlaps(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void Overlaps(in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void Overlaps(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void Raycast(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBakedStatic(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBakedStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBody(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBody(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastDynamic(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeDynamic(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeStatic(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastStatic(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RemoveDistanceNormalConstraint(int id) { }

	public void RemoveHullData(PhysicsRuntimeLayerType layerType, int hullDataId) { }

	public void RemoveLinearVelocityLimitationConstraint(int id) { }

	public void RemoveShape(PhysicsRuntimeLayerType layerType, ShapeType type, int id) { }

	public void RemoveStaticContactConstraint(int id) { }

	public void SetAngularVelocity(PhysicsBodyId bodyId, in Vector3 angularVelocity) { }

	public void SetChangedBodiesForNextTick(ReadOnlySpan<PhysicsBodyId> changedBodies) { }

	public void SetEnabled(PhysicsBodyId bodyId, bool value) { }

	public void SetLinearVelocity(PhysicsBodyId bodyId, in Vector3 linearVelocity) { }

	public void SetLocalAngularVelocity(PhysicsBodyId bodyId, in Vector3 localAngularVelocity) { }

	public void SetSleepCounter(PhysicsBodyId bodyId, int value) { }

	public void TickContactsSolve() { }

	public void TickContactsUpdate(IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback) { }

	public void TickPrepare() { }

	public void UpdateMassAndInertia(PhysicsBodyId bodyId, float invMass) { }

	public void Warp(PhysicsBodyId bodyId, in Vector3 position, in Quaternion orientation) { }

}

