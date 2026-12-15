namespace Tripolygon.UModelerX.Runtime;

public class BSPTreeDouble
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Vector3, Vector3d> <>9__11_0; //Field offset: 0x8
		public static Func<Vector2, Vector2d> <>9__11_1; //Field offset: 0x10
		public static Func<Vector3d, Vector3> <>9__11_2; //Field offset: 0x18
		public static Func<Vector2d, Vector2> <>9__11_3; //Field offset: 0x20
		public static Func<Vector3d, Vector2d> <>9__34_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal Vector3d <ClipPolygon>b__11_0(Vector3 a) { }

		internal Vector2d <ClipPolygon>b__11_1(Vector2 a) { }

		internal Vector3 <ClipPolygon>b__11_2(Vector3d a) { }

		internal Vector2 <ClipPolygon>b__11_3(Vector2d a) { }

		internal Vector2d <IsEar>b__34_0(Vector3d v) { }

	}

	private class Node
	{
		public Plane plane; //Field offset: 0x10
		public Node downNode; //Field offset: 0x20
		public Node upperNode; //Field offset: 0x28

		public Node() { }

	}

	private const double Epsilon = 9,99999974737875E-05; //Field offset: 0x0
	private static Queue<List`1<Int32>> _temp; //Field offset: 0x0
	private Node rootNode; //Field offset: 0x10
	private AABB boundBox; //Field offset: 0x18

	public AABB BoundBox
	{
		 get { } //Length: 27
	}

	private static BSPTreeDouble() { }

	public BSPTreeDouble() { }

	private static void AddMissingPointOnEdge(List<Vector3d> vertices, List<Int32> polygons, int vertexCount) { }

	private static List<Int32> AllocTempList() { }

	public static Vector3d AnyPlaneNormal(List<Vector3d> vertices, List<Int32> polygon, int offset, int count) { }

	private static void CheckSplitedEdge(List<Int32> polygons, List<Int32> edge, List<Int32> splitbuf) { }

	public bool ClipPolygon(List<Vector3> unityVertices, List<Vector2> unityUVs, List<Int32> polygons, bool clipInner, bool includeOnPolygon) { }

	private static bool ClipRecur(Node node, List<Vector3d> vertices, List<Vector2d> uvs, List<Int32> polygon, int offset, bool clipInner, List<Int32> splitbuf, int vertexCount, bool includeOnPolygon, int level) { }

	private static bool Contains(List<Int32> polygon, int offset, int count, int value) { }

	public void Create(EdMesh edMesh) { }

	private Node CreateNode(EdMesh edMesh, List<Vector3d> vertices, List<Int32> polygons, int lv = 0) { }

	private static Int32[] DecomposePolygon(Vector3d[] points, bool ccw) { }

	private static void DecomposePolygon(List<Vector3d> vertices, List<Int32> polygons, Vector3d normal) { }

	private static void EliminatePointOnLine(List<Vector3d> vertices, List<Int32> polygon, int vertexCount) { }

	private static bool FindEdge(List<Int32> polygons, int offset, int count, int offset2, int count2, ref int matchoff1, ref int matchoff2, ref int matchcount) { }

	public AABB get_BoundBox() { }

	private static Vector3d GetVertices(EdMesh edMesh, int vertexID) { }

	private static Vector3d GetVertices(EdMesh edMesh, List<Vector3d> vertices, int vertexID) { }

	public bool Intersects(AABB b) { }

	private static bool IsCCW(Vector2d[] points, IList<Int32> PolyVerts, int AIndex, int BIndex, int CIndex) { }

	public static bool IsConvex(List<Vector3d> vertices, List<Int32> polygon, int offset, int count, bool rotatable = false) { }

	private static bool IsEar(Vector3d[] point3d, IList<Int32> PolyVerts, int AIndex, int BIndex, int CIndex) { }

	private static bool IsEqual(Vector3d va, Vector3d vb) { }

	private static bool IsMergedPolyonConvex(List<Vector3d> vertices, List<Int32> polygons, int offset, int count, int offset2, int count2, int matchoff1, int matchoff2, int matchcount) { }

	private static bool IsOnline(int p, List<Int32> splitbuf, int e1, int e2) { }

	private static bool IsPointInTriangle(Vector2d TestPoint, Vector2d A, Vector2d B, Vector2d C) { }

	private static bool IsPointOnLineSegment(Vector2d TestPoint, Vector2d A, Vector2d B) { }

	private static bool MergeConvex(List<Int32> downNode, int offset, int count1, List<Int32> upperNode, int e1, int e2) { }

	private static bool MergePolygon(List<Vector3d> vertices, List<Int32> polygons, bool convexonly) { }

	private static void ReleaseList(List<Int32> list) { }

	private static void RotateConvex(List<Vector3d> vertices, List<Int32> polygon, int offset, int count) { }

	private static bool SlicePolygon(List<Vector3d> vertices, List<Vector2d> uvs, List<Int32> polygon, int offset, Plane plane, List<Int32> downNode, List<Int32> upperNode, List<Int32> splitbuff, List<Int32> edge, bool includeOnPolygon) { }

	private int Split(EdMesh edMesh, List<Vector3d> vertices, List<Int32> polygons, Plane plane, List<Int32> downNode, List<Int32> upperNode, int skipoffset) { }

	private static Int32[] SplitPolygon(List<Vector3d> vertices, List<Int32> polygon, int offset, int count, Vector3d normal) { }

	private static bool TestOnLine(Vector3d v1, Vector3d v2, Vector3d p) { }

	private static double VectorSign(Vector2d Vec, Vector2d A, Vector2d B) { }

	private static void WeldVertex(List<Vector3d> vertices, List<Int32> polygon, int vertexCount) { }

}

