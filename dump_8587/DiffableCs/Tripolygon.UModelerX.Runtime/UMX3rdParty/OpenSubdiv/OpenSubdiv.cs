namespace UMX3rdParty.OpenSubdiv;

public class OpenSubdiv
{
	internal enum CreasingMethod : int
	{
		CREASE_UNIFORM = 0,
		CREASE_CHAIKIN = 1,
	}

	internal enum FVarLinearInterpolation : int
	{
		None = 0,
		CornersOnly = 1,
		CornersPlus1 = 2,
		CornersPlus2 = 3,
		Boundaries = 4,
		All = 5,
	}

	internal enum TriangleSubdivision : int
	{
		TRI_SUB_CATMARK = 0,
		TRI_SUB_SMOOTH = 1,
	}

	internal enum VtxBoundaryInterpolation : int
	{
		EdgeOnly = 1,
		EdgeAndCorner = 2,
	}


	public OpenSubdiv() { }

	public static void DeleteSubdivision(int subdivisionID) { }

	public static bool InitOpenCL() { }

	public static int InitSubdivision(int maxLevel, int numVertices, int numUVs, int numFaces, Int32[] vertsPerFace, Int32[] vertFaces, Int32[] uvFaces, ref int lenVertCount, ref int lenUVCount, ref int lenFacesCount, int subOptions) { }

	public static bool IsEnableOpenCL() { }

	public static void ReleaseOpenCL() { }

	public static int SetOption(VtxBoundaryInterpolation interpolation = 1, FVarLinearInterpolation linearInterpolation = 0, CreasingMethod creasing = 0, TriangleSubdivision triangleSubdivision = 0) { }

	public static void UpdateSubdivisionIndexBuffer(int subdivisionID, Int32[] outVertIndices, Int32[] outUVIndices, Int32[] outParentFaces) { }

	public static void UpdateSubdivisionVertexBuffer(int subdivisionID, Vector3[] verts, Vector2[] uvs, Vector3[] outVertex, Vector2[] outUV) { }

}

