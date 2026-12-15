namespace Tripolygon.UModelerX.Runtime;

public class EdMeshBooleanImpl
{
	private class FindVertexOnEdge
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Vector3 p1; //Field offset: 0x10

			public <>c__DisplayClass4_0() { }

			internal int <FindEdgeVertex>b__0(Vector3 v1, Vector3 v2) { }

		}

		private const float Epsilon = 1E-05; //Field offset: 0x0
		private readonly List<Int32> faces; //Field offset: 0x10
		private readonly List<Bounds> bounds; //Field offset: 0x18
		private readonly EdMesh mesh; //Field offset: 0x20

		public FindVertexOnEdge(EdMesh mesh) { }

		public bool FindEdgeVertex(Vector3 p1, Vector3 p2, List<Vector3> positions) { }

		private bool IsPointOnSegment(Vector3 point, Vector3 p1, Vector3 p2) { }

	}

	private class VertexMap
	{
		private const float Epsilon = 0,001; //Field offset: 0x0
		private readonly Dictionary<UInt32, Int32> head; //Field offset: 0x10
		private readonly List<Vector3> vertices; //Field offset: 0x18
		private readonly List<Int32> nextVertex; //Field offset: 0x20
		private readonly List<Int32> ids; //Field offset: 0x28

		public VertexMap() { }

		private static uint Hash(Vector3 v) { }

		private static uint Hash(Vector3Int v) { }

		private static bool IsEqual(Vector3 va, Vector3 vb) { }

		public void SetVertexID(int id, Vector3 v) { }

		public bool TryGetValue(Vector3 v, out int id) { }

	}

	private const float Epsilon = 0,0001; //Field offset: 0x0

	public EdMeshBooleanImpl() { }

	private static void AddMeshData(EdMesh sourceMesh, EdMesh targetMesh, VertexMap vertexMap, Dictionary<Int32, Int32> uvMap, FindVertexOnEdge findVertexOnEdge, Dictionary<Int32, Int32> materialOffset, HashSet<Int32> intersectFace1, HashSet<Int32> intersectFaces) { }

	private static bool AddNewVertex(EdMesh sourceMesh, EdMesh targetMesh, Dictionary<Int32, Int32> vertexMap, Dictionary<Int32, Int32> uvMap, List<Int32> newVertexIDs, List<Int32> newUVIDs, bool unwrapChecker, EdLoopHelper loop, int index = -1) { }

	private static Vector3 CalcFaceNormal(EdMesh sourceMesh, int faceID) { }

	private static void CleanupMesh(EdMesh sourceMesh, EdMesh targetMesh, HashSet<Int32> intersectFaces) { }

	public static EdMesh ClipMesh(EdMesh sourceMesh, BSPTree bspTree, bool clipInner, bool flip, bool includeOnPolygon, HashSet<Int32> intersectFaces = null) { }

	public static BSPTree CreateBSPTree(EdMesh edMesh) { }

	private static int CreateUV(EdMesh mesh, int uvId, EdMesh newMesh, Dictionary<Int32, Int32> table, int vidx) { }

	private static int CreateVertex(EdMesh mesh, int vertexId, EdMesh newMesh, Dictionary<Int32, Int32> table) { }

	public static EdMesh Difference(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out List<Material>& materials) { }

	public static void Flip(EdMesh edMesh) { }

	public static EdMesh Intersection(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out List<Material>& materials) { }

	private static bool IsStraightLine(Vector3 p1, Vector3 p2, Vector3 p3) { }

	public static EdMesh Join(EdMesh m1, EdMesh m2, Dictionary<Int32, Int32> materialOffset, HashSet<Int32> intersectFace1, HashSet<Int32> intersectFace2) { }

	public static Dictionary<Int32, Int32> JoinMaterial(List<Material> alreadyMaterials, List<Material> addMaterials) { }

	public static void MeshUVCleaning(EdMesh edMesh) { }

	public static Vector3 ResetForm(EdMesh edMesh, UModelerXEditableMesh targetModeler, out EdMesh modelerAMesh, out EdMesh modelerBMesh) { }

	public static EdMesh ResetForm(UModelerXEditableMesh modeler) { }

	public static Vector3 ResetForms(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out EdMesh modelerAMesh, out EdMesh modelerBMesh) { }

	private static void TransformVertex(EdMesh mesh, Matrix4x4 matrix) { }

	private static bool TryMergeFace(IList<Int32> face1, IList<Int32> face2, out int v1, out int v2) { }

	public static EdMesh Union(UModelerXEditableMesh[] modelers, out List<Material>& materials) { }

	public static EdMesh Union(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out List<Material>& materials) { }

}

