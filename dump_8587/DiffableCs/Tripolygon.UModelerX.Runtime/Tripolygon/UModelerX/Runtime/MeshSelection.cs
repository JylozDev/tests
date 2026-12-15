namespace Tripolygon.UModelerX.Runtime;

public class MeshSelection
{
	private class SpanBlock
	{
		public float y1; //Field offset: 0x10
		public float y2; //Field offset: 0x14
		public float x1; //Field offset: 0x18
		public float x2; //Field offset: 0x1C
		public float x3; //Field offset: 0x20
		public float x4; //Field offset: 0x24
		public float lefta; //Field offset: 0x28
		public float leftb; //Field offset: 0x2C
		public float leftc; //Field offset: 0x30
		public float righta; //Field offset: 0x34
		public float rightb; //Field offset: 0x38
		public float rightc; //Field offset: 0x3C
		public Rect bound; //Field offset: 0x40

		public SpanBlock() { }

	}

	private static Single[] _d; //Field offset: 0x0
	private static Vector2[] _v1; //Field offset: 0x8
	private Mesh mesh; //Field offset: 0x10
	private EdMesh edMesh; //Field offset: 0x18
	private int materialIndex; //Field offset: 0x20
	private Vector3[] vertices; //Field offset: 0x28
	private Vector2[] uvs; //Field offset: 0x30
	private Vector2[] uvs2; //Field offset: 0x38
	private Rect[] uvBounds; //Field offset: 0x40
	private TextureMaskArray faceBitMask; //Field offset: 0x48

	private static MeshSelection() { }

	public MeshSelection(EdMesh mesh, int materialIndex) { }

	public MeshSelection(Mesh mesh, int materialIndex) { }

	private void AddFaceToMesh(EdFaceHelper face, int faceID, List<Vector3> vertices, List<Vector2> uvs, List<Vector2> uvs2, List<Int32> triangles) { }

	public void BakePolygonMaskTexture(Byte[] polygonList) { }

	private static bool Contains(Rect body, Rect child) { }

	private void CreateMesh(EdMesh edMesh, int materialIndex) { }

	private void CreateMesh(Mesh mesh, int materialIndex) { }

	private static SpanBlock CreateSpanBlock(float y1, float y2, float x1, float x2, float x3, float x4) { }

	public void Dispose() { }

	private static float Distance(float a, float b, float c, Vector2 p) { }

	private static List<Single> DivideSegmentY(Vector2[] points) { }

	public void DrawColor(RenderTexture target, Color color) { }

	public void EraseColor(RenderTexture target) { }

	public Byte[] GatherIslandPolygon(Rect selectionRect, bool isIsolated) { }

	public Byte[] GatherIslandPolygon(Rect selectionRect, Matrix4x4 transformMatrix, bool isIsolated, Int32[] filteredFaces, bool isFrontOnly) { }

	private Byte[] GatherIslandPolygon(HashSet<Int32> selectedFaceIDs) { }

	private Byte[] GatherIsolatePolygon(HashSet<Int32> isolateSelectedFaceIDs) { }

	public Byte[] GatherPolygon(Int32[] faceList) { }

	private Byte[] GatherPolygon(HashSet<Int32> faceIDs) { }

	public Byte[] GatherPolygon(Rect selectionRect, Vector2[] selectionPoints) { }

	public Byte[] GatherPolygon(Rect selectionRect, Matrix4x4 projectionMatrix, Vector2[] selectionPoints, Int32[] filteredFaces, bool isPolygonMode) { }

	private static bool OverlapTest(SpanBlock[] span, Rect bound, Vector2[] v, int offset, int count) { }

	private static bool OverlapTest(Rect rect, Vector2[] v, int offset, int count, int step = 0) { }

	private static bool OverlapTest(SpanBlock span, Vector2[] v, int offset, int count, int step = 0) { }

	private static Vector2 Projection(Vector3 vertex, Matrix4x4 projectionMatrix) { }

	private static Vector2 Right(Vector2 v) { }

	private SpanBlock[] SplitPolygon(Vector2[] points) { }

	private void UpdateMesh(Vector3[] vertices, Vector2[] uvs, Vector2[] uvs2, Int32[] triangles) { }

}

