namespace Models.Physics.Manifolds.Tests;

public static class SphereTriangleManifoldTest
{
	public const int MaxContactsCount = 1; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<SphereTriangleManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static SphereTriangleManifoldTest() { }

	public static int Test(in Vector3 position1, float radius1, byte surfaceType1, float margin1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in SphereTriangleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

