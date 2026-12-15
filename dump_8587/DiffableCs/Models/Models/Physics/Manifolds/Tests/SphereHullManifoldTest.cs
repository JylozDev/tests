namespace Models.Physics.Manifolds.Tests;

public static class SphereHullManifoldTest
{
	public const int MaxContactsCount = 2; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<SphereHullManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static SphereHullManifoldTest() { }

	public static int Test(in Vector3 position1, float radius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, in HullShapeData hull2, byte surfaceType2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in SphereHullManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

