namespace Tripolygon.UModelerX.Runtime;

public struct EdEdgeHelper
{
	private readonly EdMesh edMesh; //Field offset: 0x0
	private readonly int edgeID; //Field offset: 0x8

	public float EdgeLength
	{
		 get { } //Length: 262
	}

	public Vector3 EdgeNormal
	{
		 get { } //Length: 411
	}

	public bool IsAlive
	{
		 get { } //Length: 81
	}

	public int LoopID
	{
		 get { } //Length: 255
		 set { } //Length: 65
	}

	public int V0DLNextEdgeID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public int V0DLPrevEdgeID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public int V0ID
	{
		 get { } //Length: 65
		 set { } //Length: 67
	}

	public Vector3 V0Pos
	{
		 get { } //Length: 127
	}

	public int V1DLNextEdgeID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public int V1DLPrevEdgeID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public int V1ID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public Vector3 V1Pos
	{
		 get { } //Length: 125
	}

	public EdEdgeHelper(EdMesh inEdMesh, int inEdgeID) { }

	private void AppendDiskEdge(int vertexID) { }

	public void BuildDiskCycle() { }

	public bool CheckRenderableFlags(EEdRenderableFlag flags) { }

	public bool ContainLoop(int searchLoopID) { }

	public int CountConnectedFaces() { }

	public void DeleteDiskEdge(int vertexID) { }

	public void FindAllFaceIDs(out HashSet<Int32>& outFaceIDs) { }

	public float get_EdgeLength() { }

	public Vector3 get_EdgeNormal() { }

	public bool get_IsAlive() { }

	public int get_LoopID() { }

	public int get_V0DLNextEdgeID() { }

	public int get_V0DLPrevEdgeID() { }

	public int get_V0ID() { }

	public Vector3 get_V0Pos() { }

	public int get_V1DLNextEdgeID() { }

	public int get_V1DLPrevEdgeID() { }

	public int get_V1ID() { }

	public Vector3 get_V1Pos() { }

	public Vector3 GetAnotherVertexPosition(int vID) { }

	public int GetAnotherVID(int vID) { }

	public bool GetClosestPositionDistance(Vector3 pos, out Vector3 closestPos, out bool betweenEdge) { }

	public int GetContainVID(HashSet<Int32> vertexIDs) { }

	public int GetDiskNextEdgeID(int vertexID) { }

	public int GetDiskPrevEdgeID(int vertexID) { }

	public EdEdge GetEdge() { }

	public Vector3 GetEdgeNormal(HashSet<Int32> startVertexIDs) { }

	public Vector3 GetEdgeNormal(int startVertexID) { }

	public EdMesh GetEdMesh() { }

	public int GetID() { }

	public int GetNextFaceEdgeID(int vertexID) { }

	public int GetNextFaceID(int vertexID) { }

	public int GetNextFaceLoopID(int vertexID) { }

	public int GetPrevFaceEdgeID(int vertexID) { }

	public int GetPrevFaceID(int vertexID) { }

	public int GetPrevFaceLoopID(int vertexID) { }

	public void GetRadialFaceIDs(out List<Int32>& outFaceIDs) { }

	public int GetRadialFirstLoopIDByVertexID(int vertexID) { }

	public void GetRadialLoopIDs(out List<Int32>& outLoopIDs) { }

	public EEdRenderableFlag GetRenderableFlags() { }

	public bool IsBorder() { }

	public bool IsEndEdge() { }

	public bool IsEqualEdge(EdEdgeHelper edgeHelper) { }

	public bool IsFlipFaces() { }

	public bool IsHoleEdge() { }

	public bool IsManifold() { }

	public bool IsPlaneFaces() { }

	public bool IsSingle() { }

	public bool IsVertexInEdge(int vertexID) { }

	public void JoinAllFaceAndHoleIDs(ref HashSet<Int32>& refFaceIDs, bool includeHole) { }

	public void JoinAllFaceIDs(ref HashSet<Int32>& refFaceIDs) { }

	public void JoinAllLoopIDs(ref HashSet<Int32>& refLoopIDs) { }

	public Vector3 MiddlePos() { }

	public void set_LoopID(int value) { }

	public void set_V0DLNextEdgeID(int value) { }

	public void set_V0DLPrevEdgeID(int value) { }

	public void set_V0ID(int value) { }

	public void set_V1DLNextEdgeID(int value) { }

	public void set_V1DLPrevEdgeID(int value) { }

	public void set_V1ID(int value) { }

	public void SetDiskNextEdgeID(int vertexID, int nextEdgeID) { }

	public void SetDiskPrevEdgeID(int vertexID, int prevEdgeID) { }

	public virtual string ToString() { }

}

