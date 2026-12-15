namespace Models.Physics.Manifolds.Tests;

public static class BoxStaticCapsuleManifoldTest
{
	private static class ClosestLineBoxPointsContext
	{
		public static readonly Single[] sign; //Field offset: 0x0
		public const float tanchorEps = 1E-19; //Field offset: 0x0
		public static readonly Single[] s; //Field offset: 0x8
		public static readonly Single[] v; //Field offset: 0x10
		public static readonly Single[] v2; //Field offset: 0x18
		public static readonly Single[] h; //Field offset: 0x20
		public static readonly Int32[] region; //Field offset: 0x28
		public static readonly Single[] tanchor; //Field offset: 0x30
		public static readonly Single[] tmp; //Field offset: 0x38

		private static ClosestLineBoxPointsContext() { }

	}

	public const int MaxContactsCount = 4; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<BoxCapsuleManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static BoxStaticCapsuleManifoldTest() { }

	private static void ClosestLineBoxPoints(Vector3 p1, Vector3 p2, Vector3 boxPosition, Quaternion boxOrientation, float boxWidth, float boxHeight, float boxLength, out Vector3 linePoint, out Vector3 boxPoint) { }

	private static int SphereSphereTest(in Vector3 position1, in Quaternion orientation1, in Vector3 spherePosition1, float radius1, byte surfaceType1, in Vector3 position2, in Quaternion orientation2, in Vector3 spherePosition2, float radius2, byte surfaceType2, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in BoxCapsuleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, float length2, float radius2, byte surfaceType2, float margin2, int maxc, in Span<ManifoldPoint>& manifolds) { }

}

