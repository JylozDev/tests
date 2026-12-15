namespace Models.Physics.Intersections.Tests;

public static class SphereHullIntersectionTest
{
	private const int _gjkMaxIterationsCount = 20; //Field offset: 0x0
	private static GJKSimplexData _gjkSimplexData; //Field offset: 0x0
	private static float3[] _hullPolygon; //Field offset: 0x18

	public static bool Test(in Vector3 sphereCenter, float sphereRadius, in Vector3 hullPosition, in Quaternion hullOrientation, in HullShapeData hull) { }

}

