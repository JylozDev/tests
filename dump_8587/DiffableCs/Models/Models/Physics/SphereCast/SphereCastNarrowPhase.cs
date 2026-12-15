namespace Models.Physics.SphereCast;

public static class SphereCastNarrowPhase
{
	private static readonly TerrainSphereCastTestResult _terrainSphereCastTestResult; //Field offset: 0x0

	private static SphereCastNarrowPhase() { }

	public static void ClearResult(SphereCastResult result) { }

	public static bool IsHitBakedBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId) { }

	private static bool IsHitBakedBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId) { }

	public static bool IsHitBody(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds) { }

	private static bool IsHitCompoundShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, PhysicsBodyId bodyId) { }

	public static bool IsHitRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, PhysicsBodyId bodyId) { }

	public static bool IsHitRuntimeBodyAsPlayer(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, float playerLength, float playerRadius) { }

	private static bool IsHitRuntimeBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId) { }

	private static bool IsHitSingleShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId) { }

	private static void SphereCastAddContactToResult(PhysicsBodyId bodyId, in Vector3 contactPosition, in Vector3 contactNormal, float contactDistance, byte contactSurfaceType, SphereCastResult result) { }

	private static void SphereCastAddOverlapContactToResult(PhysicsBodyId bodyId, SphereCastResult result) { }

	private static void SphereCastBakedBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result) { }

	private static void SphereCastBakedBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result) { }

	public static void SphereCastBody(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, bool calculateSurfaceType, SphereCastResult result) { }

	private static void SphereCastCompoundShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result) { }

	public static void SphereCastRuntimeBodyAsPlayer(PhysicsData data, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, float playerLength, float playerRadius, byte playerSurfaceType, SphereCastResult result) { }

	private static void SphereCastRuntimeBodyShape(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId, bool calculateSurfaceType, SphereCastResult result) { }

	private static void SphereCastSingleShapeRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId, bool calculateSurfaceType, SphereCastResult result) { }

	public static bool SphereOverlapBody(PhysicsData data, PhysicsBodyId bodyId, in Vector3 sphereCenter, float sphereRadius, SphereCastResult result) { }

}

