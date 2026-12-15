namespace Models.Physics.Manifolds.Tests;

public static class PlayerPlayerManifoldTest
{
	public const int MaxContactsCount = 1; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<PlayerPlayerManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static PlayerPlayerManifoldTest() { }

	public static int Test(in Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 position2, float length2, float radius2, byte surfaceType2, float margin2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in PlayerPlayerManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

