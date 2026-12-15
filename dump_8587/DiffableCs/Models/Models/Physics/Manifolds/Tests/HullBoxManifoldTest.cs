namespace Models.Physics.Manifolds.Tests;

public static class HullBoxManifoldTest
{
	public const int MaxContactsCount = 4; //Field offset: 0x0
	public static readonly ManifoldBatchTestDelegate<HullBoxManifoldTestInput> BatchTestDelegate; //Field offset: 0x0
	private static HullShapeData[] _boxHulls; //Field offset: 0x8
	private static HullHullManifoldTestInput[] _hullHullManifoldTestInputs; //Field offset: 0x10
	private static HullShapeData[] _hullHulls; //Field offset: 0x18
	private static HullBoxManifoldTestInput[] _hullBoxManifoldTestInputs; //Field offset: 0x20
	private static ManifoldSettings _innerManifoldSettings; //Field offset: 0x28
	private static readonly NarrowPhaseContactCache[] _innerContactCachesPrev; //Field offset: 0x38
	private static readonly NarrowPhaseContactCache[] _innerContactCaches; //Field offset: 0x40
	private static readonly ManifoldTestOutputPointer[] _innerManifoldTestOutputPointers; //Field offset: 0x48
	private static ManifoldPoint[] _innerOutputMemory; //Field offset: 0x50

	private static HullBoxManifoldTest() { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in Vector3 position2, in Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin, int maxContactsCount, in Span<ManifoldPoint>& manifolds) { }

	public static void Test(in Span<HullBoxManifoldTestInput>& inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache>& contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in Span<ManifoldTestOutputPointer>& outputPointers, in ManifoldPoint[] outputMemory) { }

}

