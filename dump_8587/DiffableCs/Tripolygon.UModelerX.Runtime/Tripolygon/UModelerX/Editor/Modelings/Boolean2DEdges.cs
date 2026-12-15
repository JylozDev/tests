namespace Tripolygon.UModelerX.Editor.Modelings;

public class Boolean2DEdges
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public PlaneEx collectPlane; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal bool <CollectPlaneEdges>b__0(int edgeID) { }

	}

	public PlaneEx CollectPlane; //Field offset: 0x10
	public AABB2D aabb; //Field offset: 0xC0
	public Paths64 edgeFacePaths; //Field offset: 0xE8
	public List<Int32> PlaneEdges; //Field offset: 0xF0
	public Dictionary<Int32, Int32> mirrorVertexTrans; //Field offset: 0xF8
	public HashSet<Int32> mirrorVertexIDs; //Field offset: 0x100

	public bool IsEdges
	{
		 get { } //Length: 61
	}

	public Boolean2DEdges() { }

	public static bool CollectOnlyEdges(List<Int32> lineVertices, List<Int32> lineEdges, HashSet<Int32> targetEdges, EdMesh edMesh, int edgeID) { }

	public static bool CollectOnlyEdgesVertices(List<Int32> lineVertices, HashSet<Int32> targetEdges, EdMesh edMesh, int edgeID, List<Int32> exceptEdges) { }

	public bool CollectPlaneEdges(EdMesh edMesh, int EdgeID, PlaneEx collectPlane) { }

	public bool get_IsEdges() { }

	public int GetMirrorVertex(EdMesh edMesh, int vertexID) { }

	private ValueTuple<Int32, Int32> GetNextEdge(EdMesh edMesh, int edgeID, int prevVertexID, HashSet<Int32> targetEdges) { }

	public List<Paths64> Intersect2D(List<Boolean2DFace> colliderFaces, out List<Int32>& intersectFaces) { }

	public bool IsIntersect(AABB2D aabb) { }

}

