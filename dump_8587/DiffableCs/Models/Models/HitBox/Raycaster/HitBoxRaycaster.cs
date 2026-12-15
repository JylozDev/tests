namespace Models.HitBox.Raycaster;

public static class HitBoxRaycaster
{
	private static readonly List<Int32> _aabbRaycastResult; //Field offset: 0x0

	private static HitBoxRaycaster() { }

	public static void Raycast(HitBoxesData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, RaycastResult result) { }

	private static bool RaycastBoxPart(HitBoxBoxShape[] shapes, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool RaycastCapsulePart(HitBoxCapsuleShape[] shapes, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool RaycastHullPart(HitBoxHullShape[] shapes, PhysicsLinkedListData<HullShapeData> hullData, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool RaycastPart(HitBoxShapesData hitBoxesShapes, HitBoxShapeType shapeType, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool RaycastSpherePart(HitBoxSphereShape[] shapes, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

}

