namespace Models.Physics.Manifolds.Tests;

public static class PlayerTriangleManifoldTest
{
	private const float _eps = 0,0001; //Field offset: 0x0
	private const int _gjkMaxIterations = 8; //Field offset: 0x0
	private const int _epaMaxIterations = 8; //Field offset: 0x0
	private const int _polygon1Length = 2; //Field offset: 0x0
	private const int _polygon2Length = 3; //Field offset: 0x0
	private static readonly Vector3[] _polygon1; //Field offset: 0x0
	public const int MaxContactsCount = 1; //Field offset: 0x0
	private static readonly Vector3[] _polygon2; //Field offset: 0x8
	public static readonly ManifoldTestDelegate<PlayerTriangleManifoldTestInput> TestDelegate; //Field offset: 0x10

	private static PlayerTriangleManifoldTest() { }

	private static bool IsPointProjectionInsideTriangle(in Vector3 pointProjection, in Vector3 triangleA, in Vector3 triangleB, in Vector3 triangleC, in Vector3 trianglePlaneNormal) { }

	private static int Test(in PlayerTriangleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, in Span<ManifoldPoint>& manifolds) { }

}

