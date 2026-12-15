namespace Tripolygon.UModelerX.Runtime;

public struct EdVertexHelper
{
	private readonly EdMesh edMesh; //Field offset: 0x0
	private readonly int vertexID; //Field offset: 0x8

	public BoneWeight BoneWeight
	{
		 get { } //Length: 74
		 set { } //Length: 72
	}

	public Color Color
	{
		 get { } //Length: 66
		 set { } //Length: 62
	}

	public int EdgeID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public bool IsAlive
	{
		 get { } //Length: 81
	}

	public Vector3 Pos
	{
		 get { } //Length: 87
		 set { } //Length: 79
	}

	public EdVertexHelper(EdMesh inEdMesh, int inVertrexID) { }

	public void CollectAllEdgeIDs(ref HashSet<Int32>& outEdgeIDs) { }

	public void CollectAllEdgeIDs(ref HashSet<Int32>& outEdgeIDs, bool IsEdgeOnly) { }

	public void CollectAllFaceExceptHoleLoopIDs(ref HashSet<Int32>& outFaceIDs) { }

	public void CollectAllFaceHoleIDs(ref HashSet<Int32>& outFaceHoleIDs) { }

	public void CollectAllFaceIDs(ref HashSet<Int32>& outFaceIDs, bool includeHoleLoop = true) { }

	public void CollectAllVertexIDs(ref HashSet<Int32>& refEdgeIDs) { }

	public int CountConnectedEdges() { }

	public int CountConnectedFaces() { }

	public void FindAllEdgeIDs(out List<Int32>& outEdgeIDs) { }

	public void FindAllFaceIDs(out HashSet<Int32>& outFaceIDs, bool includeHoleLoop = true) { }

	public HashSet<Int32> FindAllUVs(int matID = -1) { }

	public void FindAllUVs(ref HashSet<Int32>& uvIDs, int uvChannel, int matID = -1) { }

	public int FindEdgeID(int anotherVertexID) { }

	public BoneWeight get_BoneWeight() { }

	public Color get_Color() { }

	public int get_EdgeID() { }

	public bool get_IsAlive() { }

	public Vector3 get_Pos() { }

	public EdMesh GetEdMesh() { }

	public int GetID() { }

	public int GetOnlyEdgeCount() { }

	public EEdRenderableFlag GetRenderableFlags() { }

	public EdVertex GetVertex() { }

	public Vector3 GetVertexNormal() { }

	public Vector3 GetVertexScaledNormal() { }

	public void InheritVertex(EdVertexHelper parentVertex) { }

	public bool IsBoneWeightsEnabled() { }

	public bool IsBorder() { }

	public bool IsColorEnabled() { }

	public bool IsSingle() { }

	public void set_BoneWeight(BoneWeight value) { }

	public void set_Color(Color value) { }

	public void set_EdgeID(int value) { }

	public void set_Pos(Vector3 value) { }

	public void SetRenderableFlags(EEdRenderableFlag flags) { }

	public virtual string ToString() { }

	public void UpdateLoopPosNormalUV() { }

}

