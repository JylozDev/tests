namespace Models.Utils.Extensions;

public static class ColliderExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public CollidersDescription colliders; //Field offset: 0x10
		public CollidersIdData collidersIdData; //Field offset: 0x18
		public int boxCount; //Field offset: 0x20
		public int triangleCount; //Field offset: 0x24
		public int capsuleCount; //Field offset: 0x28
		public int hullCount; //Field offset: 0x2C
		public int hullDataCount; //Field offset: 0x30
		public Vector3 parentPosition; //Field offset: 0x34
		public Quaternion parentOrientation; //Field offset: 0x40
		public PhysicsSceneModel physicsSceneModel; //Field offset: 0x50

		public <>c__DisplayClass22_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_1
	{
		public int boxesStartIndex; //Field offset: 0x10
		public int boxesEndIndex; //Field offset: 0x14
		public int trianglesStartIndex; //Field offset: 0x18
		public int trianglesEndIndex; //Field offset: 0x1C
		public int capsulesStartIndex; //Field offset: 0x20
		public int capsulesEndIndex; //Field offset: 0x24
		public int hullDataStartIndex; //Field offset: 0x28
		public int hullDataEndIndex; //Field offset: 0x2C
		public int hullsStartIndex; //Field offset: 0x30
		public int hullsEndIndex; //Field offset: 0x34
		public <>c__DisplayClass22_0 CS$<>8__locals1; //Field offset: 0x38

		public <>c__DisplayClass22_1() { }

		internal void <CreateStaticCollidersWithInitSteps>b__0() { }

	}

	private static readonly CollidersIdData _mockCollidersIdData; //Field offset: 0x0

	private static ColliderExtensions() { }

	public static void AddBodyTypeToColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData, int bodyType) { }

	private static void AddBoxShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in BoxColliderDescription box, Span<Single> parentTransform, in Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId) { }

	private static void AddCapsuleShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in CapsuleColliderDescription capsule, Span<Single> parentTransform, in Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId) { }

	private static void AddHullShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in HullColliderDescription hull, int hullDataId, Span<Single> parentTransform, in Quaternion parentOrientation, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId) { }

	private static void AddTriangleShape(PhysicsSceneModel physicsSceneModel, PhysicsRuntimeLayerType layerType, in TriangleColliderDescription triangle, Span<Single> parentTransform, out Vector3 worldPosition, out Quaternion worldOrientation, out ShapeType shapeType, out int shapeId) { }

	private static void AwakeBodies(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData) { }

	private static void ClearCollidersDataIds(CollidersIdData collidersIdData) { }

	public static void CreateAwakeKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData) { }

	public static void CreateAwakeStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation) { }

	public static void CreateAwakeStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData) { }

	public static PhysicsBodyId CreateBoxKinematicCollider(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static void CreateBoxStaticCollider(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, in Vector3 parentPosition, in Quaternion parentOrientation, List<PhysicsBodyId> bodyIds) { }

	public static PhysicsBodyId CreateBoxStaticCollider(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static void CreateBoxStaticColliders(PhysicsSceneModel physicsSceneModel, ReadOnlySpan<BoxColliderDescription> boxes, in Vector3 parentPosition, in Quaternion parentOrientation, List<PhysicsBodyId> bodyIds) { }

	public static PhysicsBodyId CreateCapsuleKinematicCollider(PhysicsSceneModel physicsSceneModel, in CapsuleColliderDescription capsule, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static PhysicsBodyId CreateCapsuleStaticCollider(PhysicsSceneModel physicsSceneModel, in CapsuleColliderDescription capsule, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static PhysicsBodyId CreateHullKinematicCollider(PhysicsSceneModel physicsSceneModel, in HullColliderDescription hull, int hullDataId, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static PhysicsBodyId CreateHullStaticCollider(PhysicsSceneModel physicsSceneModel, in HullColliderDescription hull, int hullDataId, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static void CreateKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData) { }

	public static void CreateStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation) { }

	public static void CreateStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, in Vector3 parentPosition, in Quaternion parentOrientation, CollidersIdData collidersIdData) { }

	public static void CreateStaticCollidersWithInitSteps(InitStepsModel initStepsModel, int groupSize, int groupScore, PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, Vector3 parentPosition, Quaternion parentOrientation, CollidersIdData collidersIdData) { }

	public static PhysicsBodyId CreateTriangleKinematicCollider(PhysicsSceneModel physicsSceneModel, in TriangleColliderDescription triangle, Span<Single> parentTransform) { }

	public static PhysicsBodyId CreateTriangleStaticCollider(PhysicsSceneModel physicsSceneModel, in TriangleColliderDescription triangle, Span<Single> parentTransform) { }

	public static void DestroyColliders(PhysicsSceneModel physicsSceneModel, List<PhysicsBodyId> bodyIds) { }

	private static void DestroyColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData, PhysicsRuntimeLayerType layerType) { }

	public static void DestroyKinematicColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData) { }

	public static void DestroyStaticColliders(PhysicsSceneModel physicsSceneModel, CollidersIdData collidersIdData) { }

	public static void DisposeCollidersDescription(CollidersDescription colliders) { }

	private static void UpdateIdDataArrayCapacity(ref T[] array, int requiredSize) { }

	private static void UpdateIdDataCapacity(CollidersDescription colliders, CollidersIdData collidersIdData) { }

	private static void WarpBox(PhysicsSceneModel physicsSceneModel, in BoxColliderDescription box, PhysicsBodyId bodyId, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	private static void WarpCapsule(PhysicsSceneModel physicsSceneModel, in CapsuleColliderDescription capsule, PhysicsBodyId bodyId, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	public static void WarpColliders(PhysicsSceneModel physicsSceneModel, CollidersDescription colliders, CollidersIdData collidersIdData, in Vector3 parentPosition, in Quaternion parentOrientation) { }

	private static void WarpHull(PhysicsSceneModel physicsSceneModel, in HullColliderDescription hull, PhysicsBodyId bodyId, Span<Single> parentTransform, in Quaternion parentOrientation) { }

	private static void WarpTriangle(PhysicsSceneModel physicsSceneModel, in TriangleColliderDescription triangle, PhysicsBodyId bodyId, Span<Single> parentTransform) { }

}

