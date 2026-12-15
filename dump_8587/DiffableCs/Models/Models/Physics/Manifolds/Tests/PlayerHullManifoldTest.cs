namespace Models.Physics.Manifolds.Tests;

public static class PlayerHullManifoldTest
{
	public const int MaxContactsCount = 1; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<PlayerHullManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static PlayerHullManifoldTest() { }

	public static int Test(in Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, in HullShapeData hull2, byte surfaceType2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in PlayerHullManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

