namespace Models.Physics.Manifolds.Tests;

public static class HullTriangleManifoldTest
{
	private static float3[] _facePolygonVerticesCache; //Field offset: 0x0
	public const int MaxContactsCount = 4; //Field offset: 0x0
	private static float3[] _clippingPolygonCache; //Field offset: 0x8
	private static ManifoldPointNative[] _nativeManifolds; //Field offset: 0x10
	public static readonly ManifoldTestDelegate<HullTriangleManifoldTestInput> TestDelegate; //Field offset: 0x18

	private static HullTriangleManifoldTest() { }

	private static int HullTriangleTest(in float4x4 transformMatrix1, in HullShapeData hull1, byte surfaceType1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, in Span<float3>& facePolygonVerticesCache, in Span<float3>& clippingPolygonCache, int maxContactPoints, in Span<ManifoldPointNative>& manifolds) { }

	private static int Test(in HullTriangleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, int maxContactPoints, in Span<ManifoldPoint>& manifolds) { }

}

