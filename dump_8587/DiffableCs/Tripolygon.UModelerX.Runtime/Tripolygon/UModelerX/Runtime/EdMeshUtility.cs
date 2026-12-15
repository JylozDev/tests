namespace Tripolygon.UModelerX.Runtime;

public class EdMeshUtility
{

	public EdMeshUtility() { }

	public static float CalculateAngle(Vector3 centerPos, Vector3 pos, PlaneEx plane, float angleSnap) { }

	public static Vector3 CalculateBottomCenter(UModelerXEditableMesh modelerMesh) { }

	public static Vector3 CalculateCenter(UModelerXEditableMesh modelerMesh) { }

	public static AABB CalculateLocalAABBWithSelection(UModelerXEditableMesh modelerMesh, EdElemSelection selection) { }

	public static Vector3 CalculateTopCenter(UModelerXEditableMesh modelerMesh) { }

	public static Vector3 CalculateVertexNormal(EdMesh inMesh, int vertexID) { }

	public static AABB CalculateWorldAABB(UModelerXEditableMesh modelerMesh) { }

	public static bool ComputeCircumCircleRadiusAndCenter(Vector2 v0, Vector2 v1, Vector2 v2, out float out_radius, out Vector2 out_center) { }

	public static bool CreateArc(Vector2 first, Vector2 second, Vector2 third, int segment_count, out List<Vector2>& outPoints, out Vector2 circum_circle_center) { }

	public static List<Vector3> CreateDisk(Vector3 centerPos, float radius, int segmentNum, float angleSnap, PlaneEx plane, Vector3 cursorPos, List<Vector3> outSegments) { }

	private static void CreatePointOnArcT(Vector2 start, Vector2 center, float radian, int segmentCnt, out List<Vector2>& outPoints) { }

	private static void CreatePointsOnArc(float radius, Vector2 center, float startRadian, float diffRadian, int segmentCount, out List<Vector2>& outPoints) { }

	public static int FindNextLoopEdge(EdMesh edMesh, int edgeID, int vertexID) { }

	public static List<Int32> FindRingEdges(EdMesh edMesh, int edgeID, List<Int32> outRingEdgeIDs = null) { }

	public static int FindSharedEdge(EdMesh edMesh, int faceID0, int faceID1) { }

	public static void GetMultiChannelUVIDs(EdMesh edMesh, List<Int32> loopIDs, List<ValueTuple`2<Int32, List`1<Int32>>> uvChannelList) { }

	public static void KillFace(EdMesh edMesh, int faceID) { }

	public static void KillHoleInFace(EdMesh edMesh, int faceHoleID) { }

	public static void KillLoop(EdMesh edMesh, int loopID) { }

	public static void KillOnlyEdge(EdMesh edMesh, int edgeID) { }

	public static void KillOnlyFace(EdMesh edMesh, int faceID) { }

	public static void KillOnlyHoleInFace(EdMesh edMesh, int faceHoleID) { }

	public static void KillOnlyLoop(EdMesh edMesh, int loopID) { }

	public static void MovePivot(UModelerXEditableMesh modelerMesh, Vector3 targetWorldPivotPos) { }

	public static void MovePivot(EdMesh edMesh, Matrix4x4 localToWorldMatrix, Vector3 worldPosition, Vector3 targetWorldPivotPos) { }

	public static void SplitByFaceNormal(EdMesh edMesh, IEnumerable<Int32> FaceIDs, float normalAngle, ref List<List`1<Int32>>& smoothingGroup, ref List<HashSet`1<Int32>>& notSmoothingFaces) { }

	public static float SquaredDistanceToPoint(Vector2 p0, Vector2 p1, Vector2 point) { }

	public static void TransformMatrix4X4(EdMesh edMesh, Matrix4x4 applyMatrix4x4) { }

	public static void TransformVector3(EdMesh edMesh, Vector3 move) { }

	public static Int32[][] UVIslandizeFaces(EdMesh edMesh, IEnumerable<Int32> inSelectedFaceIDs, int uvChannel) { }

	public static bool ValidateCheck(EdMesh edMesh) { }

}

