namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public class TriangulatorClassic
{
	internal enum EDirection : int
	{
		Right = 0,
		Left = 1,
		Up = 2,
		Down = 3,
		Other = 4,
	}

	private enum EPointType : int
	{
		Start = 0,
		End = 1,
		Regular = 2,
		Split = 3,
		Merge = 4,
		Invalid = 5,
	}

	internal class FloatIntComparer : IComparer<KeyValuePair`2<Single, Int32>>
	{

		public FloatIntComparer() { }

		public override int Compare(KeyValuePair<Single, Int32> x, KeyValuePair<Single, Int32> y) { }

	}

	private class Point
	{
		public Vector2 pos; //Field offset: 0x10
		public int loopID; //Field offset: 0x18
		public Vector3 loopPos; //Field offset: 0x1C
		public Point next; //Field offset: 0x28
		public Point prev; //Field offset: 0x30
		public EPointType type; //Field offset: 0x38
		public EDirection interiorDir; //Field offset: 0x3C
		public EDirection whichSideInMonotone; //Field offset: 0x40

		public Point() { }

		public void Clear() { }

		public bool IsCCW() { }

		public bool IsCCW(Point p0, Point p1, Point p2) { }

		public bool IsCW() { }

		public bool IsCW(Point p0, Point p1, Point p2) { }

	}

	private class PointPair
	{
		public Point p0; //Field offset: 0x10
		public Point p1; //Field offset: 0x18

		public PointPair() { }

		public PointPair(Point _p0, Point _p1) { }

		public PointPair Clone() { }

		public PointPair Swap() { }

	}

	private EdFaceHelper face; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"loopID", "pos", "uv"})]
	private List<List`1<ValueTuple`3<Int32, Vector3, Vector2>>> loopsLists; //Field offset: 0x20
	private List<Int32> nGonTriangles; //Field offset: 0x28
	private List<Point> points_; //Field offset: 0x30
	private Queue<Point> pointsQueue_; //Field offset: 0x38
	public CachedMesh mesh; //Field offset: 0x40

	public TriangulatorClassic() { }

	private void AddDiagonal(HashSet<KeyValuePair`2<Point, Point>> diagonal_set, Point p0, Point p1) { }

	private void AddFace(Point p0, Point p1, Point p2, List<Point> monotone, CachedMesh mesh) { }

	private void AddTriangle(Point p0, Point p1, Point p2, CachedMesh mesh) { }

	private List<List`1<Point>> BreakDownToMonotones() { }

	private BSPTree2D BuildBSPTree2D(List<Point> points) { }

	private float Cosine(Point p0, Point p1, Point p2) { }

	private Quaternion FindBestRotQuaternion() { }

	private Point FindDirectLeftEdge(HashSet<Point> edge_search_tree, Point point) { }

	private List<List`1<Point>> FindMonotoneLoops(HashSet<KeyValuePair`2<Point, Point>> diagonal_set) { }

	private Point FindNextPoint(Point p, List<Point> points) { }

	private EPointType GetHelperType(Dictionary<Point, Point> helpers, Point helper) { }

	private void Init() { }

	private void InitializePoints() { }

	private void InitializeSortedDict(out SortedDictionary<KeyValuePair`2<Single, Int32>, Point>& out_sorted_points) { }

	private bool IsCCW(Point p0, Point p1, Point p2) { }

	private bool IsCCW(Point point) { }

	private bool IsConvex(List<Point> points) { }

	private bool IsCW(Point p0, Point p1, Point p2) { }

	private bool IsCW(Point point) { }

	private bool IsDegenerated(Point p0, Point p1, Point p2) { }

	private bool IsInside(BSPTree2D bspTree, List<Point> monotone, int i0, int i1) { }

	private bool IsInsideEdge(PointPair point_edge, Point p) { }

	private void MarkPointTypes(Point start_point) { }

	private bool SolveTJunctionsInTriangle(Point p0, Point p1, Point p2, List<Point> monotone, CachedMesh mesh) { }

	private bool SortMonotonPoints(List<Point> monotone, out SortedDictionary<KeyValuePair`2<Single, Int32>, Int32>& sorted_points) { }

	public bool Triangulate(ref EdFaceHelper polygon, List<Int32> nGonTriangles) { }

	private void TriangulateConcave() { }

	private void TriangulateConcaveMonotone(List<Point> monotone, CachedMesh mesh) { }

	private void TriangulateConvexMonotone(List<Point> monotone, CachedMesh mesh) { }

}

