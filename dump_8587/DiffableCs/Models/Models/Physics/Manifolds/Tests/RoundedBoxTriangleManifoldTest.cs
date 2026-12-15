namespace Models.Physics.Manifolds.Tests;

public static class RoundedBoxTriangleManifoldTest
{
	private const int _polygon1Length = 8; //Field offset: 0x0
	private const int _polygon2Length = 3; //Field offset: 0x0
	private static readonly Vector3[] _polygon1; //Field offset: 0x0
	private const int _gjkMaxIterations = 15; //Field offset: 0x0
	private const int _epaMaxIterations = 15; //Field offset: 0x0
	public const int MaxContactsCount = 1; //Field offset: 0x0
	private static readonly Vector3[] _polygon2; //Field offset: 0x8
	public static readonly ManifoldTestDelegate<RoundedBoxTriangleManifoldTestInput> TestDelegate; //Field offset: 0x10

	private static RoundedBoxTriangleManifoldTest() { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, float roundRadius1, byte surfaceType1, float margin1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, float margin2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in RoundedBoxTriangleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

