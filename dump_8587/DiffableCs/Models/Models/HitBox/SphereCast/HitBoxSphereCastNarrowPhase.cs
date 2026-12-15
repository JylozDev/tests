namespace Models.HitBox.SphereCast;

public static class HitBoxSphereCastNarrowPhase
{

	private static bool AABBSphereCastTest(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

	public static void ClearResult(HitBoxSphereCastResult result) { }

	private static void SphereCastAddContactToResult(PhysicsBodyId bodyId, int hitBoxId, in Vector3 contactPosition, in Vector3 contactNormal, float contactDistance, byte contactSurfaceType, HitBoxSphereCastResult result) { }

	private static void SphereCastAddOverlapContactToResult(PhysicsBodyId bodyId, int hitBoxId, byte contactSurfaceType, HitBoxSphereCastResult result) { }

	private static bool SphereCastBoxPart(HitBoxBoxShape[] shapes, int shapeId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool SphereCastCapsulePart(HitBoxCapsuleShape[] shapes, int shapeId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	public static void SphereCastHitBox(HitBoxesData data, int hitBoxId, PhysicsBodyId bodyId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, Func<Int32, Boolean> hitTypeFilter, HitBoxSphereCastResult result) { }

	private static bool SphereCastHitBoxPart(HitBoxShapesData shapes, HitBoxShapeType shapeType, int shapeId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool SphereCastHullPart(HitBoxHullShape[] shapes, PhysicsLinkedListData<HullShapeData> hullData, int shapeId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool SphereCastSpherePart(HitBoxSphereShape[] shapes, int shapeId, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	public static bool SphereOverlapHitBox(HitBoxesData data, int hitBoxId, PhysicsBodyId bodyId, in Vector3 sphereCenter, float sphereRadius, Func<Int32, Boolean> hitTypeFilter, HitBoxSphereCastResult result) { }

}

