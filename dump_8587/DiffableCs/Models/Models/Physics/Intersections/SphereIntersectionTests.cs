namespace Models.Physics.Intersections;

public static class SphereIntersectionTests
{

	public static bool TestBakedBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	private static bool TestBakedShape(PhysicsStaticShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, StaticShapeType shapeType, int shapeId) { }

	public static bool TestBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	private static bool TestCompoundRuntimeBody(PhysicsShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, ref RigidBodyData body) { }

	public static bool TestRuntimeBody(PhysicsData data, in Vector3 sphereCenter, float sphereRadius, PhysicsBodyId bodyId) { }

	private static bool TestRuntimeShape(PhysicsShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId) { }

}

