namespace Tripolygon.UModelerX.Runtime;

public class Triangulator
{
	public const int stereoTriangleLength = 6; //Field offset: 0x0

	public Triangulator() { }

	public static int DecodeRGBA(Color32 color) { }

	public static int DecodeUInt(int uintIndex) { }

	public static Color32 EncodeRGBA(uint index) { }

	private static int GetLoopID(EdMesh edMesh, int faceID, int vertexID) { }

	private static bool GetQuadTriangluateType(EdMesh edMesh, Int32[] loopIDs, int offset) { }

	public static bool HasHoles(EdMesh edMesh, int faceID) { }

	internal static bool IsConvexHull(EdMesh edMesh, Vector3 planeNormal, Int32[] loopIDs, int offset, int loopCount) { }

	public static bool Triangulate(EdMesh edMesh, int faceID, int offset, ref Int32[] stereoTriangles, out int outVertexNum) { }

	public static void TriangulateNGon(EdMesh edMesh, int faceID, out Int32[] nGonTriangles) { }

	public static void TriangulateWithExtraData(EdMesh edMesh, int faceID, int offset, ref Int32[] stereoTriangles) { }

}

