namespace Models.Physics.PhysicsBodies;

public static class PhysicsBody
{

	public static PhysicsLinkedListData<StaticBodyData> GetBakedBodies(PhysicsData data, PhysicsBodyId bodyId) { }

	public static StaticBodyData GetBakedBody(PhysicsData data, PhysicsBodyId bodyId) { }

	public static StaticBoxShapeData GetBakedBodyBoxShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static StaticCapsuleShapeData GetBakedBodyCapsuleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static StaticHullShapeData GetBakedBodyHullShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static StaticBodyData GetBakedBodyRef(PhysicsData data, PhysicsBodyId bodyId) { }

	public static StaticTriangleShapeData GetBakedBodyTriangleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static PhysicsLinkedListData<HullShapeData> GetBakedHullData(PhysicsData data, PhysicsBodyId bodyId) { }

	public static PhysicsStaticShapesData GetBakedShapes(PhysicsData data, PhysicsBodyId bodyId) { }

	public static BVHTreeData GetBakedTree(PhysicsData data, PhysicsBodyId bodyId) { }

	public static int GetBodyType(PhysicsData data, PhysicsBodyId bodyId) { }

	public static PhysicsRegularGridData GetRegularGrid(PhysicsData data, PhysicsBodyId bodyId) { }

	public static PhysicsLinkedListData<RigidBodyData> GetRuntimeBodies(PhysicsData data, PhysicsBodyId bodyId) { }

	public static RigidBodyData GetRuntimeBody(PhysicsData data, PhysicsBodyId bodyId) { }

	public static BoxShapeData GetRuntimeBodyBoxShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static CapsuleShapeData GetRuntimeBodyCapsuleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static RuntimeHullShapeData GetRuntimeBodyHullShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static PlayerShapeData GetRuntimeBodyPlayerShapeRef(PhysicsData data, PhysicsBodyId bodyId) { }

	public static PlayerShapeData GetRuntimeBodyPlayerShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static RigidBodyData GetRuntimeBodyRef(PhysicsData data, PhysicsBodyId bodyId) { }

	public static RoundedBoxShapeData GetRuntimeBodyRoundedBoxShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static SphereShapeData GetRuntimeBodySphereShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static TerrainShapeData GetRuntimeBodyTerrainShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static TriangleShapeData GetRuntimeBodyTriangleShapeRef(PhysicsData data, PhysicsBodyId bodyId, int shapeId) { }

	public static PhysicsLinkedListData<HullShapeData> GetRuntimeHullData(PhysicsData data, PhysicsBodyId bodyId) { }

	public static PhysicsRegularGridData GetRuntimeRegularGrid(PhysicsData data, PhysicsBodyId bodyId) { }

	public static PhysicsShapesData GetRuntimeShapes(PhysicsData data, PhysicsBodyId bodyId) { }

	public static BVHTreeData GetRuntimeTree(PhysicsData data, PhysicsBodyId bodyId) { }

	public static AABB GetSpatialStructAABB(PhysicsData data, PhysicsBodyId bodyId) { }

	public static BVHTreeData GetTree(PhysicsData data, PhysicsBodyId bodyId) { }

	public static bool IsBakedBody(PhysicsBodyId bodyId) { }

	public static bool IsRuntimeBody(PhysicsBodyId bodyId) { }

	public static bool UsesRegularGrid(PhysicsBodyId bodyId) { }

	public static bool UsesTree(PhysicsBodyId bodyId) { }

}

