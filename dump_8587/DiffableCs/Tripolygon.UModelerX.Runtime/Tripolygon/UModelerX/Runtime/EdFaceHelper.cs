namespace Tripolygon.UModelerX.Runtime;

public struct EdFaceHelper
{
	public EdMesh edMesh; //Field offset: 0x0
	public int faceID; //Field offset: 0x8

	public AABB BoundBox
	{
		 get { } //Length: 106
	}

	public int EntryHoleID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public int EntryLoopID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public bool IsAlive
	{
		 get { } //Length: 81
	}

	public bool IsConvexHull
	{
		 get { } //Length: 659
	}

	public bool IsFlat
	{
		 get { } //Length: 759
	}

	[Obsolete("멀티UV 이전 코드. GetUnwrappedChannel() 로 변경합니다.")]
	public bool IsUnwrapped
	{
		 get { } //Length: 69
		 set { } //Length: 111
	}

	public int LastHoleID
	{
		 get { } //Length: 487
	}

	public int MatID
	{
		 get { } //Length: 63
		 set { } //Length: 65
	}

	public PlaneEx Plane
	{
		 get { } //Length: 220
	}

	public int SmoothingGroup
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public byte UnwrappedChannel
	{
		 get { } //Length: 67
		 set { } //Length: 68
	}

	[Obsolete("멀티UV 이전 코드")]
	public int UVIslandID
	{
		 get { } //Length: 56
	}

	public int VertexNum
	{
		 get { } //Length: 57
	}

	public EdFaceHelper(EdMesh inEdMesh, int inFaceID) { }

	public Vector3 AveragePos() { }

	public Vector2 AverageUV() { }

	public float CalculateArea() { }

	public Vector3 ClosestPointOnFace(Vector3 pos) { }

	public void CollectAllEdgeIDs(ref List<Int32>& faceEdgeIDs) { }

	public void CollectAllEdgeIDs(ref HashSet<Int32>& faceEdgeIDs) { }

	public void CollectAllEdgeIDs(ref HashSet<Int32>& faceEdgeIDs, bool includeOuter, bool includeHole) { }

	public void CollectAllLoopIDs(ref List<Int32>& faceLoops) { }

	public bool ContainsEdge(Vector3 edgeP0, Vector3 edgeP1) { }

	public bool ContainsEdge(int vertex0ID, int vertex1ID) { }

	public bool FindClosestEdge(Vector3 pos, out int outClosestEdgeID, out Vector3 outPosOnEdge) { }

	public int FindLoopByEdgeID(int edgeID) { }

	public int FindOppositeEdge(int edgeID) { }

	public void Flip() { }

	public void GatherAllEdgesAdjacentFaceIDs(out HashSet<Int32>& outFaceIDs, bool includeHole = true) { }

	public void GatherAllVerticesAdjacentFaceIDs(out HashSet<Int32>& outFaceIDs) { }

	public void GatherHalfFaceElements(int vertex0ID, int vertex1ID, out List<Int32>& outVertexIDs, out List<Int32>& outLoopIDs, out List<Int32>& outUVIDs, int uvChannel = 0) { }

	public void GatherHalfFaceElementsMultiUV(int vertex0ID, int vertex1ID, out List<Int32>& outVertexIDs, out List<Int32>& outLoopIDs, out List<ValueTuple`2<Int32, List`1<Int32>>>& inMultiUVIDs) { }

	public AABB get_BoundBox() { }

	public int get_EntryHoleID() { }

	public int get_EntryLoopID() { }

	public bool get_IsAlive() { }

	public bool get_IsConvexHull() { }

	public bool get_IsFlat() { }

	public bool get_IsUnwrapped() { }

	public int get_LastHoleID() { }

	public int get_MatID() { }

	public PlaneEx get_Plane() { }

	public int get_SmoothingGroup() { }

	public byte get_UnwrappedChannel() { }

	public int get_UVIslandID() { }

	public int get_VertexNum() { }

	[Obsolete("너무느림. 파편화")]
	public Int32[] GetAllLoopList() { }

	public static float GetClosestEdgeDistance(Vector3 pos, List<Vector3> edges, out int outClosestIndex, out Vector3 outPosOnEdge) { }

	public float GetClosestLoopDistance(Vector3 pos, out int outClosestLoopID, out Vector3 outPosOnEdge) { }

	public EdMesh GetEdMesh() { }

	public EdFace GetFace() { }

	public int GetID() { }

	public Int32[] GetLoopList() { }

	public List<List`1<ValueTuple`3<Int32, Vector3, Vector2>>> GetLoopsLists() { }

	public float GetSignedUVArea(int uvChannel) { }

	public bool GetUnwrappedChannel(int uvChannel) { }

	public int GetUVIslandID(int uvChannel) { }

	public void GetUVList(int uvChannel, List<Int32> faceUVIDs) { }

	public Int32[] GetUVList(int uvChannel) { }

	public Vector2 GetUVWithInsidePoint(Vector3 pos) { }

	public void GetVertexList(List<Int32> faceVertexIDs) { }

	public Int32[] GetVertexList() { }

	public void InheritFace(EdFaceHelper parentFace, InheritFaceOptions options) { }

	private void InheritFace_EdegTurnExtraData(EdFaceHelper parentFace, InheritFaceOptions options) { }

	public void InvalidateCache() { }

	public bool IsPosInside(Vector3 pos) { }

	public bool IsUVInside(Vector2[] faceUVs, Vector2 uv) { }

	public bool IsUVInside(Vector2 uv) { }

	public bool IsVerticesCrossing(int crossV0ID, int crossV1ID) { }

	public void JoinAllEdgesAdjacentFaceIDs(ref HashSet<Int32>& outFaceIDs, bool excludeThis) { }

	public bool Rayhit(Ray localRay, out float outT) { }

	public void set_EntryHoleID(int value) { }

	public void set_EntryLoopID(int value) { }

	public void set_IsUnwrapped(bool value) { }

	public void set_MatID(int value) { }

	public void set_SmoothingGroup(int value) { }

	public void set_UnwrappedChannel(byte value) { }

	public void SetHelper(EdMesh inEdMesh, int inFaceID) { }

	public void SetUnwrappedChannel(int uvChannel, bool isUnwrapped) { }

	public virtual string ToString() { }

	public void UpdateLoopPosNormalUV() { }

	public void UpdatePlane() { }

	private static float VectorAngle3D(Vector3 a, Vector3 b, Vector3 normal) { }

}

