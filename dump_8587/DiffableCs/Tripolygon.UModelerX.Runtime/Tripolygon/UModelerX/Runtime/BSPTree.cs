namespace Tripolygon.UModelerX.Runtime;

public class BSPTree
{
	private class Node
	{
		public Plane plane; //Field offset: 0x10
		public Node downNode; //Field offset: 0x20
		public Node upperNode; //Field offset: 0x28

		public Node() { }

	}

	private const float Epsilon = 0,0001; //Field offset: 0x0
	private static Queue<List`1<Int32>> _temp; //Field offset: 0x0
	private Node rootNode; //Field offset: 0x10
	private AABB boundBox; //Field offset: 0x18

	public AABB BoundBox
	{
		 get { } //Length: 27
	}

	private static BSPTree() { }

	public BSPTree() { }

	private static void AddMissingPointOnEdge(List<Vector3> vertices, List<Int32> polygons, int vertexCount) { }

	private static List<Int32> AllocTempList() { }

	public static Vector3 AnyPlaneNormal(List<Vector3> vertices, List<Int32> polygon, int offset, int count) { }

	private static void CheckSplitedEdge(List<Int32> polygons, List<Int32> edge, List<Int32> splitbuf) { }

	public bool ClipPolygon(List<Vector3> vertices, List<Vector2> uvs, List<Int32> polygons, bool clipInner, bool includeOnPolygon) { }

	private static bool ClipRecur(Node node, List<Vector3> vertices, List<Vector2> uvs, List<Int32> polygon, int offset, bool clipInner, List<Int32> splitbuf, int vertexCount, bool includeOnPolygon, int level) { }

	private static bool Contains(List<Int32> polygon, int offset, int count, int value) { }

	public void Create(EdMesh edMesh) { }

	private Node CreateNode(EdMesh edMesh, List<Vector3> vertices, List<Int32> polygons, int lv = 0) { }

	private static Int32[] DecomposePolygon(Vector2[] points, bool ccw) { }

	private static void DecomposePolygon(List<Vector3> vertices, List<Int32> polygons, Vector3 normal) { }

	private static void EliminatePointOnLine(List<Vector3> vertices, List<Int32> polygon, int vertexCount) { }

	private static bool FindEdge(List<Int32> polygons, int offset, int count, int offset2, int count2, ref int matchoff1, ref int matchoff2, ref int matchcount) { }

	public AABB get_BoundBox() { }

	private static Vector3 GetVertices(EdMesh edMesh, int vertexID) { }

	private static Vector3 GetVertices(EdMesh edMesh, List<Vector3> vertices, int vertexID) { }

	public bool Intersects(AABB b) { }

	private static bool IsCCW(Vector2[] points, IList<Int32> PolyVerts, int AIndex, int BIndex, int CIndex) { }

	public static bool IsConvex(List<Vector3> vertices, List<Int32> polygon, int offset, int count, bool rotatable = false) { }

	private static bool IsEar(Vector2[] points, IList<Int32> PolyVerts, int AIndex, int BIndex, int CIndex) { }

	private static bool IsEqual(Vector3 va, Vector3 vb) { }

	private static bool IsMergedPolyonConvex(List<Vector3> vertices, List<Int32> polygons, int offset, int count, int offset2, int count2, int matchoff1, int matchoff2, int matchcount) { }

	private static bool IsOnline(int p, List<Int32> splitbuf, int e1, int e2) { }

	private static bool IsPointInTriangle(Vector2 TestPoint, Vector2 A, Vector2 B, Vector2 C) { }

	private static bool IsPointOnLineSegment(Vector2 TestPoint, Vector2 A, Vector2 B) { }

	private static bool MergeConvex(List<Int32> downNode, int offset, int count1, List<Int32> upperNode, int e1, int e2) { }

	private static bool MergePolygon(List<Vector3> vertices, List<Int32> polygons, bool convexonly) { }

	private static void ReleaseList(List<Int32> list) { }

	private static void RotateConvex(List<Vector3> vertices, List<Int32> polygon, int offset, int count) { }

	private static bool SlicePolygon(List<Vector3> vertices, List<Vector2> uvs, List<Int32> polygon, int offset, Plane plane, List<Int32> downNode, List<Int32> upperNode, List<Int32> splitbuff, List<Int32> edge, bool includeOnPolygon) { }

	private int Split(EdMesh edMesh, List<Vector3> vertices, List<Int32> polygons, Plane plane, List<Int32> downNode, List<Int32> upperNode, int skipoffset) { }

	private static Int32[] SplitPolygon(List<Vector3> vertices, List<Int32> polygon, int offset, int count, Vector3 normal) { }

	private static bool TestOnLine(Vector3 v1, Vector3 v2, Vector3 p) { }

	private static float VectorSign(Vector2 Vec, Vector2 A, Vector2 B) { }

	private static void WeldVertex(List<Vector3> vertices, List<Int32> polygon, int vertexCount) { }

}

