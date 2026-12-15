namespace Tripolygon.UModelerX.Runtime;

public class PolygonUVIsland
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Vector2> <>9__23_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hole", "islandIdx", "holeIdx"})]
		public static Comparison<ValueTuple`3<HoleData, Int32, Int32>> <>9__32_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <ExtractConvexHull>b__23_0(Vector2 a, Vector2 b) { }

		internal int <TryPlaceInHoles>b__32_0(ValueTuple<HoleData, Int32, Int32> a, ValueTuple<HoleData, Int32, Int32> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public PolygonUVIsland <>4__this; //Field offset: 0x10
		public float step; //Field offset: 0x18
		public float maxX; //Field offset: 0x1C
		public float maxY; //Field offset: 0x20
		public float progress; //Field offset: 0x24
		public bool hasPlaced; //Field offset: 0x28
		public Vector2 packedMinTotal; //Field offset: 0x2C
		public Vector2 packedMaxTotal; //Field offset: 0x34
		public float bestScoreGlobal; //Field offset: 0x3C
		public CollisionGrid spatialGrid; //Field offset: 0x40
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"poly", "outer", "holes", "min", "max"})]
		public List<ValueTuple`5<Vector2[], Vector2[], List`1<HoleData>, Vector2, Vector2>> collisionData; //Field offset: 0x58
		public Dictionary<Vector2Int, List`1<Vector2>> vertexHash; //Field offset: 0x60
		public float cellSize; //Field offset: 0x68
		public Single[] rotations; //Field offset: 0x70
		public object lockObj; //Field offset: 0x78
		public Vector2 bestPosGlobal; //Field offset: 0x80
		public float bestRotGlobal; //Field offset: 0x88
		public bool foundGlobal; //Field offset: 0x8C

		public <>c__DisplayClass33_0() { }

		internal void <TryPlaceBestFit>b__0(Tuple<Int32, Int32> range, ParallelLoopState state) { }

	}

	private struct CollisionGrid
	{
		public List<Int32>[2] grid; //Field offset: 0x0
		public float cellSize; //Field offset: 0x8
		public int dimX; //Field offset: 0xC
		public int dimY; //Field offset: 0x10

		public CollisionGrid(float maxX, float maxY, float cellSize) { }

		public void Add(int index, Vector2 min, Vector2 max, float padding) { }

		public void GetNearbyIndices(Vector2 min, Vector2 max, float padding, HashSet<Int32> result) { }

	}

	internal struct HoleData
	{
		public Vector2[] points; //Field offset: 0x0
		public Vector2 min; //Field offset: 0x8
		public Vector2 max; //Field offset: 0x10
		public float area; //Field offset: 0x18
		public Vector2 center; //Field offset: 0x1C
		public float usedArea; //Field offset: 0x24

		public HoleData(Vector2[] pts) { }

	}

	private struct RotatedData
	{
		public Vector2[] poly; //Field offset: 0x0
		public Vector2[] outerOutline; //Field offset: 0x8
		public List<HoleData> holes; //Field offset: 0x10
		public Vector2 min; //Field offset: 0x18
		public Vector2 max; //Field offset: 0x20

	}

	private const float HoleUsageThreshold = 0,95; //Field offset: 0x0
	private const float LargeHoleThreshold = 0,005; //Field offset: 0x0
	private const int HoleGridDimension = 6; //Field offset: 0x0
	private const float DefaultCellSize = 0,2; //Field offset: 0x0
	public Vector2[] originalUVs; //Field offset: 0x10
	public Int32[] uvIDs; //Field offset: 0x18
	public Vector2[] polygon; //Field offset: 0x20
	public Vector2[] outerOutline; //Field offset: 0x28
	public List<HoleData> holes; //Field offset: 0x30
	public float islandArea; //Field offset: 0x38
	public Vector2[] packedUVs; //Field offset: 0x40
	public Vector2 positionOffset; //Field offset: 0x48
	public float rotation; //Field offset: 0x50
	public float localScaleFactor; //Field offset: 0x54
	public float padding; //Field offset: 0x58
	public float bestAngle; //Field offset: 0x5C
	private RotatedData[] rotatedCache; //Field offset: 0x60
	private Vector2[] transformedBuffer; //Field offset: 0x68

	public PolygonUVIsland(Int32[] uvIDs, Vector2[] uvs, Vector2[][] outlines = null) { }

	public Vector2[] ApplyTransformToUVs(Vector2[] uvs, Vector2 offset, float rotationDegrees, float scaleFactor = 1) { }

	private Vector2[] ExtractConvexHull(Vector2[] points) { }

	private float GetRotationForMinAABB(Vector2[] polygon) { }

	private Vector2Int GetSpatialKey(Vector2 v, float cellSize) { }

	public Vector2[] GetTransformedPolygon(Vector2 offset, float rotationDegrees, float scaleFactor = 1) { }

	private static bool HasSeparatingAxis(Vector2[] a, Vector2[] b, float padding) { }

	public static bool IsPointInPolygon(Vector2 p, Vector2[] polygon) { }

	public static bool IsPolygonInsideHole(Vector2[] poly, Vector2[] hole, float padding) { }

	private int Orientation(Vector2 p, Vector2 q, Vector2 r) { }

	public static bool PolygonsOverlap(Vector2[] polyA, Vector2[] polyB, float padding) { }

	private static void ProjectPolygon(Vector2[] poly, Vector2 axis, out float min, out float max) { }

	private static bool SegmentsIntersectRobust(Vector2 a, Vector2 b, Vector2 c, Vector2 d) { }

	public bool TryPlaceBestFit(List<PolygonUVIsland> collisionIslands, float progress = 0, float step = 0,02, float maxX = 1, float maxY = 1, bool useHoles = true) { }

	private bool TryPlaceInHoles(List<PolygonUVIsland> collisionIslands, List<ValueTuple`5<Vector2[], Vector2[], List`1<HoleData>, Vector2, Vector2>> collisionData, CollisionGrid spatialGrid, out Vector2 bestPos, out float bestRot) { }

}

