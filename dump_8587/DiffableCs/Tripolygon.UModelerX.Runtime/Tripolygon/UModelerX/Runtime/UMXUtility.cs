namespace Tripolygon.UModelerX.Runtime;

public class UMXUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<String> <>9__40_0; //Field offset: 0x8
		public static Predicate<String> <>9__43_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <MirrorBone>b__43_0(string a) { }

		internal bool <SplitWords>b__40_0(string a) { }

	}

	internal enum Intersection : int
	{
		DontCross = 0,
		DontCrossParallel = 1,
		Cross = 2,
	}

	private static Vector3[] ElementalAxes; //Field offset: 0x0
	private static string splitPattern; //Field offset: 0x8
	private static String[] leftRightStrings; //Field offset: 0x10

	private static UMXUtility() { }

	public UMXUtility() { }

	public static bool AddedCheckAndMerge(List<Int32> vertexIDs, List<Int32> uvIDs, List<Int32> addedVertexIDs, List<Int32> addedUVIDs) { }

	public static bool AreCoplanar(Vector3 edge0V0, Vector3 edge0V1, Vector3 edge1V0, Vector3 edge10V1, float epsilon = 1E-05) { }

	public static void CalcTextureAxis(Vector3 normal, out Vector3 xv, out Vector3 yv) { }

	public static Vector3 CalculateFaceCenterPos(EdMesh edMesh, int faceID) { }

	public static Vector2 CalculateTexCoords(Vector3 pos, Vector3 normal) { }

	public static void CalculateTextureBasis(Vector3 normal, out Vector3 basisU, out Vector3 basisV) { }

	public static Mesh CloneMesh(Mesh sourceMesh) { }

	public static List<String> DifferenceWords(string inputA, string inputB) { }

	public static int FindNearestEdge(EdMesh edMesh, int faceId, Ray localRay) { }

	public static int FindNearestFace(EdMesh edMesh, PlaneEx plane, Ray localRay, out float outT) { }

	public static int FindNearestFace(EdMesh edMesh, Ray localRay, out float outT) { }

	public static int FindNearestFace(EdMesh edMesh, Int32[] nearstFaceIDs, Ray localRay, out float outT) { }

	public static int FindNearestVertex(Camera camera, Rect viewRect, EdMesh mesh, Ray localRay, out float outT) { }

	public static int FindSharedFaceIDFromTwoEdges(EdMesh edMesh, int edge0ID, int edge1ID) { }

	public static List<Int32> FindSharedFaceIDsFromTwoVertices(EdMesh edMesh, int vertex0ID, int vertex1ID) { }

	public static float GetAdaptedVertexSize(Camera camera, Vector3 worldPos) { }

	public static string GetDictionaryString(Dictionary<T, U> elems) { }

	public static string GetElemString(IEnumerable<T> elems) { }

	public static string GetElemString(IEnumerable elems) { }

	public static string GetElemString(IEnumerable<Int32> elems, int start, int end) { }

	public static Intersection GetIntersection(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2, out Vector2 intersection, out float t) { }

	public static float GetScreenSize(Camera camera) { }

	public static bool IsPointLocatedOnEdge(EdMesh edMesh, Vector3 point, int edgeID) { }

	public static Vector2 LocalPosToCameraPos(Camera camera, Vector3 localPos) { }

	public static bool MirrorBone(string inputA, string inputB) { }

	public static bool RaycastToSphere(Ray ray, Vector3 center, float radius) { }

	public static bool RayCylinderIntersection(Vector3 p1, Vector3 p2, Vector3 rayOrigin, Vector3 rayDir, float radius, out float distance, out Vector3 hitPoint) { }

	public static bool RayhitToEdge(Vector3 edgeP0, Vector3 edgeP1, Ray ray, out float outT, float hitRadius = 0,02) { }

	public static bool RayhitToEdge(EdMesh edMesh, int edgeID, Ray ray, out float outT, float hitRadius = 0,002) { }

	public static bool RayhitToEdgeAffectCameraDist(Vector3 edgeP0, Vector3 edgeP1, Ray ray, out float outT, float hitRadius = 0,002) { }

	public static bool RayhitToEdgeSegment(EdMesh edMesh, int edgeID, Ray ray, out float outDistance, float screenSize, float hitRadius) { }

	public static bool RayhitToFace(EdMesh edMesh, int faceID, Ray localRay, out float outT) { }

	public static int RayhitToFaceEdges(EdMesh edMesh, int faceId, Ray localRay, out float outT, float screenSize) { }

	public static int RayhitToFaceVertices(EdMesh edMesh, int faceID, Ray localRay, Vector3 localCameraPos, float screenSize, out float outT) { }

	public static bool RayhitToVertex(EdMesh edMesh, int vertexID, Ray localRay, Vector3 localCameraPos, float screenSize, out float outT) { }

	public static bool RayIntersectsEdge(Vector3 rayOrigin, Vector3 rayDir, Vector3 edgeStart, Vector3 edgeEnd, out float distance) { }

	public static bool RayIntersectsEdgeDouble(Vector3 edgeV0, Vector3 edgeV1, Ray ray, out float distance) { }

	public static List<T> RotateList(List<T> list, int newStartIndex, bool clipStartAndEnd) { }

	public static List<String> SplitWords(string input) { }

	public static Ray ToLocalRay(Ray worldRay) { }

	public static Vector2 TransformUV(Vector2 uv, FaceUVParam faceUVParam, Vector2 uvCenter) { }

}

