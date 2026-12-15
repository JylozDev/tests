namespace Models.Physics.Manifolds.Tests;

public static class CapsuleCapsuleManifoldTest
{
	public const int MaxContactsCount = 1; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<CapsuleCapsuleManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static CapsuleCapsuleManifoldTest() { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, float length2, float radius2, byte surfaceType2, float margin2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in CapsuleCapsuleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

