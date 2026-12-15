namespace Models.HitBox.Intersections;

public static class HitBoxSphereIntersectionTests
{

	public static bool TestHitBox(HitBoxesData data, in Vector3 sphereCenter, float sphereRadius, int hitBoxId, Func<Int32, Boolean> hitTypeFilter, out byte contactSurfaceType) { }

	private static bool TestHitBoxPart(HitBoxShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, in AABB sphereAABB, HitBoxShapeType shapeType, int shapeId) { }

}

