namespace Utils.Geometry;

[Extension]
public static class GeometryUtils
{

	public static float GetScreenRelativeHeight(float size, float distance, float cameraFieldOfView) { }

	public static float GetScreenRelativeHeight(float size, float distance, float cameraFieldOfView, float lodBias) { }

	public static float GetTriangleArea(float3 a, float3 b, float3 c) { }

	public static float3 GetTriangleCenter(float3 vertex0, float3 vertex1, float3 vertex2) { }

	public static float3 GetTriangleNormal(float3 vertex0, float3 vertex1, float3 vertex2) { }

	public static ValueTuple<float2, float2, float2> GetViewSpaceBoundsForTriangle(float3 vertex0, float3 vertex1, float3 vertex2, float3 cameraForward, float3 cameraUp, float3 cameraRight) { }

	[Extension]
	public static bool IsNaN(Vector3 vector3) { }

	[Extension]
	public static bool IsNaN(float3 vector3) { }

	public static bool IsPointInsideTriangle(float2 checkedPoint, float2 vertex0, float2 vertex1, float2 vertex2) { }

	public static float PointToRectDistanceSqr(float2 rectMin, float2 rectMax, float2 rectCenter, float2 point) { }

	public static bool RectIntersection(float2 aMin, float2 aMax, float2 bMin, float2 bMax) { }

	public static bool TestPlanesAABB(in NativeArray<Plane>& planes, Bounds bounds) { }

	public static bool TestPlanesAABBList(in NativeList<Plane>& planes, Bounds bounds) { }

	public static bool TryEnsureCamera(ref Camera camera) { }

}

