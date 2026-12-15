namespace Models.Physics.ShapeRaycaster;

public static class PhysicsShapeRaycaster
{

	public static bool RaycastShape(PhysicsShapesData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, out Vector3 contactPosition, out Vector3 contactNormal, out byte surfaceType, out int hitType) { }

	public static bool RaycastStaticShape(PhysicsStaticShapesData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, StaticShapeType shapeType, int shapeId, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, out Vector3 contactPosition, out Vector3 contactNormal, out byte surfaceType, out int hitType) { }

}

